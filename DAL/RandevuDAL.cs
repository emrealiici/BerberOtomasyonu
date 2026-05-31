using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.DAL
{
    public class RandevuDAL
    {
        private string connectionString = "Server=localhost;Database=BerberOtomasyon;Uid=root;Pwd=1234;";

        public void RandevuEkle(Randevu randevu)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_RandevuEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_MusteriID", randevu.MusteriID);
                cmd.Parameters.AddWithValue("p_UstaID", randevu.UstaID);
                cmd.Parameters.AddWithValue("p_HizmetID", randevu.HizmetID);
                cmd.Parameters.AddWithValue("p_RandevuTarihSaat", randevu.RandevuTarihSaat);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RandevuGuncelle(Randevu randevu)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_RandevuGuncelle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_RandevuID", randevu.RandevuID);
                cmd.Parameters.AddWithValue("p_MusteriID", randevu.MusteriID);
                cmd.Parameters.AddWithValue("p_UstaID", randevu.UstaID);
                cmd.Parameters.AddWithValue("p_HizmetID", randevu.HizmetID);
                cmd.Parameters.AddWithValue("p_RandevuTarihSaat", randevu.RandevuTarihSaat);
                cmd.Parameters.AddWithValue("p_Durum", randevu.Durum);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RandevuSil(int randevuID)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_RandevuSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_RandevuID", randevuID);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Randevu> RandevuListele()
        {
            List<Randevu> randevular = new List<Randevu>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_RandevuListele", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    randevular.Add(new Randevu
                    {
                        RandevuID = Convert.ToInt32(reader["RandevuID"]),
                        MusteriID = Convert.ToInt32(reader["MusteriID"]),
                        UstaID = Convert.ToInt32(reader["UstaID"]),
                        HizmetID = Convert.ToInt32(reader["HizmetID"]),
                        RandevuTarihSaat = Convert.ToDateTime(reader["RandevuTarihSaat"]),
                        Durum = reader["Durum"].ToString()
                    });
                }
            }
            return randevular;
        }
    }
}