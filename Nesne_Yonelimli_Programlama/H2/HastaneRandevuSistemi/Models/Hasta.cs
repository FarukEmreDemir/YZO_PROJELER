using System;
using System.Linq;

namespace HastaneRandevuSistemi.Models
{
    public class Hasta : Kisi
    {
        public Hasta()
        {
            KisiTuru = "Hasta";
        }

        public Hasta(string adSoyad, string tcNo)
        {
            DogrulaVeAta(adSoyad, tcNo, DateTime.Today, string.Empty, dogumTarihiZorunlu: false, telefonZorunlu: false);
            DogumTarihi = null;
            Telefon = string.Empty;
            KisiTuru = "Hasta";
        }

        public Hasta(string adSoyad, string tcNo, DateTime? dogumTarihi, string telefon)
        {
            DogrulaVeAta(adSoyad, tcNo, dogumTarihi, telefon, dogumTarihiZorunlu: true, telefonZorunlu: true);
            KisiTuru = "Hasta";
        }

        private void DogrulaVeAta(
            string adSoyad,
            string tcNo,
            DateTime? dogumTarihi,
            string telefon,
            bool dogumTarihiZorunlu,
            bool telefonZorunlu)
        {
            string temizAd = adSoyad?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(temizAd) || temizAd.Length < 2)
                throw new ArgumentException("Hasta adı soyadı en az 2 karakter olmalıdır.", nameof(adSoyad));

            if (temizAd.Any(char.IsDigit))
                throw new ArgumentException("Hasta adı soyadı rakam içeremez.", nameof(adSoyad));

            string temizTc = tcNo?.Trim() ?? string.Empty;
            if (temizTc.Length != 11 || !temizTc.All(char.IsDigit))
                throw new ArgumentException("TC Kimlik Numarası 11 haneli ve yalnızca rakamlardan oluşmalıdır.", nameof(tcNo));

            if (dogumTarihiZorunlu)
            {
                if (!dogumTarihi.HasValue)
                    throw new ArgumentException("Lütfen doğum tarihini seçin.", nameof(dogumTarihi));

                if (dogumTarihi.Value.Date > DateTime.Today)
                    throw new ArgumentException("Doğum tarihi bugünden büyük olamaz.", nameof(dogumTarihi));
            }

            string temizTel = telefon?.Trim() ?? string.Empty;
            if (telefonZorunlu || !string.IsNullOrEmpty(temizTel))
            {
                if (!temizTel.All(char.IsDigit) || temizTel.Length != 11)
                    throw new ArgumentException("Telefon numarası 11 haneli ve yalnızca rakamlardan oluşmalıdır (örn. 05551234567).", nameof(telefon));
            }

            AdSoyad = temizAd;
            TcNo = temizTc;
            DogumTarihi = dogumTarihiZorunlu ? dogumTarihi?.Date : null;
            Telefon = temizTel;
        }
    }
}