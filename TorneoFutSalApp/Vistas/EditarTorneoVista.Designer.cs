namespace TorneoFutSalApp.Vistas
{
    partial class EditarTorneoVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditarTorneoVista));
            pnlTituloVista = new Panel();
            lblFormulario = new Label();
            pnlDatos = new Panel();
            chkFechaFin = new CheckBox();
            chkFechaInicio = new CheckBox();
            numAno = new NumericUpDown();
            cmbCategoriaGenero = new ComboBox();
            lblCategoriaGenero = new Label();
            dtpFechaFin = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            cmbEstado = new ComboBox();
            cmbCategoriaEtaria = new ComboBox();
            txtNombre = new TextBox();
            lblFechaFin = new Label();
            lblFechaInicio = new Label();
            lblEstado = new Label();
            lblCategoriaEtaria = new Label();
            lblAnio = new Label();
            lblFiltrarPorAno = new Label();
            pnlBotones = new Panel();
            btnCancelar = new PictureBox();
            btnGuardar = new PictureBox();
            pnlTituloVista.SuspendLayout();
            pnlDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAno).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).BeginInit();
            SuspendLayout();
            // 
            // pnlTituloVista
            // 
            pnlTituloVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlTituloVista.Controls.Add(lblFormulario);
            pnlTituloVista.Location = new Point(25, 25);
            pnlTituloVista.Name = "pnlTituloVista";
            pnlTituloVista.Size = new Size(474, 70);
            pnlTituloVista.TabIndex = 32;
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormulario.ForeColor = Color.White;
            lblFormulario.Location = new Point(29, 22);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(112, 27);
            lblFormulario.TabIndex = 4;
            lblFormulario.Text = "Formulario";
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(30, 41, 59);
            pnlDatos.Controls.Add(chkFechaFin);
            pnlDatos.Controls.Add(chkFechaInicio);
            pnlDatos.Controls.Add(numAno);
            pnlDatos.Controls.Add(cmbCategoriaGenero);
            pnlDatos.Controls.Add(lblCategoriaGenero);
            pnlDatos.Controls.Add(dtpFechaFin);
            pnlDatos.Controls.Add(dtpFechaInicio);
            pnlDatos.Controls.Add(cmbEstado);
            pnlDatos.Controls.Add(cmbCategoriaEtaria);
            pnlDatos.Controls.Add(txtNombre);
            pnlDatos.Controls.Add(lblFechaFin);
            pnlDatos.Controls.Add(lblFechaInicio);
            pnlDatos.Controls.Add(lblEstado);
            pnlDatos.Controls.Add(lblCategoriaEtaria);
            pnlDatos.Controls.Add(lblAnio);
            pnlDatos.Controls.Add(lblFiltrarPorAno);
            pnlDatos.Location = new Point(25, 116);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(474, 266);
            pnlDatos.TabIndex = 33;
            // 
            // chkFechaFin
            // 
            chkFechaFin.AutoSize = true;
            chkFechaFin.Location = new Point(131, 219);
            chkFechaFin.Name = "chkFechaFin";
            chkFechaFin.Size = new Size(15, 14);
            chkFechaFin.TabIndex = 29;
            chkFechaFin.UseVisualStyleBackColor = true;
            chkFechaFin.CheckedChanged += chkFechaFin_CheckedChanged;
            // 
            // chkFechaInicio
            // 
            chkFechaInicio.AutoSize = true;
            chkFechaInicio.Location = new Point(131, 188);
            chkFechaInicio.Name = "chkFechaInicio";
            chkFechaInicio.Size = new Size(15, 14);
            chkFechaInicio.TabIndex = 28;
            chkFechaInicio.UseVisualStyleBackColor = true;
            chkFechaInicio.CheckedChanged += chkFechaInicio_CheckedChanged;
            // 
            // numAno
            // 
            numAno.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numAno.Location = new Point(131, 57);
            numAno.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numAno.Name = "numAno";
            numAno.Size = new Size(299, 23);
            numAno.TabIndex = 27;
            // 
            // cmbCategoriaGenero
            // 
            cmbCategoriaGenero.BackColor = Color.LightGray;
            cmbCategoriaGenero.DisplayMember = "Text";
            cmbCategoriaGenero.FlatStyle = FlatStyle.Flat;
            cmbCategoriaGenero.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategoriaGenero.FormattingEnabled = true;
            cmbCategoriaGenero.Location = new Point(312, 88);
            cmbCategoriaGenero.Name = "cmbCategoriaGenero";
            cmbCategoriaGenero.Size = new Size(118, 24);
            cmbCategoriaGenero.TabIndex = 26;
            cmbCategoriaGenero.ValueMember = "Value";
            // 
            // lblCategoriaGenero
            // 
            lblCategoriaGenero.AutoSize = true;
            lblCategoriaGenero.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoriaGenero.ForeColor = Color.White;
            lblCategoriaGenero.Location = new Point(252, 90);
            lblCategoriaGenero.Name = "lblCategoriaGenero";
            lblCategoriaGenero.Size = new Size(54, 17);
            lblCategoriaGenero.TabIndex = 25;
            lblCategoriaGenero.Text = "Género:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.CalendarFont = new Font("Inter", 9F);
            dtpFechaFin.Enabled = false;
            dtpFechaFin.Font = new Font("Inter", 9F);
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(152, 215);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(267, 22);
            dtpFechaFin.TabIndex = 24;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.CalendarFont = new Font("Inter", 9F);
            dtpFechaInicio.Enabled = false;
            dtpFechaInicio.Font = new Font("Inter", 9F);
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(152, 183);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(267, 22);
            dtpFechaInicio.TabIndex = 23;
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.LightGray;
            cmbEstado.DisplayMember = "Text";
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(131, 123);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(299, 24);
            cmbEstado.TabIndex = 22;
            cmbEstado.ValueMember = "Value";
            // 
            // cmbCategoriaEtaria
            // 
            cmbCategoriaEtaria.BackColor = Color.LightGray;
            cmbCategoriaEtaria.DisplayMember = "Text";
            cmbCategoriaEtaria.FlatStyle = FlatStyle.Flat;
            cmbCategoriaEtaria.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategoriaEtaria.FormattingEnabled = true;
            cmbCategoriaEtaria.Location = new Point(131, 88);
            cmbCategoriaEtaria.Name = "cmbCategoriaEtaria";
            cmbCategoriaEtaria.Size = new Size(100, 24);
            cmbCategoriaEtaria.TabIndex = 21;
            cmbCategoriaEtaria.ValueMember = "Value";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Font = new Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.ForeColor = Color.Black;
            txtNombre.Location = new Point(131, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(299, 16);
            txtNombre.TabIndex = 15;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaFin.ForeColor = Color.White;
            lblFechaFin.Location = new Point(45, 217);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(67, 17);
            lblFechaFin.TabIndex = 13;
            lblFechaFin.Text = "Fecha Fin:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaInicio.ForeColor = Color.White;
            lblFechaInicio.Location = new Point(45, 186);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(80, 17);
            lblFechaInicio.TabIndex = 12;
            lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(45, 123);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(52, 17);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado:";
            // 
            // lblCategoriaEtaria
            // 
            lblCategoriaEtaria.AutoSize = true;
            lblCategoriaEtaria.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoriaEtaria.ForeColor = Color.White;
            lblCategoriaEtaria.Location = new Point(45, 90);
            lblCategoriaEtaria.Name = "lblCategoriaEtaria";
            lblCategoriaEtaria.Size = new Size(69, 17);
            lblCategoriaEtaria.TabIndex = 10;
            lblCategoriaEtaria.Text = "Categoría:";
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnio.ForeColor = Color.White;
            lblAnio.Location = new Point(45, 60);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(35, 17);
            lblAnio.TabIndex = 9;
            lblAnio.Text = "Año:";
            // 
            // lblFiltrarPorAno
            // 
            lblFiltrarPorAno.AutoSize = true;
            lblFiltrarPorAno.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFiltrarPorAno.ForeColor = Color.White;
            lblFiltrarPorAno.Location = new Point(45, 31);
            lblFiltrarPorAno.Name = "lblFiltrarPorAno";
            lblFiltrarPorAno.Size = new Size(59, 17);
            lblFiltrarPorAno.TabIndex = 8;
            lblFiltrarPorAno.Text = "Nombre:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnCancelar);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Location = new Point(25, 403);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(474, 58);
            pnlBotones.TabIndex = 34;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(30, 41, 59);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(345, 11);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(5, 0, 0, 0);
            btnCancelar.Size = new Size(126, 35);
            btnCancelar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnCancelar.TabIndex = 30;
            btnCancelar.TabStop = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(30, 41, 59);
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.Location = new Point(221, 11);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(5, 0, 0, 0);
            btnGuardar.Size = new Size(124, 35);
            btnGuardar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnGuardar.TabIndex = 29;
            btnGuardar.TabStop = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // EditarTorneoVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 33, 55);
            ClientSize = new Size(530, 483);
            Controls.Add(pnlBotones);
            Controls.Add(pnlDatos);
            Controls.Add(pnlTituloVista);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "EditarTorneoVista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Formulario para torneo";
            Load += EditarTorneoVista_Load;
            pnlTituloVista.ResumeLayout(false);
            pnlTituloVista.PerformLayout();
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAno).EndInit();
            pnlBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTituloVista;
        private Panel pnlDatos;
        private Panel pnlBotones;
        private Label lblFormulario;
        private PictureBox btnCancelar;
        private PictureBox btnGuardar;
        private Label lblCategoriaEtaria;
        private Label lblAnio;
        private Label lblFiltrarPorAno;
        private Label lblFechaFin;
        private Label lblFechaInicio;
        private Label lblEstado;
        private TextBox txtNombre;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpFechaInicio;
        private ComboBox cmbEstado;
        private ComboBox cmbCategoriaEtaria;
        private ComboBox cmbCategoriaGenero;
        private Label lblCategoriaGenero;
        private NumericUpDown numAno;
        private CheckBox chkFechaInicio;
        private CheckBox chkFechaFin;
    }
}