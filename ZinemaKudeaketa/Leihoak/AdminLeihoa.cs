using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ZinemaKudeaketa.Datuak;
using ZinemaKudeaketa.Modeloak;

namespace ZinemaKudeaketa.Leihoak
{
    public class AdminLeihoa : Form
    {
        private readonly PelikulakDao pelikulak = new PelikulakDao();
        private ListBox lstAktiboak;
        private ListBox lstEzabatuak;

        public AdminLeihoa()
        {
            Text = "Kudeaketa";
            Size = new Size(780, 540);
            StartPosition = FormStartPosition.CenterParent;
            SortuDiseinua();
            Kargatu();
        }

        private void SortuDiseinua()
        {
            BackColor = Color.FromArgb(245, 241, 234);
            var goikoa = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(18), BackColor = Color.FromArgb(91, 61, 49) };
            var lbl = new Label { Text = "Filmen kudeaketa", Dock = DockStyle.Left, Width = 300, ForeColor = Color.White, Font = new Font("Segoe UI", 16F, FontStyle.Bold) };
            var btnGehitu = new Button { Text = "Gehitu", Dock = DockStyle.Right, Width = 110 };
            PrestatuBotoia(btnGehitu, Color.FromArgb(233, 198, 143), Color.FromArgb(55, 39, 33));
            btnGehitu.Click += (s, e) => IrekiFormularioa(null);

            var fitxak = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Padding = new Point(12, 6) };
            var tabAktiboak = new TabPage("Aktiboak") { BackColor = BackColor, Padding = new Padding(18) };
            var tabEzabatuak = new TabPage("Zaborrontzia") { BackColor = BackColor, Padding = new Padding(18) };

            lstAktiboak = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F), DisplayMember = "Izenburua" };
            lstEzabatuak = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F), DisplayMember = "Izenburua" };

            var aktiboBotoiak = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft };
            var btnAldatu = new Button { Text = "Aldatu", Width = 110, Height = 40 };
            var btnEzabatu = new Button { Text = "Ezabatu", Width = 110, Height = 40 };
            PrestatuBotoia(btnAldatu, Color.White, Color.FromArgb(91, 61, 49));
            PrestatuBotoia(btnEzabatu, Color.FromArgb(170, 52, 47), Color.White);
            btnAldatu.Click += (s, e) => AldatuAukeratua();
            btnEzabatu.Click += (s, e) => SoftDelete();
            aktiboBotoiak.Controls.Add(btnEzabatu);
            aktiboBotoiak.Controls.Add(btnAldatu);

            var zaborBotoiak = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft };
            var btnBerreskuratu = new Button { Text = "Berreskuratu", Width = 130, Height = 40 };
            var btnHard = new Button { Text = "Ezabatu", Width = 110, Height = 40 };
            PrestatuBotoia(btnBerreskuratu, Color.White, Color.FromArgb(91, 61, 49));
            PrestatuBotoia(btnHard, Color.FromArgb(170, 52, 47), Color.White);
            btnBerreskuratu.Click += (s, e) => Berreskuratu();
            btnHard.Click += (s, e) => HardDelete();
            zaborBotoiak.Controls.Add(btnHard);
            zaborBotoiak.Controls.Add(btnBerreskuratu);

            tabAktiboak.Controls.Add(lstAktiboak);
            tabAktiboak.Controls.Add(aktiboBotoiak);
            tabEzabatuak.Controls.Add(lstEzabatuak);
            tabEzabatuak.Controls.Add(zaborBotoiak);
            fitxak.TabPages.Add(tabAktiboak);
            fitxak.TabPages.Add(tabEzabatuak);
            goikoa.Controls.Add(btnGehitu);
            goikoa.Controls.Add(lbl);
            Controls.Add(fitxak);
            Controls.Add(goikoa);
        }

        private void Kargatu()
        {
            lstAktiboak.DataSource = null;
            lstAktiboak.DataSource = pelikulak.Aktiboak();
            lstEzabatuak.DataSource = null;
            lstEzabatuak.DataSource = pelikulak.Ezabatuak();
        }

        private void AldatuAukeratua()
        {
            var filma = lstAktiboak.SelectedItem as Filma;
            if (filma != null) IrekiFormularioa(filma);
        }

        private void SoftDelete()
        {
            var filma = lstAktiboak.SelectedItem as Filma;
            if (filma == null) return;
            if (MessageBox.Show("Filma zaborrontzira bidali?", "Baieztatu", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    pelikulak.SoftDelete(filma.Id, filma.Izenburua);
                    Kargatu();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message, "Errorea", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Berreskuratu()
        {
            var filma = lstEzabatuak.SelectedItem as Filma;
            if (filma == null) return;
            pelikulak.Berreskuratu(filma.Id, filma.Izenburua);
            Kargatu();
        }

        private void HardDelete()
        {
            var filma = lstEzabatuak.SelectedItem as Filma;
            if (filma == null) return;
            if (MessageBox.Show("Filma behin betiko ezabatu?", "Kontuz", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    pelikulak.HardDelete(filma.Id, filma.Izenburua);
                    Kargatu();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Ezin da filma behin betiko ezabatu.\n\n" + ex.Message, "Errorea", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void IrekiFormularioa(Filma filma)
        {
            using (var leihoa = new PelikulaFormularioa(filma))
            {
                if (leihoa.ShowDialog(this) == DialogResult.OK) Kargatu();
            }
        }

        private void PrestatuBotoia(Button botoia, Color fondoa, Color testua)
        {
            botoia.FlatStyle = FlatStyle.Flat;
            botoia.FlatAppearance.BorderSize = 0;
            botoia.BackColor = fondoa;
            botoia.ForeColor = testua;
            botoia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            botoia.Resize += (s, e) => Borobildu(botoia, 14);
            Borobildu(botoia, 14);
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
    }
}
