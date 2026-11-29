using System;

namespace HastaneRandevuSistemi.Models
{
    public class Kisi
    {
        public int KisiId { get; set; }
        public string AdSoyad { get; set; }
        public string TcNo { get; set; }
        public string Telefon { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string KisiTuru { get; set; }

        public Kisi()
        {
            AdSoyad = string.Empty;
            TcNo = string.Empty;
            Telefon = string.Empty;
            KisiTuru = "Kisi";
        }
    }
}