using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu.DAL
{
    public class UstaDAL
    {
        private string connectionString = "Server=localhost;Database=BerberOtomasyon;Uid=root;Pwd=1234;";

        public void UstaEkle(Usta usta)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_UstaEkle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_Ad", usta.Ad);
                cmd.Parameters.AddWithValue("p_Soyad", usta.Soyad);
                cmd.Parameters.AddWithValue("p_Uzmanlik", usta.Uzmanlik);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UstaGuncelle(Usta usta)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_UstaGuncelle", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_UstaID", usta.UstaID);
                cmd.Parameters.AddWithValue("p_Ad", usta.Ad);
                cmd.Parameters.AddWithValue("p_Soyad", usta.Soyad);
                cmd.Parameters.AddWithValue("p_Uzmanlik", usta.Uzmanlik);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UstaSil(int ustaID)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_UstaSil", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_UstaID", ustaID);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usta> UstaListele()
        {
            List<Usta> ustalar = new List<Usta>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand("sp_UstaListele", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ustalar.Add(new Usta
                    {
                        UstaID = Convert.ToInt32(reader["UstaID"]),
                        Ad = reader["Ad"].ToString(),
                        Soyad = reader["Soyad"].ToString(),
                        Uzmanlik = reader["Uzmanlik"].ToString()
                    });
                }
            }
            return ustalar;
        }
    }
}