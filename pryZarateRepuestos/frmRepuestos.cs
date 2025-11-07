using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            cmbMarca.Items.Clear();
            cmbMarca.Items.AddRange(new string[] { "P", "F", "R" });
            cmbOrigen.Items.Clear();
            cmbOrigen.Items.AddRange(new string[] { "N", "I" });
            txtRepuestos.Clear();
            numRepuesto.Minimum = 0;
            numRepuesto.Maximum = 999999;
            numPrecio.Minimum = 0;
            numPrecio.Maximum = 1000000;
            numPrecio.DecimalPlaces = 2;
        }
        private bool ValidarDatos()
        {
            if (cmbMarca.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione la marca (P, F o R).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmbOrigen.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el origen (N o I).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            int numero = (int)numRepuesto.Value;
            if (numero <= 0 || numero > 999999)
            {
                MessageBox.Show("El número de repuesto debe ser mayor que 0 y hasta 6 dígitos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            string desc = txtDescripcion.Text.Trim();
            if (string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("Ingrese la descripción del repuesto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (desc.Length > 50)
            {
                MessageBox.Show("La descripción no puede superar 50 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            float precio = (float)numPrecio.Value;
            if (precio <= 0f)
            {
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
            return true;
        }
        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (cantidad >= MAX)
            {
                MessageBox.Show("Se alcanzó el límite de 100 repuestos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnCargar.Enabled = false;
                return;
            }
            if (!ValidarDatos())
                return;
            repuestos[cantidad].Marca = cmbMarca.SelectedItem.ToString();
            repuestos[cantidad].Origen = cmbOrigen.SelectedItem.ToString();
            repuestos[cantidad].Numero = (int)numRepuesto.Value;
            repuestos[cantidad].Descripcion = txtDescripcion.Text.Trim();
            repuestos[cantidad].Precio = (float)numPrecio.Value;
            cantidad++;
            MessageBox.Show("Repuesto cargado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            if (cantidad == MAX)
            {
                MessageBox.Show("Se completó la capacidad de carga (100 repuestos).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
        }
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cmbMarcaConsultar.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una marca para consultar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string marcaConsulta = cmbMarcaConsultar.SelectedItem.ToString();
            string origenConsulta = null;

            if (optNacional.Checked)
                origenConsulta = "N";
            else if (optImportado.Checked)
                origenConsulta = "I";
            if (origenConsulta == null)
            {
                MessageBox.Show("Seleccione el origen (Nacional o Importado) para consultar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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