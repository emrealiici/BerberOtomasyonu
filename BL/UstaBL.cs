using System;
using System.Collections.Generic;
using BerberOtomasyonu.DAL;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.BL
{
    public class UstaBL
    {
        private UstaDAL _ustaDAL = new UstaDAL();

        public void UstaEkle(Usta usta)
        {
            if (string.IsNullOrWhiteSpace(usta.Ad) || string.IsNullOrWhiteSpace(usta.Soyad))
            {
                Console.WriteLine("Hata: Usta Adı ve Soyadı boş bırakılamaz!");
                return;
            }
            _ustaDAL.UstaEkle(usta);
            Console.WriteLine("Usta başarıyla eklendi.");
        }

        public void UstaGuncelle(Usta usta)
        {
            _ustaDAL.UstaGuncelle(usta);
            Console.WriteLine("Usta başarıyla güncellendi.");
        }

        public void UstaSil(int ustaID)
        {
            _ustaDAL.UstaSil(ustaID);
            Console.WriteLine("Usta başarıyla silindi.");
        }

        public List<Usta> UstaListele()
        {
            return _ustaDAL.UstaListele();
        }
    }
}