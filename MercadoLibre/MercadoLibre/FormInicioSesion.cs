using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static MercadoLibre.Form1;

namespace MercadoLibre
{
    public partial class FormInicioSesion : Form
    {
        public FormInicioSesion()
        {
            InitializeComponent();

            textBox1.TextChanged += textBox1_TextChanged;
            textBox2.TextChanged += textBox2_TextChanged;

            CrearAdminSiNoExiste();

        }

        private void CrearAdminSiNoExiste()
        {
            bool adminExiste = false;

            if (System.IO.File.Exists("Usuarios.txt"))
            {
                string contenido = System.IO.File.ReadAllText("Usuarios.txt");
                string[] usuarios = contenido.Split(
                    new string[] { "----------------" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string usuario in usuarios)
                {
                    foreach (string linea in usuario.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (linea.StartsWith("Alias tarjeta:") &&
                            linea.Substring("Alias tarjeta:".Length).Trim() == "administrador")
                        {
                            adminExiste = true;
                            break;
                        }
                    }
                    if (adminExiste) break;
                }
            }

            if (!adminExiste)
            {
                string adminEntry =
                    "Nombre: Administrador General\n" +
                    "Correo: admin@mercadolibre.com\n" +
                    "Documento: INE\n" +
                    "Alias tarjeta: administrador\n" +
                    "NIP: 0000\n" +
                    "Contraseña: admin123\n" +
                    "Número de tarjeta: 0000 0000 0000 0000\n" +
                    "Número de cuenta: 00000000000\n" +
                    "----------------\n";

                System.IO.File.AppendAllText("Usuarios.txt", adminEntry);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string alias = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(alias) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingrese alias y contraseña");
                return;
            }

            if (!System.IO.File.Exists("Usuarios.txt"))
            {
                MessageBox.Show("No hay usuarios registrados");
                return;
            }

            string contenido = System.IO.File.ReadAllText("Usuarios.txt");
            string[] usuarios = contenido.Split(new string[] { "----------------" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string usuario in usuarios)
            {
                string[] lineas = usuario.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                string aliasGuardado = null;
                string passwordGuardado = null;
                string numeroTarjeta = null;
                string numeroCuenta = null;
                string nombreCompleto = null;

                foreach (string linea in lineas)
                {
                    if (linea.StartsWith("Alias tarjeta:"))
                        aliasGuardado = linea.Substring("Alias tarjeta:".Length).Trim();

                    if (linea.StartsWith("Contraseña:"))
                        passwordGuardado = linea.Substring("Contraseña:".Length).Trim();

                    if (linea.StartsWith("Número de tarjeta:"))
                        numeroTarjeta = linea.Substring("Número de tarjeta:".Length).Trim();

                    // ✅ AGREGADAS: leen Nombre y Número de cuenta del archivo
                    if (linea.StartsWith("Nombre:"))
                        nombreCompleto = linea.Substring("Nombre:".Length).Trim();

                    if (linea.StartsWith("Número de cuenta:"))
                        numeroCuenta = linea.Substring("Número de cuenta:".Length).Trim();
                }

                if (aliasGuardado == alias && passwordGuardado == password)
                {

                    if (alias == "administrador")
                    {
                        FormADMIN formAdmin = new FormADMIN();
                        formAdmin.Show();
                        this.Hide();
                        return;
                    }

                    // ✅ GUARDAR SESIÓN
                    Sesion.IniciadaSesion = true;
                    Sesion.Alias = alias;
                    Sesion.NombreCompleto = nombreCompleto ?? "";
                    Sesion.NumeroTarjeta = numeroTarjeta ?? "";
                    Sesion.NumeroCuenta = numeroCuenta ?? "";


                    Tarjetacs form = new Tarjetacs(alias, numeroTarjeta, numeroCuenta ?? "", nombreCompleto ?? "");
                    form.Show();
                    this.Hide();
                    return;
                }
            }

            MessageBox.Show("Alias o contraseña incorrectos");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text.Length < 4)
                textBox1.BackColor = Color.MistyRose;
            else
                textBox1.BackColor = Color.White;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text.Length < 6)
                textBox2.BackColor = Color.MistyRose;
            else
                textBox2.BackColor = Color.White;
        }

    }
}