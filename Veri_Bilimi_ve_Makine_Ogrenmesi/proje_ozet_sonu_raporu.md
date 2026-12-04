# Online Alışveriş Satın Alma Niyeti (Dönüşüm Analizi) – Özet Sonuç Raporu

**Öğrenci:** Faruk Emre DEMİR – 363425030  
**Ders:** Veri Bilimi ve Uygulamalı Makine Öğrenmesi  

## 1. Proje Amacı ve Veri Kaynağı
E-ticaret ziyaretçilerinin oturum davranışları, sayfa etkileşim metrikleri ve trafik kaynağı verileri üzerinden satın alma dönüşümünü (`Revenue`: 0 / 1) tahmin eden uçtan uca makine öğrenmesi modeli ve tahmin API servisi geliştirilmiştir.

* **Veri Seti:** UCI / Kaggle *Online Shoppers Purchasing Intention Dataset* (12.330 oturum, 18 değişken).
* **Veritabanı Entegrasyonu:** Ham CSV verisi `db_yukle.py` ile yerel SQLite veritabanına (`shoppers.db` – `sessions` tablosu) aktarılmış ve analiz sürecinde SQL sorgusu ile çekilmiştir.

## 2. Veri Hazırlama ve Ön İşleme
* **Tekrar Eden Kayıtlar:** Veri bütünlüğünü korumak ve model ezberini önlemek amacıyla 125 tekrar eden oturum kaydı temizlenmiş, analiz **12.205** benzersiz oturum üzerinden yürütülmüştür (`Revenue=0`: %84,36, `Revenue=1`: %15,64).
* **Veri Sızıntısı (Data Leakage) Önlemi:** Veri seti önce `%80 Eğitim (9.764)` ve `%20 Test (2.441)` olarak `stratify=y` ile bölünmüştür. Sayısal değişkenler (`StandardScaler`) ve kategorik değişkenler (`OneHotEncoder`) yalnızca eğitim setine `fit` edilerek dönüştürülmüş ve toplam 74 özellik elde edilmiştir.

## 3. Keşifsel Veri Analizi (EDA) Bulguları
* **Sayfa Değeri (`PageValues`):** Hedef değişken `Revenue` ile en yüksek pozitif korelasyona sahip değişkendir ($r = 0{,}49$). Satın alma gerçekleşen oturumlar belirgin şekilde daha yüksek `PageValues` değerlerinde yoğunlaşmaktadır.
* **Hemen Çıkma Oranı (`BounceRates`):** `ExitRates` ile yüksek pozitif korelasyon ($r = 0{,}90$) göstermekte, `Revenue` ile negatif ilişki ($r = -0{,}15$) sergilemektedir; satın alma olmayan oturumlarda hemen çıkma oranı daha yüksektir.
* **Hafta İçi / Hafta Sonu Dağılımı:** Hafta içi 9.346 oturumda dönüşüm oranı **%15,08** iken, hafta sonu 2.859 oturumda dönüşüm oranı **%17,45** olarak gerçekleşmiştir.

## 4. Modelleme, Değerlendirme ve Hiperparametre İyileştirmesi
Dengesiz sınıf dağılımı nedeniyle değerlendirmede **F1-Score**, **Precision** ve **Recall** metrikleri esas alınmıştır.

| Model | Durum | Accuracy | Precision | Recall | F1-Score |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **Karar Ağacı (Decision Tree)** | Başlangıç | 0,8546 | 0,5333 | 0,5654 | 0,5489 |
| **KNN ($k=5$)** | Başlangıç | 0,8734 | 0,6622 | 0,3901 | 0,4909 |
| **Naive Bayes (GaussianNB)** | Başlangıç | 0,2773 | 0,1756 | 0,9791 | 0,2978 |
| **Optimize Karar Ağacı** | 5-Katlı CV + GridSearch | **0,9021** | **0,7581** | **0,5497** | **0,6373** |
| **Optimize KNN** | 5-Katlı CV + GridSearch | 0,8693 | 0,6245 | 0,4136 | 0,4976 |

* **Seçilen En İyi Model:** 5-Katlı Stratified Cross-Validation ve `GridSearchCV` sonucunda `max_depth=4`, `min_samples_leaf=10`, `min_samples_split=2` parametreleriyle **Optimize Karar Ağacı** (CV F1: `0,6441`, Test F1: `0,6373`) seçilmiştir. Ağaç derinliğinin sınırlandırılması aşırı öğrenmeyi (overfitting) önlemiş ve test seti F1 skorunu 0,5489'dan 0,6373'e yükseltmiştir.
* **Confusion Matrix Özeti (Test Seti - 2.441 Oturum):** True Negative: `1992`, False Positive: `67`, True Positive: `210`, False Negative: `172`.

## 5. Model Servisleştirme (Flask API)
Eğitilen ön işleme hattı (`ColumnTransformer`) ve en iyi model `satis_niyet_modeli.joblib` dosyasına kaydedilmiş ve `app.py` üzerinden REST API olarak sunulmuştur:

* `GET /health` $\rightarrow$ Servis ve aktif model durum kontrolü (`200 OK`).
* `POST /predict` $\rightarrow$ Oturum özelliklerini JSON formatında alarak `satin_alma_tahmini` (`0` veya `1`), `satin_alma_olasiligi` ve karar açıklamasını döndürür.

### Örnek API İsteği ve Çıktısı
```json
{
  "Administrative": 0,
  "Administrative_Duration": 0.0,
  "Informational": 0,
  "Informational_Duration": 0.0,
  "ProductRelated": 15,
  "ProductRelated_Duration": 950.0,
  "BounceRates": 0.0,
  "ExitRates": 0.015,
  "PageValues": 28.5,
  "SpecialDay": 0.0,
  "Month": "Nov",
  "OperatingSystems": 2,
  "Browser": 2,
  "Region": 1,
  "TrafficType": 2,
  "VisitorType": "Returning_Visitor",
  "Weekend": 1
}
```
Dönen Yanıt:
```json
{
  "satin_alma_tahmini": 1,
  "satin_alma_olasiligi": 0.8991,
  "aciklama": "Satın alma niyeti yüksek"
}
```

## 6. Teslim Dosya Listesi
* `db_yukle.py` & `shoppers.db`: Veritabanı aktarım betiği ve SQLite veritabanı
* `proje_analiz.ipynb`: Veri temizleme, EDA grafikleri, model eğitimi ve CV kodları
* `satis_niyet_modeli.joblib`: Kaydedilmiş ön işleyici ve Optimize Karar Ağacı modeli
* `app.py`: Flask tahmin API servisi
* `PROJE_OZET_RAPORU.md`: Proje özet sonuç raporu