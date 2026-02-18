using Archivos_secuenciales_indexados;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Archivos_secuenciales_indexados
{
    public partial class Form1 : Form
    {
        ManejadorIndexado logic = new ManejadorIndexado();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            logic.LlenarLista(listBox1);
        }   
        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string linea = listBox1.SelectedItem.ToString();
                string[] partes = linea.Split('|');

                txtCodigo.Text = partes[0];
                txtProducto.Text = partes[1];
                txtPrecio.Text = partes[2];
            }
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtCodigo.Focus();
        }

        private void btnagregar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigo.Text) || string.IsNullOrEmpty(txtProducto.Text))
            {
                MessageBox.Show("Llena los datos por favor.");
                return;
            }

            logic.AgregarProducto(txtCodigo.Text, txtProducto.Text, txtPrecio.Text);

            Limpiar();
            logic.LlenarLista(listBox1);
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            logic.EliminarProducto(txtCodigo.Text);
            Limpiar();
            logic.LlenarLista(listBox1);
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;
            string resultado = logic.BuscarProducto(codigo);

            if (resultado != null)
            {
                string[] partes = resultado.Split('|');
                txtProducto.Text = partes[1];
                txtPrecio.Text = partes[2];
            }
            else
            {
                MessageBox.Show("Código no existe en el índice.");
            }
        }
    }
}