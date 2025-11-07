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
            public string Marca;       // "P","F","R"
            public string Origen;      // "N","I"
            public int Numero;         // hasta 6 dígitos
            public string Descripcion; // hasta 50 chars
            public float Precio;
        }
        const int MAX = 100;
        REPUESTO[] repuestos = new REPUESTO[MAX];
        int cantidad = 0;
            private void frmRepuestos_Load(object sender, EventArgs e)
        {
            cmbMarca.Items.Clear();
            cmbMarca.Items.AddRange(new string[] { "P", "F", "R" });
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbOrigen.Items.Clear();
            cmbOrigen.Items.AddRange(new string[] { "N", "I" });
            cmbOrigen.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbMarcaConsultar.Items.Clear();
            cmbMarcaConsultar.Items.AddRange(new string[] { "P", "F", "R" });
            cmbMarcaConsultar.DropDownStyle = ComboBoxStyle.DropDownList;

            numRepuesto.Minimum = 0;
            numRepuesto.Maximum = 999999; 

            numPrecio.Minimum = 0;
            numPrecio.Maximum = 1000000;
            numPrecio.DecimalPlaces = 2;

           
            txtDescripcion.MaxLength = 50;

      
            txtRepuestos.Clear();
            txtRepuestos.Multiline = true;
            txtRepuestos.ScrollBars = ScrollBars.Vertical;
            txtRepuestos.ReadOnly = true;
        }

        private bool ValidarDatos()
        {
            bool ok = true;

            cmbMarca.BackColor = SystemColors.Window;
            cmbOrigen.BackColor = SystemColors.Window;
            txtDescripcion.BackColor = SystemColors.Window;
            numPrecio.BackColor = SystemColors.Window;

            if (cmbMarca.SelectedIndex == -1)
            {
                cmbMarca.BackColor = Color.LightCoral;
                MessageBox.Show("Seleccione la marca (P, F o R).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmbOrigen.SelectedIndex == -1)
            {
                cmbOrigen.BackColor = Color.LightCoral;
                MessageBox.Show("Seleccione el origen (N o I).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            int numero = (int)numRepuesto.Value;
            if (numero <= 0)
            {
                MessageBox.Show("Ingrese un número de repuesto mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (numero > 999999)
            {
                MessageBox.Show("El número del repuesto debe tener máximo 6 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string desc = txtDescripcion.Text.Trim();
            if (string.IsNullOrEmpty(desc))
            {
                txtDescripcion.BackColor = Color.LightCoral;
                MessageBox.Show("La descripción no puede estar vacía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (desc.Length > 50)
            {
                txtDescripcion.BackColor = Color.LightCoral;
                MessageBox.Show("La descripción no puede superar 50 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            float precio = (float)numPrecio.Value;
            if (precio <= 0f)
            {
                numPrecio.BackColor = Color.LightCoral;
                MessageBox.Show("Ingrese un precio mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            for (int i = 0; i < cantidad; i++)
            {
                if (repuestos[i].Numero == numero)
                {
                    MessageBox.Show("Ya existe un repuesto con ese número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return ok;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (cantidad >= MAX)
            {
                MessageBox.Show("Se alcanzó la capacidad máxima de 100 repuestos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnCargar.Enabled = false;
                return;
            }

            if (!ValidarDatos())
                return;

            REPUESTO r = new REPUESTO
            {
                Marca = cmbMarca.SelectedItem.ToString(),
                Origen = cmbOrigen.SelectedItem.ToString(),
                Numero = (int)numRepuesto.Value,
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = (float)numPrecio.Value
            };

            repuestos[cantidad] = r;
            cantidad++;

            MessageBox.Show($"Repuesto cargado. Total cargados: {cantidad}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();

            if (cantidad == MAX)
            {
                MessageBox.Show("Se completó la carga de 100 repuestos. No se permiten más ingresos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnCargar.Enabled = false;
            }
        }

        private void LimpiarCampos()
        {
            cmbMarca.SelectedIndex = -1;
            cmbOrigen.SelectedIndex = -1;
            numRepuesto.Value = numRepuesto.Minimum;
            txtDescripcion.Clear();
            numPrecio.Value = numPrecio.Minimum;

            cmbMarca.BackColor = SystemColors.Window;
            cmbOrigen.BackColor = SystemColors.Window;
            txtDescripcion.BackColor = SystemColors.Window;
            numPrecio.BackColor = SystemColors.Window;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cmbMarcaConsultar.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione la marca (P, F o R) en el panel de consulta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string marcaConsulta = cmbMarcaConsultar.SelectedItem.ToString();
            string origenConsulta = null;
            if (optNacional.Checked) origenConsulta = "N";
            else if (optImportado.Checked) origenConsulta = "I";

            if (origenConsulta == null)
            {
                MessageBox.Show("Seleccione el origen (Nacional o Importado) en el panel de consulta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtRepuestos.Clear();
            bool encontrado = false;
            for (int i = 0; i < cantidad; i++)
            {
                if (repuestos[i].Marca == marcaConsulta && repuestos[i].Origen == origenConsulta)
                {
                    txtRepuestos.AppendText($"Número: {repuestos[i].Numero} | {repuestos[i].Descripcion} | ${repuestos[i].Precio:F2}\r\n");
                    encontrado = true;
                }
            }

            if (!encontrado)
                txtRepuestos.Text = "No se encontraron repuestos con esos criterios.";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
