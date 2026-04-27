using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using ZinemaKudeaketa.Modeloak;
using ZinemaKudeaketa.Tresnak;

namespace ZinemaKudeaketa.Datuak
{
    public class PelikulakDao
    {
        public List<Filma> Aktiboak()
        {
            return IrakurriZerrenda("SELECT * FROM pelikulak WHERE ezabatuta = 0 ORDER BY izenburua");
        }

        public List<Filma> Ezabatuak()
        {
            return IrakurriZerrenda("SELECT * FROM pelikulak WHERE ezabatuta = 1 ORDER BY eguneratze_azken_data DESC");
        }

        public void Gorde(Filma filma)
        {
            if (filma.Id == 0)
            {
                Sortu(filma);
            }
            else
            {
                Aldatu(filma);
            }
        }

        public void SoftDelete(int id, string izenburua)
        {
            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand("UPDATE pelikulak SET ezabatuta = 1 WHERE id = @id", db))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            FitxategiLoga.Idatzi("SOFT_DELETE", $"Filma: {izenburua} (ID {id})");
        }

        public void Berreskuratu(int id, string izenburua)
        {
            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand("UPDATE pelikulak SET ezabatuta = 0 WHERE id = @id", db))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            FitxategiLoga.Idatzi("BERRESKURATU", $"Filma: {izenburua} (ID {id})");
        }

        public void HardDelete(int id, string izenburua)
        {
            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand("DELETE FROM pelikulak WHERE id = @id", db))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            FitxategiLoga.Idatzi("HARD_DELETE", $"Filma: {izenburua} (ID {id})");
        }

        private void Sortu(Filma filma)
        {
            const string sql = @"INSERT INTO pelikulak (izenburua, eserleku_kopurua, portada, deskribapena)
                                 VALUES (@izenburua, @eserlekuak, @irudia, @deskribapena)";

            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand(sql, db))
            {
                GehituParametroak(cmd, filma);
                cmd.ExecuteNonQuery();
            }

            FitxategiLoga.Idatzi("SORTU", $"Filma: {filma.Izenburua}, eserlekuak: {filma.EserlekuKopurua}");
        }

        private void Aldatu(Filma filma)
        {
            const string sql = @"UPDATE pelikulak
                                 SET izenburua = @izenburua,
                                     eserleku_kopurua = @eserlekuak,
                                     portada = @irudia,
                                     deskribapena = @deskribapena
                                 WHERE id = @id";

            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand(sql, db))
            {
                cmd.Parameters.AddWithValue("@id", filma.Id);
                GehituParametroak(cmd, filma);
                cmd.ExecuteNonQuery();
            }

            FitxategiLoga.Idatzi("ALDATU", $"Filma: {filma.Izenburua} (ID {filma.Id}), eserlekuak: {filma.EserlekuKopurua}");
        }

        private List<Filma> IrakurriZerrenda(string sql)
        {
            var zerrenda = new List<Filma>();
            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand(sql, db))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    zerrenda.Add(new Filma
                    {
                        Id = dr.GetInt32("id"),
                        Izenburua = dr.GetString("izenburua"),
                        EserlekuKopurua = dr.GetInt32("eserleku_kopurua"),
                        Irudia = dr.IsDBNull(dr.GetOrdinal("portada")) ? "" : dr.GetString("portada"),
                        Deskribapena = dr.IsDBNull(dr.GetOrdinal("deskribapena")) ? "" : dr.GetString("deskribapena"),
                        Ezabatuta = dr.GetBoolean("ezabatuta")
                    });
                }
            }

            return zerrenda;
        }

        private void GehituParametroak(MySqlCommand cmd, Filma filma)
        {
            cmd.Parameters.AddWithValue("@izenburua", filma.Izenburua);
            cmd.Parameters.AddWithValue("@eserlekuak", filma.EserlekuKopurua);
            cmd.Parameters.AddWithValue("@irudia", filma.Irudia ?? "");
            cmd.Parameters.AddWithValue("@deskribapena", filma.Deskribapena ?? "");
        }
    }
}
