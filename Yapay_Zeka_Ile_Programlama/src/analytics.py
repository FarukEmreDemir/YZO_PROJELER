from itertools import combinations
import numpy as np
import pandas as pd
from src.db import read_table_df


def load_enriched_sales_df() -> pd.DataFrame:
    subeler = read_table_df("Subeler")
    urunler = read_table_df("Urunler")
    musteriler = read_table_df("Musteriler")
    satislar = read_table_df("Satislar")
    detaylar = read_table_df("SatisDetaylari")

    satislar["IslemTarihi"] = pd.to_datetime(satislar["IslemTarihi"])
    musteriler["KayitTarihi"] = pd.to_datetime(musteriler["KayitTarihi"])

    df = (
        detaylar.merge(satislar, on="SatisID", how="inner")
        .merge(urunler, on="UrunID", how="inner", suffixes=("", "_Urun"))
        .merge(musteriler, on="MusteriID", how="inner", suffixes=("", "_Musteri"))
        .merge(subeler, on="SubeID", how="inner", suffixes=("", "_Sube"))
    )
    if "Sehir_Sube" in df.columns:
        df["Sehir"] = df["Sehir_Sube"]
    elif "Sehir_x" in df.columns:
        df["Sehir"] = df["Sehir_x"]

    df["SatirCiro"] = df["Adet"] * df["BirimFiyat"]
    df["SatirMaliyet"] = df["Adet"] * df["AlisFiyati"]
    df["SatirKar"] = df["SatirCiro"] - df["SatirMaliyet"]
    df["Tarih"] = df["IslemTarihi"].dt.date
    df["Saat"] = df["IslemTarihi"].dt.hour
    df["GunAdi"] = df["IslemTarihi"].dt.day_name()

    gun_ceviri = {
        "Monday": "Pazartesi",
        "Tuesday": "Salı",
        "Wednesday": "Çarşamba",
        "Thursday": "Perşembe",
        "Friday": "Cuma",
        "Saturday": "Cumartesi",
        "Sunday": "Pazar",
    }
    df["GunAdiTR"] = df["GunAdi"].map(gun_ceviri).fillna(df["GunAdi"])
    return df, urunler, musteriler, subeler, satislar


def filter_sales_data(
    df: pd.DataFrame,
    start_date=None,
    end_date=None,
    subeler=None,
    kategoriler=None,
    only_completed: bool = True,
) -> pd.DataFrame:
    out = df.copy()
    if only_completed:
        out = out[out["Durum"] == "Tamamlandi"]
    if start_date is not None:
        out = out[out["Tarih"] >= start_date]
    if end_date is not None:
        out = out[out["Tarih"] <= end_date]
    if subeler:
        out = out[out["SubeAdi"].isin(subeler)]
    if kategoriler:
        out = out[out["Kategori"].isin(kategoriler)]
    return out.reset_index(drop=True)


def compute_kpis(filtered_df: pd.DataFrame) -> dict:
    if filtered_df.empty:
        return {
            "toplam_ciro": 0.0,
            "toplam_kar": 0.0,
            "kar_orani_pct": 0.0,
            "satis_adedi": 0,
            "urun_adedi": 0,
            "ortalama_sepet": 0.0,
        }

    toplam_ciro = float(filtered_df["SatirCiro"].sum())
    toplam_kar = float(filtered_df["SatirKar"].sum())
    kar_orani_pct = (toplam_kar / toplam_ciro * 100.0) if toplam_ciro > 0 else 0.0

    sepet_tutari = filtered_df.groupby("SatisID")["SatirCiro"].sum()
    satis_adedi = int(sepet_tutari.shape[0])
    urun_adedi = int(filtered_df["Adet"].sum())
    ortalama_sepet = float(sepet_tutari.mean()) if satis_adedi > 0 else 0.0

    return {
        "toplam_ciro": round(toplam_ciro, 2),
        "toplam_kar": round(toplam_kar, 2),
        "kar_orani_pct": round(kar_orani_pct, 2),
        "satis_adedi": satis_adedi,
        "urun_adedi": urun_adedi,
        "ortalama_sepet": round(ortalama_sepet, 2),
    }


def analyze_products_and_stock(filtered_df: pd.DataFrame, urunler_df: pd.DataFrame) -> tuple[pd.DataFrame, pd.DataFrame]:
    satis_ozet = (
        filtered_df.groupby(["UrunID", "UrunAdi", "Kategori", "MevcutStok"], as_index=False)
        .agg(
            SatilanAdet=("Adet", "sum"),
            ToplamCiro=("SatirCiro", "sum"),
            ToplamKar=("SatirKar", "sum"),
        )
    )

    katalog = urunler_df[["UrunID", "UrunAdi", "Kategori", "MevcutStok"]].copy()
    merged = katalog.merge(
        satis_ozet[["UrunID", "SatilanAdet", "ToplamCiro", "ToplamKar"]],
        on="UrunID",
        how="left",
    )
    merged["SatilanAdet"] = merged["SatilanAdet"].fillna(0).astype(int)
    merged["ToplamCiro"] = merged["ToplamCiro"].fillna(0.0).round(2)
    merged["ToplamKar"] = merged["ToplamKar"].fillna(0.0).round(2)

    yildiz_urunler = merged.sort_values(by=["ToplamKar", "SatilanAdet"], ascending=[False, False]).reset_index(drop=True)

    # Ölü stok: stokta ürün varken satış adedi 0 veya çok düşük olanlar
    olu_stoklar = merged[(merged["MevcutStok"] > 0) & (merged["SatilanAdet"] <= 2)].sort_values(
        by=["SatilanAdet", "MevcutStok"], ascending=[True, False]
    ).reset_index(drop=True)

    return yildiz_urunler, olu_stoklar


def analyze_time_and_dimensions(filtered_df: pd.DataFrame) -> dict[str, pd.DataFrame]:
    if filtered_df.empty:
        empty = pd.DataFrame()
        return {"saat": empty, "gun": empty, "sube": empty, "kategori": empty}

    saat_df = (
        filtered_df.groupby("Saat", as_index=False)
        .agg(IslemSayisi=("SatisID", "nunique"), Ciro=("SatirCiro", "sum"))
        .sort_values("Saat")
    )

    gun_sirasi = ["Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar"]
    gun_df = (
        filtered_df.groupby("GunAdiTR", as_index=False)
        .agg(IslemSayisi=("SatisID", "nunique"), Ciro=("SatirCiro", "sum"))
    )
    gun_df["Sira"] = gun_df["GunAdiTR"].apply(lambda g: gun_sirasi.index(g) if g in gun_sirasi else 99)
    gun_df = gun_df.sort_values("Sira").drop(columns=["Sira"]).reset_index(drop=True)

    sube_group_cols = ["SubeAdi", "Sehir"] if "Sehir" in filtered_df.columns else ["SubeAdi"]
    sube_df = (
        filtered_df.groupby(sube_group_cols, as_index=False)
        .agg(IslemSayisi=("SatisID", "nunique"), Ciro=("SatirCiro", "sum"), Kar=("SatirKar", "sum"))
        .sort_values("Ciro", ascending=False)
        .reset_index(drop=True)
    )
    if "Sehir" not in sube_df.columns:
        sube_df["Sehir"] = "Bilinmiyor"

    kategori_df = (
        filtered_df.groupby("Kategori", as_index=False)
        .agg(SatilanAdet=("Adet", "sum"), Ciro=("SatirCiro", "sum"), Kar=("SatirKar", "sum"))
        .sort_values("Ciro", ascending=False)
        .reset_index(drop=True)
    )

    return {"saat": saat_df, "gun": gun_df, "sube": sube_df, "kategori": kategori_df}


def segment_customers(filtered_df: pd.DataFrame, musteriler_df: pd.DataFrame) -> pd.DataFrame:
    ref_date = filtered_df["IslemTarihi"].max() if not filtered_df.empty else pd.Timestamp.now()

    agg_df = (
        filtered_df.groupby(["MusteriID", "AdSoyad"], as_index=False)
        .agg(
            AlisverisSikligi=("SatisID", "nunique"),
            ToplamHarcama=("SatirCiro", "sum"),
            SonIslemTarihi=("IslemTarihi", "max"),
        )
    )

    full_cust = musteriler_df[["MusteriID", "AdSoyad", "Sehir"]].merge(agg_df, on=["MusteriID", "AdSoyad"], how="left")
    full_cust["AlisverisSikligi"] = full_cust["AlisverisSikligi"].fillna(0).astype(int)
    full_cust["ToplamHarcama"] = full_cust["ToplamHarcama"].fillna(0.0).round(2)
    full_cust["SonIslemGunOnce"] = (ref_date - full_cust["SonIslemTarihi"]).dt.days.fillna(999).astype(int)

    med_siklik = max(1.0, float(full_cust[full_cust["AlisverisSikligi"] > 0]["AlisverisSikligi"].median())) if (full_cust["AlisverisSikligi"] > 0).any() else 1.0
    med_harcama = float(full_cust[full_cust["ToplamHarcama"] > 0]["ToplamHarcama"].median()) if (full_cust["ToplamHarcama"] > 0).any() else 0.0

    def label_segment(row) -> str:
        if row["AlisverisSikligi"] == 0:
            return "Pasif / Hiç Alım Yok"
        if row["SonIslemGunOnce"] > 25 and row["AlisverisSikligi"] >= med_siklik:
            return "Kaybedilme Riski"
        if row["AlisverisSikligi"] >= med_siklik and row["ToplamHarcama"] >= med_harcama:
            return "Sadık Müşteri"
        if row["AlisverisSikligi"] == 1 and row["SonIslemGunOnce"] <= 15:
            return "Yeni Müşteri"
        return "Düzenli / Standart"

    full_cust["Segment"] = full_cust.apply(label_segment, axis=1)
    return full_cust.sort_values(by=["ToplamHarcama", "AlisverisSikligi"], ascending=[False, False]).reset_index(drop=True)

    full_cust["Segment"] = full_cust.apply(label_segment, axis=1)
    return full_cust.sort_values(by=["ToplamHarcama", "AlisverisSikligi"], ascending=[False, False]).reset_index(drop=True)


def analyze_frequently_bought_together(filtered_df: pd.DataFrame, top_n: int = 8) -> pd.DataFrame:
    if filtered_df.empty:
        return pd.DataFrame(columns=["UrunA", "UrunB", "BirlikteSatisAdedi", "Oneri"])

    pair_counts: dict[tuple[str, str], int] = {}
    for _, grp in filtered_df.groupby("SatisID"):
        items = sorted(set(grp["UrunAdi"].dropna().tolist()))
        if len(items) >= 2:
            for a, b in combinations(items, 2):
                pair_counts[(a, b)] = pair_counts.get((a, b), 0) + 1

    if not pair_counts:
        return pd.DataFrame(columns=["UrunA", "UrunB", "BirlikteSatisAdedi", "Oneri"])

    rows = [
        {
            "UrunA": a,
            "UrunB": b,
            "BirlikteSatisAdedi": count,
            "Oneri": f"'{a}' ve '{b}' için ikili kampanya paketi veya yan yana raf yerleşimi değerlendirilebilir.",
        }
        for (a, b), count in pair_counts.items()
    ]
    return pd.DataFrame(rows).sort_values("BirlikteSatisAdedi", ascending=False).head(top_n).reset_index(drop=True)


def forecast_sales_and_stock(filtered_df: pd.DataFrame, urunler_df: pd.DataFrame, horizon_days: int = 14) -> tuple[pd.DataFrame, pd.DataFrame]:
    if filtered_df.empty:
        return pd.DataFrame(), pd.DataFrame()

    daily = (
        filtered_df.groupby("Tarih", as_index=False)
        .agg(GunlukAdet=("Adet", "sum"), GunlukCiro=("SatirCiro", "sum"))
        .sort_values("Tarih")
    )
    daily["Tarih_dt"] = pd.to_datetime(daily["Tarih"])

    # Son pencere ortalaması ve doğrusal eğilim (trend) karışımı
    y_adet = daily["GunlukAdet"].to_numpy(dtype=float)
    y_ciro = daily["GunlukCiro"].to_numpy(dtype=float)

    if len(y_adet) >= 3:
        x = np.arange(len(y_adet), dtype=float)
        slope_adet, intercept_adet = np.polyfit(x, y_adet, 1)
        slope_ciro, intercept_ciro = np.polyfit(x, y_ciro, 1)
        base_adet = float(np.mean(y_adet[-7:]))
        base_ciro = float(np.mean(y_ciro[-7:]))
    else:
        slope_adet = slope_ciro = 0.0
        base_adet = float(np.mean(y_adet))
        base_ciro = float(np.mean(y_ciro))

    last_date = daily["Tarih_dt"].max()
    forecast_rows = []
    for step in range(1, horizon_days + 1):
        f_date = last_date + pd.Timedelta(days=step)
        trend_adet = base_adet + 0.35 * (slope_adet * step)
        trend_ciro = base_ciro + 0.35 * (slope_ciro * step)
        forecast_rows.append(
            {
                "Tarih": f_date.date(),
                "TahminiAdet": round(max(0.0, trend_adet), 1),
                "TahminiCiro": round(max(0.0, trend_ciro), 2),
            }
        )
    forecast_df = pd.DataFrame(forecast_rows)

    # Ürün bazlı önümüzdeki horizon_days tahmini ve stok ihtiyacı
    total_days = max(1, (daily["Tarih_dt"].max() - daily["Tarih_dt"].min()).days + 1)
    prod_sales = filtered_df.groupby("UrunID", as_index=False)["Adet"].sum().rename(columns={"Adet": "DonemSatisAdet"})

    stock_df = urunler_df[["UrunID", "UrunAdi", "Kategori", "MevcutStok"]].merge(prod_sales, on="UrunID", how="left")
    stock_df["DonemSatisAdet"] = stock_df["DonemSatisAdet"].fillna(0)
    stock_df["GunlukOrtTalep"] = stock_df["DonemSatisAdet"] / total_days
    stock_df[f"Tahmini{horizon_days}GunTalep"] = np.ceil(stock_df["GunlukOrtTalep"] * horizon_days).astype(int)
    stock_df["OnerilenSiparisAdedi"] = np.maximum(0, stock_df[f"Tahmini{horizon_days}GunTalep"] - stock_df["MevcutStok"]).astype(int)
    stock_df["StokDurumu"] = np.where(
        stock_df["OnerilenSiparisAdedi"] > 0,
        "Kritik / Sipariş Gerekli",
        np.where(stock_df["DonemSatisAdet"] == 0, "Ölü Stok Riski", "Yeterli"),
    )
    stock_df["GunlukOrtTalep"] = stock_df["GunlukOrtTalep"].round(2)

    return forecast_df, stock_df.sort_values(by=["OnerilenSiparisAdedi", "StokDurumu"], ascending=[False, True]).reset_index(drop=True)


if __name__ == "__main__":
    full_df, urunler_df, musteriler_df, _, _ = load_enriched_sales_df()
    completed_df = filter_sales_data(full_df, only_completed=True)
    kpis = compute_kpis(completed_df)
    yildiz, olu = analyze_products_and_stock(completed_df, urunler_df)
    seg = segment_customers(completed_df, musteriler_df)
    pairs = analyze_frequently_bought_together(completed_df)
    fc_df, st_df = forecast_sales_and_stock(completed_df, urunler_df, horizon_days=14)

    print("KPI Özeti:", kpis)
    print("\nYıldız Ürünler (İlk 3):\n", yildiz.head(3))
    print("\nÖlü Stok / Düşük Hareket:\n", olu)
    print("\nMüşteri Segment Dağılımı:\n", seg["Segment"].value_counts())
    print("\nBirlikte Alınan Ürünler (İlk 3):\n", pairs.head(3))
    print("\n14 Günlük Satış Tahmini (İlk 5):\n", fc_df.head(5))
    print("\nStok İhtiyaç Özeti:\n", st_df[["UrunAdi", "MevcutStok", "Tahmini14GunTalep", "OnerilenSiparisAdedi", "StokDurumu"]])