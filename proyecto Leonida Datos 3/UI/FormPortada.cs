using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoLeonida.UI
{
    public class FormPortada : Form
    {
        private Timer _timerParpadeo;
        private bool _parpadeoVisible = true;
        private Label _lblPresione;

        public FormPortada()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "GTA VI - Proyecto Leonida";
            this.Size = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            GTA6Theme.AplicarTema(this);

            var lblTitulo = new Label
            {
                Text = "G  T  A    V I",
                Font = new Font("Segoe UI", 48F, FontStyle.Bold),
                ForeColor = GTA6Theme.Rosa,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(900, 80),
                Location = new Point(0, 30),
                BackColor = Color.Transparent,
            };

            var lblSubtitulo = new Label
            {
                Text = "P R O Y E C T O   L E O N I D A",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = GTA6Theme.Cyan,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(900, 35),
                Location = new Point(0, 115),
                BackColor = Color.Transparent,
            };

            var lblMateria = new Label
            {
                Text = "Estructuras de Datos III - Procesamiento de Transmisiones",
                Font = GTA6Theme.FuentePequena,
                ForeColor = GTA6Theme.TextoSecundario,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(900, 25),
                Location = new Point(0, 150),
                BackColor = Color.Transparent,
            };

            var panelLinea = new Panel
            {
                BackColor = GTA6Theme.Rosa,
                Size = new Size(500, 2),
                Location = new Point(200, 185),
            };

            var panelIntegrantes = new Panel
            {
                BackColor = GTA6Theme.FondoPaneles,
                Size = new Size(700, 150),
                Location = new Point(100, 220),
                BorderStyle = BorderStyle.None,
            };

            var lblIntegrantesTitle = new Label
            {
                Text = "INTEGRANTE",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = GTA6Theme.Dorado,
                Location = new Point(20, 15),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            var lblInt1Nombre = new Label
            {
                Text = "Nombre:   [Michael Rondon]",
                Font = GTA6Theme.FuenteNormal,
                ForeColor = GTA6Theme.TextoClaro,
                Location = new Point(40, 65),
                AutoSize = true,
                BackColor = Color.Transparent,
            };
            var lblInt1Cedula = new Label
            {
                Text = "Cedula:   [V-31.648.585]",
                Font = GTA6Theme.FuenteNormal,
                ForeColor = GTA6Theme.TextoClaro,
                Location = new Point(40, 95),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            panelIntegrantes.Controls.AddRange(new Control[] {
                lblIntegrantesTitle,
                lblInt1Nombre, lblInt1Cedula,
            });

            _lblPresione = new Label
            {
                Text = "PRESIONE ENTER O HAGA CLIC PARA CONTINUAR",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = GTA6Theme.Naranja,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(900, 35),
                Location = new Point(0, 450),
                BackColor = Color.Transparent,
            };

            var lblFooter = new Label
            {
                Text = "2026 - Proyecto Leonida - Vice City - Datos III",
                Font = GTA6Theme.FuentePequena,
                ForeColor = GTA6Theme.TextoSecundario,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(900, 25),
                Location = new Point(0, 550),
                BackColor = Color.Transparent,
            };

            this.Controls.AddRange(new Control[] {
                lblTitulo, lblSubtitulo, lblMateria, panelLinea,
                panelIntegrantes, _lblPresione, lblFooter,
            });

            _timerParpadeo = new Timer { Interval = 600 };
            _timerParpadeo.Tick += (s, e) =>
            {
                _parpadeoVisible = !_parpadeoVisible;
                _lblPresione.Visible = _parpadeoVisible;
            };
            _timerParpadeo.Start();

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                    AbrirPrincipal();
            };
            this.Click += (s, e) => AbrirPrincipal();
            _lblPresione.Click += (s, e) => AbrirPrincipal();

            this.Paint += FormPortada_Paint;
        }

        private void FormPortada_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(GTA6Theme.Rosa, 3))
            {
                e.Graphics.DrawRectangle(pen, 2, 2,
                    this.ClientSize.Width - 5, this.ClientSize.Height - 5);
            }
        }

        private void AbrirPrincipal()
        {
            _timerParpadeo.Stop();
            var principal = new FormPrincipal();
            principal.Show();
            this.Hide();
            principal.FormClosed += (s2, e2) => this.Close();
        }
    }
}
