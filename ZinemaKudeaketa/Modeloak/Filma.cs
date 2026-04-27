using System;

namespace ZinemaKudeaketa.Modeloak
{
    public class Filma
    {
        public int Id { get; set; }
        public string Izenburua { get; set; }
        public int EserlekuKopurua { get; set; }
        public string Irudia { get; set; }
        public string Deskribapena { get; set; }
        public bool Ezabatuta { get; set; }

        public override string ToString()
        {
            return Izenburua;
        }
    }
}
