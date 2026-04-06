using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MercadoLibre
{
    public partial class Form2Reportecs : Form
    {
        public Form2Reportecs()
        {
            InitializeComponent();
        }

        public void CargarReporte(List<string> datos)
        {
            listBox1.Items.Clear();
            listBox1.Items.AddRange(datos.ToArray());
        }

        private void Form2Reportecs_Load(object sender, EventArgs e)
        {

        }
    }
}
