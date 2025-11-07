namespace pryZarateRepuestos
{
    partial class frmRepuestos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRepuestos));
            lblIngrsar = new Label();
            lblOrigen = new Label();
            lblNumero = new Label();
            lblPrecio = new Label();
            lblDescripcion = new Label();
            numRepuesto = new NumericUpDown();
            lblMarca = new Label();
            pnlIngresar = new Panel();
            numPrecio = new NumericUpDown();
            cmbMarca = new ComboBox();
            cmbOrigen = new ComboBox();
            txtDescripcion = new TextBox();
            btnCargar = new Button();
            btnCancelar = new Button();
            lblConsultarDatos = new Label();
            txtRepuestos = new TextBox();
            lblOrigenConsultar = new Label();
            lblMarcaConsultar = new Label();
            cmbMarcaConsultar = new ComboBox();
            pnlConsultar = new Panel();
            optImportado = new RadioButton();
            optNacional = new RadioButton();
            btnConsultar = new Button();
            lblRepuestosFiltrados = new Label();
            ((System.ComponentModel.ISupportInitialize)numRepuesto).BeginInit();
            pnlIngresar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            pnlConsultar.SuspendLayout();
            SuspendLayout();
            // 
            // lblIngrsar
            // 
            lblIngrsar.AutoSize = true;
            lblIngrsar.Font = new Font("Nirmala UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIngrsar.Location = new Point(58, 33);
            lblIngrsar.Name = "lblIngrsar";
            lblIngrsar.Size = new Size(153, 30);
            lblIngrsar.TabIndex = 0;
            lblIngrsar.Text = "Ingresar datos";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOrigen.Location = new Point(17, 80);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(58, 21);
            lblOrigen.TabIndex = 3;
            lblOrigen.Text = "Origen";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumero.Location = new Point(17, 117);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(154, 21);
            lblNumero.TabIndex = 4;
            lblNumero.Text = "Número de repuesto";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(17, 155);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(53, 21);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(17, 194);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(91, 21);
            lblDescripcion.TabIndex = 6;
            lblDescripcion.Text = "Descripción";
            // 
            // numRepuesto
            // 
            numRepuesto.BackColor = Color.SeaShell;
            numRepuesto.Location = new Point(177, 119);
            numRepuesto.Name = "numRepuesto";
            numRepuesto.Size = new Size(120, 23);
            numRepuesto.TabIndex = 8;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMarca.Location = new Point(17, 44);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(53, 21);
            lblMarca.TabIndex = 9;
            lblMarca.Text = "Marca";
            // 
            // pnlIngresar
            // 
            pnlIngresar.Controls.Add(numPrecio);
            pnlIngresar.Controls.Add(cmbMarca);
            pnlIngresar.Controls.Add(cmbOrigen);
            pnlIngresar.Controls.Add(numRepuesto);
            pnlIngresar.Controls.Add(lblMarca);
            pnlIngresar.Controls.Add(lblOrigen);
            pnlIngresar.Controls.Add(lblDescripcion);
            pnlIngresar.Controls.Add(lblNumero);
            pnlIngresar.Controls.Add(lblPrecio);
            pnlIngresar.Controls.Add(txtDescripcion);
            pnlIngresar.Location = new Point(49, 51);
            pnlIngresar.Name = "pnlIngresar";
            pnlIngresar.Size = new Size(328, 315);
            pnlIngresar.TabIndex = 10;
            // 
            // numPrecio
            // 
            numPrecio.BackColor = Color.SeaShell;
            numPrecio.Location = new Point(81, 155);
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(120, 23);
            numPrecio.TabIndex = 14;
            // 
            // cmbMarca
            // 
            cmbMarca.BackColor = Color.SeaShell;
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(81, 45);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(121, 23);
            cmbMarca.TabIndex = 13;
            // 
            // cmbOrigen
            // 
            cmbOrigen.BackColor = Color.SeaShell;
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Location = new Point(81, 80);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(121, 23);
            cmbOrigen.TabIndex = 12;
            // 
            // txtDescripcion
            // 
            txtDescripcion.BackColor = Color.SeaShell;
            txtDescripcion.ForeColor = SystemColors.WindowFrame;
            txtDescripcion.Location = new Point(17, 218);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(280, 75);
            txtDescripcion.TabIndex = 11;
            // 
            // btnCargar
            // 
            btnCargar.BackColor = Color.RosyBrown;
            btnCargar.FlatStyle = FlatStyle.Popup;
            btnCargar.Font = new Font("Segoe UI", 9.75F);
            btnCargar.Location = new Point(271, 372);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(106, 41);
            btnCargar.TabIndex = 11;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = false;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.RosyBrown;
            btnCancelar.FlatStyle = FlatStyle.Popup;
            btnCancelar.Font = new Font("Segoe UI", 9.75F);
            btnCancelar.Location = new Point(49, 372);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(106, 41);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblConsultarDatos
            // 
            lblConsultarDatos.AutoSize = true;
            lblConsultarDatos.Font = new Font("Nirmala UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConsultarDatos.Location = new Point(450, 33);
            lblConsultarDatos.Name = "lblConsultarDatos";
            lblConsultarDatos.Size = new Size(167, 30);
            lblConsultarDatos.TabIndex = 13;
            lblConsultarDatos.Text = "Consultar datos";
            // 
            // txtRepuestos
            // 
            txtRepuestos.BackColor = Color.SeaShell;
            txtRepuestos.ForeColor = SystemColors.WindowFrame;
            txtRepuestos.Location = new Point(783, 86);
            txtRepuestos.Multiline = true;
            txtRepuestos.Name = "txtRepuestos";
            txtRepuestos.Size = new Size(252, 280);
            txtRepuestos.TabIndex = 11;
            txtRepuestos.Text = "Respuestos filtrados";
            // 
            // lblOrigenConsultar
            // 
            lblOrigenConsultar.AutoSize = true;
            lblOrigenConsultar.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOrigenConsultar.Location = new Point(17, 80);
            lblOrigenConsultar.Name = "lblOrigenConsultar";
            lblOrigenConsultar.Size = new Size(58, 21);
            lblOrigenConsultar.TabIndex = 3;
            lblOrigenConsultar.Text = "Origen";
            // 
            // lblMarcaConsultar
            // 
            lblMarcaConsultar.AutoSize = true;
            lblMarcaConsultar.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMarcaConsultar.Location = new Point(17, 44);
            lblMarcaConsultar.Name = "lblMarcaConsultar";
            lblMarcaConsultar.Size = new Size(53, 21);
            lblMarcaConsultar.TabIndex = 9;
            lblMarcaConsultar.Text = "Marca";
            // 
            // cmbMarcaConsultar
            // 
            cmbMarcaConsultar.BackColor = Color.SeaShell;
            cmbMarcaConsultar.FormattingEnabled = true;
            cmbMarcaConsultar.Location = new Point(81, 44);
            cmbMarcaConsultar.Name = "cmbMarcaConsultar";
            cmbMarcaConsultar.Size = new Size(121, 23);
            cmbMarcaConsultar.TabIndex = 13;
            // 
            // pnlConsultar
            // 
            pnlConsultar.Controls.Add(optImportado);
            pnlConsultar.Controls.Add(optNacional);
            pnlConsultar.Controls.Add(btnConsultar);
            pnlConsultar.Controls.Add(cmbMarcaConsultar);
            pnlConsultar.Controls.Add(lblMarcaConsultar);
            pnlConsultar.Controls.Add(lblOrigenConsultar);
            pnlConsultar.Location = new Point(440, 51);
            pnlConsultar.Name = "pnlConsultar";
            pnlConsultar.Size = new Size(328, 315);
            pnlConsultar.TabIndex = 14;
            // 
            // optImportado
            // 
            optImportado.AutoSize = true;
            optImportado.Location = new Point(81, 109);
            optImportado.Name = "optImportado";
            optImportado.Size = new Size(81, 19);
            optImportado.TabIndex = 18;
            optImportado.TabStop = true;
            optImportado.Text = "Importado";
            optImportado.UseVisualStyleBackColor = true;
            // 
            // optNacional
            // 
            optNacional.AutoSize = true;
            optNacional.Location = new Point(81, 84);
            optNacional.Name = "optNacional";
            optNacional.Size = new Size(72, 19);
            optNacional.TabIndex = 17;
            optNacional.TabStop = true;
            optNacional.Text = "Nacional";
            optNacional.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.RosyBrown;
            btnConsultar.FlatStyle = FlatStyle.Popup;
            btnConsultar.Font = new Font("Segoe UI", 9.75F);
            btnConsultar.Location = new Point(17, 261);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(295, 41);
            btnConsultar.TabIndex = 16;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // lblRepuestosFiltrados
            // 
            lblRepuestosFiltrados.AutoSize = true;
            lblRepuestosFiltrados.Font = new Font("Nirmala UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRepuestosFiltrados.Location = new Point(783, 51);
            lblRepuestosFiltrados.Name = "lblRepuestosFiltrados";
            lblRepuestosFiltrados.Size = new Size(201, 30);
            lblRepuestosFiltrados.TabIndex = 15;
            lblRepuestosFiltrados.Text = "Repuestos filtrados";
            // 
            // frmRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1107, 494);
            Controls.Add(lblRepuestosFiltrados);
            Controls.Add(lblConsultarDatos);
            Controls.Add(btnCancelar);
            Controls.Add(btnCargar);
            Controls.Add(txtRepuestos);
            Controls.Add(lblIngrsar);
            Controls.Add(pnlIngresar);
            Controls.Add(pnlConsultar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRepuestos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            Load += frmRepuestos_Load;
            ((System.ComponentModel.ISupportInitialize)numRepuesto).EndInit();
            pnlIngresar.ResumeLayout(false);
            pnlIngresar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            pnlConsultar.ResumeLayout(false);
            pnlConsultar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIngrsar;
        private Label lblOrigen;
        private Label lblNumero;
        private Label lblPrecio;
        private Label lblDescripcion;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numRepuesto;
        private Label lblMarca;
        private Panel pnlIngresar;
        private ComboBox cmbOrigen;
        private ComboBox cmbMarca;
        private TextBox txtDescripcion;
        private Button btnCargar;
        private Button btnCancelar;
        private Label lblConsultarDatos;
        private TextBox txtRepuestos;
        private Label lblOrigenConsultar;
        private Label lblMarcaConsultar;
        private ComboBox cmbMarcaConsultar;
        private Panel pnlConsultar;
        private Label lblRepuestosFiltrados;
        private Button btnConsultar;
        private RadioButton optImportado;
        private RadioButton optNacional;
        private NumericUpDown numPrecio;
    }
}