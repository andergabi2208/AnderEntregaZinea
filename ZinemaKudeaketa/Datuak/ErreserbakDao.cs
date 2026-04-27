using MySql.Data.MySqlClient;
using System;
using ZinemaKudeaketa.Modeloak;
using ZinemaKudeaketa.Tresnak;

namespace ZinemaKudeaketa.Datuak
{
    public class ErreserbakDao
    {
        public int Okupatutakoak(int filmaId)
        {
            using (var db = DbKonexioa.Ireki())
            using (var cmd = new MySqlCommand("SELECT IFNULL(SUM(eserleku_kopurua), 0) FROM erreserbak WHERE pelikula_id = @id", db))
            {
                cmd.Parameters.AddWithValue("@id", filmaId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Gorde(Erreserba erreserba)
        {
            if (!Balidazioak.EserlekuErreserbaZuzena(erreserba.Eserlekuak))
            {
                throw new InvalidOperationException("Erreserba bakoitzean 1 eta 5 eserleku artean aukeratu behar dira.");
            }

            using (var db = DbKonexioa.Ireki())
            using (var tx = db.BeginTransaction())
            {
                int edukiera = IrakurriEdukiera(db, tx, erreserba.FilmaId);
                int okupatuta = IrakurriOkupazioa(db, tx, erreserba.FilmaId);

                if (okupatuta + erreserba.Eserlekuak > edukiera)
                {
                    throw new InvalidOperationException("Ez dago nahikoa eserleku libre.");
                }

                const string sql = @"INSERT INTO erreserbak
                                     (pelikula_id, izena, abizena, telefonoa, email, eserleku_kopurua, erreserba_eguna)
                                     VALUES
                                     (@filma, @izena, @abizena, @telefonoa, @email, @eserlekuak, NOW())";
                using (var cmd = new MySqlCommand(sql, db, tx))
                {
                    cmd.Parameters.AddWithValue("@filma", erreserba.FilmaId);
                    cmd.Parameters.AddWithValue("@izena", erreserba.Izena);
                    cmd.Parameters.AddWithValue("@abizena", erreserba.Abizena);
                    cmd.Parameters.AddWithValue("@telefonoa", erreserba.Telefonoa);
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(erreserba.Email) ? (object)DBNull.Value : erreserba.Email);
                    cmd.Parameters.AddWithValue("@eserlekuak", erreserba.Eserlekuak);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }

            FitxategiLoga.Idatzi("ERRESERBA", $"Izena: {erreserba.Izena} {erreserba.Abizena}, telefonoa: {erreserba.Telefonoa}, filma ID: {erreserba.FilmaId}, eserlekuak: {erreserba.Eserlekuak}");
        }

        private int IrakurriEdukiera(MySqlConnection db, MySqlTransaction tx, int filmaId)
        {
            using (var cmd = new MySqlCommand("SELECT eserleku_kopurua FROM pelikulak WHERE id = @id AND ezabatuta = 0 FOR UPDATE", db, tx))
            {
                cmd.Parameters.AddWithValue("@id", filmaId);
                var balioa = cmd.ExecuteScalar();
                if (balioa == null)
                {
                    throw new InvalidOperationException("Filma ez dago erabilgarri.");
                }

                return Convert.ToInt32(balioa);
            }
        }

        private int IrakurriOkupazioa(MySqlConnection db, MySqlTransaction tx, int filmaId)
        {
            using (var cmd = new MySqlCommand("SELECT IFNULL(SUM(eserleku_kopurua), 0) FROM erreserbak WHERE pelikula_id = @id", db, tx))
            {
                cmd.Parameters.AddWithValue("@id", filmaId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
