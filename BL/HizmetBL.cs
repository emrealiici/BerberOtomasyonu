using System;
using System.Collections.Generic;
using BerberOtomasyonu.DAL;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.BL
{
    public class HizmetBL
    {
        private HizmetDAL _hizmetDAL = new HizmetDAL();

        public void HizmetEkle(Hizmet hizmet)
        {
            if (hizmet.Fiyat <= 0)
            {
                Console.WriteLine("Hata: Hizmet fiyatı 0'dan büyük olmalıdır!");
                return;
            }
            if (hizmet.TahminiSureDk <= 0)
            {
                Console.WriteLine("Hata: Tahmini süre 0'dan büyük olmalıdır!");
                return;
            }
            
            _hizmetDAL.HizmetEkle(hizmet);
            Console.WriteLine("Hizmet başarıyla eklendi.");
        }

        public void HizmetGuncelle(Hizmet hizmet)
        {
            _hizmetDAL.HizmetGuncelle(hizmet);
            Console.WriteLine("Hizmet başarıyla güncellendi.");
        }

        public void HizmetSil(int hizmetID)
        {
            _hizmetDAL.HizmetSil(hizmetID);
            Console.WriteLine("Hizmet başarıyla silindi.");
        }

        public List<Hizmet> HizmetListele()
        {
            return _hizmetDAL.HizmetListele();
        }
    }
}