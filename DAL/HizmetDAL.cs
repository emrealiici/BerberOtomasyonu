using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.DAL
{
    public class HizmetDAL
    {
        private string connectionString = "Server=localhost;Database=BerberOtomasyon;Uid=root;Pwd=1234;";

        public void HizmetEkle(Hizmet hizmet)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_HizmetEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_HizmetAdi", hizmet.HizmetAdi);
                cmd.Parameters.AddWithValue("p_Fiyat", hizmet.Fiyat);
                cmd.Parameters.AddWithValue("p_TahminiSureDk", hizmet.TahminiSureDk);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void HizmetGuncelle(Hizmet hizmet)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_HizmetGuncelle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_HizmetID", hizmet.HizmetID);
                cmd.Parameters.AddWithValue("p_HizmetAdi", hizmet.HizmetAdi);
                cmd.Parameters.AddWithValue("p_Fiyat", hizmet.Fiyat);
                cmd.Parameters.AddWithValue("p_TahminiSureDk", hizmet.TahminiSureDk);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void HizmetSil(int hizmetID)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_HizmetSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_HizmetID", hizmetID);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Hizmet> HizmetListele()
        {
            List<Hizmet> hizmetler = new List<Hizmet>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_HizmetListele", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    hizmetler.Add(new Hizmet
                    {
                        HizmetID = Convert.ToInt32(reader["HizmetID"]),
                        HizmetAdi = reader["HizmetAdi"].ToString(),
                        Fiyat = Convert.ToDecimal(reader["Fiyat"]),
                        TahminiSureDk = Convert.ToInt32(reader["TahminiSureDk"])
                    });
                }
            }
            return hizmetler;
        }
    }
}