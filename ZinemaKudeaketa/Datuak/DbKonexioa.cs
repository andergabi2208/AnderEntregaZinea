using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using ZinemaKudeaketa.Tresnak;

namespace ZinemaKudeaketa.Datuak
{
    public static class DbKonexioa
    {
        public static MySqlConnection Ireki()
        {
            try
            {
                var konexioa = new MySqlConnection(DBKonfig.KonexioKatea());
                konexioa.Open();
                return konexioa;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Datu-basera konektatzean errorea: " + ex.Message);
                throw;
            }
        }
    }
}
