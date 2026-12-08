from __future__ import annotations

from datetime import datetime, timedelta
from pathlib import Path
import random

import numpy as np
import pandas as pd
from sqlalchemy import text

from src.db import ensure_database_exists, get_engine, run_sql_file


def _clean_text(val: object, default: str = "") -> str:
    if val is None or (isinstance(val, float) and np.isnan(val)) or pd.isna(val):
        return default
    s = str(val).strip()
    if not s or s.lower() in {"none", "nan", "null", "-"}:
        return default
    # Türkçe karakter duyarlı title case ve yaygın başlık düzeltmeleri
    words = [w for w in s.split() if w]
    formatted = []
    for w in words:
        lower_w = w.lower()
        if lower_w == "çarşı":
            formatted.append("Çarşı")
        elif lower_w == "ve":
            formatted.append("ve")
        elif lower_w == "&":
            formatted.append("&")
        elif lower_w == "usb-c":
            formatted.append("USB-C")
        elif lower_w == "xl":
            formatted.append("XL")
        elif lower_w == "mah":
            formatted.append("mAh")
        elif lower_w == "1080p":
            formatted.append("1080p")
        else:
            formatted.append(w.capitalize())
    return " ".join(formatted)


def generate_raw_store_data(seed: int = 42) -> dict[str, pd.DataFrame]:
    rng = random.Random(seed)
    np_rng = np.random.default_rng(seed)

    subeler_df = pd.DataFrame(
        [
            {"SubeAdi": "Kadıköy Merkez", "Sehir": "İstanbul"},
            {"SubeAdi": "Ümraniye Meydan", "Sehir": "İstanbul"},
            {"SubeAdi": "Beşiktaş Çarşı", "Sehir": "İstanbul"},
            {"SubeAdi": "Çankaya", "Sehir": "Ankara"},
        ]
    )

    urunler_df = pd.DataFrame(
        [
            # Elektronik
            {"UrunAdi": "Mekanik Klavye", "Kategori": "Elektronik", "AlisFiyati": 1150.0, "SatisFiyati": 1899.0, "MevcutStok": 26},
            {"UrunAdi": "Kablosuz Mouse", "Kategori": "Elektronik", "AlisFiyati": 340.0, "SatisFiyati": 599.0, "MevcutStok": 48},
            {"UrunAdi": "Kablosuz Kulaklık", "Kategori": "Elektronik", "AlisFiyati": 950.0, "SatisFiyati": 1599.0, "MevcutStok": 22},
            {"UrunAdi": "Webcam 1080p", "Kategori": "Elektronik", "AlisFiyati": 620.0, "SatisFiyati": 1049.0, "MevcutStok": 30},
            {"UrunAdi": "Aksiyon Kamerası", "Kategori": "Elektronik", "AlisFiyati": 3400.0, "SatisFiyati": 4999.0, "MevcutStok": 32},  # Ölü stok adayı
            {"UrunAdi": "Akıllı Saat Bandı", "Kategori": "Elektronik", "AlisFiyati": 700.0, "SatisFiyati": 1199.0, "MevcutStok": 25},

            # Aksesuar
            {"UrunAdi": "USB-C Şarj Kablosu", "Kategori": "Aksesuar", "AlisFiyati": 85.0, "SatisFiyati": 199.0, "MevcutStok": 120},
            {"UrunAdi": "Laptop Standı", "Kategori": "Aksesuar", "AlisFiyati": 410.0, "SatisFiyati": 749.0, "MevcutStok": 32},
            {"UrunAdi": "10000 mAh Powerbank", "Kategori": "Aksesuar", "AlisFiyati": 480.0, "SatisFiyati": 849.0, "MevcutStok": 38},
            {"UrunAdi": "USB Hub 4-Port", "Kategori": "Aksesuar", "AlisFiyati": 240.0, "SatisFiyati": 459.0, "MevcutStok": 44},
            {"UrunAdi": "Mousepad XL", "Kategori": "Aksesuar", "AlisFiyati": 130.0, "SatisFiyati": 279.0, "MevcutStok": 60},

            # Ev & Yaşam
            {"UrunAdi": "Termos Bardak", "Kategori": "Ev & Yaşam", "AlisFiyati": 250.0, "SatisFiyati": 469.0, "MevcutStok": 55},
            {"UrunAdi": "Masa Lambası", "Kategori": "Ev & Yaşam", "AlisFiyati": 540.0, "SatisFiyati": 949.0, "MevcutStok": 24},
            {"UrunAdi": "Aromaterapi Difüzör", "Kategori": "Ev & Yaşam", "AlisFiyati": 390.0, "SatisFiyati": 699.0, "MevcutStok": 28},
            {"UrunAdi": "Dijital Mutfak Terazisi", "Kategori": "Ev & Yaşam", "AlisFiyati": 210.0, "SatisFiyati": 399.0, "MevcutStok": 38},
            {"UrunAdi": "Dekoratif Duvar Saati", "Kategori": "Ev & Yaşam", "AlisFiyati": 680.0, "SatisFiyati": 1149.0, "MevcutStok": 18},  # Ölü stok adayı

            # Ofis & Kırtasiye
            {"UrunAdi": "Ergonomik Ayak Dayama", "Kategori": "Ofis & Kırtasiye", "AlisFiyati": 310.0, "SatisFiyati": 569.0, "MevcutStok": 26},
            {"UrunAdi": "Manyetik Planlayıcı Pano", "Kategori": "Ofis & Kırtasiye", "AlisFiyati": 160.0, "SatisFiyati": 319.0, "MevcutStok": 45},
            {"UrunAdi": "Metal Masa Düzenleyici", "Kategori": "Ofis & Kırtasiye", "AlisFiyati": 145.0, "SatisFiyati": 289.0, "MevcutStok": 48},
            {"UrunAdi": "Ajanda & Kalem Seti", "Kategori": "Ofis & Kırtasiye", "AlisFiyati": 110.0, "SatisFiyati": 229.0, "MevcutStok": 55},

            # Kişisel Bakım
            {"UrunAdi": "Şarjlı Tıraş Makinesi", "Kategori": "Kişisel Bakım", "AlisFiyati": 650.0, "SatisFiyati": 1149.0, "MevcutStok": 20},
            {"UrunAdi": "İyonik Saç Kurutma Makinesi", "Kategori": "Kişisel Bakım", "AlisFiyati": 780.0, "SatisFiyati": 1349.0, "MevcutStok": 18},
            {"UrunAdi": "Sonic Yüz Temizleme Cihazı", "Kategori": "Kişisel Bakım", "AlisFiyati": 320.0, "SatisFiyati": 599.0, "MevcutStok": 34},
            {"UrunAdi": "Seyahat Bakım Çantası", "Kategori": "Kişisel Bakım", "AlisFiyati": 120.0, "SatisFiyati": 249.0, "MevcutStok": 50},
        ]
    )

    adlar = [
        "Ahmet", "Elif", "Mert", "Zeynep", "Burak", "Selin", "Emre", "Deniz", "Can", "İrem",
        "Hakan", "Buse", "Kerem", "Ece", "Arda", "Ceren", "Kaan", "Melis", "Yusuf", "Defne",
    ]
    soyadlar = [
        "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Aydın", "Arslan", "Koç", "Özdemir", "Yıldız",
        "Korkmaz", "Polat", "Aksoy", "Doğan", "Yalçın", "Güneş",
    ]
    sehirler = ["İstanbul", "Ankara", "İzmir", "Bursa", "Antalya"]

    musteriler_rows = []
    base_reg_date = datetime(2026, 8, 15)
    for idx in range(1, 81):
        ad_soyad = "  kerem yılmaz  " if idx == 42 else f"{rng.choice(adlar)} {rng.choice(soyadlar)}"
        musteriler_rows.append(
            {
                "MusteriRef": idx,
                "AdSoyad": ad_soyad,
                "KayitTarihi": (base_reg_date + timedelta(days=int(np_rng.integers(0, 60)))).date(),
                "Sehir": rng.choice(sehirler),
            }
        )
    musteriler_df = pd.DataFrame(musteriler_rows)

    # 5 (Aksiyon Kamerası) ve 16 (Dekoratif Duvar Saati) ölü stok kalsın; diğer 22 ürün düzenli satılsın
    aktif_urunler = [u for u in range(1, 25) if u not in (5, 16)]
    yildiz_urunler = [1, 2, 3, 7, 8, 9, 12, 13, 21, 22]

    satislar_rows = []
    detaylar_rows = []
    start_dt = datetime(2026, 9, 20, 10, 0)

    # Önce 1..80 arasındaki HER müşteriye en az 1 tamamlanmış satış ata ki 0 / 999 yığılması olmasın
    musteri_kuyrugu = list(range(1, 81))
    rng.shuffle(musteri_kuyrugu)

    for satis_idx in range(1, 521):
        if satis_idx <= 80:
            musteri_ref = musteri_kuyrugu[satis_idx - 1]
        elif satis_idx <= 220:
            # Sadık / sık alışveriş yapan grup (1..20)
            musteri_ref = rng.choice(list(range(1, 21)))
        elif satis_idx <= 340:
            # Yeni / son dönem müşterileri (61..80)
            musteri_ref = rng.choice(list(range(61, 81)))
        else:
            musteri_ref = int(np_rng.integers(1, 81))

        if musteri_ref in range(1, 21):
            day_offset = int(np_rng.integers(35, 75))
        elif musteri_ref in range(21, 45):
            day_offset = int(np_rng.integers(0, 35))
        elif musteri_ref in range(61, 81):
            day_offset = int(np_rng.integers(55, 75))
        else:
            day_offset = int(np_rng.integers(10, 72))

        saat = rng.choices(
            list(range(9, 22)),
            weights=[1, 1, 2, 3, 3, 2, 2, 3, 4, 4, 3, 2, 1],
            k=1,
        )[0]
        dakika = int(np_rng.integers(0, 60))
        dt = start_dt + timedelta(days=day_offset, hours=saat, minutes=dakika)

        sube_idx = int(np_rng.integers(1, len(subeler_df) + 1))
        durum = "Tamamlandi" if satis_idx <= 80 else rng.choices(
            ["Tamamlandi", "Iptal", "Iade"], weights=[0.88, 0.06, 0.06], k=1
        )[0]

        satislar_rows.append(
            {
                "SatisRef": satis_idx,
                "MusteriRef": musteri_ref,
                "SubeRef": sube_idx,
                "IslemTarihi": dt,
                "Durum": durum,
            }
        )

        kalem_sayisi = int(np_rng.integers(1, 5))
        secilen_urunler = []
        for _ in range(kalem_sayisi):
            aday = rng.choice(yildiz_urunler) if rng.random() < 0.62 else rng.choice(aktif_urunler)
            if aday not in secilen_urunler:
                secilen_urunler.append(aday)

        if 1 in secilen_urunler and 2 not in secilen_urunler and rng.random() < 0.35:
            secilen_urunler.append(2)
        if 7 in secilen_urunler and 9 not in secilen_urunler and rng.random() < 0.30:
            secilen_urunler.append(9)

        for u_idx in secilen_urunler:
            adet = int(np_rng.integers(1, 4))
            fiyat = float(urunler_df.loc[u_idx - 1, "SatisFiyati"])
            detaylar_rows.append(
                {
                    "SatisRef": satis_idx,
                    "UrunRef": u_idx,
                    "Adet": adet,
                    "BirimFiyat": fiyat,
                }
            )

    return {
        "subeler": subeler_df,
        "urunler": urunler_df,
        "musteriler": musteriler_df,
        "satislar": pd.DataFrame(satislar_rows),
        "detaylar": pd.DataFrame(detaylar_rows),
    }


def clean_store_data(raw_data: dict[str, pd.DataFrame]) -> dict[str, pd.DataFrame]:
    # 1. Şubeler
    subeler = raw_data["subeler"].copy()
    subeler["SubeAdi"] = subeler["SubeAdi"].apply(lambda x: _clean_text(x, "Merkez Şube"))
    subeler["Sehir"] = subeler["Sehir"].apply(lambda x: _clean_text(x, "Belirtilmemiş"))
    subeler = subeler.drop_duplicates(subset=["SubeAdi", "Sehir"]).reset_index(drop=True)
    subeler["SubeID"] = np.arange(1, len(subeler) + 1)

    # 2. Ürünler
    urunler = raw_data["urunler"].copy()
    urunler["UrunAdi"] = urunler["UrunAdi"].apply(lambda x: _clean_text(x, "İsimsiz Ürün"))
    urunler["Kategori"] = urunler["Kategori"].apply(lambda x: _clean_text(x, "Genel"))
    urunler["AlisFiyati"] = pd.to_numeric(urunler["AlisFiyati"], errors="coerce").fillna(0.0)
    urunler["SatisFiyati"] = pd.to_numeric(urunler["SatisFiyati"], errors="coerce").fillna(0.0)
    urunler["MevcutStok"] = pd.to_numeric(urunler["MevcutStok"], errors="coerce").fillna(0).astype(int)

    urunler = urunler[
        (urunler["AlisFiyati"] > 0)
        & (urunler["SatisFiyati"] > 0)
        & (urunler["SatisFiyati"] >= urunler["AlisFiyati"])
        & (urunler["MevcutStok"] >= 0)
    ].copy()
    urunler = urunler.drop_duplicates(subset=["UrunAdi", "Kategori"]).reset_index(drop=True)
    urunler["UrunID"] = np.arange(1, len(urunler) + 1)

    # 3. Müşteriler
    musteriler = raw_data["musteriler"].copy()
    musteriler["AdSoyad"] = musteriler["AdSoyad"].apply(lambda x: _clean_text(x, "Misafir Müşteri"))
    musteriler["Sehir"] = musteriler["Sehir"].apply(lambda x: _clean_text(x, "Belirtilmemiş"))
    musteriler["KayitTarihi"] = pd.to_datetime(musteriler["KayitTarihi"], errors="coerce").fillna(
        pd.Timestamp("2026-08-15")
    )
    musteriler = musteriler.reset_index(drop=True)
    musteriler["MusteriID"] = np.arange(1, len(musteriler) + 1)

    ref_to_musteri_id = dict(zip(musteriler["MusteriRef"], musteriler["MusteriID"]))
    ref_to_sube_id = {idx + 1: int(row["SubeID"]) for idx, row in subeler.iterrows()}
    ref_to_urun_id = {idx + 1: int(row["UrunID"]) for idx, row in urunler.iterrows()}

    # 4. Satışlar
    satislar = raw_data["satislar"].copy()
    satislar["MusteriID"] = satislar["MusteriRef"].map(ref_to_musteri_id)
    satislar["SubeID"] = satislar["SubeRef"].map(ref_to_sube_id)
    satislar["IslemTarihi"] = pd.to_datetime(satislar["IslemTarihi"], errors="coerce")
    satislar["Durum"] = satislar["Durum"].apply(lambda x: _clean_text(x, "Tamamlandi"))

    satislar = satislar.dropna(subset=["MusteriID", "SubeID", "IslemTarihi"]).copy()
    satislar = satislar.drop_duplicates(subset=["SatisRef"]).reset_index(drop=True)
    satislar["MusteriID"] = satislar["MusteriID"].astype(int)
    satislar["SubeID"] = satislar["SubeID"].astype(int)
    satislar["SatisID"] = np.arange(1, len(satislar) + 1)

    ref_to_satis_id = dict(zip(satislar["SatisRef"], satislar["SatisID"]))

    # 5. Satış Detayları
    detaylar = raw_data["detaylar"].copy()
    detaylar["SatisID"] = detaylar["SatisRef"].map(ref_to_satis_id)
    detaylar["UrunID"] = detaylar["UrunRef"].map(ref_to_urun_id)
    detaylar["Adet"] = pd.to_numeric(detaylar["Adet"], errors="coerce").fillna(0).astype(int)
    detaylar["BirimFiyat"] = pd.to_numeric(detaylar["BirimFiyat"], errors="coerce").fillna(0.0)

    detaylar = detaylar.dropna(subset=["SatisID", "UrunID"]).copy()
    detaylar = detaylar[(detaylar["Adet"] > 0) & (detaylar["BirimFiyat"] > 0)].copy()
    detaylar["SatisID"] = detaylar["SatisID"].astype(int)
    detaylar["UrunID"] = detaylar["UrunID"].astype(int)
    detaylar = detaylar.groupby(["SatisID", "UrunID"], as_index=False).agg(
        Adet=("Adet", "sum"),
        BirimFiyat=("BirimFiyat", "mean"),
    )
    detaylar["SatirToplami"] = (detaylar["Adet"] * detaylar["BirimFiyat"]).round(2)

    return {
        "subeler": subeler[["SubeID", "SubeAdi", "Sehir"]],
        "urunler": urunler[["UrunID", "UrunAdi", "Kategori", "AlisFiyati", "SatisFiyati", "MevcutStok"]],
        "musteriler": musteriler[["MusteriID", "AdSoyad", "KayitTarihi", "Sehir"]],
        "satislar": satislar[["SatisID", "MusteriID", "SubeID", "IslemTarihi", "Durum"]],
        "detaylar": detaylar[["SatisID", "UrunID", "Adet", "BirimFiyat", "SatirToplami"]],
    }


def load_clean_data_to_sql(clean_data: dict[str, pd.DataFrame]) -> dict[str, int]:
    ensure_database_exists()
    schema_path = Path(__file__).resolve().parent.parent / "sql" / "01_schema.sql"
    if schema_path.exists():
        run_sql_file(schema_path)

    engine = get_engine()

    with engine.begin() as conn:
        conn.execute(text("DELETE FROM SatisDetaylari"))
        conn.execute(text("DELETE FROM Satislar"))
        conn.execute(text("DELETE FROM Musteriler"))
        conn.execute(text("DELETE FROM Urunler"))
        conn.execute(text("DELETE FROM Subeler"))

        for _, row in clean_data["subeler"].iterrows():
            conn.execute(
                text(
                    "SET IDENTITY_INSERT Subeler ON; "
                    "INSERT INTO Subeler (SubeID, SubeAdi, Sehir) VALUES (:SubeID, :SubeAdi, :Sehir); "
                    "SET IDENTITY_INSERT Subeler OFF;"
                ),
                {"SubeID": int(row["SubeID"]), "SubeAdi": row["SubeAdi"], "Sehir": row["Sehir"]},
            )

        for _, row in clean_data["urunler"].iterrows():
            conn.execute(
                text(
                    "SET IDENTITY_INSERT Urunler ON; "
                    "INSERT INTO Urunler (UrunID, UrunAdi, Kategori, AlisFiyati, SatisFiyati, MevcutStok) "
                    "VALUES (:UrunID, :UrunAdi, :Kategori, :AlisFiyati, :SatisFiyati, :MevcutStok); "
                    "SET IDENTITY_INSERT Urunler OFF;"
                ),
                {
                    "UrunID": int(row["UrunID"]),
                    "UrunAdi": row["UrunAdi"],
                    "Kategori": row["Kategori"],
                    "AlisFiyati": float(row["AlisFiyati"]),
                    "SatisFiyati": float(row["SatisFiyati"]),
                    "MevcutStok": int(row["MevcutStok"]),
                },
            )

        for _, row in clean_data["musteriler"].iterrows():
            kayit_dt = pd.to_datetime(row["KayitTarihi"]).to_pydatetime()
            conn.execute(
                text(
                    "SET IDENTITY_INSERT Musteriler ON; "
                    "INSERT INTO Musteriler (MusteriID, AdSoyad, KayitTarihi, Sehir) "
                    "VALUES (:MusteriID, :AdSoyad, :KayitTarihi, :Sehir); "
                    "SET IDENTITY_INSERT Musteriler OFF;"
                ),
                {
                    "MusteriID": int(row["MusteriID"]),
                    "AdSoyad": row["AdSoyad"],
                    "KayitTarihi": kayit_dt,
                    "Sehir": row["Sehir"],
                },
            )

        for _, row in clean_data["satislar"].iterrows():
            islem_dt = pd.to_datetime(row["IslemTarihi"]).to_pydatetime()
            conn.execute(
                text(
                    "SET IDENTITY_INSERT Satislar ON; "
                    "INSERT INTO Satislar (SatisID, MusteriID, SubeID, IslemTarihi, Durum) "
                    "VALUES (:SatisID, :MusteriID, :SubeID, :IslemTarihi, :Durum); "
                    "SET IDENTITY_INSERT Satislar OFF;"
                ),
                {
                    "SatisID": int(row["SatisID"]),
                    "MusteriID": int(row["MusteriID"]),
                    "SubeID": int(row["SubeID"]),
                    "IslemTarihi": islem_dt,
                    "Durum": row["Durum"],
                },
            )

        for _, row in clean_data["detaylar"].iterrows():
            conn.execute(
                text(
                    "INSERT INTO SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat, SatirToplami) "
                    "VALUES (:SatisID, :UrunID, :Adet, :BirimFiyat, :SatirToplami);"
                ),
                {
                    "SatisID": int(row["SatisID"]),
                    "UrunID": int(row["UrunID"]),
                    "Adet": int(row["Adet"]),
                    "BirimFiyat": float(row["BirimFiyat"]),
                    "SatirToplami": float(row["SatirToplami"]),
                },
            )

    return {
        "subeler": len(clean_data["subeler"]),
        "urunler": len(clean_data["urunler"]),
        "musteriler": len(clean_data["musteriler"]),
        "satislar": len(clean_data["satislar"]),
        "detaylar": len(clean_data["detaylar"]),
    }


if __name__ == "__main__":
    raw = generate_raw_store_data()
    cleaned = clean_store_data(raw)
    counts = load_clean_data_to_sql(cleaned)
    print("Aktarım tamamlandı:", counts)