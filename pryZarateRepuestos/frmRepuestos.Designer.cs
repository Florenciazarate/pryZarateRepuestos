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
            label2 = new Label();
            lblOrigen = new Label();
            lblNumero = new Label();
            lblPrecio = new Label();
            lblDescripcion = new Label();
            this.numPrecio = new NumericUpDown();
            numRepuesto = new NumericUpDown();
            lblMarca = new Label();
            pnlIngresarpnlIngresar = new Panel();
            cmbOrigen = new ComboBox();
            cmbMarca = new ComboBox();
            txtDescripcion = new TextBox();
            btnCargar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            textRepuestos = new TextBox();
            lblOrigenConsultar = new Label();
            lblMarcaConsultar = new Label();
            cmbMarcaConsultar = new ComboBox();
            pnlConsultar = new Panel();
            lblRepuestosFiltrados = new Label();
            btnConsultar = new Button();
            ((System.ComponentModel.ISupportInitialize)this.numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRepuesto).BeginInit();
            pnlIngresarpnlIngresar.SuspendLayout();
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(215, 86);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 2;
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
            // numPrecio
            // 
            this.numPrecio.BackColor = Color.SeaShell;
            this.numPrecio.Location = new Point(76, 156);
            this.numPrecio.Name = "numPrecio";
            this.numPrecio.Size = new Size(120, 23);
            this.numPrecio.TabIndex = 7;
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
            // pnlIngresarpnlIngresar
            // 
            pnlIngresarpnlIngresar.Controls.Add(cmbMarca);
            pnlIngresarpnlIngresar.Controls.Add(cmbOrigen);
            pnlIngresarpnlIngresar.Controls.Add(numRepuesto);
            pnlIngresarpnlIngresar.Controls.Add(lblMarca);
            pnlIngresarpnlIngresar.Controls.Add(this.numPrecio);
            pnlIngresarpnlIngresar.Controls.Add(lblOrigen);
            pnlIngresarpnlIngresar.Controls.Add(lblDescripcion);
            pnlIngresarpnlIngresar.Controls.Add(lblNumero);
            pnlIngresarpnlIngresar.Controls.Add(lblPrecio);
            pnlIngresarpnlIngresar.Controls.Add(txtDescripcion);
            pnlIngresarpnlIngresar.Location = new Point(49, 51);
            pnlIngresarpnlIngresar.Name = "pnlIngresarpnlIngresar";
            pnlIngresarpnlIngresar.Size = new Size(328, 315);
            pnlIngresarpnlIngresar.TabIndex = 10;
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
            // cmbMarca
            // 
            cmbMarca.BackColor = Color.SeaShell;
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(81, 46);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(121, 23);
            cmbMarca.TabIndex = 13;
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
            txtDescripcion.Text = "Añade una descripción";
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
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(450, 33);
            label1.Name = "label1";
            label1.Size = new Size(167, 30);
            label1.TabIndex = 13;
            label1.Text = "Consultar datos";
            // 
            // textRepuestos
            // 
            textRepuestos.BackColor = Color.SeaShell;
            textRepuestos.ForeColor = SystemColors.WindowFrame;
            textRepuestos.Location = new Point(783, 86);
            textRepuestos.Multiline = true;
            textRepuestos.Name = "textRepuestos";
            textRepuestos.Size = new Size(252, 280);
            textRepuestos.TabIndex = 11;
            textRepuestos.Text = "Respuestos filtrados";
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
            cmbMarcaConsultar.Location = new Point(81, 46);
            cmbMarcaConsultar.Name = "cmbMarcaConsultar";
            cmbMarcaConsultar.Size = new Size(121, 23);
            cmbMarcaConsultar.TabIndex = 13;
            // 
            // pnlConsultar
            // 
            pnlConsultar.Controls.Add(btnConsultar);
            pnlConsultar.Controls.Add(cmbMarcaConsultar);
            pnlConsultar.Controls.Add(lblMarcaConsultar);
            pnlConsultar.Controls.Add(lblOrigenConsultar);
            pnlConsultar.Location = new Point(440, 51);
            pnlConsultar.Name = "pnlConsultar";
            pnlConsultar.Size = new Size(328, 315);
            pnlConsultar.TabIndex = 14;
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
            // 
            // frmRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1107, 494);
            Controls.Add(lblRepuestosFiltrados);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnCargar);
            Controls.Add(textRepuestos);
            Controls.Add(label2);
            Controls.Add(lblIngrsar);
            Controls.Add(pnlIngresarpnlIngresar);
            Controls.Add(pnlConsultar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRepuestos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de repuestos";
            ((System.ComponentModel.ISupportInitialize)this.numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRepuesto).EndInit();
            pnlIngresarpnlIngresar.ResumeLayout(false);
            pnlIngresarpnlIngresar.PerformLayout();
            pnlConsultar.ResumeLayout(false);
            pnlConsultar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIngrsar;
        private Label label2;
        private Label lblOrigen;
        private Label lblNumero;
        private Label lblPrecio;
        private Label lblDescripcion;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numRepuesto;
        private Label lblMarca;
        private Panel pnlIngresarpnlIngresar;
        private ComboBox cmbOrigen;
        private ComboBox cmbMarca;
        private TextBox txtDescripcion;
        private Button btnCargar;
        private Button btnCancelar;
        private Label label1;
        private TextBox textRepuestos;
        private Label lblOrigenConsultar;
        private Label lblMarcaConsultar;
        private ComboBox cmbMarcaConsultar;
        private Panel pnlConsultar;
        private Label lblRepuestosFiltrados;
        private Button btnConsultar;
    }
}