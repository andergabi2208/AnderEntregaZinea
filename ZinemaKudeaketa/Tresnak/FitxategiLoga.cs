using System;
using System.IO;

namespace ZinemaKudeaketa.Tresnak
{
    public static class FitxategiLoga
    {
        private static readonly string Bidea = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            "mugimenduak.txt");

        public static void Prestatu()
        {
            if (!File.Exists(Bidea))
            {
                File.WriteAllText(Bidea, "");
            }
        }

        public static void Idatzi(string mugimendua, string xehetasuna)
        {
            string lerroa = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {mugimendua} - {xehetasuna}{Environment.NewLine}";
            File.AppendAllText(Bidea, lerroa);
        }
    }
}
