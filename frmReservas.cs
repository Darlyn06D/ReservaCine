using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReservaCine
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            HabilitarBotonAgregar();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            HabilitarBotonAgregar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
       string.IsNullOrWhiteSpace(txtDUI.Text) ||
       cmbCategoria.SelectedIndex == -1 ||
       cmbPelicula.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor complete todos los campos.");
                return;
            }

            dgvReservas.Rows.Add(txtNombre.Text, txtDUI.Text, cmbCategoria.SelectedItem.ToString(), cmbPelicula.SelectedItem.ToString());

            txtNombre.Clear();
            txtDUI.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmbPelicula.Items.Clear();

            btnAgregar.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDUI.Clear();
            cmbCategoria.Items.Clear();
            cmbPelicula.Items.Clear();

            cmbCategoria.Items.Add("Acción");
            cmbCategoria.Items.Add("Comedia");
            cmbCategoria.Items.Add("Terror");
            cmbCategoria.Items.Add("Drama");

            dgvReservas.Columns.Clear();
            dgvReservas.Columns.Add("Nombre", "Nombre");
            dgvReservas.Columns.Add("DUI", "DUI");
            dgvReservas.Columns.Add("Categoria", "Categoría");
            dgvReservas.Columns.Add("Pelicula", "Película");

            btnAgregar.Enabled = false;
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            HabilitarBotonAgregar();
            cmbPelicula.Items.Clear();
            switch (cmbCategoria.SelectedItem.ToString())
            {
                case "Acción":
                    cmbPelicula.Items.Add("Rápido y Furioso");
                    cmbPelicula.Items.Add("Misión Imposible");
                    break;
                case "Comedia":
                    cmbPelicula.Items.Add("La Máscara");
                    cmbPelicula.Items.Add("Superbad");
                    break;
                case "Terror":
                    cmbPelicula.Items.Add("It");
                    cmbPelicula.Items.Add("El Conjuro");
                    break;
                case "Drama":
                    cmbPelicula.Items.Add("Forrest Gump");
                    cmbPelicula.Items.Add("La La Land");
                    break;
            }
            if (cmbPelicula.Items.Count > 0)
                cmbPelicula.SelectedIndex = 0;
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void txtDUI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '-')
                e.Handled = true;
        }

        private void HabilitarBotonAgregar()
        {
            btnAgregar.Enabled =
                !string.IsNullOrWhiteSpace(txtNombre.Text) &&
                !string.IsNullOrWhiteSpace(txtDUI.Text) &&
                cmbCategoria.SelectedIndex != -1 &&
                cmbPelicula.SelectedIndex != -1;
        }

        private void cmbPelicula_SelectedIndexChanged(object sender, EventArgs e)
        {
            HabilitarBotonAgregar();
        }
    }
}
// Nombre: Darlyn Dinora Andrade Zuniga
// Autoevaluación: 9/10