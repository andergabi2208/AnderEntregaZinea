using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace ZinemaKudeaketa.Tresnak
{
    public static class DBKonfig
    {
        public static string KonexioKatea()
        {
            return $"Server=localhost;Database=zinema;Uid=root;Pwd=abc123ABC;";
        }

        public static MySqlConnection Ireki()
        {
            try
            {
                var konexioa = new MySqlConnection(KonexioKatea());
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
