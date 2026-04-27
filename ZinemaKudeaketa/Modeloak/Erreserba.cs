using System;

namespace ZinemaKudeaketa.Modeloak
{
    public class Erreserba
    {
        public int Id { get; set; }
        public int FilmaId { get; set; }
        public string Izena { get; set; }
        public string Abizena { get; set; }
        public string Telefonoa { get; set; }
        public string Email { get; set; }
        public int Eserlekuak { get; set; }
        public DateTime Eguna { get; set; }
    }
}
