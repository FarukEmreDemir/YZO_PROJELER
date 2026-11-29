using System;

namespace HastaneRandevuSistemi.Models
{
    public class Doktor : Kisi
    {
        public int DoktorId { get; set; }
        public int PoliklinikId { get; set; }
        public string Unvan { get; set; }

        public Doktor()
        {
            Unvan = string.Empty;
            KisiTuru = "Doktor";
        }

        public Doktor(string adSoyad, string tcNo, string telefon, DateTime? dogumTarihi, int poliklinikId, string unvan)
        {
            if (string.IsNullOrWhiteSpace(adSoyad) || adSoyad.Trim().Length < 2)
                throw new ArgumentException("Doktor adı soyadı en az 2 karakter olmalıdır.", nameof(adSoyad));

            if (string.IsNullOrWhiteSpace(tcNo) || tcNo.Trim().Length != 11 || !long.TryParse(tcNo.Trim(), out _))
                throw new ArgumentException("TC Kimlik Numarası 11 haneli ve yalnızca rakamlardan oluşmalıdır.", nameof(tcNo));

            if (poliklinikId <= 0)
                throw new ArgumentException("Lütfen geçerli bir poliklinik seçin.", nameof(poliklinikId));

            AdSoyad = adSoyad.Trim();
            TcNo = tcNo.Trim();
            Telefon = telefon?.Trim() ?? string.Empty;
            DogumTarihi = dogumTarihi;
            PoliklinikId = poliklinikId;
            Unvan = string.IsNullOrWhiteSpace(unvan) ? "Uzm. Dr." : unvan.Trim();
            KisiTuru = "Doktor";
        }
    }
}