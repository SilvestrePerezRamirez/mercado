using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MercadoLibre
{
    public partial class FormRegistro : Form
    {

        private string numeroTarjetaGenerada = "";
        private string numeroCuentaGenerada = "";

        public FormRegistro()
        {
            InitializeComponent();

            comboBox2.Items.Add("INE");
            comboBox2.Items.Add("Pasaporte");
            comboBox2.Items.Add("CURP");
            comboBox2.Items.Add("RFC");
        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Ingrese su nombre");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Ingrese apellido paterno");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Ingrese apellido materno");
                return;
            }

            // CORREO (usar UN solo textbox -> aquí textBox4)
            try
            {
                var correo = new System.Net.Mail.MailAddress(textBox9.Text);
            }
            catch
            {
                MessageBox.Show("Ingrese un correo válido");
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un documento");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox8.Text))
            {
                MessageBox.Show("Ingrese un alias para la tarjeta");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Ingrese una contraseña");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox7.Text) || textBox7.Text.Length != 4 || !int.TryParse(textBox7.Text, out _))
            {
                MessageBox.Show("Ingrese un NIP válido de 4 dígitos");
                return;
            }

            if (!checkBox1.Checked)
            {
                MessageBox.Show("Debe aceptar los términos");
                return;
            }

            // GENERAR TARJETA
            numeroTarjetaGenerada = GenerarNumeroTarjeta();
            numeroCuentaGenerada = GenerarNumeroCuenta();

            // GUARDAR
            string datos =
                $"Nombre: {textBox1.Text} {textBox2.Text} {textBox3.Text}\n" +
                $"Correo: {textBox4.Text}\n" +
                $"Documento: {comboBox2.SelectedItem}\n" +
                $"Alias tarjeta: {textBox8.Text}\n" +
                $"NIP: {textBox7.Text}\n" +
                $"Contraseña: {textBox6.Text}\n" +
                $"Número de tarjeta: {numeroTarjetaGenerada}\n" +
                $"Número de cuenta: {numeroCuentaGenerada}\n"; ;

            System.IO.File.AppendAllText("Usuarios.txt", datos + "\n----------------\n");

            MessageBox.Show($"Cuenta creada correctamente \n Tarjeta: {numeroTarjetaGenerada} \n Cuenta: {numeroCuentaGenerada} ");
        }

        private string GenerarNumeroTarjeta()
        {
            Random rnd = new Random();
            string numero = "";

            for (int i = 0; i < 4; i++)
            {
                numero += rnd.Next(1000, 9999).ToString();
                if (i < 3) numero += " ";
            }

            return numero;
        }

        private string GenerarNumeroCuenta()
        {
            Random rnd = new Random();
            string cuenta = "";

            // Primer dígito nunca es 0
            cuenta += rnd.Next(1, 9).ToString();

            // Los 10 dígitos restantes
            for (int i = 0; i < 10; i++)
            {
                cuenta += rnd.Next(0, 9).ToString();
            }

            return cuenta;
        }

        private void button2_Click(object sender, EventArgs e) // IR A TARJETA
        {
            if (string.IsNullOrEmpty(numeroTarjetaGenerada))
            {
                MessageBox.Show("Primero debes crear la cuenta");
                return;
            }

            string alias = textBox8.Text;
            string nombreCompleto = $"{textBox1.Text} {textBox2.Text} {textBox3.Text}";

            Tarjetacs form = new Tarjetacs(alias, numeroTarjetaGenerada, numeroCuentaGenerada, nombreCompleto);
            form.Show();
            this.Hide();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
