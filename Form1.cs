using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        Cola cola = new Cola(5); // Cola de tamaño

        public Form1()
        {
            InitializeComponent();
        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            try
            {
                string valor = txtValor.Text;
                cola.Encolar(valor);
                lblCola.Text = "Cola: " + cola.MostrarCola();
                txtValor.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            try
            {
                string valor = cola.Desencolar();
                MessageBox.Show("Elemento eliminado: " + valor);
                lblCola.Text = "Cola: " + cola.MostrarCola();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            try
            {
                string valor = cola.Peek();
                MessageBox.Show("Primer elemento: " + valor);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVacia_Click(object sender, EventArgs e)
        {
            if (cola.EstaVacia())
                MessageBox.Show("La cola está vacía");
            else
                MessageBox.Show("La cola tiene elementos");
        }
    }
}
