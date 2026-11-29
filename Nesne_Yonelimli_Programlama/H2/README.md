# Hastane Randevu Sistemi - Hafta 2

**Öğrenci:** Faruk Emre Demir (363425030)  
**Ders:** Nesne Yönelimli Programlama  

## 1. Hafta 2 Kapsamında Tamamlanan Geliştirmeler
* **Veritabanı Katmanı (`Data/VeriTabani.cs`):** SQL Server bağlantısı için `Microsoft.Data.SqlClient` altyapısı kuruldu; parametreli sorgular için `ExecuteQuery`, `ExecuteNonQuery` ve eklenen kaydın `SCOPE_IDENTITY()` değerini döndüren `ExecuteScalar` metotları eklendi.
* **Kalıtım ve Veri Modeli Uygulaması:** `Kisiler` tablosu ile ilişkili `Hastalar`, `Doktorlar` ve `Poliklinikler` tabloları arasında birincil/yabancı anahtar (`KisiId`, `PoliklinikId`) bütünlüğü sağlandı.
* **Kullanıcı Arayüzleri (Windows Forms):**
  * **`HastaForm`:** Hasta ekleme, güncelleme, silme ve listeleme (CRUD) işlemleri tamamlandı.
  * **`DoktorForm`:** Poliklinik ve ünvan (`ComboBox` üzerinden standart ünvan seçimi) eşleştirmeli doktor CRUD işlemleri tamamlandı.
  * **`PoliklinikForm`:** Poliklinik tanımlama ve yönetim ekranı oluşturuldu.
* **Giriş Doğrulamaları ve Arayüz Kuralları:**
  * TC Kimlik Numarası ve Telefon Numarası alanları için yalnızca rakam girişi ve **11 hane** zorunluluğu getirildi.
  * Doğum tarihi seçimi (`DateTimePicker`) zorunlu hale getirildi.
  * `DataGridView` tabloları salt okunur (`ReadOnly = true`), tam satır seçimli ve açılışta seçimsiz olacak şekilde yapılandırıldı.
  * `TextBox` kontrolleri için yer tutucu (placeholder) ve temizleme akışları standartlaştırıldı.

## 2. Güncel Klasör ve Sınıf Yapısı

```text
H2/
├── HastaneRandevuSistemi.slnx
├── README.md
└── HastaneRandevuSistemi/
    ├── Data/
    │   └── VeriTabani.cs
    ├── Models/
    │   ├── Kisi.cs
    │   ├── Hasta.cs
    │   ├── Doktor.cs
    │   └── Poliklinik.cs
    ├── Forms/
    │   ├── HastaForm.cs
    │   ├── DoktorForm.cs
    │   └── PoliklinikForm.cs
    ├── Form1.cs
    └── Program.cs
```

## 3. Güncel Sınıf Diyagramı (Hafta 2 Durumu)

```mermaid
classDiagram
    class Kisi {
        +int KisiId
        +string AdSoyad
        +string TcNo
        +string Telefon
        +DateTime? DogumTarihi
        +string KisiTuru
    }
    class Hasta {
        +int HastaId
        +Hasta()
        +Hasta(string adSoyad, string tcNo)
        +Hasta(string adSoyad, string tcNo, DateTime? dogumTarihi, string telefon)
    }
    class Doktor {
        +int DoktorId
        +int PoliklinikId
        +string Unvan
        +Doktor()
        +Doktor(string adSoyad, string tcNo, string telefon, DateTime? dogumTarihi, int poliklinikId, string unvan)
    }
    class Poliklinik {
        +int PoliklinikId
        +string Ad
        +decimal MuayeneUcreti
    }
    class VeriTabani {
        +ExecuteQuery(string sqlSorgu, params SqlParameter[] parametreler) DataTable
        +ExecuteNonQuery(string sqlSorgu, params SqlParameter[] parametreler) int
        +ExecuteScalar(string sqlSorgu, params SqlParameter[] parametreler) object
    }

    Kisi <|-- Hasta
    Kisi <|-- Doktor
    Poliklinik "1" -- "*" Doktor
```