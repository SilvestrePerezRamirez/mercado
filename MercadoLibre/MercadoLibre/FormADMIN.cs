using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using static MercadoLibre.FormADMIN;

namespace MercadoLibre
{
    public partial class FormADMIN : Form
    {
        // ══════════════════════════════════════════
        //  MODELOS
        // ══════════════════════════════════════════
        public class UsuarioData
        {
            public string Alias { get; set; }
            public string Tarjeta { get; set; }
            public decimal Saldo { get; set; }
            public List<MovimientoData> Movimientos { get; set; } = new();
        }

        public class MovimientoData
        {
            public string Tipo { get; set; }
            public string Metodo { get; set; }
            public string Direccion { get; set; }
            public decimal Monto { get; set; }
            public decimal Comision { get; set; }
            public decimal SaldoFinal { get; set; }
            public DateTime Fecha { get; set; }
            public string CuentaDestino { get; set; }
            public string BancoDestino { get; set; }
        }

        public class MovimientoGlobal : MovimientoData
        {
            public string NombreCompleto { get; set; }
            public string Alias { get; set; }
            public string Tarjeta { get; set; }
        }

        public enum TipoLinea
        {
            Encabezado,
            Seccion,
            Fila,
            Espaciado,
            SaldoFinal,
            Pie
        }

        public class LineaReporte
        {
            public TipoLinea Tipo { get; set; }
            public string Etiqueta { get; set; } = "";
            public string Valor { get; set; } = "";
        }

        // ══════════════════════════════════════════
        //  CAMPOS
        // ══════════════════════════════════════════
        private string carpetaDatos;
        private List<UsuarioData> todosUsuarios = new();
        private List<MovimientoGlobal> historialGlobal = new();

        private Panel panelHeader;
        private Panel panelMenu;
        private Panel panelContenido;
        private Panel panelEstadisticas;

        private Button btnResumen;
        private Button btnDesglose;
        private Button btnUsuarios;
        private Button btnExportar;
        private Button btnImprimir;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnNotificaciones;

        private Label lblTotalUsuarios;
        private Label lblSaldoTotal;
        private Label lblMovTotal;
        private Label lblNotifBadge;

        private Panel vistaResumen;
        private Panel vistaDesglose;
        private Panel vistaUsuarios;
        private Panel vistaNotificaciones;

        private DataGridView gridUsuarios;
        private DataGridView gridMovimientos;
        private FlowLayoutPanel flowResumen;
        private RichTextBox rtbDesglose;

        // ── BÚSQUEDA ──
        private TextBox txtBuscarUsuario;
        private Panel panelBusqueda;

        // ── NOTIFICACIONES ──
        private List<string> listaNotificaciones = new();
        private Panel panelNotifContenido;

        // ── FILTROS ──
        private ComboBox cmbFiltroTipo;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Button btnAplicarFiltro;
        private Button btnLimpiarFiltro;

        private List<string> _lineasImpresion;
        private List<LineaReporte> _lineasReporte;

        private int _lineaImpresion = 0;

        // ── COLORES DEL TEMA ──
        private readonly Color AzulPrimario = Color.FromArgb(0, 102, 204);
        private readonly Color AzulOscuro = Color.FromArgb(15, 35, 70);
        private readonly Color AzulMedio = Color.FromArgb(22, 44, 90);
        private readonly Color AzulClaro = Color.FromArgb(224, 238, 255);
        private readonly Color Superficie = Color.FromArgb(245, 248, 252);
        private readonly Color BordeColor = Color.FromArgb(210, 222, 238);

        // ══════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════
        public FormADMIN()
        {
            carpetaDatos = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MercadoLibre", "Usuarios");
            Directory.CreateDirectory(carpetaDatos);

            InicializarComponentes();
            CargarTodosLosDatos();
            MostrarResumenGeneral();
        }

        // ══════════════════════════════════════════
        //  DISEÑO
        // ══════════════════════════════════════════
        private void InicializarComponentes()
        {
            this.Text = "Panel de Administrador — MercadoPago";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Superficie;
            this.Font = new Font("Segoe UI", 9f);

            // ── HEADER ──
            panelHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = AzulOscuro };
            var lblTitulo = new Label
            {
                Text = "⚙  PANEL DE ADMINISTRADOR — MercadoPago",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 16)
            };
            var lblFecha = new Label
            {
                Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm"),
                ForeColor = Color.FromArgb(160, 195, 240),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(lblFecha);
            panelHeader.Resize += (s, e) => lblFecha.Location = new Point(panelHeader.Width - 190, 24);

            // ── ESTADÍSTICAS ──
            panelEstadisticas = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = AzulClaro,
                Padding = new Padding(14, 0, 14, 0)
            };
            lblTotalUsuarios = CrearLblStat("👤  Usuarios: 0", 16);
            lblSaldoTotal = CrearLblStat("💰  Saldo total: $0.00", 240);
            lblMovTotal = CrearLblStat("📋  Movimientos: 0", 530);
            panelEstadisticas.Controls.AddRange(new Control[] { lblTotalUsuarios, lblSaldoTotal, lblMovTotal });

            // ── MENÚ LATERAL ──
            panelMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = AzulMedio,
                Padding = new Padding(0, 10, 0, 10)
            };

            btnResumen = MkBtn("📊  Reporte general", 0);
            btnDesglose = MkBtn("📋  Desglose global", 1);
            btnUsuarios = MkBtn("👥  Usuarios", 2);
            btnActualizar = MkBtn("🔄  Actualizar datos", 3);
            btnImprimir = MkBtn("🖨   Imprimir reporte", 4);
            btnExportar = MkBtn("📤  Exportar CSV", 5);
            btnNotificaciones = MkBtn("🔔  Notificaciones", 6);
            btnEliminar = MkBtn("🗑   Eliminar usuario", 7);
            btnEliminar.ForeColor = Color.FromArgb(255, 120, 120);

            // Badge de notificaciones
            lblNotifBadge = new Label
            {
                Text = "0",
                ForeColor = Color.White,
                BackColor = Color.Crimson,
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                Size = new Size(18, 18),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                Location = new Point(165, 10 + 6 * 48 + 14)
            };
            panelMenu.Controls.Add(lblNotifBadge);
            lblNotifBadge.BringToFront();

            btnResumen.Click += (s, e) => MostrarResumenGeneral();
            btnDesglose.Click += (s, e) => MostrarDesglose(todosUsuarios, historialGlobal);
            btnUsuarios.Click += (s, e) => MostrarUsuarios();
            btnActualizar.Click += (s, e) => { CargarTodosLosDatos(); MostrarResumenGeneral(); };
            btnImprimir.Click += BtnImprimir_Click;
            btnExportar.Click += BtnExportar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnNotificaciones.Click += (s, e) => MostrarNotificaciones();

            panelMenu.Controls.AddRange(new Control[]
            {
                btnResumen, btnDesglose, btnUsuarios, btnActualizar,
                btnImprimir, btnExportar, btnNotificaciones, btnEliminar
            });

            // ── CONTENIDO ──
            panelContenido = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14) };

            // ──────────────────────────────────────
            // VISTA 1 — REPORTE GENERAL
            // ──────────────────────────────────────
            vistaResumen = new Panel { Dock = DockStyle.Fill, Visible = true };

            // Panel de filtros
            var panelFiltros = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.White,
                Padding = new Padding(8, 6, 8, 6)
            };
            panelFiltros.Paint += PintarBorde;

            var lblFiltroTipo = new Label
            {
                Text = "Filtrar por tipo:",
                Location = new Point(10, 13),
                AutoSize = true,
                ForeColor = Color.FromArgb(60, 80, 110)
            };

            cmbFiltroTipo = new ComboBox
            {
                Location = new Point(115, 9),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbFiltroTipo.Items.AddRange(new object[]
            {
                "Todos", "Depósito", "Transferencia", "Retiro",
                "Recarga", "Pago de servicio", "Recarga autopista"
            });
            cmbFiltroTipo.SelectedIndex = 0;

            var lblDesde = new Label { Text = "Desde:", Location = new Point(310, 13), AutoSize = true, ForeColor = Color.FromArgb(60, 80, 110) };
            dtpDesde = new DateTimePicker { Location = new Point(358, 8), Width = 130, Format = DateTimePickerFormat.Short };
            dtpDesde.Value = DateTime.Now.AddMonths(-1);

            var lblHasta = new Label { Text = "Hasta:", Location = new Point(500, 13), AutoSize = true, ForeColor = Color.FromArgb(60, 80, 110) };
            dtpHasta = new DateTimePicker { Location = new Point(548, 8), Width = 130, Format = DateTimePickerFormat.Short };

            btnAplicarFiltro = new Button
            {
                Text = "Aplicar",
                Location = new Point(692, 8),
                Size = new Size(72, 28),
                BackColor = AzulPrimario,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAplicarFiltro.FlatAppearance.BorderSize = 0;
            btnAplicarFiltro.Click += (s, e) => AplicarFiltros();

            btnLimpiarFiltro = new Button
            {
                Text = "Limpiar",
                Location = new Point(770, 8),
                Size = new Size(72, 28),
                BackColor = Color.FromArgb(240, 243, 248),
                ForeColor = Color.FromArgb(60, 80, 110),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLimpiarFiltro.FlatAppearance.BorderSize = 0;
            btnLimpiarFiltro.Click += (s, e) => { cmbFiltroTipo.SelectedIndex = 0; dtpDesde.Value = DateTime.Now.AddMonths(-1); dtpHasta.Value = DateTime.Now; AplicarFiltros(); };

            panelFiltros.Controls.AddRange(new Control[]
            {
                lblFiltroTipo, cmbFiltroTipo, lblDesde, dtpDesde,
                lblHasta, dtpHasta, btnAplicarFiltro, btnLimpiarFiltro
            });

            flowResumen = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 215,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                Padding = new Padding(0, 8, 0, 8)
            };

            gridMovimientos = CrearGrid();
            gridMovimientos.Dock = DockStyle.Fill;
            gridMovimientos.Columns.AddRange(
                Col("Fecha", 130), Col("Usuario", 100), Col("Tipo", 100),
                Col("Método", 120), Col("Dirección", 80),
                Col("Monto", 90), Col("Comisión", 80), Col("Saldo final", 100));

            vistaResumen.Controls.Add(gridMovimientos);
            vistaResumen.Controls.Add(panelFiltros);
            vistaResumen.Controls.Add(flowResumen);

            // ──────────────────────────────────────
            // VISTA 2 — DESGLOSE
            // ──────────────────────────────────────
            vistaDesglose = new Panel { Dock = DockStyle.Fill, Visible = false };
            rtbDesglose = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                Font = new Font("Consolas", 10f),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            vistaDesglose.Controls.Add(rtbDesglose);

            // ──────────────────────────────────────
            // VISTA 3 — TABLA DE USUARIOS + BÚSQUEDA
            // ──────────────────────────────────────
            vistaUsuarios = new Panel { Dock = DockStyle.Fill, Visible = false };

            panelBusqueda = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.White,
                Padding = new Padding(8, 6, 8, 6)
            };
            panelBusqueda.Paint += PintarBorde;

            var lblBuscar = new Label
            {
                Text = "🔍  Buscar usuario:",
                Location = new Point(10, 13),
                AutoSize = true,
                ForeColor = Color.FromArgb(60, 80, 110)
            };

            txtBuscarUsuario = new TextBox
            {
                Location = new Point(140, 9),
                Width = 280,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(30, 30, 60)
            };
            txtBuscarUsuario.TextChanged += (s, e) => FiltrarTablaUsuarios();

            var btnLimpiarBusqueda = new Button
            {
                Text = "✕ Limpiar",
                Location = new Point(430, 9),
                Size = new Size(80, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 243, 248),
                ForeColor = Color.FromArgb(60, 80, 110),
                Cursor = Cursors.Hand
            };
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.Click += (s, e) => { txtBuscarUsuario.Text = ""; FiltrarTablaUsuarios(); };

            var lblInfoBusqueda = new Label
            {
                Text = "Doble clic en un usuario para ver su desglose detallado",
                Location = new Point(530, 13),
                AutoSize = true,
                ForeColor = Color.FromArgb(130, 150, 180),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic)
            };

            panelBusqueda.Controls.AddRange(new Control[] { lblBuscar, txtBuscarUsuario, btnLimpiarBusqueda, lblInfoBusqueda });

            gridUsuarios = CrearGrid();
            gridUsuarios.Dock = DockStyle.Fill;
            gridUsuarios.Columns.AddRange(
                Col("Alias", 140), Col("Tarjeta", 200), Col("Saldo actual", 120),
                Col("Movimientos", 100), Col("Último mov.", 160));
            gridUsuarios.CellDoubleClick += GridUsuarios_DoubleClick;

            vistaUsuarios.Controls.Add(gridUsuarios);
            vistaUsuarios.Controls.Add(panelBusqueda);

            // ──────────────────────────────────────
            // VISTA 4 — NOTIFICACIONES
            // ──────────────────────────────────────
            vistaNotificaciones = new Panel { Dock = DockStyle.Fill, Visible = false };

            var panelNotifHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.White,
                Padding = new Padding(14, 0, 14, 0)
            };
            panelNotifHeader.Paint += PintarBorde;

            var lblNotifTitulo = new Label
            {
                Text = "🔔  Centro de Notificaciones",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = AzulOscuro,
                AutoSize = true,
                Location = new Point(14, 14)
            };

            var btnLimpiarNotif = new Button
            {
                Text = "Limpiar todo",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 235, 235),
                ForeColor = Color.Crimson,
                Size = new Size(100, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnLimpiarNotif.FlatAppearance.BorderSize = 0;
            btnLimpiarNotif.Click += (s, e) => LimpiarNotificaciones();
            panelNotifHeader.Resize += (s, e) =>
                btnLimpiarNotif.Location = new Point(panelNotifHeader.Width - 120, 10);

            panelNotifHeader.Controls.Add(lblNotifTitulo);
            panelNotifHeader.Controls.Add(btnLimpiarNotif);

            panelNotifContenido = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Superficie,
                Padding = new Padding(14)
            };

            vistaNotificaciones.Controls.Add(panelNotifContenido);
            vistaNotificaciones.Controls.Add(panelNotifHeader);

            // ── AGREGAR VISTAS AL CONTENEDOR ──
            panelContenido.Controls.Add(vistaResumen);
            panelContenido.Controls.Add(vistaDesglose);
            panelContenido.Controls.Add(vistaUsuarios);
            panelContenido.Controls.Add(vistaNotificaciones);

            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenu);
            this.Controls.Add(panelEstadisticas);
            this.Controls.Add(panelHeader);
        }

        // ══════════════════════════════════════════
        //  HELPERS UI
        // ══════════════════════════════════════════
        private void PintarBorde(object sender, PaintEventArgs e)
        {
            var p = sender as Control;
            using var pen = new Pen(BordeColor, 1f);
            e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }

        private Label CrearLblStat(string txt, int x) => new Label
        {
            Text = txt,
            AutoSize = true,
            Location = new Point(x, 18),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(10, 55, 120)
        };

        private Button MkBtn(string txt, int idx)
        {
            var b = new Button
            {
                Text = txt,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(200, 220, 255),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Size = new Size(200, 44),
                Location = new Point(0, 10 + idx * 48),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(0, 102, 204);
            b.MouseLeave += (s, e) => b.BackColor = Color.Transparent;
            return b;
        }

        private DataGridView CrearGrid()
        {
            var g = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(218, 228, 242),
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9f),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(38, 38, 58),
                    SelectionBackColor = Color.FromArgb(198, 224, 255),
                    SelectionForeColor = Color.FromArgb(0, 50, 120),
                    Padding = new Padding(4, 3, 4, 3)
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    BackColor = AzulOscuro,
                    ForeColor = Color.White,
                    Padding = new Padding(4, 5, 4, 5)
                },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36
            };
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            { BackColor = Color.FromArgb(238, 245, 255) };
            return g;
        }

        private DataGridViewTextBoxColumn Col(string h, int w) =>
            new DataGridViewTextBoxColumn { HeaderText = h, MinimumWidth = w, FillWeight = w };

        // ══════════════════════════════════════════
        //  CARGA DE DATOS
        // ══════════════════════════════════════════
        private void CargarTodosLosDatos()
        {
            todosUsuarios.Clear();
            historialGlobal.Clear();

            foreach (string archivo in Directory.GetFiles(carpetaDatos, "datos_*.json"))
            {
                try
                {
                    var u = JsonSerializer.Deserialize<UsuarioData>(File.ReadAllText(archivo));
                    if (u != null) todosUsuarios.Add(u);
                }
                catch { }
            }

            string rutaH = Path.Combine(carpetaDatos, "historial_global.json");
            if (File.Exists(rutaH))
            {
                try
                {
                    historialGlobal = JsonSerializer.Deserialize<List<MovimientoGlobal>>(File.ReadAllText(rutaH)) ?? new();
                }
                catch { }
            }

            ActualizarEstadisticas();
            GenerarNotificacionesAutomaticas();
        }

        private void ActualizarEstadisticas()
        {
            decimal saldoTotal = todosUsuarios.Sum(u => u.Saldo);
            lblTotalUsuarios.Text = $"👤  Usuarios: {todosUsuarios.Count}";
            lblSaldoTotal.Text = $"💰  Saldo total: ${saldoTotal:0.00}";
            lblMovTotal.Text = $"📋  Movimientos: {historialGlobal.Count}";
        }

        // ══════════════════════════════════════════
        //  NOTIFICACIONES
        // ══════════════════════════════════════════
        private void GenerarNotificacionesAutomaticas()
        {
            // Saldos en cero o negativos
            foreach (var u in todosUsuarios.Where(u => u.Saldo <= 0))
                AgregarNotificacion($"⚠  Usuario '{u.Alias}' tiene saldo en $0.00 o negativo.", "warning");

            // Usuarios sin movimientos
            foreach (var u in todosUsuarios)
            {
                bool tieneMov = historialGlobal.Any(m => m.Alias == u.Alias);
                if (!tieneMov)
                    AgregarNotificacion($"ℹ  Usuario '{u.Alias}' registrado pero sin movimientos.", "info");
            }

            // Movimientos grandes (>$5000)
            var grandss = historialGlobal.Where(m => m.Monto > 5000).ToList();
            foreach (var m in grandss)
                AgregarNotificacion($"💸  Movimiento grande: {m.Alias} — {m.Tipo} de ${m.Monto:0.00} el {m.Fecha:dd/MM/yyyy}.", "danger");

            ActualizarBadgeNotif();
        }

        private void AgregarNotificacion(string texto, string tipo)
        {
            if (listaNotificaciones.Contains(texto)) return;
            listaNotificaciones.Add(texto);
        }

        private void ActualizarBadgeNotif()
        {
            int total = listaNotificaciones.Count;
            lblNotifBadge.Text = total > 9 ? "9+" : total.ToString();
            lblNotifBadge.Visible = total > 0;
        }

        private void LimpiarNotificaciones()
        {
            listaNotificaciones.Clear();
            ActualizarBadgeNotif();
            MostrarNotificaciones();
        }

        private void MostrarNotificaciones()
        {
            vistaResumen.Visible = false;
            vistaDesglose.Visible = false;
            vistaUsuarios.Visible = false;
            vistaNotificaciones.Visible = true;

            panelNotifContenido.Controls.Clear();

            if (listaNotificaciones.Count == 0)
            {
                var lblVacio = new Label
                {
                    Text = "✅  Sin notificaciones pendientes.",
                    Font = new Font("Segoe UI", 11f),
                    ForeColor = Color.FromArgb(100, 130, 160),
                    AutoSize = true,
                    Location = new Point(20, 30)
                };
                panelNotifContenido.Controls.Add(lblVacio);
                return;
            }

            int y = 10;
            foreach (var notif in listaNotificaciones)
            {
                Color fondo, borde, texto;
                if (notif.StartsWith("⚠"))
                { fondo = Color.FromArgb(255, 248, 220); borde = Color.FromArgb(200, 160, 0); texto = Color.FromArgb(120, 80, 0); }
                else if (notif.StartsWith("💸"))
                { fondo = Color.FromArgb(255, 235, 235); borde = Color.Crimson; texto = Color.Crimson; }
                else
                { fondo = Color.FromArgb(232, 244, 255); borde = AzulPrimario; texto = Color.FromArgb(0, 60, 140); }

                var card = new Panel
                {
                    Location = new Point(10, y),
                    Width = panelNotifContenido.Width - 40,
                    Height = 40,
                    BackColor = fondo,
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                card.Paint += (s, e) =>
                {
                    e.Graphics.FillRectangle(new SolidBrush(borde), 0, 0, 4, card.Height);
                    using var pen = new Pen(Color.FromArgb(180, borde));
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                };
                var lbl = new Label
                {
                    Text = notif,
                    ForeColor = texto,
                    Font = new Font("Segoe UI", 9.5f),
                    AutoSize = false,
                    Width = card.Width - 12,
                    Height = 38,
                    Location = new Point(12, 10),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                card.Controls.Add(lbl);
                panelNotifContenido.Controls.Add(card);
                y += 48;
            }
        }

        // ══════════════════════════════════════════
        //  FILTROS EN REPORTE GENERAL
        // ══════════════════════════════════════════
        private void AplicarFiltros()
        {
            string tipoFiltro = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1);

            var filtrados = historialGlobal
                .Where(m => m.Fecha >= desde && m.Fecha < hasta)
                .Where(m => tipoFiltro == "Todos" || m.Tipo == tipoFiltro)
                .OrderByDescending(m => m.Fecha)
                .ToList();

            gridMovimientos.Rows.Clear();
            foreach (var m in filtrados)
            {
                int fila = gridMovimientos.Rows.Add(
                    m.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    m.Alias, m.Tipo, m.Metodo, m.Direccion,
                    $"${m.Monto:0.00}", $"${m.Comision:0.00}", $"${m.SaldoFinal:0.00}");

                var row = gridMovimientos.Rows[fila];
                if (m.Direccion == "Ingreso") row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 130, 60);
                else if (m.Direccion == "Egreso") row.DefaultCellStyle.ForeColor = Color.Crimson;
            }
        }

        // ══════════════════════════════════════════
        //  BÚSQUEDA DE USUARIOS
        // ══════════════════════════════════════════
        private void FiltrarTablaUsuarios()
        {
            string busqueda = txtBuscarUsuario.Text.Trim().ToLower();
            gridUsuarios.Rows.Clear();

            var lista = string.IsNullOrEmpty(busqueda)
                ? todosUsuarios
                : todosUsuarios.Where(u =>
                    u.Alias.ToLower().Contains(busqueda) ||
                    u.Tarjeta.ToLower().Contains(busqueda)).ToList();

            foreach (var u in lista)
            {
                var movs = historialGlobal.Where(m => m.Alias == u.Alias).ToList();
                string ultimoMov = movs.Count > 0
                    ? movs.Max(m => m.Fecha).ToString("dd/MM/yyyy HH:mm")
                    : "Sin movimientos";

                int fila = gridUsuarios.Rows.Add(
                    u.Alias, u.Tarjeta, $"${u.Saldo:0.00}", movs.Count, ultimoMov);

                if (u.Saldo <= 0)
                    gridUsuarios.Rows[fila].Cells[2].Style.ForeColor = Color.Crimson;
            }
        }

        // ══════════════════════════════════════════
        //  VISTA 1 — REPORTE GENERAL
        // ══════════════════════════════════════════
        private void MostrarResumenGeneral()
        {
            vistaResumen.Visible = true;
            vistaDesglose.Visible = false;
            vistaUsuarios.Visible = false;
            vistaNotificaciones.Visible = false;

            flowResumen.Controls.Clear();

            decimal totalDepositos = historialGlobal.Where(m => m.Tipo == "Depósito").Sum(m => m.Monto);
            decimal totalTransfEnv = historialGlobal.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso").Sum(m => m.Monto);
            decimal totalTransfRec = historialGlobal.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Ingreso").Sum(m => m.Monto);
            decimal totalRetiros = historialGlobal.Where(m => m.Tipo == "Retiro").Sum(m => m.Monto);
            decimal totalRecargas = historialGlobal.Where(m => m.Tipo == "Recarga").Sum(m => m.Monto);
            decimal totalServicios = historialGlobal.Where(m => m.Tipo == "Pago de servicio").Sum(m => m.Monto);
            decimal totalAutopistas = historialGlobal.Where(m => m.Tipo == "Recarga autopista").Sum(m => m.Monto);
            decimal totalComisiones = historialGlobal.Sum(m => m.Comision);
            decimal saldoSistema = todosUsuarios.Sum(u => u.Saldo);

            // Nuevas métricas
            decimal promedioSaldo = todosUsuarios.Count > 0 ? saldoSistema / todosUsuarios.Count : 0;
            int movHoy = historialGlobal.Count(m => m.Fecha.Date == DateTime.Today);

            flowResumen.Controls.Add(MkTarjeta("💰 Saldo total sistema", $"${saldoSistema:0.00}", Color.FromArgb(0, 102, 204)));
            flowResumen.Controls.Add(MkTarjeta("⬇ Depósitos totales", $"${totalDepositos:0.00}", Color.FromArgb(0, 150, 80)));
            flowResumen.Controls.Add(MkTarjeta("⬆ Transferencias enviadas", $"${totalTransfEnv:0.00}", Color.FromArgb(180, 60, 40)));
            flowResumen.Controls.Add(MkTarjeta("⬇ Transferencias recibidas", $"${totalTransfRec:0.00}", Color.FromArgb(0, 130, 100)));
            flowResumen.Controls.Add(MkTarjeta("🏧 Retiros totales", $"${totalRetiros:0.00}", Color.FromArgb(140, 80, 0)));
            flowResumen.Controls.Add(MkTarjeta("📱 Recargas telefónicas", $"${totalRecargas:0.00}", Color.FromArgb(80, 40, 160)));
            flowResumen.Controls.Add(MkTarjeta("🏠 Pagos de servicios", $"${totalServicios:0.00}", Color.FromArgb(20, 100, 140)));
            flowResumen.Controls.Add(MkTarjeta("🛣 Recargas autopistas", $"${totalAutopistas:0.00}", Color.FromArgb(100, 100, 20)));
            flowResumen.Controls.Add(MkTarjeta("💸 Comisiones cobradas", $"${totalComisiones:0.00}", Color.FromArgb(160, 40, 80)));
            flowResumen.Controls.Add(MkTarjeta("📊 Saldo promedio/usuario", $"${promedioSaldo:0.00}", Color.FromArgb(60, 80, 160)));
            flowResumen.Controls.Add(MkTarjeta("📅 Movimientos hoy", $"{movHoy}", Color.FromArgb(0, 120, 140)));

            // Cargar grid con filtros activos
            AplicarFiltros();
        }

        private Panel MkTarjeta(string titulo, string valor, Color color)
        {
            var p = new Panel
            {
                Size = new Size(195, 88),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 8, 8),
                Padding = new Padding(12)
            };
            p.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 5, p.Height);
                using var pen = new Pen(BordeColor);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            var lblTit = new Label
            {
                Text = titulo,
                AutoSize = false,
                Width = 168,
                Height = 36,
                Location = new Point(14, 10),
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(90, 100, 120),
                TextAlign = ContentAlignment.TopLeft
            };
            var lblVal = new Label
            {
                Text = valor,
                AutoSize = false,
                Width = 168,
                Height = 30,
                Location = new Point(14, 48),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = color,
                TextAlign = ContentAlignment.MiddleLeft
            };
            p.Controls.Add(lblTit);
            p.Controls.Add(lblVal);
            return p;
        }

        // ══════════════════════════════════════════
        //  VISTA 2 — DESGLOSE POR SECCIONES
        // ══════════════════════════════════════════
        private void MostrarDesglose(List<UsuarioData> usuarios, List<MovimientoGlobal> movimientos)
        {
            vistaResumen.Visible = false;
            vistaDesglose.Visible = true;
            vistaUsuarios.Visible = false;
            vistaNotificaciones.Visible = false;

            rtbDesglose.Clear();

            AppendTitulo("═══════════════════════════════════════════════════════════════════");
            AppendTitulo("              DESGLOSE GENERAL — TODOS LOS USUARIOS");
            AppendTitulo($"              Generado: {DateTime.Now:dd/MM/yyyy HH:mm}");
            AppendTitulo("═══════════════════════════════════════════════════════════════════");
            rtbDesglose.AppendText("\n");

            foreach (var u in usuarios.OrderBy(u => u.Alias))
            {
                var movs = movimientos.Where(m => m.Alias == u.Alias).ToList();

                AppendSeccion($"▌ USUARIO: {u.Alias.ToUpper()}   |   Tarjeta: {u.Tarjeta}   |   Saldo: ${u.Saldo:0.00}");

                AppendSubSeccion("  2. INGRESO DE DINERO");
                DesglosarMetodo(movs, "Depósito", "Deposito por OXXO", "  OXXO");
                DesglosarMetodo(movs, "Depósito", "Deposito por 7Eleven", "  7Eleven");
                foreach (var banco in new[] { "BBVA", "Banamex", "Santander", "Banorte", "HSBC" })
                {
                    DesglosarMetodo(movs, "Depósito", $"Deposito {banco}", $"  Depósito {banco}");
                    DesglosarMetodo(movs, "Depósito", $"Transferencia {banco}", $"  Transf. recibida {banco}");
                }
                DesglosarMetodo(movs, "Depósito", "Dinero del extranjero", "  Extranjero (USD→MXN)");
                DesglosarMetodo(movs, "Depósito", "Ingreso en Euros", "  Euros→MXN");

                AppendSubSeccion("  3. TRANSFERENCIAS ENVIADAS");
                var trEnv = movs.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso").ToList();
                AppendFila("  No. transferencias enviadas", trEnv.Count.ToString());
                AppendFila("  Monto total", $"${trEnv.Sum(m => m.Monto):0.00}");
                int idx = 1;
                foreach (var t in trEnv)
                    AppendFila($"    #{idx++} {t.Fecha:dd/MM/yyyy HH:mm}  Cta:{t.CuentaDestino ?? "N/A"}",
                               $"${t.Monto:0.00}");

                AppendSubSeccion("  4. RETIROS");
                foreach (var lugar in new[] { "Mercado pago Express", "7Eleven", "Soriana", "Chedrawi", "Aurrera", "Walmart" })
                    DesglosarMetodo(movs, "Retiro", lugar, $"  {lugar}");

                AppendSubSeccion("  5. RECARGAS TELEFÓNICAS");
                foreach (var comp in new[] { "A&T", "UNERFON", "Telcel", "Movistar", "Bait" })
                    DesglosarMetodo(movs, "Recarga", comp, $"  {comp}");

                AppendSubSeccion("  6. PAGOS DE SERVICIOS");
                foreach (var serv in new[] { "Pagar internet", "Pagar agua", "Pagar luz" })
                    DesglosarMetodo(movs, "Pago de servicio", serv, $"  {serv}");

                AppendSubSeccion("  7. RECARGAS AUTOPISTAS");
                foreach (var tag in new[] { "Pase", "Televia" })
                    DesglosarMetodo(movs, "Recarga autopista", tag, $"  {tag}");

                AppendSubSeccion("  8. TOTALES DEL USUARIO");
                AppendFila("  Total ingresos (depósitos)", $"${movs.Where(m => m.Tipo == "Depósito").Sum(m => m.Monto):0.00}");
                AppendFila("  Total transferencias enviadas", $"${movs.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso").Sum(m => m.Monto):0.00}");
                AppendFila("  Total retiros", $"${movs.Where(m => m.Tipo == "Retiro").Sum(m => m.Monto):0.00}");
                AppendFila("  Total recargas telefónicas", $"${movs.Where(m => m.Tipo == "Recarga").Sum(m => m.Monto):0.00}");
                AppendFila("  Total pagos de servicios", $"${movs.Where(m => m.Tipo == "Pago de servicio").Sum(m => m.Monto):0.00}");
                AppendFila("  Total recargas autopistas", $"${movs.Where(m => m.Tipo == "Recarga autopista").Sum(m => m.Monto):0.00}");
                AppendFila("  Total comisiones cobradas", $"${movs.Sum(m => m.Comision):0.00}");
                AppendFila("  ► SALDO ACTUAL", $"${u.Saldo:0.00}");
                rtbDesglose.AppendText("\n");
            }

            AppendTitulo("═══════════════════════════════════════════════════════════════════");
            AppendTitulo("                   TOTALES GLOBALES DEL SISTEMA");
            AppendTitulo("═══════════════════════════════════════════════════════════════════");
            AppendFila("Total usuarios", $"{usuarios.Count}");
            AppendFila("Total movimientos", $"{movimientos.Count}");
            AppendFila("Saldo total en sistema", $"${usuarios.Sum(u => u.Saldo):0.00}");
            AppendFila("Total depósitos", $"${movimientos.Where(m => m.Tipo == "Depósito").Sum(m => m.Monto):0.00}");
            AppendFila("Total transferencias enviadas", $"${movimientos.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso").Sum(m => m.Monto):0.00}");
            AppendFila("Total transferencias recibidas", $"${movimientos.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Ingreso").Sum(m => m.Monto):0.00}");
            AppendFila("Total retiros", $"${movimientos.Where(m => m.Tipo == "Retiro").Sum(m => m.Monto):0.00}");
            AppendFila("Total recargas telefónicas", $"${movimientos.Where(m => m.Tipo == "Recarga").Sum(m => m.Monto):0.00}");
            AppendFila("Total pagos de servicios", $"${movimientos.Where(m => m.Tipo == "Pago de servicio").Sum(m => m.Monto):0.00}");
            AppendFila("Total recargas autopistas", $"${movimientos.Where(m => m.Tipo == "Recarga autopista").Sum(m => m.Monto):0.00}");
            AppendFila("Total comisiones cobradas", $"${movimientos.Sum(m => m.Comision):0.00}");
        }

        private void AppendTitulo(string txt)
        {
            int s = rtbDesglose.TextLength;
            rtbDesglose.AppendText(txt + "\n");
            rtbDesglose.Select(s, txt.Length);
            rtbDesglose.SelectionColor = Color.FromArgb(0, 80, 180);
            rtbDesglose.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);
            rtbDesglose.SelectionLength = 0;
        }

        private void AppendSeccion(string txt)
        {
            int s = rtbDesglose.TextLength;
            rtbDesglose.AppendText(txt + "\n");
            rtbDesglose.Select(s, txt.Length);
            rtbDesglose.SelectionBackColor = Color.FromArgb(220, 235, 255);
            rtbDesglose.SelectionColor = Color.FromArgb(0, 60, 140);
            rtbDesglose.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);
            rtbDesglose.SelectionLength = 0;
        }

        private void AppendSubSeccion(string txt)
        {
            int s = rtbDesglose.TextLength;
            rtbDesglose.AppendText(txt + "\n");
            rtbDesglose.Select(s, txt.Length);
            rtbDesglose.SelectionColor = Color.FromArgb(0, 120, 80);
            rtbDesglose.SelectionFont = new Font("Consolas", 9.5f, FontStyle.Bold);
            rtbDesglose.SelectionLength = 0;
        }

        private void AppendFila(string etiqueta, string valor)
        {
            string linea = etiqueta.PadRight(44) + valor;
            int s = rtbDesglose.TextLength;
            rtbDesglose.AppendText(linea + "\n");
            rtbDesglose.Select(s + 44, valor.Length);
            rtbDesglose.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);
            rtbDesglose.SelectionColor = Color.FromArgb(30, 30, 30);
            rtbDesglose.SelectionLength = 0;
        }

        private void DesglosarMetodo(List<MovimientoGlobal> movs, string tipo, string metodo, string etiqueta)
        {
            var lista = movs.Where(m => m.Tipo == tipo && m.Metodo == metodo).ToList();
            if (lista.Count == 0) return;
            AppendFila($"{etiqueta} (x{lista.Count})", $"${lista.Sum(m => m.Monto):0.00}");
        }

        // ══════════════════════════════════════════
        //  VISTA 3 — TABLA DE USUARIOS
        // ══════════════════════════════════════════
        private void MostrarUsuarios()
        {
            vistaResumen.Visible = false;
            vistaDesglose.Visible = false;
            vistaUsuarios.Visible = true;
            vistaNotificaciones.Visible = false;

            FiltrarTablaUsuarios();
        }

        private void GridUsuarios_DoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string alias = gridUsuarios.Rows[e.RowIndex].Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(alias)) return;

            var usuarioFiltrado = todosUsuarios.Where(u => u.Alias == alias).ToList();
            var movimientosFiltrados = historialGlobal.Where(m => m.Alias == alias).ToList();
            MostrarDesglose(usuarioFiltrado, movimientosFiltrados);
        }

        // ══════════════════════════════════════════
        //  IMPRIMIR
        // ══════════════════════════════════════════
        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            CargarTodosLosDatos();
            _lineasReporte = PrepararDatosImpresion();
            _lineaImpresion = 0;

            var doc = new PrintDocument();
            doc.DefaultPageSettings.Landscape = false;
            doc.PrintPage += ImprimirPaginaReporte;     

            var preview = new PrintPreviewDialog
            {
                Document = doc,
                Width = 980,
                Height = 780,
                StartPosition = FormStartPosition.CenterScreen
            };
            preview.ShowDialog();
        }

        private void ImprimirPaginaReporte(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            float y = 35f, mx = 45f, maxY = e.PageBounds.Height - 45f;

            var fTitulo = new Font("Courier New", 13f, FontStyle.Bold);
            var fSeccion = new Font("Courier New", 10f, FontStyle.Bold);
            var fNormal = new Font("Courier New", 8.5f);
            var fSaldo = new Font("Courier New", 11f, FontStyle.Bold);

            var azul = new SolidBrush(Color.FromArgb(0, 60, 160));
            var verde = new SolidBrush(Color.FromArgb(0, 120, 60));
            var marron = new SolidBrush(Color.FromArgb(140, 50, 0));

            while (_lineaImpresion < _lineasReporte.Count)
            {
                var linea = _lineasReporte[_lineaImpresion];
                float alto = 13f;

                switch (linea.Tipo)
                {
                    case TipoLinea.Encabezado:
                        alto = 40f;
                        if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }
                        g.DrawString("MERCADO PAGO — REPORTE GLOBAL DE ADMINISTRADOR",
                            fTitulo, azul, mx, y);
                        g.DrawString($"Generado: {DateTime.Now:dd/MM/yyyy  HH:mm:ss}",
                            fNormal, Brushes.Gray, mx, y + 22);
                        break;

                    case TipoLinea.Seccion:
                        alto = 18f;
                        if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }
                        g.FillRectangle(new SolidBrush(Color.FromArgb(220, 235, 255)),
                            mx - 5, y - 1, 680f, alto + 2);
                        g.DrawString(linea.Etiqueta, fSeccion, azul, mx, y);
                        break;

                    case TipoLinea.Fila:
                        alto = 13f;
                        if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }
                        string fila = linea.Etiqueta.PadRight(42) + linea.Valor;
                        g.DrawString(fila, fNormal, Brushes.Black, mx, y);
                        break;

                    case TipoLinea.Espaciado:
                        alto = 8f;
                        if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }
                        g.DrawLine(new Pen(Color.FromArgb(180, 200, 230), 0.5f),
                            mx, y + 3, mx + 680, y + 3);
                        break;

                    case TipoLinea.SaldoFinal:
                        alto = 20f;
                        if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }
                        g.DrawString($"► SALDO TOTAL DEL SISTEMA: {linea.Valor}",
                            fSaldo, marron, mx, y);
                        break;

                    case TipoLinea.Pie:
                        alto = 20f;
                        if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }
                        g.DrawLine(new Pen(Color.FromArgb(0, 80, 180), 0.5f),
                            mx, y, mx + 680, y);
                        g.DrawString("— Fin del reporte —", fNormal, Brushes.Gray,
                            mx + 280, y + 4);
                        break;
                }

                y += alto + 2f;
                _lineaImpresion++;
            }
            e.HasMorePages = false;

        Fin:
            fTitulo.Dispose(); fSeccion.Dispose(); fNormal.Dispose(); fSaldo.Dispose();
            azul.Dispose(); verde.Dispose(); marron.Dispose();
        }

        private List<LineaReporte> PrepararDatosImpresion()
        {
            var lineas = new List<LineaReporte>();

            // ── Usamos los datos globales ya cargados ──
            var movs = historialGlobal;   // List<MovimientoGlobal>
            var usuarios = todosUsuarios; // List<UsuarioData>

            // ══════════════════════════════════════════
            // ENCABEZADO
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Encabezado });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 1 — INFORME GENERAL
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "1. INFORME GENERAL" });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total de usuarios registrados:",
                Valor = $"{usuarios.Count}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total de movimientos:",
                Valor = $"{movs.Count}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Saldo total del sistema:",
                Valor = $"${usuarios.Sum(u => u.Saldo):0.00}"
            });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 2 — INGRESO DE DINERO
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "2. INGRESO DE DINERO" });

            void AgFila(string etiqueta, int count, decimal suma)
            {
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"No. {etiqueta}:",
                    Valor = $"{count}"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"Ingreso $ {etiqueta}:",
                    Valor = $"{suma:0.00}"
                });
            }

            var deposOXXO = movs.Where(m => m.Tipo == "Depósito" && m.Metodo == "Deposito por OXXO").ToList();
            var deposSiete = movs.Where(m => m.Tipo == "Depósito" && m.Metodo == "Deposito por 7Eleven").ToList();
            AgFila("ingresos en OXXO", deposOXXO.Count, deposOXXO.Sum(m => m.Monto));
            AgFila("ingresos en 7Eleven", deposSiete.Count, deposSiete.Sum(m => m.Monto));

            foreach (var banco in new[] { "BBVA", "Banamex", "Santander", "Banorte", "HSBC" })
            {
                var dep = movs.Where(m => m.Tipo == "Depósito" && m.Metodo == $"Deposito {banco}").ToList();
                AgFila($"depósitos {banco}", dep.Count, dep.Sum(m => m.Monto));
            }

            foreach (var banco in new[] { "BBVA", "Banamex", "Santander", "Banorte", "HSBC" })
            {
                var tr = movs.Where(m => m.Tipo == "Depósito" && m.Metodo == $"Transferencia {banco}").ToList();
                AgFila($"transferencias recibidas {banco}", tr.Count, tr.Sum(m => m.Monto));
            }

            var deposExtran = movs.Where(m => m.Tipo == "Depósito" && m.Metodo == "Dinero del extranjero").ToList();
            var deposEuros = movs.Where(m => m.Tipo == "Depósito" && m.Metodo == "Ingreso en Euros").ToList();
            AgFila("ingresos del extranjero (USD→MXN)", deposExtran.Count, deposExtran.Sum(m => m.Monto));
            AgFila("ingresos en Euros (EUR→MXN)", deposEuros.Count, deposEuros.Sum(m => m.Monto));
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 3 — TRANSFERENCIAS ENVIADAS
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "3. TRANSFERENCIAS ENVIADAS" });
            var transferEgreso = movs.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso").ToList();
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "No. de transferencias enviadas:",
                Valor = $"{transferEgreso.Count}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Monto $ total:",
                Valor = $"{transferEgreso.Sum(m => m.Monto):0.00}"
            });

            int idx = 1;
            foreach (var t in transferEgreso.OrderBy(t => t.Fecha))
            {
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"  Transferencia #{idx++} — Usuario: {t.Alias}",
                    Valor = ""
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = "    Fecha:",
                    Valor = $"{t.Fecha:dd/MM/yyyy HH:mm}"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = "    Cuenta destino:",
                    Valor = t.CuentaDestino ?? "N/A"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = "    Banco:",
                    Valor = t.BancoDestino ?? "N/A"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = "    Monto $:",
                    Valor = $"{t.Monto:0.00}"
                });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 4 — RETIROS
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "4. RETIROS" });
            foreach (var lugar in new[] { "Mercado pago Express", "7Eleven", "Soriana", "Chedrawi", "Aurrera", "Walmart" })
            {
                var ret = movs.Where(m => m.Tipo == "Retiro" && m.Metodo == lugar).ToList();
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"No. retiros en {lugar}:",
                    Valor = $"{ret.Count}"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"$ {lugar}:",
                    Valor = $"{ret.Sum(m => m.Monto):0.00}"
                });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 5 — RECARGAS TELEFÓNICAS
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "5. RECARGAS TELEFÓNICAS" });
            foreach (var comp in new[] { "A&T", "UNERFON", "Telcel", "Movistar", "Bait" })
            {
                var rec = movs.Where(m => m.Tipo == "Recarga" && m.Metodo == comp).ToList();
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"No. recargas {comp}:",
                    Valor = $"{rec.Count}"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"$ {comp}:",
                    Valor = $"{rec.Sum(m => m.Monto):0.00}"
                });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 6 — PAGOS DE SERVICIOS
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "6. PAGOS DE SERVICIOS" });
            foreach (var serv in new[] { "Pagar internet", "Pagar agua", "Pagar luz" })
            {
                var pag = movs.Where(m => m.Tipo == "Pago de servicio" && m.Metodo == serv).ToList();
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"No. pagos {serv}:",
                    Valor = $"{pag.Count}"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"$ {serv}:",
                    Valor = $"{pag.Sum(m => m.Monto):0.00}"
                });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 7 — RECARGAS AUTOPISTAS
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "7. RECARGAS AUTOPISTAS" });
            foreach (var tag in new[] { "Pase", "Televia" })
            {
                var aut = movs.Where(m => m.Tipo == "Recarga autopista" && m.Metodo == tag).ToList();
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"No. recargas {tag}:",
                    Valor = $"{aut.Count}"
                });
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"$ {tag}:",
                    Valor = $"{aut.Sum(m => m.Monto):0.00}"
                });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // ══════════════════════════════════════════
            // SECCIÓN 8 — TOTALES GLOBALES
            // ══════════════════════════════════════════
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "8. TOTALES GLOBALES DEL SISTEMA" });

            decimal totalComisiones = movs.Sum(m => m.Comision);
            decimal totalDepositos = movs.Where(m => m.Tipo == "Depósito").Sum(m => m.Monto);
            decimal totalTransfRec = movs.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Ingreso").Sum(m => m.Monto);
            decimal totalTransfEnv = movs.Where(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso").Sum(m => m.Monto);
            decimal totalRetiros = movs.Where(m => m.Tipo == "Retiro").Sum(m => m.Monto);
            decimal totalRecargas = movs.Where(m => m.Tipo == "Recarga").Sum(m => m.Monto);
            decimal totalServicios = movs.Where(m => m.Tipo == "Pago de servicio").Sum(m => m.Monto);
            decimal totalAutopistas = movs.Where(m => m.Tipo == "Recarga autopista").Sum(m => m.Monto);
            decimal saldoSistema = usuarios.Sum(u => u.Saldo);

            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total comisiones cobradas:",
                Valor = $"${totalComisiones:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total ingresos (depósitos):",
                Valor = $"${totalDepositos:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total transf. recibidas:",
                Valor = $"${totalTransfRec:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total transf. enviadas:",
                Valor = $"${totalTransfEnv:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total retiros:",
                Valor = $"${totalRetiros:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total recargas telefónicas:",
                Valor = $"${totalRecargas:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total pagos de servicios:",
                Valor = $"${totalServicios:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Total recargas autopistas:",
                Valor = $"${totalAutopistas:0.00}"
            });
            lineas.Add(new LineaReporte
            {
                Tipo = TipoLinea.Fila,
                Etiqueta = "Saldo total en sistema:",
                Valor = $"${saldoSistema:0.00}"
            });

            // SaldoFinal muestra el saldo total del sistema
            lineas.Add(new LineaReporte { Tipo = TipoLinea.SaldoFinal, Valor = $"${saldoSistema:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Pie });

            return lineas;
        }

        private void ImprimirPagina(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            float y = 35f, mx = 45f, maxY = e.PageBounds.Height - 45f;

            var fTitulo = new Font("Courier New", 13f, FontStyle.Bold);
            var fUsuario = new Font("Courier New", 10f, FontStyle.Bold);
            var fSec = new Font("Courier New", 9f, FontStyle.Bold);
            var fNormal = new Font("Courier New", 8.5f, FontStyle.Regular);
            var fSaldo = new Font("Courier New", 10f, FontStyle.Bold);
            var fStat = new Font("Courier New", 9f, FontStyle.Bold);

            var azulOscuro = new SolidBrush(Color.FromArgb(0, 60, 160));
            var azul = new SolidBrush(Color.FromArgb(0, 102, 204));
            var verde = new SolidBrush(Color.FromArgb(0, 120, 60));
            var gris = new SolidBrush(Color.FromArgb(80, 80, 80));
            var negro = Brushes.Black;
            var marronSaldo = new SolidBrush(Color.FromArgb(140, 50, 0));

            while (_lineaImpresion < _lineasImpresion.Count)
            {
                string raw = _lineasImpresion[_lineaImpresion];
                string tag = "", texto = raw;

                if (raw.StartsWith("#") && raw.IndexOf('#', 1) >= 0)
                {
                    int end = raw.IndexOf('#', 1);
                    tag = raw.Substring(1, end - 1);
                    texto = raw.Substring(end + 1);
                }

                float alto = tag == "TITULO" ? 22f : tag == "USUARIO" ? 18f
                           : tag == "SEC" ? 15f : tag == "SEP" ? 10f
                           : tag == "SEP2" ? 8f : 13f;

                if (y + alto > maxY) { e.HasMorePages = true; goto Fin; }

                switch (tag)
                {
                    case "TITULO": g.DrawString(texto, fTitulo, azulOscuro, mx, y); break;
                    case "STAT": g.DrawString(texto, fStat, azul, mx, y); break;
                    case "USUARIO":
                        g.FillRectangle(new SolidBrush(Color.FromArgb(220, 235, 255)), mx - 5, y - 1, 680f, alto + 2);
                        g.DrawString(texto, fUsuario, azulOscuro, mx, y);
                        break;
                    case "DATO": g.DrawString(texto, fNormal, gris, mx, y); break;
                    case "SEC": g.DrawString(texto, fSec, verde, mx, y); break;
                    case "SEC2": g.DrawString(texto, fSec, azul, mx, y); break;
                    case "FILA": g.DrawString(texto, fNormal, negro, mx, y); break;
                    case "FILA2": g.DrawString(texto, fNormal, gris, mx, y); break;
                    case "SALDO": g.DrawString(texto, fSaldo, marronSaldo, mx, y); break;
                    case "SEP":
                        g.DrawLine(new Pen(Color.FromArgb(0, 80, 180), 0.5f), mx, y + 4, mx + 680, y + 4);
                        break;
                    case "SEP2":
                        g.DrawLine(new Pen(Color.FromArgb(180, 200, 230), 0.5f), mx, y + 3, mx + 680, y + 3);
                        break;
                    default:
                        if (!string.IsNullOrWhiteSpace(texto))
                            g.DrawString(texto, fNormal, negro, mx, y);
                        break;
                }

                y += alto;
                _lineaImpresion++;
            }
            e.HasMorePages = false;

        Fin:
            fTitulo.Dispose(); fUsuario.Dispose(); fSec.Dispose();
            fNormal.Dispose(); fSaldo.Dispose(); fStat.Dispose();
            azulOscuro.Dispose(); azul.Dispose(); verde.Dispose();
            gris.Dispose(); marronSaldo.Dispose();
        }

        // ══════════════════════════════════════════
        //  EXPORTAR CSV
        // ══════════════════════════════════════════
        private void BtnExportar_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Exportar historial global",
                Filter = "CSV (*.csv)|*.csv",
                FileName = $"reporte_admin_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Fecha,Alias,Tarjeta,Nombre,Tipo,Metodo,Direccion,Monto,Comision,SaldoFinal,CuentaDestino,BancoDestino");
                foreach (var m in historialGlobal.OrderBy(m => m.Fecha))
                    sb.AppendLine(string.Join(",",
                        m.Fecha.ToString("dd/MM/yyyy HH:mm"), m.Alias, m.Tarjeta,
                        m.NombreCompleto, m.Tipo, m.Metodo, m.Direccion,
                        m.Monto.ToString("0.00"), m.Comision.ToString("0.00"),
                        m.SaldoFinal.ToString("0.00"),
                        m.CuentaDestino ?? "", m.BancoDestino ?? ""));

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show($"Exportado:\n{dlg.FileName}", "Exportar CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════
        //  ELIMINAR USUARIO
        // ══════════════════════════════════════════
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!vistaUsuarios.Visible || gridUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Ve a 'Usuarios', selecciona uno y luego presiona Eliminar.",
                    "Eliminar usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string alias = gridUsuarios.SelectedRows[0].Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(alias)) return;

            if (alias == "administrador")
            {
                MessageBox.Show("No puedes eliminar al administrador.", "Eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"¿Eliminar al usuario '{alias}' y todos sus datos?\n\nEsta acción no se puede deshacer.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            string rutaUsuario = Path.Combine(carpetaDatos, $"datos_{alias}.json");
            if (File.Exists(rutaUsuario)) File.Delete(rutaUsuario);

            historialGlobal.RemoveAll(m => m.Alias == alias);
            File.WriteAllText(Path.Combine(carpetaDatos, "historial_global.json"),
                JsonSerializer.Serialize(historialGlobal, new JsonSerializerOptions { WriteIndented = true }));

            CargarTodosLosDatos();
            MostrarUsuarios();
            MessageBox.Show($"Usuario '{alias}' eliminado correctamente.", "Listo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}