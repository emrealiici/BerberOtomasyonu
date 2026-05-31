using System;

namespace BerberOtomasyonu.Entities
{
    public class Hizmet
    {
        public int HizmetID { get; set; }
        public string HizmetAdi { get; set; }
        public decimal Fiyat { get; set; }
        public int TahminiSureDk { get; set; }
    }
}