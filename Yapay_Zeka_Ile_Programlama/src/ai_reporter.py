import os
from datetime import datetime
from dotenv import load_dotenv
from google import genai

load_dotenv()


def build_fallback_summary(
    kpis: dict,
    yildiz_df,
    olu_stok_df,
    stok_ihtiyac_df,
    birlikte_df,
    filtre_ozeti: str,
) -> str:
    top_urun = (
        f"{yildiz_df.iloc[0]['UrunAdi']} ({yildiz_df.iloc[0]['ToplamKar']:.2f} TL kâr)"
        if yildiz_df is not None and not yildiz_df.empty
        else "Veri yok"
    )
    olu_list = (
        ", ".join(olu_stok_df["UrunAdi"].astype(str).tolist()[:4])
        if olu_stok_df is not None and not olu_stok_df.empty
        else "Belirgin ölü stok yok"
    )
    kritik_df = (
        stok_ihtiyac_df[stok_ihtiyac_df["OnerilenSiparisAdedi"] > 0]
        if stok_ihtiyac_df is not None and not stok_ihtiyac_df.empty
        else None
    )
    kritik_list = (
        ", ".join(
            f"{r['UrunAdi']} (+{int(r['OnerilenSiparisAdedi'])} adet)"
            for _, r in kritik_df.head(4).iterrows()
        )
        if kritik_df is not None and not kritik_df.empty
        else "Kritik stok açığı görünmüyor"
    )
    pair_text = (
        f"{birlikte_df.iloc[0]['UrunA']} + {birlikte_df.iloc[0]['UrunB']} ({int(birlikte_df.iloc[0]['BirlikteSatisAdedi'])} kez)"
        if birlikte_df is not None and not birlikte_df.empty
        else "Yeterli çapraz satış verisi yok"
    )

    return (
        f"### Yönetici Özet Raporu (Yerel Özet Modu)\n"
        f"**Filtre:** {filtre_ozeti}\n\n"
        f"**1. Genel Performans:** Toplam ciro **{kpis.get('toplam_ciro', 0):,.2f} TL**, "
        f"net brüt kâr **{kpis.get('toplam_kar', 0):,.2f} TL** (kâr oranı **%{kpis.get('kar_orani_pct', 0):.2f}**), "
        f"tamamlanan satış adedi **{kpis.get('satis_adedi', 0)}**, ortalama sepet **{kpis.get('ortalama_sepet', 0):,.2f} TL**.\n\n"
        f"**2. Yıldız Ürün ve Ölü Stok:** En yüksek kâr getiren ürün **{top_urun}**. "
        f"Ölü/düşük hareketli stok adayları: **{olu_list}**.\n\n"
        f"**3. Stok İhtiyacı ve Kampanya Aksiyonu:** Sipariş öncelikli ürünler: **{kritik_list}**. "
        f"Öne çıkan birlikte alım ikilisi: **{pair_text}**."
    )


def generate_executive_report(
    kpis: dict,
    yildiz_df,
    olu_stok_df,
    stok_ihtiyac_df,
    birlikte_df,
    segment_df,
    filtre_ozeti: str = "Tüm Dönem / Tüm Şubeler / Tüm Kategoriler",
    model_name: str = "gemini-3.5-flash-lite",
) -> str:
    api_key = os.getenv("GEMINI_API_KEY", "").strip()
    if not api_key or "buraya_kendi_gemini_api_anahtarin" in api_key:
        return build_fallback_summary(
            kpis, yildiz_df, olu_stok_df, stok_ihtiyac_df, birlikte_df, filtre_ozeti
        )

    yildiz_str = (
        yildiz_df[["UrunAdi", "Kategori", "SatilanAdet", "ToplamCiro", "ToplamKar"]]
        .head(5)
        .to_string(index=False)
        if yildiz_df is not None and not yildiz_df.empty
        else "Veri yok"
    )
    olu_str = (
        olu_stok_df[["UrunAdi", "Kategori", "MevcutStok", "SatilanAdet"]]
        .head(5)
        .to_string(index=False)
        if olu_stok_df is not None and not olu_stok_df.empty
        else "Yok"
    )
    kritik_df = (
        stok_ihtiyac_df[stok_ihtiyac_df["OnerilenSiparisAdedi"] > 0]
        if stok_ihtiyac_df is not None and not stok_ihtiyac_df.empty
        else None
    )
    kritik_str = (
        kritik_df[["UrunAdi", "MevcutStok", "OnerilenSiparisAdedi", "StokDurumu"]]
        .head(6)
        .to_string(index=False)
        if kritik_df is not None and not kritik_df.empty
        else "Kritik sipariş ihtiyacı yok"
    )
    birlikte_str = (
        birlikte_df[["UrunA", "UrunB", "BirlikteSatisAdedi"]]
        .head(5)
        .to_string(index=False)
        if birlikte_df is not None and not birlikte_df.empty
        else "Veri yok"
    )
    segment_str = (
        segment_df["Segment"].value_counts().to_string()
        if segment_df is not None and not segment_df.empty and "Segment" in segment_df.columns
        else "Veri yok"
    )

    prompt = f"""
Sen deneyimli bir perakende ve mağaza operasyon analistisin. Aşağıdaki fiziksel mağaza analiz verilerine dayanarak mağaza yöneticisi için Türkçe, kısa, net ve aksiyon odaklı bir yönetici özet raporu hazırla.

Filtre Kapsamı: {filtre_ozeti}

Genel Metrikler:
- Toplam Ciro: {kpis.get('toplam_ciro', 0)} TL
- Net Brüt Kâr: {kpis.get('toplam_kar', 0)} TL
- Kâr Oranı: %{kpis.get('kar_orani_pct', 0)}
- Tamamlanan Satış Adedi: {kpis.get('satis_adedi', 0)}
- Satılan Toplam Ürün Adedi: {kpis.get('urun_adedi', 0)}
- Ortalama Sepet Tutarı: {kpis.get('ortalama_sepet', 0)} TL

En Kârlı / Yıldız Ürünler:
{yildiz_str}

Ölü / Düşük Hareketli Stoklar:
{olu_str}

Kritik Stok ve Sipariş İhtiyacı:
{kritik_str}

Birlikte Satılan Ürün İkilileri:
{birlikte_str}

Müşteri Segment Dağılımı:
{segment_str}

Rapor formatı şu başlıkları içersin:
1. **Genel Durum Özeti** (3-4 cümle)
2. **Kritik Stok ve Ölü Stok Uyarıları** (madde madde)
3. **Raf, Kampanya ve Müşteri Aksiyon Önerileri** (madde madde)
Uydurma veri ekleme; yalnızca verilen sayılara ve tablolara sadık kal.
""".strip()

    try:
        client = genai.Client(api_key=api_key)
        response = client.models.generate_content(
            model=model_name,
            contents=prompt,
        )
        text = (response.text or "").strip()
        if not text:
            return build_fallback_summary(
                kpis, yildiz_df, olu_stok_df, stok_ihtiyac_df, birlikte_df, filtre_ozeti
            )
        return text
    except Exception as exc:
        fallback = build_fallback_summary(
            kpis, yildiz_df, olu_stok_df, stok_ihtiyac_df, birlikte_df, filtre_ozeti
        )
        return f"{fallback}\n\n*(Not: Gemini API çağrısında şu hata alındı, yerel özet gösterildi: {exc})*"


def save_report_file(report_text: str, reports_dir: str = "reports") -> str:
    os.makedirs(reports_dir, exist_ok=True)
    ts = datetime.now().strftime("%Y%m%d_%H%M%S")
    file_path = os.path.join(reports_dir, f"magaza_ozet_raporu_{ts}.md")
    with open(file_path, "w", encoding="utf-8") as f:
        f.write(report_text)
    return file_path