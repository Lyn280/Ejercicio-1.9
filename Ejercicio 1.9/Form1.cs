using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_1._9
{
    public partial class Form1 : Form
    {
        private ListaGenerica<int> lista = new ListaGenerica<int>(10);
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtElemento_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int valor;
            try
            {
                valor = Convert.ToInt32(txtElemento.Text);
                lista.Agregar(valor);
                ActualizarLista();
            }
            catch
            {
                MessageBox.Show("Ingresa un número válido.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice;
            try
            {
                indice = Convert.ToInt32(txtIndiceEliminar.Text);
                lista.Eliminar(indice);
                ActualizarLista();
            }
            catch
            {
                MessageBox.Show("Ingresa un índice válido.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int valor;
            try
            {
                valor = Convert.ToInt32(txtBuscar.Text);
                int indice = ListaGenerica<int>.Buscar(lista.ObtenerElementos(), valor);
                if (indice >= 0)
                    MessageBox.Show("Elemento encontrado en el índice " + indice);
                else
                    MessageBox.Show("Elemento no encontrado");
            }
            catch
            {
                MessageBox.Show("Ingresa un número válido para buscar.");
            }
        }

        private void tnMostrar_Click(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void ActualizarLista()
        {
            lstElementos.Items.Clear();
            int[] elementos = lista.ObtenerElementos();
            for (int i = 0; i < elementos.Length; i++)
            {
                lstElementos.Items.Add(elementos[i]);
            }
        }

    }
}
   
