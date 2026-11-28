using System.Drawing;
using System.Windows.Forms;

namespace ProyectoLeonida.UI
{
    public static class GTA6Theme
    {
        public static readonly Color FondoOscuro    = Color.FromArgb(15, 10, 25);
        public static readonly Color FondoPaneles   = Color.FromArgb(25, 18, 40);
        public static readonly Color FondoCards     = Color.FromArgb(35, 25, 55);
        public static readonly Color Rosa           = Color.FromArgb(255, 50, 130);
        public static readonly Color RosaClaro      = Color.FromArgb(255, 100, 170);
        public static readonly Color Cyan           = Color.FromArgb(0, 240, 255);
        public static readonly Color CyanOscuro     = Color.FromArgb(0, 180, 200);
        public static readonly Color Naranja        = Color.FromArgb(255, 165, 0);
        public static readonly Color NaranjaClaro   = Color.FromArgb(255, 200, 80);
        public static readonly Color Dorado         = Color.FromArgb(255, 215, 0);
        public static readonly Color Verde          = Color.FromArgb(0, 255, 120);
        public static readonly Color Rojo           = Color.FromArgb(255, 50, 50);
        public static readonly Color TextoClaro     = Color.FromArgb(230, 230, 240);
        public static readonly Color TextoSecundario= Color.FromArgb(160, 155, 180);
        public static readonly Color BordeNeon      = Color.FromArgb(255, 50, 130);

        public static Font FuenteTitulo => new Font("Segoe UI", 22F, FontStyle.Bold);
        public static Font FuenteSubtitulo => new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font FuenteNormal => new Font("Consolas", 10F, FontStyle.Regular);
        public static Font FuenteMonoGrande => new Font("Consolas", 12F, FontStyle.Regular);
        public static Font FuenteBoton => new Font("Segoe UI", 11F, FontStyle.Bold);
        public static Font FuentePequena => new Font("Segoe UI", 9F, FontStyle.Regular);

        public static void AplicarTema(Form form)
        {
            form.BackColor = FondoOscuro;
            form.ForeColor = TextoClaro;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
        }

        public static Button CrearBoton(string texto, Color colorFondo)
        {
            var btn = new Button
            {
                Text = texto,
                FlatStyle = FlatStyle.Flat,
                BackColor = colorFondo,
                ForeColor = Color.White,
                Font = FuenteBoton,
                Cursor = Cursors.Hand,
                Height = 40,
            };
            btn.FlatAppearance.BorderColor = colorFondo;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(
                    Math.Min(colorFondo.R + 30, 255),
                    Math.Min(colorFondo.G + 30, 255),
                    Math.Min(colorFondo.B + 30, 255));
            return btn;
        }

        public static Panel CrearPanel()
        {
            return new Panel
            {
                BackColor = FondoPaneles,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10),
            };
        }

        public static Label CrearLabel(string texto, Font fuente, Color color)
        {
            return new Label
            {
                Text = texto,
                Font = fuente,
                ForeColor = color,
                AutoSize = true,
                BackColor = Color.Transparent,
            };
        }

        private static class Math
        {
            public static int Min(int a, int b) => a < b ? a : b;
        }
    }
}
