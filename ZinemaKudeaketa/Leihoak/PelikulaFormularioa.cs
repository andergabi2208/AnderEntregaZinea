using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ZinemaKudeaketa.Datuak;
using ZinemaKudeaketa.Modeloak;
using ZinemaKudeaketa.Tresnak;

namespace ZinemaKudeaketa.Leihoak
{
    public class PelikulaFormularioa : Form
    {
        private readonly PelikulakDao pelikulak = new PelikulakDao();
        private readonly Filma filma;
        private TextBox txtIzenburua;
        private TextBox txtEserlekuak;
        private TextBox txtIrudia;
        private TextBox txtDeskribapena;

        public PelikulaFormularioa(Filma filma)
        {
            this.filma = filma ?? new Filma();
            Text = filma == null ? "Filma gehitu" : "Filma aldatu";
            Size = new Size(560, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            SortuDiseinua();
        }

        private void SortuDiseinua()
        {
            BackColor = Color.FromArgb(245, 241, 234);
            var panela = new Panel { Dock = DockStyle.Fill, Padding = new Padding(26), BackColor = Color.White };

            txtIzenburua = SortuTextBox(filma.Izenburua);
            txtEserlekuak = SortuTextBox(filma.EserlekuKopurua == 0 ? "" : filma.EserlekuKopurua.ToString());
            txtIrudia = SortuTextBox(filma.Irudia);
            txtDeskribapena = SortuTextBox(filma.Deskribapena);
            txtDeskribapena.Multiline = true;
            txtDeskribapena.Height = 110;

            var btnGorde = new Button { Text = "Gorde", Dock = DockStyle.Bottom, Height = 44, BackColor = Color.FromArgb(188, 86, 61), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGorde.FlatAppearance.BorderSize = 0;
            btnGorde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGorde.Resize += (s, e) => Borobildu(btnGorde, 14);
            btnGorde.Click += (s, e) => Gorde();

            panela.Controls.Add(btnGorde);
            GehituEremua(panela, "Deskribapena", txtDeskribapena);
            GehituEremua(panela, "Irudiaren URL-a", txtIrudia);
            GehituEremua(panela, "Eserleku kopurua", txtEserlekuak);
            GehituEremua(panela, "Izenburua", txtIzenburua);
            Controls.Add(panela);
            Borobildu(btnGorde, 14);
        }

        private void Borobildu(Button botoia, int erradioa)
        {
            if (botoia.Width <= 0 || botoia.Height <= 0) return;
            var bidea = new GraphicsPath();
            int d = erradioa * 2;
            bidea.AddArc(0, 0, d, d, 180, 90);
            bidea.AddArc(botoia.Width - d, 0, d, d, 270, 90);
            bidea.AddArc(botoia.Width - d, botoia.Height - d, d, d, 0, 90);
            bidea.AddArc(0, botoia.Height - d, d, d, 90, 90);
            bidea.CloseFigure();
            botoia.Region = new Region(bidea);
        }

        private TextBox SortuTextBox(string testua)
        {
            return new TextBox { Text = testua ?? "", Dock = DockStyle.Top, Height = 28 };
        }

        private void GehituEremua(Panel panela, string etiketa, TextBox kutxa)
        {
            panela.Controls.Add(kutxa);
            panela.Controls.Add(new Label { Text = etiketa, Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
        }

        private void Gorde()
        {
            if (!Balidazioak.TestuaDago(txtIzenburua.Text))
            {
                MessageBox.Show("Izenburua beharrezkoa da.");
                return;
            }

            if (!int.TryParse(txtEserlekuak.Text, out int eserlekuak) || !Balidazioak.EserlekuKopuruZuzena(eserlekuak))
            {
                MessageBox.Show("Eserleku kopurua zenbaki positiboa izan behar da.");
                return;
            }

            filma.Izenburua = txtIzenburua.Text.Trim();
            filma.EserlekuKopurua = eserlekuak;
            filma.Irudia = txtIrudia.Text.Trim();
            filma.Deskribapena = txtDeskribapena.Text.Trim();
            pelikulak.Gorde(filma);
            DialogResult = DialogResult.OK;
        }
    }
}
