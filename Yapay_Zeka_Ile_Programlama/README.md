# Akıllı Mağaza Analiz Paneli

SQL Server, Python (Pandas, Plotly, Streamlit) ve Google Gemini API kullanılarak geliştirilmiş mağaza satış, stok, müşteri segmentasyonu ve raporlama paneli.

## Proje Yapısı

- `src/db.py`: SQL Server bağlantı ve sorgu yardımcıları
- `src/cleaner.py`: Veri üretme, temizleme ve SQL Server'a aktarma (`ETL`)
- `src/analytics.py`: KPI, yıldız/ölü stok, zaman/şube/kategori analizleri, müşteri segmentasyonu, birlikte alım ve satış/stok tahmini
- `src/ai_reporter.py`: Gemini API ile yönetici özet raporu ve yedek özet üretimi
- `src/app.py`: İnteraktif Streamlit arayüzü

## Kurulum ve Çalıştırma

1. Sanal ortamı oluşturup aktif edin ve bağımlılıkları kurun:
   ```bash
   pip install -r requirements.txt