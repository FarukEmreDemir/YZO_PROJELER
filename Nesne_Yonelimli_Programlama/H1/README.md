# Hastane Randevu Sistemi - Hafta 1

**Öğrenci:** Faruk Emre Demir (363425030)  
**Ders:** Nesne Yönelimli Programlama  

## 1. Roller ve Temel Akış
* **Roller:** Hasta, Sekreter, Doktor
* **Akış:** Poliklinik seç → Doktor seç → Saat seç → Randevu

## 2. Sınıf Diyagramı
* **Taban sınıf:** `Kisi`
* **Türetilen sınıflar:** `Hasta`, `Doktor`, `Hemsire`
* **Diğer sınıflar:** `Poliklinik`, `Randevu`, `Muayene`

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
        +Hasta(string adSoyad, string tcNo)
        +Hasta(string adSoyad, string tcNo, DateTime? dogumTarihi, string telefon)
    }
    class Doktor {
        +int DoktorId
        +int PoliklinikId
        +string Unvan
    }
    class Hemsire {
        +int HemsireId
        +int PoliklinikId
    }
    class Poliklinik {
        +int PoliklinikId
        +string Ad
        +decimal MuayeneUcreti
    }
    class Randevu {
        +int RandevuId
        +Hasta Hasta
        +Doktor Doktor
        +Poliklinik Poliklinik
        +DateTime RandevuTarihi
        +TimeSpan RandevuSaati
        +string Durum
    }
    class Muayene {
        +int MuayeneId
        +Randevu Randevu
        +DateTime MuayeneTarihi
        +string TaniNotu
        +decimal HesaplananUcret
    }

    Kisi <|-- Hasta
    Kisi <|-- Doktor
    Kisi <|-- Hemsire
    Poliklinik "1" -- "*" Doktor
    Randevu "1" -- "0..1" Muayene