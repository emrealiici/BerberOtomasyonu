using System;

namespace BerberOtomasyonu.Entities
{
    public class Musteri
    {
        public int MusteriID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public DateTime KayitTarihi { get; set; }
        public decimal ToplamHarcama { get; set; }
    }
}