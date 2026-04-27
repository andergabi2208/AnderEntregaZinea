using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ZinemaKudeaketa.Datuak;
using ZinemaKudeaketa.Modeloak;
using ZinemaKudeaketa.Tresnak;

namespace ZinemaKudeaketa.Leihoak
{
    public class ErreserbakLeihoa : Form
    {
        private readonly Filma filma;
        private readonly ErreserbakDao erreserbak = new ErreserbakDao();
        private TextBox txtIzena;
        private TextBox txtAbizena;
        private TextBox txtTelefonoa;
        private TextBox txtEmail;
        private NumericUpDown numEserlekuak;

        public ErreserbakLeihoa(Filma filma)
        {
            this.filma = filma;
            Text = "Erreserba";
            Size = new Size(460, 460);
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
            var titulua = new Label { Text = filma.Izenburua, Dock = DockStyle.Top, Height = 42, Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.FromArgb(91, 61, 49) };

            txtIzena = new TextBox { Dock = DockStyle.Top, Height = 28 };
            txtAbizena = new TextBox { Dock = DockStyle.Top, Height = 28 };
            txtTelefonoa = new TextBox { Dock = DockStyle.Top, Height = 28 };
            txtEmail = new TextBox { Dock = DockStyle.Top, Height = 28 };
            numEserlekuak = new NumericUpDown { Dock = DockStyle.Top, Height = 28, Minimum = 1, Maximum = 5, Value = 1 };

            var btnGorde = new Button { Text = "Erreserba egin", Dock = DockStyle.Bottom, Height = 44, BackColor = Color.FromArgb(188, 86, 61), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGorde.FlatAppearance.BorderSize = 0;
            btnGorde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGorde.Resize += (s, e) => Borobildu(btnGorde, 14);
            btnGorde.Click += (s, e) => Gorde();

            panela.Controls.Add(btnGorde);
            panela.Controls.Add(numEserlekuak);
            panela.Controls.Add(new Label { Text = "Eserlekuak (1-5)", Dock = DockStyle.Top, Height = 26 });
            panela.Controls.Add(txtEmail);
            panela.Controls.Add(new Label { Text = "Emaila (aukerakoa)", Dock = DockStyle.Top, Height = 26 });
            panela.Controls.Add(txtTelefonoa);
            panela.Controls.Add(new Label { Text = "Telefonoa", Dock = DockStyle.Top, Height = 26 });
            panela.Controls.Add(txtAbizena);
            panela.Controls.Add(new Label { Text = "Abizena", Dock = DockStyle.Top, Height = 26 });
            panela.Controls.Add(txtIzena);
            panela.Controls.Add(new Label { Text = "Izena", Dock = DockStyle.Top, Height = 26 });
            panela.Controls.Add(titulua);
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

        private void Gorde()
        {
            if (!Balidazioak.TestuaDago(txtIzena.Text) ||
                !Balidazioak.TestuaDago(txtAbizena.Text) ||
                !Balidazioak.TestuaDago(txtTelefonoa.Text))
            {
                MessageBox.Show("Izena, abizena eta telefonoa idatzi behar dira.");
                return;
            }

            var erreserba = new Erreserba
            {
                FilmaId = filma.Id,
                Izena = txtIzena.Text.Trim(),
                Abizena = txtAbizena.Text.Trim(),
                Telefonoa = txtTelefonoa.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Eserlekuak = (int)numEserlekuak.Value,
                Eguna = DateTime.Now
            };

            try
            {
                erreserbak.Gorde(erreserba);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
