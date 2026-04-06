using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace MercadoLibre
{
    public partial class Tarjetacs : Form
    {
        private string alias;
        private string numeroTarjetaGenerada;
        private string numeroCuenta;
        private string nombreCompleto;
        private decimal saldo = 0;
        private List<Movimiento> Movimientos = new List<Movimiento>();
        private string rutaArchivo;
        public static event Action MovimientoRealizado;

        private List<LineaReporte> _paginaData;
        private int _lineaActual = 0;

        public Tarjetacs(string aliasRecibido, string tarjetaRecibida, string cuentaRecibida, string nombreRecibido)
        {
            InitializeComponent();
            if (DesignMode) return;

            alias = aliasRecibido;
            numeroTarjetaGenerada = tarjetaRecibida;
            numeroCuenta = cuentaRecibida;
            nombreCompleto = nombreRecibido;

            string carpetaDatos = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MercadoLibre", "Usuarios");
            Directory.CreateDirectory(carpetaDatos);
            rutaArchivo = Path.Combine(carpetaDatos, $"datos_{alias}.json");

            CargarDatos();

            comboBox1.Items.AddRange(new object[] {
                "Deposito por OXXO",
                "Deposito por 7Eleven",
                "Deposito BBVA",
                "Deposito Banamex",
                "Deposito Santander",
                "Deposito Banorte",
                "Deposito HSBC",
                "Transferencia BBVA",
                "Transferencia Banamex",
                "Transferencia Santander",
                "Transferencia Banorte",
                "Transferencia HSBC",
                "Dinero del extranjero",
                "Ingreso en Euros"
            });

            comboBox2.Items.AddRange(new object[] {
                "Mercado pago Express",
                "7Eleven",
                "Soriana",
                "Chedrawi",
                "Aurrera",
                "Walmart"
            });

            comboBox3.Items.AddRange(new object[] {
                "BBVA", "Banamex", "Santander", "Banorte", "HSBC", ""
            });

            comboBox4.Items.AddRange(new object[] {
                "A&T", "UNERFON", "Telcel", "Movistar", "Bait"
            });

            comboBox5.Items.AddRange(new object[] {
                "Pagar internet", "Pagar agua", "Pagar luz"
            });

            comboBox6.Items.AddRange(new object[] {
                "Pase", "Televia"
            });

            textBox7.Text = saldo.ToString("0.00");

            this.FormClosed += Tarjetacs_FormClosed;
            this.FormClosing += Tarjetacs_FormClosing;
        }

        // ══════════════════════════════════════════
        //  CARGA / GUARDADO DE DATOS
        // ══════════════════════════════════════════

        public void CargarDatos()
        {
            try
            {
                if (File.Exists(rutaArchivo))
                {
                    string json = File.ReadAllText(rutaArchivo);
                    var data = JsonSerializer.Deserialize<UsuarioData>(json);
                    saldo = data?.Saldo ?? 0;
                    Movimientos = data?.Movimientos ?? new List<Movimiento>();
                }
                else
                {
                    saldo = 0;
                    Movimientos = new List<Movimiento>();
                }
            }
            catch
            {
                saldo = 0;
                Movimientos = new List<Movimiento>();
            }
        }

        private void GuardarDatos()
        {
            var data = new UsuarioData
            {
                Alias = alias,
                Tarjeta = numeroTarjetaGenerada,
                Saldo = saldo,
                Movimientos = Movimientos
            };

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaArchivo, json);

            if (Movimientos.Count > 0)
                GuardarEnHistorialGlobal(Movimientos[Movimientos.Count - 1]);
        }

        private void GuardarEnHistorialGlobal(Movimiento movimiento)
        {
            try
            {
                string carpetaDatos = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "MercadoLibre", "Usuarios");

                string rutaHistorial = Path.Combine(carpetaDatos, "historial_global.json");
                List<MovimientoGlobal> historial = new List<MovimientoGlobal>();

                if (File.Exists(rutaHistorial))
                {
                    string jsonExistente = File.ReadAllText(rutaHistorial);
                    historial = JsonSerializer.Deserialize<List<MovimientoGlobal>>(jsonExistente)
                                ?? new List<MovimientoGlobal>();
                }

                historial.Add(new MovimientoGlobal
                {
                    Alias = alias,
                    Tarjeta = numeroTarjetaGenerada,
                    NombreCompleto = nombreCompleto,
                    Tipo = movimiento.Tipo,
                    Metodo = movimiento.Metodo,
                    Direccion = movimiento.Direccion,
                    Monto = movimiento.Monto,
                    Comision = movimiento.Comision,
                    SaldoFinal = movimiento.SaldoFinal,
                    Fecha = movimiento.Fecha,
                    CuentaDestino = movimiento.CuentaDestino,
                    BancoDestino = movimiento.BancoDestino
                });

                string jsonNuevo = JsonSerializer.Serialize(historial,
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(rutaHistorial, jsonNuevo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error historial global: {ex.Message}");
            }
        }

        // ══════════════════════════════════════════
        //  EVENTOS DEL FORMULARIO
        // ══════════════════════════════════════════

        private void Tarjetacs_FormClosing(object sender, FormClosingEventArgs e) { }
        private void Tarjetacs_FormClosed(object sender, FormClosedEventArgs e) { }

        private void Tarjetacs_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            textBox5.Text = alias;
            textBox6.Text = numeroTarjetaGenerada;
            textBox3.Text = nombreCompleto;
            textBox8.Text = numeroCuenta;
            textBox5.ReadOnly = true;
            textBox6.ReadOnly = true;
            textBox7.ReadOnly = true;
        }

        // ══════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════

        private void LimpiarCombos()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;
            comboBox6.SelectedIndex = -1;
        }

        private void ActualizarSaldo()
        {
            textBox7.Text = saldo.ToString("0.00");
        }

        private decimal SumarMontos(List<Movimiento> lista)
        {
            decimal total = 0;
            foreach (var m in lista) total += m.Monto;
            return total;
        }

        private bool ValidarMonto(string texto, out decimal monto, decimal minimoPositivo = 0.01m)
        {
            if (!decimal.TryParse(texto, out monto) || monto < minimoPositivo)
            {
                MessageBox.Show($"Cantidad inválida. Ingresa un número mayor a {minimoPositivo:0.00}.",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidarSaldo(decimal montoTotal, string descripcion = "")
        {
            if (montoTotal > saldo)
            {
                string detalle = string.IsNullOrEmpty(descripcion) ? "" : $" ({descripcion})";
                MessageBox.Show(
                    $"Saldo insuficiente.\n\n" +
                    $"Monto requerido{detalle}: ${montoTotal:0.00}\n" +
                    $"Saldo disponible:        ${saldo:0.00}\n" +
                    $"Diferencia:              ${montoTotal - saldo:0.00}",
                    "Saldo insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidarCombo(ComboBox combo, string descripcion)
        {
            if (combo.SelectedItem == null)
            {
                MessageBox.Show($"Debes seleccionar {descripcion} antes de continuar.",
                    "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void MostrarExito(string titulo, string detalle)
        {
            MessageBox.Show(detalle, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ══════════════════════════════════════════
        //  MODELOS
        // ══════════════════════════════════════════

        [Serializable]
        public class UsuarioData
        {
            public string Alias { get; set; }
            public string Tarjeta { get; set; }
            public decimal Saldo { get; set; }
            public List<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
        }

        [Serializable]
        public class Movimiento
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

            public override string ToString()
            {
                return $"[{Fecha:dd/MM/yyyy HH:mm}] {Tipo} - Método: {Metodo} - Monto: ${Monto:0.00} - Comisión: ${Comision:0.00} - Saldo: ${SaldoFinal:0.00}";
            }
        }

        [Serializable]
        public class MovimientoGlobal
        {
            public string Alias { get; set; }
            public string Tarjeta { get; set; }
            public string NombreCompleto { get; set; }
            public string Tipo { get; set; }
            public string Metodo { get; set; }
            public string Direccion { get; set; }
            public decimal Monto { get; set; }
            public decimal Comision { get; set; }
            public decimal SaldoFinal { get; set; }
            public DateTime Fecha { get; set; }
            public string CuentaDestino { get; set; }
            public string BancoDestino { get; set; }
            public int Unidades { get; set; } = 1;
            public decimal CostoUnitario { get; set; } = 0;

            public override string ToString()
            {
                return $"[{Fecha:dd/MM/yyyy HH:mm}] {Tipo} ({Unidades} und x ${CostoUnitario:0.00}) - Total: ${Monto:0.00}";
            }
        }

        // ══════════════════════════════════════════
        //  BOTONES DE OPERACIÓN
        // ══════════════════════════════════════════

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox1.Text, out decimal monto)) return;
            if (!ValidarCombo(comboBox1, "el método de depósito")) return;

            string metodo = comboBox1.SelectedItem.ToString();
            decimal montoFinal = monto;
            string nota = "";

            if (metodo == "Dinero del extranjero")
            {
                montoFinal = monto * 18.0m;
                nota = $"\n(${monto:0.00} USD × 18.00 = ${montoFinal:0.00} MXN)";
            }
            else if (metodo == "Ingreso en Euros")
            {
                montoFinal = monto * 20.0m;
                nota = $"\n(${monto:0.00} EUR × 20.00 = ${montoFinal:0.00} MXN)";
            }

            saldo += montoFinal;
            ActualizarSaldo();

            Movimientos.Add(new Movimiento
            {
                Tipo = "Depósito",
                Metodo = metodo,
                Direccion = "Ingreso",
                Monto = montoFinal,
                Comision = 0,
                SaldoFinal = saldo,
                Fecha = DateTime.Now
            });

            GuardarDatos();
            textBox1.Clear();
            LimpiarCombos();

            MostrarExito("Depósito realizado ✓",
                $"Método:           {metodo}\n" +
                $"Monto acreditado: ${montoFinal:0.00}{nota}\n" +
                $"Nuevo saldo:      ${saldo:0.00}");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox2.Text, out decimal monto)) return;
            if (!ValidarCombo(comboBox2, "el establecimiento de retiro")) return;

            string opcion = comboBox2.SelectedItem.ToString();
            decimal limite = 0, comision = 0;

            switch (opcion)
            {
                case "Mercado pago Express": limite = 2000; break;
                case "7Eleven": limite = 3000; break;
                case "Soriana": limite = 2000; break;
                case "Chedrawi": limite = 9000; comision = 20; break;
                case "Aurrera": limite = 3000; comision = 15; break;
                case "Walmart": limite = 3000; comision = 15; break;
            }

            if (monto > limite)
            {
                MessageBox.Show(
                    $"El monto excede el límite de retiro para {opcion}.\n\n" +
                    $"Monto solicitado: ${monto:0.00}\n" +
                    $"Límite permitido: ${limite:0.00}",
                    "Límite de retiro excedido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = monto + comision;
            string desglose = comision > 0
                ? $"monto ${monto:0.00} + comisión ${comision:0.00}"
                : $"monto ${monto:0.00} sin comisión";

            if (!ValidarSaldo(total, desglose)) return;

            saldo -= total;
            ActualizarSaldo();

            Movimientos.Add(new Movimiento
            {
                Tipo = "Retiro",
                Metodo = opcion,
                Direccion = "Egreso",
                Monto = monto,
                Comision = comision,
                SaldoFinal = saldo,
                Fecha = DateTime.Now,
                CuentaDestino = textBox9.Text.Trim(),
                BancoDestino = comboBox3.SelectedItem?.ToString() ?? ""
            });

            GuardarDatos();
            textBox2.Clear();
            LimpiarCombos();

            MostrarExito("Retiro realizado ✓",
                $"Establecimiento:  {opcion}\n" +
                $"Monto retirado:   ${monto:0.00}\n" +
                (comision > 0 ? $"Comisión:         ${comision:0.00}\n" : "") +
                $"Total descontado: ${total:0.00}\n" +
                $"Saldo restante:   ${saldo:0.00}");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox4.Text, out decimal monto)) return;
            if (!ValidarSaldo(monto, $"transferencia de ${monto:0.00}")) return;

            saldo -= monto;
            ActualizarSaldo();

            Movimientos.Add(new Movimiento
            {
                Tipo = "Transferencia",
                Metodo = "Banco",
                Direccion = "Egreso",
                Monto = monto,
                Comision = 0,
                SaldoFinal = saldo,
                Fecha = DateTime.Now
            });

            GuardarDatos();
            textBox4.Clear();

            MostrarExito("Transferencia enviada ✓",
                $"Monto transferido: ${monto:0.00}\n" +
                $"Saldo restante:    ${saldo:0.00}");
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ESTADO DE CUENTA ===");
            sb.AppendLine($"Alias: {alias}");
            sb.AppendLine($"Tarjeta: {numeroTarjetaGenerada}");
            sb.AppendLine($"Saldo actual: ${saldo:0.00}");
            sb.AppendLine("\nMOVIMIENTOS:");

            if (Movimientos.Count == 0)
                sb.AppendLine("Sin movimientos.");
            else
                foreach (var mov in Movimientos)
                    sb.AppendLine(mov.ToString());

            MessageBox.Show(sb.ToString(), "Estado de Cuenta");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            _paginaData = PrepararDatosImpresion();
            _lineaActual = 0;

            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.Width = 900;
            preview.Height = 700;
            preview.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox10.Text, out decimal monto)) return;
            if (!ValidarCombo(comboBox4, "la compañía telefónica")) return;
            if (!ValidarSaldo(monto, $"recarga ${monto:0.00}")) return;

            string compania = comboBox4.SelectedItem.ToString();
            saldo -= monto;
            ActualizarSaldo();

            Movimientos.Add(new Movimiento
            {
                Tipo = "Recarga",
                Metodo = compania,
                Direccion = "Egreso",
                Monto = monto,
                Comision = 0,
                SaldoFinal = saldo,
                Fecha = DateTime.Now
            });

            GuardarDatos();
            textBox10.Clear();
            comboBox4.SelectedIndex = -1;

            MostrarExito("Recarga realizada ✓",
                $"Compañía:        {compania}\n" +
                $"Monto recargado: ${monto:0.00}\n" +
                $"Saldo restante:  ${saldo:0.00}");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox11.Text, out decimal monto)) return;
            if (!ValidarCombo(comboBox5, "el servicio a pagar")) return;
            if (!ValidarSaldo(monto, $"pago de servicio ${monto:0.00}")) return;

            string servicio = comboBox5.SelectedItem.ToString();
            saldo -= monto;
            ActualizarSaldo();

            Movimientos.Add(new Movimiento
            {
                Tipo = "Pago de servicio",
                Metodo = servicio,
                Direccion = "Egreso",
                Monto = monto,
                Comision = 0,
                SaldoFinal = saldo,
                Fecha = DateTime.Now
            });

            GuardarDatos();
            textBox11.Clear();
            comboBox5.SelectedIndex = -1;

            MostrarExito("Pago de servicio realizado ✓",
                $"Servicio:       {servicio}\n" +
                $"Monto pagado:   ${monto:0.00}\n" +
                $"Saldo restante: ${saldo:0.00}");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox12.Text, out decimal monto)) return;
            if (!ValidarCombo(comboBox6, "la tag de autopista")) return;
            if (!ValidarSaldo(monto, $"recarga de tag ${monto:0.00}")) return;

            string tag = comboBox6.SelectedItem.ToString();
            saldo -= monto;
            ActualizarSaldo();

            Movimientos.Add(new Movimiento
            {
                Tipo = "Recarga autopista",
                Metodo = tag,
                Direccion = "Egreso",
                Monto = monto,
                Comision = 0,
                SaldoFinal = saldo,
                Fecha = DateTime.Now
            });

            GuardarDatos();
            textBox12.Clear();
            comboBox6.SelectedIndex = -1;

            MostrarExito("Recarga de autopista realizada ✓",
                $"Tag:             {tag}\n" +
                $"Monto recargado: ${monto:0.00}\n" +
                $"Saldo restante:  ${saldo:0.00}");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!ValidarMonto(textBox4.Text, out decimal precioProducto))
            {
                MessageBox.Show("Por favor, ingresa o selecciona un monto válido para la compra.");
                return;
            }

            if (!ValidarSaldo(precioProducto, "Compra de Mercado Libre")) return;

            DialogResult confirmacion = MessageBox.Show(
                $"¿Confirmas la compra por ${precioProducto:0.00}?",
                "Confirmar Pago", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                saldo -= precioProducto;
                ActualizarSaldo();

                Movimientos.Add(new Movimiento
                {
                    Tipo = "Compra Mercado Libre",
                    Metodo = "Saldo Mercado Pago",
                    Direccion = "Egreso",
                    Monto = precioProducto,
                    Comision = 0,
                    SaldoFinal = saldo,
                    Fecha = DateTime.Now
                });

                GuardarDatos();

                MostrarExito("Compra Exitosa ✓",
                    $"Has pagado ${precioProducto:0.00} a Mercado Libre.\n" +
                    $"Saldo restante: ${saldo:0.00}");
            }
        }

        // ══════════════════════════════════════════
        //  IMPRESIÓN MULTIPÁGINA
        // ══════════════════════════════════════════

        private enum TipoLinea { Encabezado, Seccion, Fila, Espaciado, SaldoFinal, Pie }

        private class LineaReporte
        {
            public TipoLinea Tipo { get; set; }
            public string Etiqueta { get; set; } = "";
            public string Valor { get; set; } = "";
        }

        private List<LineaReporte> PrepararDatosImpresion()
        {
            var lineas = new List<LineaReporte>();

            // ENCABEZADO
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Encabezado });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 1 — INFORMACIÓN DE CUENTA
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "1. INFORMACIÓN DE CUENTA" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Alias:", Valor = alias });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Nombre:", Valor = nombreCompleto });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "No. Tarjeta:", Valor = numeroTarjetaGenerada });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "No. Cuenta:", Valor = numeroCuenta });

            int totalCuentas = 0;
            try
            {
                if (File.Exists("Usuarios.txt"))
                {
                    string contenido = File.ReadAllText("Usuarios.txt");
                    totalCuentas = contenido.Split(
                        new string[] { "----------------" },
                        StringSplitOptions.RemoveEmptyEntries).Length;
                }
            }
            catch { }

            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "No. total de cuentas:", Valor = $"{totalCuentas}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SALDO
            lineas.Add(new LineaReporte { Tipo = TipoLinea.SaldoFinal, Valor = $"${saldo:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 2 — INGRESO DE DINERO
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "2. INGRESO DE DINERO" });

            var depositos = Movimientos.FindAll(m => m.Tipo == "Depósito");
            var deposOXXO = depositos.FindAll(m => m.Metodo != null && m.Metodo.Contains("OXXO"));
            var deposSiete = depositos.FindAll(m => m.Metodo != null && m.Metodo.Contains("7Eleven"));
            var deposBBVA = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Deposito BBVA");
            var deposBanamex = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Deposito Banamex");
            var deposSantander = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Deposito Santander");
            var deposBanorte = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Deposito Banorte");
            var deposHSBC = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Deposito HSBC");
            var trBBVA = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Transferencia BBVA");
            var trBanamex = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Transferencia Banamex");
            var trSantander = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Transferencia Santander");
            var trBanorte = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Transferencia Banorte");
            var trHSBC = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Transferencia HSBC");
            var deposExtran = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Dinero del extranjero");
            var deposEuros = depositos.FindAll(m => m.Metodo != null && m.Metodo == "Ingreso en Euros");
            var transferIngreso = Movimientos.FindAll(m => m.Tipo == "Transferencia" && m.Direccion == "Ingreso");

            void AgFila(string etiqueta, int count, decimal suma)
            {
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"No. {etiqueta}:", Valor = $"{count}" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"$ {etiqueta}:", Valor = $"${suma:0.00}" });
            }

            AgFila("ingresos OXXO", deposOXXO.Count, SumarMontos(deposOXXO));
            AgFila("ingresos 7Eleven", deposSiete.Count, SumarMontos(deposSiete));
            AgFila("depósitos BBVA", deposBBVA.Count, SumarMontos(deposBBVA));
            AgFila("depósitos Banamex", deposBanamex.Count, SumarMontos(deposBanamex));
            AgFila("depósitos Santander", deposSantander.Count, SumarMontos(deposSantander));
            AgFila("depósitos Banorte", deposBanorte.Count, SumarMontos(deposBanorte));
            AgFila("depósitos HSBC", deposHSBC.Count, SumarMontos(deposHSBC));
            AgFila("transferencias recibidas BBVA", trBBVA.Count, SumarMontos(trBBVA));
            AgFila("transferencias recibidas Banamex", trBanamex.Count, SumarMontos(trBanamex));
            AgFila("transferencias recibidas Santander", trSantander.Count, SumarMontos(trSantander));
            AgFila("transferencias recibidas Banorte", trBanorte.Count, SumarMontos(trBanorte));
            AgFila("transferencias recibidas HSBC", trHSBC.Count, SumarMontos(trHSBC));
            AgFila("ingresos extranjero (USD→MXN)", deposExtran.Count, SumarMontos(deposExtran));
            AgFila("ingresos Euros (EUR→MXN)", deposEuros.Count, SumarMontos(deposEuros));
            AgFila("transferencias bancarias recibidas", transferIngreso.Count, SumarMontos(transferIngreso));
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 3 — TRANSFERENCIAS ENVIADAS
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "3. TRANSFERENCIAS ENVIADAS" });
            var transferEgreso = Movimientos.FindAll(m => m.Tipo == "Transferencia" && m.Direccion == "Egreso");
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "No. transferencias enviadas:", Valor = $"{transferEgreso.Count}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Monto $ total:", Valor = $"${SumarMontos(transferEgreso):0.00}" });

            int idxT = 1;
            foreach (var t in transferEgreso)
            {
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"  Transferencia #{idxT++}", Valor = "" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Fecha:", Valor = $"{t.Fecha:dd/MM/yyyy HH:mm}" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Cuenta destino:", Valor = t.CuentaDestino ?? "N/A" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Banco:", Valor = t.BancoDestino ?? "N/A" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Monto $:", Valor = $"${t.Monto:0.00}" });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 4 — RETIROS
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "4. RETIROS" });
            foreach (var lugar in new[] { "Mercado pago Express", "7Eleven", "Soriana", "Chedrawi", "Aurrera", "Walmart" })
            {
                var ret = Movimientos.FindAll(m => m.Tipo == "Retiro" && m.Metodo == lugar);
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"No. retiros en {lugar}:", Valor = $"{ret.Count}" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"$ {lugar}:", Valor = $"${SumarMontos(ret):0.00}" });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 5 — RECARGAS TELEFÓNICAS
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "5. RECARGAS TELEFÓNICAS" });
            foreach (var comp in new[] { "A&T", "UNERFON", "Telcel", "Movistar", "Bait" })
            {
                var rec = Movimientos.FindAll(m => m.Tipo == "Recarga" && m.Metodo == comp);
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"No. recargas {comp}:", Valor = $"{rec.Count}" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"$ {comp}:", Valor = $"${SumarMontos(rec):0.00}" });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 6 — PAGOS DE SERVICIOS
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "6. PAGOS DE SERVICIOS" });
            foreach (var serv in new[] { "Pagar internet", "Pagar agua", "Pagar luz" })
            {
                var pag = Movimientos.FindAll(m => m.Tipo == "Pago de servicio" && m.Metodo == serv);
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"No. pagos {serv}:", Valor = $"{pag.Count}" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"$ {serv}:", Valor = $"${SumarMontos(pag):0.00}" });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 7 — RECARGAS AUTOPISTAS
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "7. RECARGAS AUTOPISTAS" });
            foreach (var tag in new[] { "Pase", "Televia" })
            {
                var aut = Movimientos.FindAll(m => m.Tipo == "Recarga autopista" && m.Metodo == tag);
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"No. recargas {tag}:", Valor = $"{aut.Count}" });
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"$ {tag}:", Valor = $"${SumarMontos(aut):0.00}" });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 8 — COMPRAS EN MERCADO LIBRE
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "8. COMPRAS EN MERCADO LIBRE" });
            var compras = Movimientos.FindAll(m => m.Tipo == "Compra Mercado Libre");
            if (compras.Count == 0)
            {
                lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Sin compras registradas.", Valor = "" });
            }
            else
            {
                int numC = 1;
                foreach (var c in compras)
                {
                    string nombreProd = c.Metodo != null && c.Metodo.Contains("—")
                        ? c.Metodo.Substring(c.Metodo.IndexOf('—') + 1).Trim()
                        : c.Metodo ?? "Compra";

                    lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = $"  Compra #{numC++}", Valor = "" });
                    lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Fecha:", Valor = $"{c.Fecha:dd/MM/yyyy HH:mm}" });
                    lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Producto:", Valor = nombreProd });
                    lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "    Total pagado:", Valor = $"${c.Monto:0.00}" });
                }
                lineas.Add(new LineaReporte
                {
                    Tipo = TipoLinea.Fila,
                    Etiqueta = $"Total compras ({compras.Count}):",
                    Valor = $"${SumarMontos(compras):0.00}"
                });
            }
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Espaciado });

            // SECCIÓN 9 — TOTALES
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Seccion, Etiqueta = "9. TOTALES" });

            decimal totalComisiones = 0, totalIngresos = 0, totalTransfEnvT = 0,
                    totalTransfRecT = 0, totalRetirosT = 0, totalRecargasT = 0,
                    totalServiciosT = 0, totalAutopistasT = 0, totalComprasT = 0;

            foreach (var m in Movimientos)
            {
                totalComisiones += m.Comision;
                if (m.Tipo == "Depósito") totalIngresos += m.Monto;
                if (m.Tipo == "Transferencia" && m.Direccion == "Egreso") totalTransfEnvT += m.Monto;
                if (m.Tipo == "Transferencia" && m.Direccion == "Ingreso") totalTransfRecT += m.Monto;
                if (m.Tipo == "Retiro") totalRetirosT += m.Monto;
                if (m.Tipo == "Recarga") totalRecargasT += m.Monto;
                if (m.Tipo == "Pago de servicio") totalServiciosT += m.Monto;
                if (m.Tipo == "Recarga autopista") totalAutopistasT += m.Monto;
                if (m.Tipo == "Compra Mercado Libre") totalComprasT += m.Monto;
            }

            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total comisiones cobradas:", Valor = $"${totalComisiones:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total ingresos (depósitos):", Valor = $"${totalIngresos:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total transferencias recibidas:", Valor = $"${totalTransfRecT:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total transferencias enviadas:", Valor = $"${totalTransfEnvT:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total retiros:", Valor = $"${totalRetirosT:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total recargas telefónicas:", Valor = $"${totalRecargasT:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total pagos de servicios:", Valor = $"${totalServiciosT:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total recargas autopistas:", Valor = $"${totalAutopistasT:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Fila, Etiqueta = "Total compras Mercado Libre:", Valor = $"${totalComprasT:0.00}" });

            lineas.Add(new LineaReporte { Tipo = TipoLinea.SaldoFinal, Valor = $"${saldo:0.00}" });
            lineas.Add(new LineaReporte { Tipo = TipoLinea.Pie });

            return lineas;
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float y = 30f;
            float margen = 50f;
            float ancho = e.PageBounds.Width - (margen * 2);
            float maxY = e.PageBounds.Height - 60f;

            Font fTitulo = new Font("Arial", 15, FontStyle.Bold);
            Font fSeccion = new Font("Arial", 10, FontStyle.Bold);
            Font fNormal = new Font("Arial", 9, FontStyle.Regular);
            Font fNegrita = new Font("Arial", 9, FontStyle.Bold);
            Font fPie = new Font("Arial", 8, FontStyle.Italic);

            Brush bNegro = Brushes.Black;
            Brush bGris = new SolidBrush(Color.FromArgb(80, 80, 80));
            Brush bAzul = new SolidBrush(Color.FromArgb(0, 102, 204));
            Brush bFondoAzul = new SolidBrush(Color.FromArgb(0, 102, 204));
            Brush bBlanco = Brushes.White;
            Brush bFondoSec = new SolidBrush(Color.FromArgb(220, 235, 255));
            Pen pGris = new Pen(Color.LightGray, 1);
            Pen pAzul = new Pen(Color.FromArgb(0, 102, 204), 2);

            while (_lineaActual < _paginaData.Count)
            {
                var linea = _paginaData[_lineaActual];

                float alto;
                switch (linea.Tipo)
                {
                    case TipoLinea.Encabezado: alto = 110f; break;
                    case TipoLinea.Seccion: alto = 26f; break;
                    case TipoLinea.SaldoFinal: alto = 34f; break;
                    case TipoLinea.Espaciado: alto = 10f; break;
                    case TipoLinea.Pie: alto = 20f; break;
                    default: alto = 16f; break;
                }

                if (y + alto > maxY) { e.HasMorePages = true; goto Limpiar; }

                switch (linea.Tipo)
                {
                    case TipoLinea.Encabezado:
                        g.FillRectangle(bFondoAzul, margen, y, ancho, 40);
                        g.DrawString("MERCADO PAGO — INFORME GENERAL", fTitulo, bBlanco, margen + 10, y + 8);
                        y += 50;
                        g.DrawString($"Usuario:        {alias}", fNegrita, bNegro, margen, y); y += 16;
                        g.DrawString($"No. de tarjeta: {numeroTarjetaGenerada}", fNegrita, bNegro, margen, y); y += 16;
                        g.DrawString($"No. de cuenta:  {numeroCuenta}", fNegrita, bNegro, margen, y); y += 16;
                        g.DrawString($"Fecha:          {DateTime.Now:dd/MM/yyyy HH:mm}", fNormal, bGris, margen, y); y += 18;
                        g.DrawLine(pAzul, margen, y, margen + ancho, y);
                        break;

                    case TipoLinea.Seccion:
                        g.FillRectangle(bFondoSec, margen, y, ancho, 18);
                        g.DrawString(linea.Etiqueta, fSeccion, bAzul, margen + 4, y + 2);
                        y += 22;
                        break;

                    case TipoLinea.Fila:
                        g.DrawString(linea.Etiqueta, fNormal, bNegro, margen + 8, y + 1);
                        g.DrawString(linea.Valor, fNegrita, bNegro, margen + ancho - 90, y + 1);
                        g.DrawLine(pGris, margen, y + 15, margen + ancho, y + 15);
                        y += 16;
                        break;

                    case TipoLinea.Espaciado:
                        y += 10;
                        break;

                    case TipoLinea.SaldoFinal:
                        g.FillRectangle(bFondoAzul, margen, y, ancho, 24);
                        g.DrawString($"SALDO ACTUAL:   {linea.Valor}", fSeccion, bBlanco, margen + 10, y + 4);
                        y += 34;
                        break;

                    case TipoLinea.Pie:
                        g.DrawLine(pGris, margen, y, margen + ancho, y); y += 6;
                        g.DrawString(
                            $"Documento generado el {DateTime.Now:dd/MM/yyyy} a las {DateTime.Now:HH:mm} hs",
                            fPie, bGris, margen, y);
                        break;
                }

                _lineaActual++;
            }

            e.HasMorePages = false;

        Limpiar:
            fTitulo.Dispose(); fSeccion.Dispose(); fNormal.Dispose();
            fNegrita.Dispose(); fPie.Dispose();
            bGris.Dispose(); bAzul.Dispose(); bFondoAzul.Dispose();
            bFondoSec.Dispose(); pGris.Dispose(); pAzul.Dispose();
        }
    }
}