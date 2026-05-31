using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.DAL
{
    public class MusteriDAL
    {
        // KENDİ MYSQL ŞİFRENİ BURAYA YAZMAYI UNUTMA!
        private string connectionString = "Server=localhost;Database=BerberOtomasyon;Uid=root;Pwd=1234;";

        public void MusteriEkle(Musteri musteri)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_MusteriEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure; // Hocanın istediği kural!
                cmd.Parameters.AddWithValue("p_Ad", musteri.Ad);
                cmd.Parameters.AddWithValue("p_Soyad", musteri.Soyad);
                cmd.Parameters.AddWithValue("p_Telefon", musteri.Telefon);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void MusteriGuncelle(Musteri musteri)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_MusteriGuncelle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_MusteriID", musteri.MusteriID);
                cmd.Parameters.AddWithValue("p_Ad", musteri.Ad);
                cmd.Parameters.AddWithValue("p_Soyad", musteri.Soyad);
                cmd.Parameters.AddWithValue("p_Telefon", musteri.Telefon);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void MusteriSil(int musteriID)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_MusteriSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_MusteriID", musteriID);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Musteri> MusteriListele()
        {
            List<Musteri> musteriler = new List<Musteri>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_MusteriListele", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    musteriler.Add(new Musteri
                    {
                        MusteriID = Convert.ToInt32(reader["MusteriID"]),
                        Ad = reader["Ad"].ToString(),
                        Soyad = reader["Soyad"].ToString(),
                        Telefon = reader["Telefon"].ToString(),
                        KayitTarihi = Convert.ToDateTime(reader["KayitTarihi"]),
                        ToplamHarcama = Convert.ToDecimal(reader["ToplamHarcama"])
                    });
                }
            }
            return musteriler;
        }
    }
}