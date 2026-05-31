using System;
using System.Collections.Generic;
using BerberOtomasyonu.DAL;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.BL
{
    public class MusteriBL
    {
        private MusteriDAL _musteriDAL = new MusteriDAL();

        public void MusteriEkle(Musteri musteri)
        {
            if (string.IsNullOrWhiteSpace(musteri.Ad) || string.IsNullOrWhiteSpace(musteri.Soyad))
            {
                Console.WriteLine("Hata: Müşteri Adı ve Soyadı boş bırakılamaz!");
                return;
            }
            _musteriDAL.MusteriEkle(musteri);
            Console.WriteLine("Müşteri başarıyla eklendi.");
        }

        public void MusteriGuncelle(Musteri musteri)
        {
            _musteriDAL.MusteriGuncelle(musteri);
            Console.WriteLine("Müşteri başarıyla güncellendi.");
        }

        public void MusteriSil(int musteriID)
        {
            _musteriDAL.MusteriSil(musteriID);
            Console.WriteLine("Müşteri başarıyla silindi.");
        }

        public List<Musteri> MusteriListele()
        {
            return _musteriDAL.MusteriListele();
        }
    }
}