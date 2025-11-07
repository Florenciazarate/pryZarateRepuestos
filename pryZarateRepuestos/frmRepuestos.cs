using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static pryZarateRepuestos.frmRepuestos;

namespace pryZarateRepuestos
{
    public partial class frmRepuestos : Form
    {
        public frmRepuestos()
        {
            InitializeComponent();
        }
        public struct REPUESTO
        {
            public string Marca;
            public string Origen;
            public int Numero;
            public string Descripcion;
            public float Precio;
        }
        const int MAX = 100;
        REPUESTO[] repuestos = new REPUESTO[MAX];
        int cantidad = 0;
        private void frmRepuestos_Load(object sender, EventArgs e)
        {
            txtDescripcion.MaxLength = 50;

            cmbMarca.Items.AddRange(new string[] { "P", "F", "R" });
            cmbOrigen.Items.AddRange(new string[] { "N", "I" });
            cmbMarcaConsultar.Items.AddRange(new string[] { "P", "F", "R" });

            // Opcional: evitar que el usuario escriba manualmente
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarcaConsultar.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // ==============================
        // BOTÓN CARGAR REPUESTO
        // ==============================
        private void btnCargar_Click(object sender, EventArgs e)
        {
            // Controlar límite de 100 repuestos
            if (cantidad >= 100)
            {
                MessageBox.Show("Ya se cargaron los 100 repuestos permitidos.");
                return;
            }

            // Validar campos vacíos
            if (cmbMarca.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una marca (P, F o R).");
                cmbMarca.BackColor = Color.LightCoral;
                return;
            }
            else cmbMarca.BackColor = Color.White;

            if (cmbOrigen.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un origen (N o I).");
                cmbOrigen.BackColor = Color.LightCoral;
                return;
            }
            else cmbOrigen.BackColor = Color.White;

            // Validar número
            if (!int.TryParse(numRepuesto.Text, out int numero) || numRepuesto.Text.Length > 6)
            {
                MessageBox.Show("El número del repuesto debe ser numérico y de hasta 6 dígitos.");
                numRepuesto.BackColor = Color.LightCoral;
                return;
            }
            else
            {
                numRepuesto.BackColor = Color.White;
            }

            // Validar descripción
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || txtDescripcion.Text.Length > 50)
            {
                MessageBox.Show("La descripción debe tener entre 1 y 50 caracteres.");
                txtDescripcion.BackColor = Color.LightCoral;
                return;
            }
            else
            {
                txtDescripcion.BackColor = Color.White;
            }

            // Validar duplicado
            for (int i = 0; i < cantidad; i++)
            {
                if (repuestos[i].Numero == numero)
                {
                    MessageBox.Show("Ya existe un repuesto con ese número.");
                    numRepuesto.BackColor = Color.LightCoral;
                    return;
                }
            }

            // Crear y guardar repuesto
            REPUESTO nuevo;
            nuevo.Marca = cmbMarca.Text;
            nuevo.Origen = cmbOrigen.Text;
            nuevo.Numero = numero;
            nuevo.Descripcion = txtDescripcion.Text;
            nuevo.Precio = (float)numPrecio.Value;

            repuestos[cantidad] = nuevo;
            cantidad++;

            MessageBox.Show("Repuesto cargado correctamente.");

            // Limpiar campos
            cmbMarca.SelectedIndex = -1;
            cmbOrigen.SelectedIndex = -1;
            txtDescripcion.Clear();
            numPrecio.Value = 0;
        }

    }
}