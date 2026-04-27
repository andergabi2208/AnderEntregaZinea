namespace ZinemaKudeaketa.Tresnak
{
    public static class DBKonfig
    {
        public const string Zerbitzaria = "localhost";
        public const string DatuBasea = "zinema";
        public const string Erabiltzailea = "root";
        public const string Pasahitza = "abc123ABC";

        public static string KonexioKatea()
        {
            return $"Server={Zerbitzaria};Database={DatuBasea};Uid={Erabiltzailea};Pwd={Pasahitza};";
        }
    }
}
