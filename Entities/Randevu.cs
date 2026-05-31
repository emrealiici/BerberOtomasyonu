using System;

namespace BerberOtomasyonu.Entities
{
    public class Randevu
    {
        public int RandevuID { get; set; }
        public int MusteriID { get; set; }
        public int UstaID { get; set; }
        public int HizmetID { get; set; }
        public DateTime RandevuTarihSaat { get; set; }
        public string Durum { get; set; }
    }
}