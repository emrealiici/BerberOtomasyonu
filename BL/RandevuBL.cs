using System;
using System.Collections.Generic;
using BerberOtomasyonu.DAL;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.BL
{
    public class RandevuBL
    {
        private RandevuDAL _randevuDAL = new RandevuDAL();

        public void RandevuEkle(Randevu randevu)
        {
            // İlerideki tarihlere randevu verilmesi gibi kurallar eklenebilir.
            _randevuDAL.RandevuEkle(randevu);
            Console.WriteLine("Randevu başarıyla eklendi.");
        }

        public void RandevuGuncelle(Randevu randevu)
        {
            _randevuDAL.RandevuGuncelle(randevu);
            Console.WriteLine("Randevu başarıyla güncellendi.");
        }

        public void RandevuSil(int randevuID)
        {
            _randevuDAL.RandevuSil(randevuID);
            Console.WriteLine("Randevu başarıyla silindi.");
        }

        public List<Randevu> RandevuListele()
        {
            return _randevuDAL.RandevuListele();
        }
    }
}