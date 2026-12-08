from pathlib import Path
import sys

ROOT_DIR = str(Path(__file__).resolve().parent.parent)
if ROOT_DIR not in sys.path:
    sys.path.insert(0, ROOT_DIR)

import pandas as pd
import plotly.express as px
import streamlit as st

from src.ai_reporter import generate_executive_report, save_report_file
from src.analytics import (
    analyze_frequently_bought_together,
    analyze_products_and_stock,
    analyze_time_and_dimensions,
    compute_kpis,
    filter_sales_data,
    forecast_sales_and_stock,
    load_enriched_sales_df,
    segment_customers,
)
from src.cleaner import clean_store_data, generate_raw_store_data, load_clean_data_to_sql

st.set_page_config(
    page_title="Akıllı Mağaza Analiz Paneli",
    page_icon="📊",
    layout="wide",
)

st.title("📊 Akıllı Mağaza Analiz Paneli")
st.caption("SQL Server + Python Analitik + Gemini API Destekli Mağaza Performans ve Karar Paneli")


@st.cache_data(ttl=30)
def get_data():
    return load_enriched_sales_df()


# Sol Kontrol Paneli
with st.sidebar:
    st.header("🎛️ Filtreler ve Veri")

    if st.button("🔄 Örnek Veriyi Temizle ve DB'ye Aktar", use_container_width=True):
        with st.spinner("Ham veriler temizlenip SQL Server'a aktarılıyor..."):
            raw = generate_raw_store_data()
            cleaned = clean_store_data(raw)
            counts = load_clean_data_to_sql(cleaned)
        st.cache_data.clear()
        st.success(f"Aktarıldı: {counts['satislar']} satış, {counts['detaylar']} detay")

    try:
        full_df, urunler_df, musteriler_df, subeler_df, _ = get_data()
    except Exception as exc:
        st.error(f"Veritabanı okuma hatası: {exc}")
        st.stop()

    min_date = full_df["Tarih"].min() if not full_df.empty else pd.Timestamp.today().date()
    max_date = full_df["Tarih"].max() if not full_df.empty else pd.Timestamp.today().date()

    date_range = st.date_input(
        "Tarih Aralığı",
        value=(min_date, max_date),
        min_value=min_date,
        max_value=max_date,
    )

    if isinstance(date_range, tuple) and len(date_range) == 2:
        start_date, end_date = date_range
    else:
        start_date = end_date = date_range if not isinstance(date_range, tuple) else min_date

    sube_secenekleri = sorted(subeler_df["SubeAdi"].dropna().unique().tolist())
    secili_subeler = st.multiselect("Şube", options=sube_secenekleri, default=sube_secenekleri)

    kategori_secenekleri = sorted(urunler_df["Kategori"].dropna().unique().tolist())
    secili_kategoriler = st.multiselect(
        "Kategori", options=kategori_secenekleri, default=kategori_secenekleri
    )

    tahmin_ufku = st.slider("Satış Tahmini Ufku (Gün)", min_value=7, max_value=30, value=14, step=1)
    gemini_model = st.selectbox(
        "Gemini Modeli",
        options=["gemini-3.5-flash-lite", "gemini-2.5-flash"],
        index=0,
    )


filtered_df = filter_sales_data(
    full_df,
    start_date=start_date,
    end_date=end_date,
    subeler=secili_subeler if secili_subeler else ["__NONE__"],
    kategoriler=secili_kategoriler if secili_kategoriler else ["__NONE__"],
    only_completed=True,
)

kpis = compute_kpis(filtered_df)
yildiz_df, olu_stok_df = analyze_products_and_stock(filtered_df, urunler_df)
dims = analyze_time_and_dimensions(filtered_df)
segment_df = segment_customers(filtered_df, musteriler_df)
birlikte_df = analyze_frequently_bought_together(filtered_df, top_n=8)
forecast_df, stok_ihtiyac_df = forecast_sales_and_stock(filtered_df, urunler_df, horizon_days=tahmin_ufku)

# 1. Genel Performans Özeti (KPI Kartları)
st.subheader("1. Genel Performans Özeti")
k1, k2, k3, k4, k5 = st.columns(5)
k1.metric("Toplam Ciro", f"{kpis['toplam_ciro']:,.2f} ₺")
k2.metric("Net Brüt Kâr", f"{kpis['toplam_kar']:,.2f} ₺")
k3.metric("Kâr Oranı", f"%{kpis['kar_orani_pct']:.2f}")
k4.metric("Satış Adedi", f"{kpis['satis_adedi']}")
k5.metric("Ortalama Sepet", f"{kpis['ortalama_sepet']:,.2f} ₺")

st.divider()

# 2. Zaman, Şube ve Kategori Grafikleri
st.subheader("2. Satış Trendleri, Şube/Kategori ve Yoğun Saat/Gün")
g1, g2 = st.columns(2)

with g1:
    if not dims["sube"].empty:
        fig_sube = px.bar(
            dims["sube"],
            x="SubeAdi",
            y="Ciro",
            color="Sehir",
            text_auto=".2s",
            title="Şube Bazlı Toplam Ciro",
        )
        st.plotly_chart(fig_sube, use_container_width=True)
    else:
        st.info("Seçili filtreler için şube verisi bulunamadı.")

with g2:
    if not dims["kategori"].empty:
        fig_kat = px.pie(
            dims["kategori"],
            names="Kategori",
            values="Ciro",
            hole=0.4,
            title="Kategori Ciro Dağılımı",
        )
        st.plotly_chart(fig_kat, use_container_width=True)
    else:
        st.info("Seçili filtreler için kategori verisi bulunamadı.")

g3, g4 = st.columns(2)
with g3:
    if not dims["saat"].empty:
        fig_saat = px.bar(
            dims["saat"],
            x="Saat",
            y="IslemSayisi",
            title="Saat Bazlı İşlem Yoğunluğu",
        )
        st.plotly_chart(fig_saat, use_container_width=True)
    else:
        st.info("Saat bazlı veri bulunamadı.")

with g4:
    if not dims["gun"].empty:
        fig_gun = px.bar(
            dims["gun"],
            x="GunAdiTR",
            y="Ciro",
            title="Haftanın Gününe Göre Ciro",
        )
        st.plotly_chart(fig_gun, use_container_width=True)
    else:
        st.info("Gün bazlı veri bulunamadı.")

st.divider()

# 3. Yıldız Ürünler, Ölü Stok ve Satış/Stok Tahmini
st.subheader("3. Ürün & Stok Analizi ve Satış Tahmini")
p1, p2 = st.columns(2)

with p1:
    st.markdown("**⭐ Yıldız Ürünler (Kâra Göre)**")
    st.dataframe(
        yildiz_df[["UrunAdi", "Kategori", "SatilanAdet", "MevcutStok", "ToplamCiro", "ToplamKar"]],
        use_container_width=True,
        hide_index=True,
    )

with p2:
    st.markdown("**🧊 Ölü / Düşük Hareketli Stok Uyarıları**")
    if not olu_stok_df.empty:
        st.dataframe(
            olu_stok_df[["UrunAdi", "Kategori", "MevcutStok", "SatilanAdet", "ToplamCiro"]],
            use_container_width=True,
            hide_index=True,
        )
    else:
        st.success("Seçili kriterlerde ölü stok adayı bulunmuyor.")

f1, f2 = st.columns(2)
with f1:
    st.markdown(f"**📈 Önümüzdeki {tahmin_ufku} Günlük Tahmini Ciro**")
    if not forecast_df.empty:
        fig_fc = px.line(
            forecast_df,
            x="Tarih",
            y="TahminiCiro",
            markers=True,
            title=f"{tahmin_ufku} Günlük Satış Ciro Tahmini",
        )
        st.plotly_chart(fig_fc, use_container_width=True)
    else:
        st.info("Tahmin için yeterli geçmiş satış verisi yok.")

with f2:
    st.markdown(f"**📦 {tahmin_ufku} Günlük Stok İhtiyaç ve Sipariş Önerisi**")
    if not stok_ihtiyac_df.empty:
        st.dataframe(
            stok_ihtiyac_df[
                ["UrunAdi", "MevcutStok", f"Tahmini{tahmin_ufku}GunTalep", "OnerilenSiparisAdedi", "StokDurumu"]
            ],
            use_container_width=True,
            hide_index=True,
        )

st.divider()

# 4. Müşteri Segmentasyonu ve Birlikte Alınan Ürünler
st.subheader("4. Müşteri Segmentasyonu ve Birlikte Satılan Ürünler")
c1, c2 = st.columns(2)

with c1:
    st.markdown("**👥 Müşteri Segmentleri**")
    if not segment_df.empty:
        seg_counts = segment_df["Segment"].value_counts().reset_index()
        seg_counts.columns = ["Segment", "MusteriSayisi"]
        fig_seg = px.bar(seg_counts, x="Segment", y="MusteriSayisi", title="Segment Dağılımı")
        st.plotly_chart(fig_seg, use_container_width=True)
        st.dataframe(
            segment_df[["AdSoyad", "Sehir", "AlisverisSikligi", "ToplamHarcama", "SonIslemGunOnce", "Segment"]],
            use_container_width=True,
            hide_index=True,
        )

with c2:
    st.markdown("**🛒 Birlikte Satılan Ürün Önerileri**")
    if not birlikte_df.empty:
        st.dataframe(
            birlikte_df[["UrunA", "UrunB", "BirlikteSatisAdedi", "Oneri"]],
            use_container_width=True,
            hide_index=True,
        )
    else:
        st.info("Seçili filtrelerde birlikte satın alma çifti bulunamadı.")

st.divider()

# 5. Gemini API Yönetici Özeti ve Rapor İndirme
st.subheader("5. Yapay Zeka Yönetici Özeti ve Rapor Çıktısı")
filtre_ozeti = (
    f"Tarih: {start_date} - {end_date} | "
    f"Şubeler: {', '.join(secili_subeler) if secili_subeler else 'Hiçbiri'} | "
    f"Kategoriler: {', '.join(secili_kategoriler) if secili_kategoriler else 'Hiçbiri'}"
)

if "ai_report_text" not in st.session_state:
    st.session_state["ai_report_text"] = ""

col_btn1, col_btn2 = st.columns([1, 2])
with col_btn1:
    rapor_uret = st.button("✨ Gemini ile Yönetici Özeti Oluştur", type="primary", use_container_width=True)

if rapor_uret:
    with st.spinner("Gemini API analiz verilerini değerlendiriyor..."):
        report_out = generate_executive_report(
            kpis=kpis,
            yildiz_df=yildiz_df,
            olu_stok_df=olu_stok_df,
            stok_ihtiyac_df=stok_ihtiyac_df,
            birlikte_df=birlikte_df,
            segment_df=segment_df,
            filtre_ozeti=filtre_ozeti,
            model_name=gemini_model,
        )
        saved_path = save_report_file(report_out)
        st.session_state["ai_report_text"] = report_out
        st.session_state["saved_report_path"] = saved_path

if st.session_state["ai_report_text"]:
    st.markdown(st.session_state["ai_report_text"])
    if st.session_state.get("saved_report_path"):
        st.caption(f"Rapor diske kaydedildi: `{st.session_state['saved_report_path']}`")
    st.download_button(
        label="⬇️ Raporu İndir (.md)",
        data=st.session_state["ai_report_text"],
        file_name="akilli_magaza_ozet_raporu.md",
        mime="text/markdown",
    )