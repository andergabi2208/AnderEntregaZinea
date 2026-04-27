namespace ZinemaKudeaketa.Tresnak
{
    public static class Balidazioak
    {
        public static bool TestuaDago(string balioa)
        {
            return !string.IsNullOrWhiteSpace(balioa);
        }

        public static bool EserlekuErreserbaZuzena(int kopurua)
        {
            return kopurua >= 1 && kopurua <= 5;
        }

        public static bool EserlekuKopuruZuzena(int kopurua)
        {
            return kopurua > 0;
        }
    }
}
