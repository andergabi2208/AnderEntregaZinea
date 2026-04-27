using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ZinemaKudeaketa.Datuak;
using ZinemaKudeaketa.Modeloak;

namespace ZinemaKudeaketa.Leihoak
{
    public class HasieraLeihoa : Form
    {
        private readonly PelikulakDao pelikulak = new PelikulakDao();
        private readonly ErreserbakDao erreserbak = new ErreserbakDao();
        private ListBox lstFilmak;
        private Label lblIzenburua;
        private Label lblLibre;
        private Label lblDeskribapena;
        private PictureBox imgKartela;
        private Button btnErreserbatu;
        private Filma aukeratua;

        public HasieraLeihoa()
        {
            Text = "Zinema Kudeaketa";
            Size = new Size(1050, 680);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            SortuDiseinua();
            KargatuFilmak();
        }

        private void SortuDiseinua()
        {
            BackColor = Color.FromArgb(245, 241, 234);
            Font = new Font("Segoe UI", 10F);

            var goikoa = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Color.FromArgb(91, 61, 49), Padding = new Padding(24, 16, 24, 16) };
            var marka = new Label
            {
                Text = "Zinema Kudeaketa",
                Dock = DockStyle.Left,
                Width = 420,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold)
            };

            var btnAdmin = new Button { Text = "Kudeaketa", Dock = DockStyle.Right, Width = 140 };
            PrestatuBotoia(btnAdmin, Color.FromArgb(233, 198, 143), Color.FromArgb(55, 39, 33));
            btnAdmin.Click += (s, e) => IrekiAdmin();

            var edukia = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(24), BackColor = BackColor };
            edukia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
            edukia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var ezkerra = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18) };
            var lblZerrenda = new Label { Text = "Gaurko filmak", Dock = DockStyle.Top, Height = 36, Font = new Font("Segoe UI", 14F, FontStyle.Bold) };
            lstFilmak = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11F), DisplayMember = "Izenburua" };
            lstFilmak.SelectedIndexChanged += (s, e) => ErakutsiFilma();
            ezkerra.Controls.Add(lstFilmak);
            ezkerra.Controls.Add(lblZerrenda);

            var eskuma = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24), Margin = new Padding(22, 0, 0, 0) };
            imgKartela = new PictureBox { Dock = DockStyle.Left, Width = 275, BackColor = Color.FromArgb(231, 226, 217), SizeMode = PictureBoxSizeMode.Zoom };

            var datuak = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 0, 0, 0), BackColor = Color.White };
            lblIzenburua = new Label { Dock = DockStyle.Top, Height = 52, Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.FromArgb(91, 61, 49) };
            lblLibre = new Label { Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(43, 125, 94) };
            lblDeskribapena = new Label { Dock = DockStyle.Top, Height = 170, ForeColor = Color.FromArgb(94, 88, 83) };
            btnErreserbatu = new Button { Text = "Erreserba egin", Dock = DockStyle.Bottom, Height = 48 };
            PrestatuBotoia(btnErreserbatu, Color.FromArgb(188, 86, 61), Color.White);
            btnErreserbatu.Click += (s, e) => IrekiErreserba();

            datuak.Controls.Add(btnErreserbatu);
            datuak.Controls.Add(lblDeskribapena);
            datuak.Controls.Add(lblLibre);
            datuak.Controls.Add(lblIzenburua);
            eskuma.Controls.Add(datuak);
            eskuma.Controls.Add(imgKartela);
            edukia.Controls.Add(ezkerra, 0, 0);
            edukia.Controls.Add(eskuma, 1, 0);
            goikoa.Controls.Add(btnAdmin);
            goikoa.Controls.Add(marka);
            Controls.Add(edukia);
            Controls.Add(goikoa);
        }

        private void KargatuFilmak()
        {
            List<Filma> datuak = pelikulak.Aktiboak();
            lstFilmak.DataSource = null;
            lstFilmak.DataSource = datuak;
            if (datuak.Count > 0)
            {
                lstFilmak.SelectedIndex = 0;
            }
            else
            {
                Garbitu();
            }
        }

        private void ErakutsiFilma()
        {
            aukeratua = lstFilmak.SelectedItem as Filma;
            if (aukeratua == null)
            {
                Garbitu();
                return;
            }

            int libre = aukeratua.EserlekuKopurua - erreserbak.Okupatutakoak(aukeratua.Id);
            lblIzenburua.Text = aukeratua.Izenburua;
            lblLibre.Text = libre + " eserleku libre";
            lblLibre.ForeColor = libre > 0 ? Color.FromArgb(43, 125, 94) : Color.FromArgb(170, 52, 47);
            lblDeskribapena.Text = string.IsNullOrWhiteSpace(aukeratua.Deskribapena) ? "Deskribapenik gabe." : aukeratua.Deskribapena;
            imgKartela.ImageLocation = aukeratua.Irudia;
            btnErreserbatu.Enabled = libre > 0;
        }

        private void Garbitu()
        {
            aukeratua = null;
            lblIzenburua.Text = "Ez dago filmik";
            lblLibre.Text = "";
            lblDeskribapena.Text = "";
            imgKartela.ImageLocation = null;
            btnErreserbatu.Enabled = false;
        }

        private void IrekiErreserba()
        {
            if (aukeratua == null) return;
            using (var leihoa = new ErreserbakLeihoa(aukeratua))
            {
                if (leihoa.ShowDialog(this) == DialogResult.OK)
                {
                    KargatuFilmak();
                }
            }
        }

        private void IrekiAdmin()
        {
            using (var leihoa = new AdminLeihoa())
            {
                leihoa.ShowDialog(this);
                KargatuFilmak();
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
