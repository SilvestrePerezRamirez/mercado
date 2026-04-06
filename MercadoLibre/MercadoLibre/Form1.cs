using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace MercadoLibre
{
    public partial class Form1 : Form
    {

        double totalGeneral = 0;

        int totalProductos = 0;

        int comprasDeposito = 0;
        int comprasDebito = 0;
        int comprasCredito = 0;
        int comprasCreditoMeses = 0;
        int comprasMPContado = 0;
        int comprasMPCredito = 0;

        double totalVentas = 0;
        double totalDepositos = 0;
        double totalDebito = 0;
        double totalCredito = 0;
        double totalCreditoMeses = 0;
        double totalMPContado = 0;
        double totalMPCredito = 0;
        double totalIntereses = 0;

        double totalCargosPesoVolumen = 0;

        int enviosFull = 0;
        int enviosNormal = 0;

        int ultimoEnvio = 0;

        int cancelDerecho = 0;
        int cancelDefecto = 0;
        int cancelDemora = 0;

        double ultimaCompra = 0;
        bool compraRealizada = false;

        double ultimoInteres = 0;
        int ultimoMetodoPago = 0;

        const double TarifaKg = 2.50;   // $ por kg
        const double TarifaCm3 = 0.01;   // $ por volumen

        double ultimaComisionPeso = 0;
        double ultimaComisionVolumen = 0;
        double totalComisionesPeso = 0;
        double totalComisionesVolumen = 0;

        double[] precios =
        {
        12500,350,1200,3800,2000,9500,4300,750,1600,1500,
        180,320,500,1250,2900,870,3400,2200,260,1000,
        1900,1300,2400,2800,1150,400,600,1450,1520,150
        };

        double[] pesosKg =
        {
            2.50, 0.10, 1.20, 5.50, 0.35, 0.18, 0.65, 0.20, 0.45, 0.30,
            0.02, 0.01, 0.22, 0.08, 7.00, 0.40, 25.0, 30.0, 0.10, 3.50,
            3.20, 4.10, 12.0, 5.00, 2.00, 0.30, 0.50, 0.25, 0.28, 0.05
        };

        double[] volumenesM3 =   // largo × ancho × alto en cm → cm³
        {
            30*22*4,   // Laptop HP
            12*8*4,    // Mouse
            45*15*4,   // Teclado
            60*40*12,  // Monitor
            22*20*8,   // Audífonos
            16*8*2,    // Smartphone
            26*18*2,   // Tablet
            10*10*6,   // Cámara web
            18*18*18,  // Bocina JBL
            14*14*2,   // Disco duro
            8*3*1,     // USB
            3*3*0.5,   // microSD
            16*9*3,    // Power Bank
            5*4*1,     // Smartwatch
            50*40*30,  // Impresora
            22*16*7,   // Router
            70*70*130, // Silla gamer
            140*70*75, // Escritorio
            15*10*8,   // Ventilador
            40*30*25,  // Aspiradora
            30*24*30,  // Cafetera
            40*25*35,  // Licuadora
            50*40*35,  // Horno
            38*34*34,  // Freidora
            40*35*22,  // Sartenes
            40*15*10,  // Lámpara
            50*30*20,  // Mochila
            18*14*6,   // Control Xbox
            18*14*6,   // Control PS
            20*2*1     // Cable HDMI
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            listBox1.Items.Add("PRODUCTO                                  PRECIO");
            listBox1.Items.Add("--------------------------------------------------------");
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Laptop HP 14''", 12500));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Mouse inalámbrico Logitech", 350));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Teclado mecánico RGB", 1200));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Monitor Samsung 24''", 3800));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Audífonos Bluetooth Sony", 2000));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Smartphone Samsung Galaxy", 9500));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Tablet Lenovo 10''", 4300));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Cámara web HD Logitech", 750));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Bocina Bluetooth JBL", 1600));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Disco duro externo 1TB", 1500));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Memoria USB 64GB", 180));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Tarjeta microSD 128GB", 320));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Power Bank 20000mAh", 500));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Smartwatch Xiaomi", 1250));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Impresora multifuncional HP", 2900));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Router WiFi TP-Link", 870));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Silla gamer ergonómica", 3400));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Escritorio para computadora", 2200));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Ventilador portátil USB", 260));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Aspiradora portátil", 1000));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Cafetera automática", 1900));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Licuadora Oster", 1300));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Horno eléctrico", 2400));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Freidora de aire", 2800));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Juego de sartenes", 1150));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Lámpara LED de escritorio", 400));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Mochila para laptop", 600));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Control para Xbox", 1450));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Control para PlayStation", 1520));
            listBox1.Items.Add(string.Format("{0,-35} ${1,10:N2}", "Cable HDMI 2 metros", 150));

            comboContado.Items.Add("Deposito");
            comboContado.Items.Add("Tarjeta de debito");
            comboContado.Items.Add("Tarjeta de credito");

            comboMSI.Items.Add("3 MSI");
            comboMSI.Items.Add("6 MSI");
            comboMSI.Items.Add("12 MSI");

            comboMercadoPago.Items.Add("Contado");
            comboMercadoPago.Items.Add("Credito");

            comboMetodoPago.Items.Add("3 meses");
            comboMetodoPago.Items.Add("6 meses");

            comboBox1.Items.Add("Derecho de compra");
            comboBox1.Items.Add("Producto defectuoso o incompleto");
            comboBox1.Items.Add("Producto con demora o tardio");

            ActualizarEstadoSesion();
            listBox1.SelectedIndexChanged += (s, e) => MostrarComisionesProducto();
        }

        // ══════════════════════════════════════════
        //  MODELOS INTERNOS PARA MERCADO PAGO
        // ══════════════════════════════════════════

        private class DatosUsuarioMP
        {
            public string Alias { get; set; }
            public string Tarjeta { get; set; }
            public decimal Saldo { get; set; }
            public List<MovimientoMP> Movimientos { get; set; } = new List<MovimientoMP>();
        }

        private class MovimientoMP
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

        // Replica la estructura de MovimientoGlobal de Tarjetacs para el historial global
        private class MovimientoGlobalML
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
        }

        // ══════════════════════════════════════════
        //  PAGO CON MERCADO PAGO (CORREGIDO)
        // ══════════════════════════════════════════

        private bool ProcesarPagoMercadoPago(double montoA_Pagar, string nombreProducto = "Compra Mercado Libre")
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MercadoLibre", "Usuarios");
            string rutaArchivo = Path.Combine(carpeta, $"datos_{Sesion.Alias}.json");

            if (!File.Exists(rutaArchivo))
            {
                MessageBox.Show(
                    "No se encontró tu billetera digital.\nVe a la sección 'Tarjeta' para configurar tu saldo inicial.",
                    "Billetera no encontrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                // 1. Leer datos completos usando el modelo tipado correcto
                string json = File.ReadAllText(rutaArchivo);
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var datos = JsonSerializer.Deserialize<DatosUsuarioMP>(json, opciones);

                if (datos == null)
                {
                    MessageBox.Show("Error al leer los datos de la billetera.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                decimal monto = (decimal)montoA_Pagar;

                // 2. Validar saldo suficiente
                if (datos.Saldo < monto)
                {
                    MessageBox.Show(
                        $"Saldo insuficiente.\n\n" +
                        $"Saldo disponible:  ${datos.Saldo:0.00}\n" +
                        $"Total requerido:   ${monto:0.00}\n" +
                        $"Diferencia:        ${monto - datos.Saldo:0.00}",
                        "Saldo insuficiente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                // 3. Descontar saldo
                datos.Saldo -= monto;

                // 4. Crear y agregar el movimiento al historial del usuario
                var nuevoMovimiento = new MovimientoMP
                {
                    Tipo = "Compra Mercado Libre",
                    Metodo = $"Saldo Mercado Pago — {nombreProducto}",
                    Direccion = "Egreso",
                    Monto = monto,
                    Comision = 0,
                    SaldoFinal = datos.Saldo,
                    Fecha = DateTime.Now
                };
                datos.Movimientos.Add(nuevoMovimiento);

                // 5. Guardar archivo del usuario con saldo Y movimiento actualizados
                string nuevoJson = JsonSerializer.Serialize(datos,
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(rutaArchivo, nuevoJson);

                // 6. Registrar también en el historial global (para el panel admin)
                GuardarEnHistorialGlobalML(nuevoMovimiento);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar el pago: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void GuardarEnHistorialGlobalML(MovimientoMP mov)
        {
            try
            {
                string carpeta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "MercadoLibre", "Usuarios");
                string rutaHistorial = Path.Combine(carpeta, "historial_global.json");

                // Leemos el historial existente como lista genérica para no perder
                // los movimientos guardados por Tarjetacs (que usan su propio tipo)
                var historial = new List<MovimientoGlobalML>();

                if (File.Exists(rutaHistorial))
                {
                    string jsonExistente = File.ReadAllText(rutaHistorial);
                    historial = JsonSerializer.Deserialize<List<MovimientoGlobalML>>(
                        jsonExistente,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                        ?? new List<MovimientoGlobalML>();
                }

                historial.Add(new MovimientoGlobalML
                {
                    Alias = Sesion.Alias,
                    Tarjeta = Sesion.NumeroTarjeta,
                    NombreCompleto = Sesion.NombreCompleto,
                    Tipo = mov.Tipo,
                    Metodo = mov.Metodo,
                    Direccion = mov.Direccion,
                    Monto = mov.Monto,
                    Comision = mov.Comision,
                    SaldoFinal = mov.SaldoFinal,
                    Fecha = mov.Fecha
                });

                File.WriteAllText(rutaHistorial,
                    JsonSerializer.Serialize(historial,
                        new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                // No interrumpimos el flujo principal si falla el historial global
                System.Diagnostics.Debug.WriteLine($"Error historial global ML: {ex.Message}");
            }
        }

        // ══════════════════════════════════════════
        //  SESIÓN
        // ══════════════════════════════════════════

        public static class Sesion
        {
            public static bool IniciadaSesion { get; set; } = false;
            public static string Alias { get; set; } = "";
            public static string NombreCompleto { get; set; } = "";
            public static string NumeroTarjeta { get; set; } = "";
            public static string NumeroCuenta { get; set; } = "";

            public static void CerrarSesion()
            {
                IniciadaSesion = false;
                Alias = "";
                NombreCompleto = "";
                NumeroTarjeta = "";
                NumeroCuenta = "";
            }
        }

        private void ActualizarEstadoSesion()
        {
            if (Sesion.IniciadaSesion)
            {
                labelSesion.Text = "👤 " + Sesion.NombreCompleto + " (" + Sesion.Alias + ")";
                labelSesion.ForeColor = Color.Green;
                button1.Enabled = true;
                button2.Enabled = true;
            }
            else
            {
                labelSesion.Text = "⚠ No has iniciado sesión";
                labelSesion.ForeColor = Color.Red;
                button1.Enabled = false;
                button2.Enabled = false;
            }
        }

        // ══════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════

        void MostrarComisionesProducto()
        {
            int index = listBox1.SelectedIndex;
            if (index <= 1) return;
            int i = index - 2;

            double comPeso = pesosKg[i] * TarifaKg;
            double comVolumen = volumenesM3[i] * TarifaCm3;

            textBox2.Text = comPeso.ToString("0.00");
            textBox3.Text = comVolumen.ToString("0.00");

            ultimaComisionPeso = comPeso;
            ultimaComisionVolumen = comVolumen;
        }

        // ══════════════════════════════════════════
        //  BOTONES
        // ══════════════════════════════════════════

        private void button2_Click(object sender, EventArgs e)
        {

            if (!Sesion.IniciadaSesion)
            {
                MessageBox.Show("Debes iniciar sesión para agregar productos.",
                                "Sesión requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listBox1.SelectedItem == null || listBox1.SelectedIndex <= 1)
            {
                MessageBox.Show("Seleccione un producto válido");
                return;
            }

            int cantidad;
            if (!int.TryParse(textBox1.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida mayor a 0");
                return;
            }

            int iProd = listBox1.SelectedIndex - 2;
            double precio = precios[iProd];
            double comPeso = pesosKg[iProd] * TarifaKg;
            double comVolumen = volumenesM3[iProd] * TarifaCm3;
            double total = precio * cantidad;

            // Acumular comisiones según cantidad
            totalComisionesPeso += comPeso * cantidad;
            totalComisionesVolumen += comVolumen * cantidad;
            totalGeneral += total;
            totalProductos += cantidad;

            string metodoSeleccionado = "";
            if (comboContado.SelectedIndex != -1) metodoSeleccionado = comboContado.Text;
            else if (comboMSI.SelectedIndex != -1) metodoSeleccionado = comboMSI.Text;
            else if (comboMercadoPago.SelectedIndex != -1) metodoSeleccionado = comboMercadoPago.Text;

            // Guardamos comisiones en el string del item para recuperarlas después
            string producto =
                listBox1.SelectedItem.ToString() +
                " | Cantidad: " + cantidad +
                " | Metodo: " + metodoSeleccionado +
                " | Index: " + iProd +
                " | ComPeso: " + comPeso.ToString("0.00") +
                " | ComVolumen: " + comVolumen.ToString("0.00");

            listBox2.Items.Add(producto);
            checkedListBox1.Items.Add(producto);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Sesion.IniciadaSesion)
            {
                MessageBox.Show("Debes iniciar sesión para realizar una compra.",
                                "Sesión requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (checkedListBox1.Items.Count == 0)
            {
                MessageBox.Show("Agregue productos primero");
                return;
            }

            int metodosSeleccionados = 0;

            if (comboContado.SelectedIndex != -1) metodosSeleccionados++;
            if (comboMSI.SelectedIndex != -1) metodosSeleccionados++;
            if (comboMercadoPago.SelectedIndex != -1) metodosSeleccionados++;

            if (metodosSeleccionados == 0)
            {
                MessageBox.Show("Seleccione un metodo de pago");
                return;
            }

            if (metodosSeleccionados > 1)
            {
                MessageBox.Show("Seleccione solo un metodo de pago");
                return;
            }

            double subtotal = totalGeneral;
            double comisionesTotales = totalComisionesPeso + totalComisionesVolumen;
            double subtotalConComisiones = subtotal + comisionesTotales;
            double total = subtotal;
            double interes = 0;


            if (checkBox1.Checked && checkBox2.Checked)
            {
                MessageBox.Show("Seleccione solo un tipo de envio");
                return;
            }

            if (!checkBox1.Checked && !checkBox2.Checked)
            {
                MessageBox.Show("Seleccione tipo de envio");
                return;
            }

            string tipoEnvio = "";

            if (checkBox1.Checked)
            {
                tipoEnvio = "FULL";
                enviosFull++;
                ultimoEnvio = 1;
            }

            if (checkBox2.Checked)
            {
                tipoEnvio = "NORMAL";
                enviosNormal++;
                ultimoEnvio = 2;
            }

            string ticket = "=============================\n";
            ticket += "        MERCADO LIBRE\n";
            ticket += "       TICKET DE COMPRA\n";
            ticket += "=============================\n\n";

            foreach (var item in listBox2.Items)
            {
                ticket += item.ToString() + "\n";
            }

            ticket += "\nSubtotal: $" + subtotal.ToString("N2") + "\n";
            ticket += "Tipo de envio: " + tipoEnvio + "\n";

            ticket += $"\n── COMISIONES DE LOGÍSTICA ──\n";
            ticket += $"Comisión por peso:   ${totalComisionesPeso:N2}\n";
            ticket += $"Comisión por volumen:${totalComisionesVolumen:N2}\n";
            ticket += $"Total comisiones:    ${comisionesTotales:N2}\n";
            ticket += $"Subtotal productos:  ${subtotal:N2}\n";
            ticket += $"Total con comisiones:${subtotalConComisiones:N2}\n";

            if (comboContado.SelectedIndex != -1)
            {
                if (comboContado.Text == "Deposito")
                {
                    comprasDeposito++;
                    totalDepositos += subtotal;
                    ultimoMetodoPago = 1;
                }

                if (comboContado.Text == "Tarjeta de debito")
                {
                    comprasDebito++;
                    totalDebito += subtotal;
                    ultimoMetodoPago = 2;
                }

                if (comboContado.Text == "Tarjeta de credito")
                {
                    comprasCredito++;
                    totalCredito += subtotal;
                    ultimoMetodoPago = 3;
                }

                ticket += "\nMetodo de pago: " + comboContado.Text;
                ticket += "\nTotal pagado: $" + subtotal.ToString("N2");
            }

            if (comboMSI.SelectedIndex != -1)
            {
                int meses = 0;

                if (comboMSI.Text == "3 MSI") meses = 3;
                if (comboMSI.Text == "6 MSI") meses = 6;
                if (comboMSI.Text == "12 MSI") meses = 12;

                double pagoMensual = subtotal / meses;

                comprasCreditoMeses++;
                totalCreditoMeses += subtotal;
                ultimoMetodoPago = 6;

                ticket += "\n\nPAGO CON TARJETA A MESES SIN INTERESES";
                ticket += "\nMeses: " + meses;
                ticket += "\nTotal a pagar: $" + subtotal.ToString("N2");

                ticket += "\n\n===== PAGOS MENSUALES =====";

                for (int i = 1; i <= meses; i++)
                {
                    ticket += "\nMes " + i + " -> $" + pagoMensual.ToString("N2");
                }
            }

            if (comboMercadoPago.SelectedIndex != -1)
            {
                if (comboMercadoPago.Text == "Contado")
                {
                    // ── Armar nombre descriptivo con los productos del carrito ──
                    string resumenProductos = listBox2.Items.Count > 0
                        ? listBox2.Items[0].ToString().Split('|')[0].Trim()
                        : "Compra Mercado Libre";

                    if (listBox2.Items.Count > 1)
                        resumenProductos += $" (+{listBox2.Items.Count - 1} más)";

                    // ── Llamar al procesador de pago corregido ──
                    if (ProcesarPagoMercadoPago(subtotalConComisiones, resumenProductos))
                    {
                        comprasMPContado++;
                        totalMPContado += subtotal;
                        ultimoMetodoPago = 4;

                        ticket += "\n\nMetodo de pago: Mercado Pago Contado";
                        ticket += "\nProductos:     $" + subtotal.ToString("N2");
                        ticket += "\nComisiones:    $" + comisionesTotales.ToString("N2");
                        ticket += "\nTotal pagado:  $" + subtotalConComisiones.ToString("N2");

                        // Limpiar carrito y mostrar ticket solo si el pago fue exitoso
                        listBox2.Items.Clear();
                        totalVentas += subtotal;
                        ultimaCompra = subtotal;
                        compraRealizada = true;

                        MessageBox.Show(ticket, "Compra exitosa ✓",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        totalGeneral = 0;
                        textBox1.Clear();
                        comboContado.SelectedIndex = -1;
                        comboMSI.SelectedIndex = -1;
                        comboMercadoPago.SelectedIndex = -1;
                        comboMetodoPago.SelectedIndex = -1;
                    }
                    // Si ProcesarPagoMercadoPago devuelve false, el usuario ya vio el error
                    return;
                }

                if (comboMercadoPago.Text == "Credito")
                {
                    if (comboMetodoPago.SelectedIndex == -1)
                    {
                        MessageBox.Show("Seleccione los meses para Mercado Pago credito");
                        return;
                    }

                    int meses = 0;

                    if (comboMetodoPago.Text == "3 meses") meses = 3;
                    if (comboMetodoPago.Text == "6 meses") meses = 6;

                    interes = subtotal * 0.10 * meses;
                    total = subtotal + interes;

                    double pagoMensual = total / meses;

                    comprasMPCredito++;
                    totalMPCredito += total;
                    totalIntereses += interes;
                    ultimoMetodoPago = 5;
                    ultimoInteres = interes;

                    ticket += "\n\nMERCADO PAGO CREDITO";
                    ticket += "\nMeses: " + meses;
                    ticket += "\nInteres total: $" + interes.ToString("N2");
                    ticket += "\nTotal a pagar: $" + total.ToString("N2");

                    ticket += "\n\n===== PAGOS MENSUALES =====";

                    for (int i = 1; i <= meses; i++)
                    {
                        ticket += "\nMes " + i + " -> $" + pagoMensual.ToString("N2");
                    }
                }
            }

            ticket += "\n\n=============================";
            ticket += "\nGracias por su compra";

            listBox2.Items.Clear();

            totalVentas += subtotal;
            ultimaCompra = subtotal;
            compraRealizada = true;

            MessageBox.Show(ticket);

            totalComisionesPeso = 0;
            totalComisionesVolumen = 0;
            totalGeneral = 0;

            textBox1.Clear();
            comboContado.SelectedIndex = -1;
            comboMSI.SelectedIndex = -1;
            comboMercadoPago.SelectedIndex = -1;
            comboMetodoPago.SelectedIndex = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<string> reporte = new List<string>();

            reporte.Add("======= REPORTE GENERAL =======");
            reporte.Add("");

            reporte.Add("Total productos comprados: " + totalProductos);
            reporte.Add("");

            reporte.Add("Numero de compras");
            reporte.Add("Deposito: " + comprasDeposito);
            reporte.Add("Tarjeta Debito: " + comprasDebito);
            reporte.Add("Tarjeta Credito: " + comprasCredito);
            reporte.Add("Credito a meses: " + comprasCreditoMeses);
            reporte.Add("Mercado Pago Contado: " + comprasMPContado);
            reporte.Add("Mercado Pago Credito: " + comprasMPCredito);
            reporte.Add("");

            reporte.Add("Totales de dinero");
            reporte.Add("Total ventas: $" + totalVentas.ToString("N2"));
            reporte.Add("Depositos: $" + totalDepositos.ToString("N2"));
            reporte.Add("Debito: $" + totalDebito.ToString("N2"));
            reporte.Add("Credito: $" + totalCredito.ToString("N2"));
            reporte.Add("Credito a meses: $" + totalCreditoMeses.ToString("N2"));
            reporte.Add("Mercado Pago contado: $" + totalMPContado);
            reporte.Add("Mercado Pago credito: $" + (totalMPCredito - totalIntereses).ToString("N2"));
            reporte.Add("Intereses: $" + totalIntereses);
            reporte.Add("");

            reporte.Add("===== ENVIOS =====");
            reporte.Add("Envios FULL: " + enviosFull);
            reporte.Add("Envios NORMAL: " + enviosNormal);
            reporte.Add("");

            reporte.Add("===== CANCELACIONES =====");
            reporte.Add("Derecho de compra: " + cancelDerecho);
            reporte.Add("Producto defectuoso o incompleto: " + cancelDefecto);
            reporte.Add("Producto con demora o tardio: " + cancelDemora);
            reporte.Add("");

            reporte.Add("===== TOTAL GENERAL CON INTERESES =====");
            double totalConIntereses = totalVentas + totalIntereses;
            reporte.Add("Total a pagar (incluyendo intereses): $" + totalConIntereses.ToString("N2"));

            reporte.Add("===== COMISIONES DE LOGÍSTICA =====");
            reporte.Add("Comisiones por peso:   $" + totalComisionesPeso.ToString("N2"));
            reporte.Add("Comisiones por volumen:$" + totalComisionesVolumen.ToString("N2"));
            reporte.Add("Total comisiones:      $" + (totalComisionesPeso + totalComisionesVolumen).ToString("N2"));

            Form2Reportecs fr = new Form2Reportecs();
            fr.CargarReporte(reporte);
            fr.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto para cancelar");
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione motivo de cancelación");
                return;
            }

            int index = checkedListBox1.SelectedIndex;

            string item = checkedListBox1.Items[index].ToString();
            string[] partes = item.Split('|');

            string productoTexto = partes[0].Trim();
            int cantidad = int.Parse(partes[1].Replace("Cantidad:", "").Trim());
            string metodoPago = partes[2].Replace("Metodo:", "").Trim();
            int indiceProducto = int.Parse(partes[3].Replace("Index:", "").Trim());

            double comPeso = 0, comVol = 0;
            if (partes.Length > 4)
                double.TryParse(partes[4].Replace("ComPeso:", "").Trim(), out comPeso);
            if (partes.Length > 5)
                double.TryParse(partes[5].Replace("ComVolumen:", "").Trim(), out comVol);

            totalComisionesPeso -= comPeso * cantidad;
            totalComisionesVolumen -= comVol * cantidad;

            double precio = precios[indiceProducto];

            totalGeneral -= precio;
            totalVentas -= precio;
            totalProductos--;

            if (metodoPago == "Deposito")
                totalDepositos -= precio;
            else if (metodoPago == "Tarjeta de debito")
                totalDebito -= precio;
            else if (metodoPago == "Tarjeta de credito")
                totalCredito -= precio;
            else if (metodoPago == "Credito a meses")
                totalCreditoMeses -= precio;
            else if (metodoPago == "Mercado Pago Contado")
                totalMPContado -= precio;
            else if (metodoPago == "Mercado Pago Credito")
                totalMPCredito -= precio;

            if (comboBox1.Text == "Derecho de compra")
                cancelDerecho++;
            else if (comboBox1.Text == "Producto defectuoso o incompleto")
                cancelDefecto++;
            else if (comboBox1.Text == "Producto con demora o tardio")
                cancelDemora++;

            if (cantidad > 1)
            {
                cantidad--;
                string nuevoTexto = productoTexto +
                                    " | Cantidad: " + cantidad +
                                    " | Metodo: " + metodoPago +
                                    " | Index: " + indiceProducto;

                checkedListBox1.Items[index] = nuevoTexto;
            }
            else
            {
                checkedListBox1.Items.RemoveAt(index);
                listBox2.Items.RemoveAt(index);
            }

            MessageBox.Show("Producto cancelado");
            button3_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Seleccione al menos un producto");
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione motivo de cancelación");
                return;
            }

            for (int i = checkedListBox1.Items.Count - 1; i >= 0; i--)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    string item = checkedListBox1.Items[i].ToString();
                    string[] partes = item.Split('|');

                    int cantidad = int.Parse(partes[1].Replace("Cantidad:", "").Trim());
                    string metodo = partes[2].Replace("Metodo:", "").Trim();
                    int indexProducto = int.Parse(partes[3].Replace("Index:", "").Trim());

                    double comPeso = 0, comVol = 0;
                    if (partes.Length > 4)
                        double.TryParse(partes[4].Replace("ComPeso:", "").Trim(), out comPeso);
                    if (partes.Length > 5)
                        double.TryParse(partes[5].Replace("ComVolumen:", "").Trim(), out comVol);

                    totalComisionesPeso -= comPeso * cantidad;
                    totalComisionesVolumen -= comVol * cantidad;

                    double precio = precios[indexProducto] * cantidad;

                    totalProductos -= cantidad;
                    totalVentas -= precio;

                    if (metodo == "Deposito")
                    {
                        totalDepositos -= precio;
                        comprasDeposito--;
                    }
                    else if (metodo == "Tarjeta de debito")
                    {
                        totalDebito -= precio;
                        comprasDebito--;
                    }
                    else if (metodo == "Tarjeta de credito")
                    {
                        totalCredito -= precio;
                        comprasCredito--;
                    }
                    else if (metodo.Contains("MSI"))
                    {
                        totalCreditoMeses -= precio;
                        comprasCreditoMeses--;
                    }
                    else if (metodo == "Contado")
                    {
                        totalMPContado -= precio;
                        comprasMPContado--;
                    }
                    else if (metodo == "Credito")
                    {
                        totalMPCredito -= precio;
                        comprasMPCredito--;
                    }

                    checkedListBox1.Items.RemoveAt(i);
                }
            }

            if (comboBox1.Text == "Derecho de compra")
                cancelDerecho++;
            else if (comboBox1.Text == "Producto defectuoso o incompleto")
                cancelDefecto++;
            else if (comboBox1.Text == "Producto con demora o tardio")
                cancelDemora++;

            MessageBox.Show("Compra(s) eliminada(s)");
            button3_Click(sender, e);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FormRegistro registroForm = new FormRegistro();
            registroForm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FormInicioSesion loginForm = new FormInicioSesion();
            loginForm.FormClosed += (s, args) => ActualizarEstadoSesion();
            loginForm.Show();

            FormInicioSesion registroForm = new FormInicioSesion();
            registroForm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Sesion.CerrarSesion();
            ActualizarEstadoSesion();
            checkedListBox1.Items.Clear();
            listBox2.Items.Clear();
            totalGeneral = 0;
            MessageBox.Show("Sesión cerrada correctamente.");
        }
    }
}