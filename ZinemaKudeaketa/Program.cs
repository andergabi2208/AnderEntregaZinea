using System;
using System.Windows.Forms;
using ZinemaKudeaketa.Leihoak;
using ZinemaKudeaketa.Tresnak;

namespace ZinemaKudeaketa
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            FitxategiLoga.Prestatu();
            Application.Run(new HasieraLeihoa());
        }
    }
}
