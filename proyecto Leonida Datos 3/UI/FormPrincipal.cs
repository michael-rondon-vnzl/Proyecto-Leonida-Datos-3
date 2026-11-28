using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using ProyectoLeonida.Modelos;
using ProyectoLeonida.TDAs;

namespace ProyectoLeonida.UI
{
    public class FormPrincipal : Form
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(
            string command, StringBuilder returnValue,
            int returnLength, IntPtr callback);

        private string _rutaArchivo;
        private string _contenidoArchivo;
        private string[] _lineasArchivo;

        private ColaConBicola<Registro> _canal1;
        private ColaConBicola<Registro> _canal2;
        private ColaConBicola<Registro> _canal3;
        private ColaConBicola<Registro> _colaGuardado;
        private ColaConBicola<Registro> _colaEliminados;
        private Bicola<Pagina> _bicolaPaginas;
        private string _audioBase64;
        private bool _fase4Confirmada;
        private int _faseActual;

        private string _aliasAudio = "LeonidaAudio";
        private string _rutaAudioTemp;
        private bool _audioActivo = false;
        private Timer _timerLoop;

        private Panel _panelHeader;
        private Panel _panelFases;
        private Panel _panelConsola;
        private Panel _panelCarrusel;
        private Panel _panelEstado;

        private RichTextBox _txtConsola;
        private RichTextBox _txtEstado;
        private Label _lblFaseActual;

        private PictureBox _picImagen;
        private RichTextBox _txtDescripcion;
        private Label _lblTituloPag;
        private Label _lblNavInfo;
        private Button _btnIzquierda, _btnDerecha;
        private Button _btnAudio;

        private Button _btnFase1, _btnFase2, _btnFase3;
        private Button _btnFase4, _btnFase5, _btnFase6;

        public FormPrincipal()
        {
            _canal1 = new ColaConBicola<Registro>();
            _canal2 = new ColaConBicola<Registro>();
            _canal3 = new ColaConBicola<Registro>();
            _colaGuardado = new ColaConBicola<Registro>();
            _colaEliminados = new ColaConBicola<Registro>();
            _bicolaPaginas = new Bicola<Pagina>();
            _audioBase64 = "";
            _faseActual = 0;
            _fase4Confirmada = false;

            _timerLoop = new Timer();
            _timerLoop.Interval = 500;
            _timerLoop.Tick += TimerLoop_Tick;

            _rutaArchivo = BuscarArchivo("transmisiones.txt");

            InicializarComponentes();
            MostrarBienvenida();
        }

        private string BuscarArchivo(string nombre)
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 6; i++)
            {
                string candidato = Path.Combine(dir, nombre);
                if (File.Exists(candidato)) return candidato;
                dir = Path.GetDirectoryName(dir);
                if (dir == null) break;
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nombre);
        }

        private void MostrarBienvenida()
        {
            EscribirConsola("========================================================", GTA6Theme.Rosa);
            EscribirConsola("  SISTEMA LEONIDA v6.0 - LISTO PARA OPERAR", GTA6Theme.Rosa);
            EscribirConsola("========================================================", GTA6Theme.Rosa);
            EscribirConsola($"  Archivo: {Path.GetFileName(_rutaArchivo)}", GTA6Theme.TextoSecundario);
            EscribirConsola("  Haga clic en Fase 1 para comenzar.\n", GTA6Theme.TextoSecundario);
        }

        private void InicializarComponentes()
        {
            this.Text = "GTA VI - Proyecto Leonida - Centro de Operaciones";
            this.Size = new Size(1360, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            GTA6Theme.AplicarTema(this);

            CrearHeader();
            CrearPanelFases();
            CrearPanelConsola();
            CrearPanelCarrusel();
            CrearPanelEstado();

            this.KeyDown += FormPrincipal_KeyDown;
            this.Paint += (s, e) =>
            {
                using (var pen = new Pen(GTA6Theme.Rosa, 2))
                    e.Graphics.DrawRectangle(pen, 1, 1,
                        ClientSize.Width - 3, ClientSize.Height - 3);
            };
        }

        private void CrearHeader()
        {
            _panelHeader = new Panel
            {
                BackColor = GTA6Theme.FondoPaneles,
                Dock = DockStyle.Top,
                Height = 55,
            };

            var lblLogo = new Label
            {
                Text = "GTA VI",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = GTA6Theme.Rosa,
                Location = new Point(15, 10),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            var lblSub = new Label
            {
                Text = "PROYECTO LEONIDA - CENTRO DE OPERACIONES",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = GTA6Theme.Cyan,
                Location = new Point(140, 18),
                AutoSize = true,
                BackColor = Color.Transparent,
            };

            _lblFaseActual = new Label
            {
                Text = "FASE: INICIO",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = GTA6Theme.Dorado,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(350, 30),
                Location = new Point(900, 12),
                BackColor = Color.Transparent,
            };

            _panelHeader.Controls.AddRange(new Control[] { lblLogo, lblSub, _lblFaseActual });
            this.Controls.Add(_panelHeader);
        }

        private void CrearPanelFases()
        {
            _panelFases = new Panel
            {
                BackColor = GTA6Theme.FondoPaneles,
                Location = new Point(10, 65),
                Size = new Size(175, 390),
            };

            var lblTitle = GTA6Theme.CrearLabel("FASES",
                new Font("Segoe UI", 11F, FontStyle.Bold), GTA6Theme.Dorado);
            lblTitle.Location = new Point(10, 8);

            _btnFase1 = CrearBotonFase("1. FileReader", 40, GTA6Theme.Rosa);
            _btnFase2 = CrearBotonFase("2. ChannelEnq", 90, GTA6Theme.Rosa);
            _btnFase3 = CrearBotonFase("3. RoundRobin", 140, GTA6Theme.Rosa);
            _btnFase4 = CrearBotonFase("4. Destroyer", 190, GTA6Theme.Naranja);
            _btnFase5 = CrearBotonFase("5. StoryBuilder", 240, GTA6Theme.Cyan);
            _btnFase6 = CrearBotonFase("6. Carousel", 290, GTA6Theme.Verde);

            _btnFase1.Click += (s, e) => EjecutarFase(1);
            _btnFase2.Click += (s, e) => EjecutarFase(2);
            _btnFase3.Click += (s, e) => EjecutarFase(3);
            _btnFase4.Click += (s, e) => EjecutarFase(4);
            _btnFase5.Click += (s, e) => EjecutarFase(5);
            _btnFase6.Click += (s, e) => EjecutarFase(6);

            _btnFase2.Enabled = false;
            _btnFase3.Enabled = false;
            _btnFase4.Enabled = false;
            _btnFase5.Enabled = false;
            _btnFase6.Enabled = false;

            _panelFases.Controls.AddRange(new Control[] {
                lblTitle, _btnFase1, _btnFase2, _btnFase3,
                _btnFase4, _btnFase5, _btnFase6 });
            this.Controls.Add(_panelFases);
        }

        private Button CrearBotonFase(string texto, int y, Color color)
        {
            var btn = GTA6Theme.CrearBoton(texto, color);
            btn.Location = new Point(10, y);
            btn.Size = new Size(155, 40);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            return btn;
        }

        private void CrearPanelConsola()
        {
            _panelConsola = new Panel
            {
                BackColor = GTA6Theme.FondoPaneles,
                Location = new Point(195, 65),
                Size = new Size(680, 390),
            };

            var lblConsola = GTA6Theme.CrearLabel("CONSOLA DE OPERACIONES",
                new Font("Segoe UI", 10F, FontStyle.Bold), GTA6Theme.Cyan);
            lblConsola.Location = new Point(10, 8);

            _txtConsola = new RichTextBox
            {
                BackColor = Color.FromArgb(10, 8, 18),
                ForeColor = GTA6Theme.TextoClaro,
                Font = GTA6Theme.FuenteNormal,
                Location = new Point(10, 30),
                Size = new Size(660, 350),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = false,
            };

            _panelConsola.Controls.AddRange(new Control[] { lblConsola, _txtConsola });
            this.Controls.Add(_panelConsola);
        }

        private void CrearPanelCarrusel()
        {
            _panelCarrusel = new Panel
            {
                BackColor = GTA6Theme.FondoPaneles,
                Location = new Point(885, 65),
                Size = new Size(455, 440),
                Visible = false,
            };

            var lblCarTitle = GTA6Theme.CrearLabel("EXPEDIENTE - CARRUSEL",
                new Font("Segoe UI", 10F, FontStyle.Bold), GTA6Theme.Rosa);
            lblCarTitle.Location = new Point(10, 8);

            _lblTituloPag = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = GTA6Theme.Dorado,
                Location = new Point(10, 32),
                Size = new Size(435, 20),
                BackColor = Color.Transparent,
            };

            _picImagen = new PictureBox
            {
                Location = new Point(10, 55),
                Size = new Size(435, 180),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(10, 8, 18),
                BorderStyle = BorderStyle.FixedSingle,
            };

            _txtDescripcion = new RichTextBox
            {
                Text = "",
                Font = GTA6Theme.FuenteNormal,
                ForeColor = GTA6Theme.TextoClaro,
                BackColor = Color.FromArgb(10, 8, 18),
                Location = new Point(10, 240),
                Size = new Size(435, 148),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true,
            };

            _btnIzquierda = GTA6Theme.CrearBoton("<- Anterior", GTA6Theme.CyanOscuro);
            _btnIzquierda.Location = new Point(10, 395);
            _btnIzquierda.Size = new Size(105, 38);
            _btnIzquierda.Click += (s, e) => Navegar(-1);

            _lblNavInfo = new Label
            {
                Text = "- / -",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = GTA6Theme.TextoClaro,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(120, 400),
                Size = new Size(95, 25),
                BackColor = Color.Transparent,
            };

            _btnDerecha = GTA6Theme.CrearBoton("Siguiente ->", GTA6Theme.CyanOscuro);
            _btnDerecha.Location = new Point(220, 395);
            _btnDerecha.Size = new Size(115, 38);
            _btnDerecha.Click += (s, e) => Navegar(1);

            _btnAudio = GTA6Theme.CrearBoton("Audio", GTA6Theme.FondoCards);
            _btnAudio.Location = new Point(345, 395);
            _btnAudio.Size = new Size(100, 38);
            _btnAudio.Font = GTA6Theme.FuentePequena;
            _btnAudio.Click += (s, e) => ToggleAudio();

            _panelCarrusel.Controls.AddRange(new Control[] {
                lblCarTitle, _lblTituloPag, _picImagen, _txtDescripcion,
                _btnIzquierda, _lblNavInfo, _btnDerecha, _btnAudio });
            this.Controls.Add(_panelCarrusel);
        }

        private void CrearPanelEstado()
        {
            _panelEstado = new Panel
            {
                BackColor = GTA6Theme.FondoPaneles,
                Location = new Point(10, 465),
                Size = new Size(1330, 285),
            };

            var lblEstTitle = GTA6Theme.CrearLabel(
                "VISUALIZACION DE COLAS Y ESTRUCTURAS",
                new Font("Segoe UI", 10F, FontStyle.Bold), GTA6Theme.Verde);
            lblEstTitle.Location = new Point(10, 8);

            _txtEstado = new RichTextBox
            {
                BackColor = Color.FromArgb(10, 8, 18),
                ForeColor = GTA6Theme.Cyan,
                Font = GTA6Theme.FuenteNormal,
                Location = new Point(10, 30),
                Size = new Size(1310, 245),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Both,
                WordWrap = false,
            };

            _panelEstado.Controls.AddRange(new Control[] { lblEstTitle, _txtEstado });
            this.Controls.Add(_panelEstado);
        }

        private void EjecutarFase(int fase)
        {
            try
            {
                switch (fase)
                {
                    case 1: Fase1_FileReader(); break;
                    case 2: Fase2_ChannelEnqueuer(); break;
                    case 3: Fase3_RoundRobinSimulator(); break;
                    case 4: Fase4_Destroyer(); break;
                    case 5: Fase5_StoryBuilder(); break;
                    case 6: Fase6_Carousel(); break;
                }
            }
            catch (Exception ex)
            {
                EscribirConsola($"ERROR: {ex.Message}", GTA6Theme.Rojo);
            }
        }

        private void Fase1_FileReader()
        {
            if (!File.Exists(_rutaArchivo))
                throw new FileNotFoundException($"Archivo no encontrado: {_rutaArchivo}");

            _contenidoArchivo = File.ReadAllText(_rutaArchivo, Encoding.UTF8);
            _lineasArchivo = File.ReadAllLines(_rutaArchivo, Encoding.UTF8);
            _faseActual = 1;

            EscribirConsola($"FASE 1 COMPLETADA - FileReader\n" +
                $"   Archivo: {Path.GetFileName(_rutaArchivo)}\n" +
                $"   Lineas leidas: {_lineasArchivo.Length}\n" +
                $"   Tamano: {_contenidoArchivo.Length:N0} caracteres", GTA6Theme.Verde);

            EscribirConsola("\n-- Vista previa del archivo --", GTA6Theme.Naranja);
            var sb = new StringBuilder();
            for (int i = 0; i < _lineasArchivo.Length; i++)
            {
                string linea = _lineasArchivo[i];
                string preview = linea.Length <= 80 ? linea : linea.Substring(0, 80) + $"... ({linea.Length} chars)";
                sb.AppendLine($"  Linea {i + 1,2}: {preview}");
            }
            EscribirConsola(sb.ToString(), GTA6Theme.TextoSecundario);

            _btnFase2.Enabled = true;
            _lblFaseActual.Text = "FASE: 1 - FileReader";
        }

        private void Fase2_ChannelEnqueuer()
        {
            if (_faseActual < 1) throw new InvalidOperationException("Debe ejecutar la Fase 1 primero.");

            _canal1.Vaciar();
            _canal2.Vaciar();
            _canal3.Vaciar();

            for (int li = 0; li < _lineasArchivo.Length; li++)
            {
                string linea = _lineasArchivo[li];
                if (string.IsNullOrWhiteSpace(linea)) continue;

                Registro reg = ExtraerRegistroConPila(linea);
                if (reg == null) continue;

                switch (reg.Canal)
                {
                    case 1: _canal1.Encolar(reg); break;
                    case 2: _canal2.Encolar(reg); break;
                    case 3: _canal3.Encolar(reg); break;
                }
            }

            _faseActual = 2;
            EscribirConsola($"FASE 2 COMPLETADA - ChannelEnqueuer\n" +
                $"   Canal 1: {_canal1.Cantidad} registros\n" +
                $"   Canal 2: {_canal2.Cantidad} registros\n" +
                $"   Canal 3: {_canal3.Cantidad} registros\n" +
                $"   Total:   {_canal1.Cantidad + _canal2.Cantidad + _canal3.Cantidad} registros", GTA6Theme.Verde);

            _btnFase3.Enabled = true;
            _lblFaseActual.Text = "FASE: 2 - ChannelEnqueuer";
            MostrarCanales();
        }

        private Registro ExtraerRegistroConPila(string linea)
        {
            var pila = new PilaConBicola<char>();
            var sb = new StringBuilder();
            var reg = new Registro();
            int campoActual = 0;

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];

                if (c == '(' || c == '[' || c == '<' || c == '{')
                {
                    pila.Apilar(c);
                    sb.Clear();
                    continue;
                }

                if (!pila.EstaVacia)
                {
                    char tope = pila.Tope();
                    bool esCierre = (tope == '(' && c == ')') ||
                                    (tope == '[' && c == ']') ||
                                    (tope == '<' && c == '>') ||
                                    (tope == '{' && c == '}');

                    if (esCierre)
                    {
                        pila.Desapilar();
                        string valor = sb.ToString();
                        sb.Clear();

                        switch (campoActual)
                        {
                            case 0:
                                int.TryParse(valor, out int id);
                                reg.Id = id;
                                break;
                            case 1:
                                int.TryParse(valor, out int canal);
                                reg.Canal = canal;
                                break;
                            case 2:
                                reg.Operacion = valor;
                                break;
                            case 3:
                                reg.Payload = valor;
                                break;
                        }
                        campoActual++;
                        continue;
                    }

                    sb.Append(c);
                }
            }

            if (campoActual < 3) return null;
            return reg;
        }

        private void Fase3_RoundRobinSimulator()
        {
            if (_faseActual < 2) throw new InvalidOperationException("Debe ejecutar la Fase 2 primero.");

            _colaGuardado.Vaciar();
            _colaEliminados.Vaciar();
            int inversiones = 0;

            while (!_canal1.EstaVacia || !_canal2.EstaVacia || !_canal3.EstaVacia)
            {
                if (!_canal1.EstaVacia)
                    inversiones += ProcesarRegistroRR(_canal1.Desencolar());

                if (!_canal2.EstaVacia)
                    inversiones += ProcesarRegistroRR(_canal2.Desencolar());

                if (!_canal3.EstaVacia)
                    inversiones += ProcesarRegistroRR(_canal3.Desencolar());
            }

            _faseActual = 3;
            EscribirConsola($"FASE 3 COMPLETADA - RoundRobinSimulator\n" +
                $"   ColaGuardado:    {_colaGuardado.Cantidad} registros\n" +
                $"   ColaEliminados:  {_colaEliminados.Cantidad} registros\n" +
                $"   Inversiones (INVERTIR): {inversiones}", GTA6Theme.Verde);

            _btnFase4.Enabled = true;
            _lblFaseActual.Text = "FASE: 3 - RoundRobin";
            MostrarColasGuardadoEliminados();
        }

        private int ProcesarRegistroRR(Registro reg)
        {
            string op = reg.Operacion?.ToUpper() ?? "";

            if (op == "AUDIO" || op == "IMAGEN" || op == "TEXTO")
            {
                _colaGuardado.Encolar(reg);
                return 0;
            }
            else if (op == "DESTRUIR")
            {
                _colaEliminados.Encolar(reg);
                return 0;
            }
            else if (op == "INVERTIR")
            {
                var pila = new PilaConBicola<Registro>();
                while (!_colaGuardado.EstaVacia)
                    pila.Apilar(_colaGuardado.Desencolar());
                while (!pila.EstaVacia)
                    _colaGuardado.Encolar(pila.Desapilar());
                return 1;
            }
            return 0;
        }

        private void Fase4_Destroyer()
        {
            if (_faseActual < 3) throw new InvalidOperationException("Debe ejecutar la Fase 3 primero.");

            _faseActual = 4;

            var sb = new StringBuilder();
            sb.AppendLine("FASE 4 - REGISTROS A DESTRUIR:");
            sb.AppendLine("----------------------------------------");
            int count = 0;
            foreach (var reg in _colaEliminados)
            {
                count++;
                string payCorto = reg.Payload ?? "";
                if (payCorto.Length > 80) payCorto = payCorto.Substring(0, 80) + "...";
                sb.AppendLine($"  #{count} | ID={reg.Id} | Canal={reg.Canal}");
                sb.AppendLine($"       Payload: {payCorto}");
            }
            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"  Total a destruir: {_colaEliminados.Cantidad}");
            EscribirConsola(sb.ToString(), GTA6Theme.Naranja);
            MostrarColaEliminados();

            var confirm = MessageBox.Show(
                $"CONFIRMACION DE DESTRUCCION\n\n" +
                $"Se destruiran {_colaEliminados.Cantidad} registros\n" +
                $"marcados con operacion DESTRUIR.\n\n" +
                $"Confirma la destruccion?",
                "GTA VI - Destroyer - Fase 4",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var reporte = new StringBuilder();
                reporte.AppendLine("REPORTE DE DESTRUCCION:");
                reporte.AppendLine("========================================");
                int destroyed = 0;
                while (!_colaEliminados.EstaVacia)
                {
                    var reg = _colaEliminados.Desencolar();
                    destroyed++;
                    reporte.AppendLine($"  [X] Registro {reg.Id} (Canal {reg.Canal}) - DESTRUIDO");
                }
                reporte.AppendLine("========================================");
                reporte.AppendLine($"  Total destruidos: {destroyed}");
                EscribirConsola(reporte.ToString(), GTA6Theme.Rojo);
                _fase4Confirmada = true;
                _btnFase5.Enabled = true;
                EscribirConsola("Destruccion confirmada.", GTA6Theme.Verde);
            }
            else
            {
                EscribirConsola("Destruccion rechazada. Reintente.", GTA6Theme.Rojo);
            }
            _lblFaseActual.Text = "FASE: 4 - Destroyer";
        }

        private void Fase5_StoryBuilder()
        {
            if (_faseActual < 4 || !_fase4Confirmada)
                throw new InvalidOperationException("Debe confirmar la Fase 4 primero.");

            _bicolaPaginas.Vaciar();
            _audioBase64 = "";
            Image imagenActual = null;
            int numero = 1;
            int countAudio = 0, countImagen = 0, countTexto = 0;

            while (!_colaGuardado.EstaVacia)
            {
                var reg = _colaGuardado.Desencolar();
                string op = reg.Operacion?.ToUpper() ?? "";

                if (op == "AUDIO")
                {
                    _audioBase64 = reg.Payload ?? "";
                    countAudio++;
                }
                else if (op == "IMAGEN")
                {
                    try
                    {
                        byte[] bytes = Convert.FromBase64String(reg.Payload);
                        using (var ms = new MemoryStream(bytes))
                        {
                            imagenActual = new Bitmap(Image.FromStream(ms));
                        }
                        countImagen++;
                    }
                    catch { }
                }
                else if (op == "TEXTO")
                {
                    string textoDescifrado = InvertirTextoConPila(reg.Payload ?? "");
                    var pagina = new Pagina(numero, imagenActual, textoDescifrado);
                    _bicolaPaginas.InsertarAlFinal(pagina);
                    numero++;
                    countTexto++;
                }
            }

            _faseActual = 5;
            EscribirConsola($"FASE 5 COMPLETADA - StoryBuilder\n" +
                $"   Pistas de audio:  {countAudio}\n" +
                $"   Imagenes decode:  {countImagen}\n" +
                $"   Textos -> Paginas: {countTexto}\n" +
                $"   Bicola<Pagina>:   {_bicolaPaginas.Cantidad} paginas\n" +
                $"   Audio Base64:     {(_audioBase64.Length > 0 ? $"{_audioBase64.Length:N0} chars" : "No disponible")}", GTA6Theme.Verde);

            _btnFase6.Enabled = true;
            _lblFaseActual.Text = "FASE: 5 - StoryBuilder";
            MostrarBicolaPaginas();
        }

        private string InvertirTextoConPila(string texto)
        {
            var pila = new PilaConBicola<char>();
            foreach (char c in texto)
                pila.Apilar(c);

            var sb = new StringBuilder();
            while (!pila.EstaVacia)
                sb.Append(pila.Desapilar());

            return sb.ToString();
        }

        private void Fase6_Carousel()
        {
            if (_faseActual < 5) throw new InvalidOperationException("Debe ejecutar la Fase 5 primero.");

            _faseActual = 6;
            EscribirConsola($"FASE 6 ACTIVADA - Carousel\n" +
                $"   Carrusel circular habilitado.\n" +
                $"   Audio en paralelo activado.\n" +
                $"   Paginas: {_bicolaPaginas.Cantidad}\n" +
                $"   Use las flechas del teclado o botones para navegar.", GTA6Theme.Verde);

            _lblFaseActual.Text = "FASE: 6 - Carousel";
            _panelCarrusel.Visible = true;
            MostrarPaginaActual();
            IniciarAudio();
        }

        private void Navegar(int dir)
        {
            if (_bicolaPaginas.EstaVacia) return;

            if (dir > 0)
            {
                var pag = _bicolaPaginas.EliminarFrente();
                _bicolaPaginas.InsertarAlFinal(pag);
            }
            else
            {
                var pag = _bicolaPaginas.EliminarFinal();
                _bicolaPaginas.InsertarAlFrente(pag);
            }

            MostrarPaginaActual();
        }

        private void MostrarPaginaActual()
        {
            if (_bicolaPaginas.EstaVacia) return;
            var pag = _bicolaPaginas.VerFrente();

            _lblTituloPag.Text = $"PAGINA {pag.Numero} / {_bicolaPaginas.Cantidad}";
            _lblNavInfo.Text = $"{pag.Numero} / {_bicolaPaginas.Cantidad}";
            _picImagen.Image = pag.Imagen;
            _txtDescripcion.Text = pag.Descripcion ?? "(sin descripcion)";
            _txtDescripcion.SelectionStart = 0;
            _txtDescripcion.ScrollToCaret();
        }

        private void IniciarAudio()
        {
            try
            {
                if (string.IsNullOrEmpty(_audioBase64))
                {
                    EscribirConsola("No se encontro pista de audio.", GTA6Theme.Naranja);
                    return;
                }

                byte[] audioBytes = Convert.FromBase64String(_audioBase64);
                string ext = ".mp3";
                if (audioBytes.Length >= 4 &&
                    audioBytes[0] == 0x52 && audioBytes[1] == 0x49 &&
                    audioBytes[2] == 0x46 && audioBytes[3] == 0x46)
                    ext = ".wav";

                _rutaAudioTemp = Path.Combine(Path.GetTempPath(), "leonida_audio" + ext);
                File.WriteAllBytes(_rutaAudioTemp, audioBytes);

                mciSendString($"close {_aliasAudio}", null, 0, IntPtr.Zero);
                int result = mciSendString($"open \"{_rutaAudioTemp}\" type mpegvideo alias {_aliasAudio}", null, 0, IntPtr.Zero);

                if (result == 0)
                {
                    mciSendString($"play {_aliasAudio} from 0", null, 0, IntPtr.Zero);
                    _audioActivo = true;
                    _timerLoop.Start();
                    _btnAudio.Text = "Audio ON";
                    _btnAudio.BackColor = GTA6Theme.Verde;
                    EscribirConsola("Audio reproduciendo en bucle.", GTA6Theme.Cyan);
                }
                else
                {
                    EscribirConsola("No se pudo cargar el audio.", GTA6Theme.Naranja);
                }
            }
            catch (Exception ex)
            {
                EscribirConsola($"Audio error: {ex.Message}", GTA6Theme.Naranja);
            }
        }

        private void TimerLoop_Tick(object sender, EventArgs e)
        {
            if (!_audioActivo) return;
            var sb = new StringBuilder(128);
            mciSendString($"status {_aliasAudio} mode", sb, 128, IntPtr.Zero);
            if (sb.ToString().Trim().ToLower() == "stopped")
                mciSendString($"play {_aliasAudio} from 0", null, 0, IntPtr.Zero);
        }

        private void ToggleAudio()
        {
            if (_audioActivo)
            {
                _timerLoop.Stop();
                _audioActivo = false;
                mciSendString($"stop {_aliasAudio}", null, 0, IntPtr.Zero);
                mciSendString($"close {_aliasAudio}", null, 0, IntPtr.Zero);
                _btnAudio.Text = "Audio OFF";
                _btnAudio.BackColor = GTA6Theme.FondoCards;
            }
            else
            {
                IniciarAudio();
            }
        }

        private void MostrarCanales()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- CANAL 1 (ColaConBicola<Registro>) ---");
            foreach (var reg in _canal1) sb.AppendLine($"  | {reg.Resumen}");
            if (_canal1.EstaVacia) sb.AppendLine("  | (vacio)");
            sb.AppendLine();

            sb.AppendLine("--- CANAL 2 (ColaConBicola<Registro>) ---");
            foreach (var reg in _canal2) sb.AppendLine($"  | {reg.Resumen}");
            if (_canal2.EstaVacia) sb.AppendLine("  | (vacio)");
            sb.AppendLine();

            sb.AppendLine("--- CANAL 3 (ColaConBicola<Registro>) ---");
            foreach (var reg in _canal3) sb.AppendLine($"  | {reg.Resumen}");
            if (_canal3.EstaVacia) sb.AppendLine("  | (vacio)");
            _txtEstado.Text = sb.ToString();
        }

        private void MostrarColasGuardadoEliminados()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- COLA GUARDADO (ColaConBicola<Registro>) - AUDIO/IMAGEN/TEXTO ---");
            int c = 0;
            foreach (var reg in _colaGuardado) { sb.AppendLine($"  | {reg.Resumen}"); c++; }
            sb.AppendLine($"--- Total: {c} ---\n");

            sb.AppendLine("--- COLA ELIMINADOS (ColaConBicola<Registro>) - DESTRUIR ---");
            c = 0;
            foreach (var reg in _colaEliminados) { sb.AppendLine($"  | {reg.Resumen}"); c++; }
            sb.AppendLine($"--- Total: {c} ---");
            _txtEstado.Text = sb.ToString();
        }

        private void MostrarColaEliminados()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- REGISTROS A DESTRUIR ---");
            foreach (var reg in _colaEliminados)
            {
                string payCorto = reg.Payload ?? "";
                if (payCorto.Length > 70) payCorto = payCorto.Substring(0, 70) + "...";
                sb.AppendLine($"  | ID={reg.Id} Canal={reg.Canal} -> {payCorto}");
            }
            _txtEstado.Text = sb.ToString();
        }

        private void MostrarBicolaPaginas()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- BICOLA DE PAGINAS (Bicola<Pagina>) ---");
            foreach (var pag in _bicolaPaginas)
            {
                string tieneImg = pag.Imagen != null ? "Si" : "No";
                string descCorta = pag.Descripcion ?? "";
                if (descCorta.Length > 70) descCorta = descCorta.Substring(0, 70) + "...";
                sb.AppendLine($"  | Pag {pag.Numero,2} | Imagen: {tieneImg} | {descCorta}");
            }
            sb.AppendLine($"--- Total paginas: {_bicolaPaginas.Cantidad} ---");
            _txtEstado.Text = sb.ToString();
        }

        private void EscribirConsola(string texto, Color color)
        {
            _txtConsola.SelectionStart = _txtConsola.TextLength;
            _txtConsola.SelectionLength = 0;
            _txtConsola.SelectionColor = color;
            _txtConsola.AppendText(texto + "\n");
            _txtConsola.ScrollToCaret();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_faseActual >= 6)
            {
                if (keyData == Keys.Left)
                {
                    Navegar(-1);
                    return true;
                }
                if (keyData == Keys.Right)
                {
                    Navegar(1);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FormPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (_faseActual >= 6)
            {
                if (e.KeyCode == Keys.Left) Navegar(-1);
                else if (e.KeyCode == Keys.Right) Navegar(1);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _timerLoop.Stop();
            _audioActivo = false;
            mciSendString($"stop {_aliasAudio}", null, 0, IntPtr.Zero);
            mciSendString($"close {_aliasAudio}", null, 0, IntPtr.Zero);
            _timerLoop.Dispose();
            try
            {
                if (_rutaAudioTemp != null && File.Exists(_rutaAudioTemp))
                    File.Delete(_rutaAudioTemp);
            }
            catch { }
            base.OnFormClosing(e);
        }
    }
}
