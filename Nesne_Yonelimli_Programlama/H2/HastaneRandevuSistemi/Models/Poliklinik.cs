using System;

namespace HastaneRandevuSistemi.Models
{
    public class Poliklinik
    {
        public int PoliklinikId { get; set; }
        public string Ad { get; set; }
        public decimal MuayeneUcreti { get; set; }

        public Poliklinik()
        {
            Ad = string.Empty;
        }

        public Poliklinik(string ad, decimal muayeneUcreti)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Poliklinik adı boş olamaz.", nameof(ad));

            if (muayeneUcreti < 0)
                throw new ArgumentException("Muayene ücreti negatif olamaz.", nameof(muayeneUcreti));

            Ad = ad.Trim();
            MuayeneUcreti = muayeneUcreti;
        }
    }
}