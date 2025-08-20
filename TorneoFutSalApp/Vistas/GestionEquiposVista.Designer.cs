namespace TorneoFutSalApp.Vistas
{
    partial class GestionEquiposVista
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionEquiposVista));
            pnlInformacionVista = new Panel();
            lblDatos = new Label();
            lblActivo = new Label();
            chkActivo = new CheckBox();
            lblFechaInscripcion = new Label();
            dtpFechaInscripcion = new DateTimePicker();
            txtLugarOrigen = new TextBox();
            lblLugarDeOrigen = new Label();
            txtNombre = new TextBox();
            cmbTorneos = new ComboBox();
            lblEquipo = new Label();
            lblNombre = new Label();
            lblTituloVista = new Label();
            pnlTabla = new Panel();
            dgvEquipos = new DataGridView();
            pnlBotones = new Panel();
            btnCancelar = new PictureBox();
            btnEliminar = new PictureBox();
            btnGuardar = new PictureBox();
            btnRefrescar = new PictureBox();
            pnlTitulo = new Panel();
            pnlInformacionVista.SuspendLayout();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).BeginInit();
            pnlTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlInformacionVista
            // 
            pnlInformacionVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacionVista.Controls.Add(lblDatos);
            pnlInformacionVista.Controls.Add(lblActivo);
            pnlInformacionVista.Controls.Add(chkActivo);
            pnlInformacionVista.Controls.Add(lblFechaInscripcion);
            pnlInformacionVista.Controls.Add(dtpFechaInscripcion);
            pnlInformacionVista.Controls.Add(txtLugarOrigen);
            pnlInformacionVista.Controls.Add(lblLugarDeOrigen);
            pnlInformacionVista.Controls.Add(txtNombre);
            pnlInformacionVista.Controls.Add(cmbTorneos);
            pnlInformacionVista.Controls.Add(lblEquipo);
            pnlInformacionVista.Controls.Add(lblNombre);
            pnlInformacionVista.Location = new Point(29, 97);
            pnlInformacionVista.Name = "pnlInformacionVista";
            pnlInformacionVista.Size = new Size(556, 257);
            pnlInformacionVista.TabIndex = 2;
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatos.ForeColor = Color.White;
            lblDatos.Location = new Point(48, 20);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(56, 23);
            lblDatos.TabIndex = 37;
            lblDatos.Text = "Datos";
            // 
            // lblActivo
            // 
            lblActivo.AutoSize = true;
            lblActivo.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActivo.ForeColor = Color.White;
            lblActivo.Location = new Point(83, 206);
            lblActivo.Name = "lblActivo";
            lblActivo.Size = new Size(62, 22);
            lblActivo.TabIndex = 36;
            lblActivo.Text = "Activo:";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(232, 215);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(15, 14);
            chkActivo.TabIndex = 35;
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblFechaInscripcion
            // 
            lblFechaInscripcion.AutoSize = true;
            lblFechaInscripcion.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaInscripcion.ForeColor = Color.White;
            lblFechaInscripcion.Location = new Point(83, 170);
            lblFechaInscripcion.Name = "lblFechaInscripcion";
            lblFechaInscripcion.Size = new Size(143, 22);
            lblFechaInscripcion.TabIndex = 34;
            lblFechaInscripcion.Text = "Fecha inscripción:";
            // 
            // dtpFechaInscripcion
            // 
            dtpFechaInscripcion.CalendarFont = new Font("Inter", 9F);
            dtpFechaInscripcion.Font = new Font("Inter", 9F);
            dtpFechaInscripcion.Format = DateTimePickerFormat.Short;
            dtpFechaInscripcion.Location = new Point(232, 172);
            dtpFechaInscripcion.Name = "dtpFechaInscripcion";
            dtpFechaInscripcion.Size = new Size(211, 22);
            dtpFechaInscripcion.TabIndex = 33;
            // 
            // txtLugarOrigen
            // 
            txtLugarOrigen.BackColor = Color.White;
            txtLugarOrigen.BorderStyle = BorderStyle.None;
            txtLugarOrigen.Font = new Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLugarOrigen.ForeColor = Color.Black;
            txtLugarOrigen.Location = new Point(232, 136);
            txtLugarOrigen.Name = "txtLugarOrigen";
            txtLugarOrigen.Size = new Size(211, 16);
            txtLugarOrigen.TabIndex = 32;
            txtLugarOrigen.TextChanged += txtLugarOrigen_TextChanged;
            // 
            // lblLugarDeOrigen
            // 
            lblLugarDeOrigen.AutoSize = true;
            lblLugarDeOrigen.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLugarDeOrigen.ForeColor = Color.White;
            lblLugarDeOrigen.Location = new Point(83, 130);
            lblLugarDeOrigen.Name = "lblLugarDeOrigen";
            lblLugarDeOrigen.Size = new Size(128, 22);
            lblLugarDeOrigen.TabIndex = 31;
            lblLugarDeOrigen.Text = "Lugar de origen:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Font = new Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.ForeColor = Color.Black;
            txtNombre.Location = new Point(232, 102);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(211, 16);
            txtNombre.TabIndex = 30;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // cmbTorneos
            // 
            cmbTorneos.BackColor = Color.LightGray;
            cmbTorneos.DisplayMember = "Text";
            cmbTorneos.FlatStyle = FlatStyle.Flat;
            cmbTorneos.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTorneos.FormattingEnabled = true;
            cmbTorneos.Location = new Point(232, 61);
            cmbTorneos.Name = "cmbTorneos";
            cmbTorneos.Size = new Size(211, 24);
            cmbTorneos.TabIndex = 29;
            cmbTorneos.ValueMember = "Value";
            cmbTorneos.SelectedIndexChanged += CmbTorneos_SelectedIndexChanged;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipo.ForeColor = Color.White;
            lblEquipo.Location = new Point(83, 59);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(66, 22);
            lblEquipo.TabIndex = 8;
            lblEquipo.Text = "Torneo:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(83, 96);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(73, 22);
            lblNombre.TabIndex = 7;
            lblNombre.Text = "Nombre:";
            // 
            // lblTituloVista
            // 
            lblTituloVista.AutoSize = true;
            lblTituloVista.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloVista.ForeColor = Color.White;
            lblTituloVista.Location = new Point(13, 8);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(191, 27);
            lblTituloVista.TabIndex = 3;
            lblTituloVista.Text = "Gestión de Equipos";
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.FromArgb(30, 41, 59);
            pnlTabla.Controls.Add(dgvEquipos);
            pnlTabla.Location = new Point(29, 380);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Size = new Size(740, 253);
            pnlTabla.TabIndex = 42;
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.AllowUserToResizeColumns = false;
            dgvEquipos.AllowUserToResizeRows = false;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvEquipos.BorderStyle = BorderStyle.None;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.EnableHeadersVisualStyles = false;
            dgvEquipos.GridColor = Color.FromArgb(29, 41, 61);
            dgvEquipos.Location = new Point(22, 23);
            dgvEquipos.MultiSelect = false;
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle2.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvEquipos.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEquipos.RowHeadersVisible = false;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.Size = new Size(696, 207);
            dgvEquipos.TabIndex = 5;
            dgvEquipos.CellClick += DgvEquipos_CellClick;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnCancelar);
            pnlBotones.Controls.Add(btnEliminar);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Controls.Add(btnRefrescar);
            pnlBotones.Location = new Point(612, 33);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(157, 321);
            pnlBotones.TabIndex = 44;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(30, 41, 59);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(18, 170);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(5, 0, 0, 0);
            btnCancelar.Size = new Size(126, 47);
            btnCancelar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnCancelar.TabIndex = 38;
            btnCancelar.TabStop = false;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(30, 41, 59);
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.Location = new Point(18, 117);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Padding = new Padding(5, 0, 0, 0);
            btnEliminar.Size = new Size(126, 47);
            btnEliminar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnEliminar.TabIndex = 40;
            btnEliminar.TabStop = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(30, 41, 59);
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.Location = new Point(18, 64);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(5, 0, 0, 0);
            btnGuardar.Size = new Size(126, 47);
            btnGuardar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnGuardar.TabIndex = 39;
            btnGuardar.TabStop = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.FromArgb(30, 41, 59);
            btnRefrescar.Image = (Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new Point(18, 11);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Padding = new Padding(5, 0, 0, 0);
            btnRefrescar.Size = new Size(126, 47);
            btnRefrescar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnRefrescar.TabIndex = 41;
            btnRefrescar.TabStop = false;
            btnRefrescar.Click += BtnRefrescar_Click;
            // 
            // pnlTitulo
            // 
            pnlTitulo.BackColor = Color.FromArgb(30, 41, 59);
            pnlTitulo.Controls.Add(lblTituloVista);
            pnlTitulo.Location = new Point(29, 30);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(556, 45);
            pnlTitulo.TabIndex = 45;
            // 
            // GestionEquiposVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            Controls.Add(pnlTitulo);
            Controls.Add(pnlBotones);
            Controls.Add(pnlTabla);
            Controls.Add(pnlInformacionVista);
            Name = "GestionEquiposVista";
            Size = new Size(800, 664);
            Load += GestionEquiposVista_Load;
            pnlInformacionVista.ResumeLayout(false);
            pnlInformacionVista.PerformLayout();
            pnlTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            pnlBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).EndInit();
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacionVista;
        private ComboBox cmbTorneos;
        private Label lblEquipo;
        private Label lblNombre;
        private Label lblTituloVista;
        private TextBox txtNombre;
        private TextBox txtLugarOrigen;
        private Label lblLugarDeOrigen;
        private Label lblFechaInscripcion;
        private DateTimePicker dtpFechaInscripcion;
        private CheckBox chkActivo;
        private Label lblActivo;
        private Panel pnlTabla;
        private DataGridView dgvEquipos;
        private Panel pnlBotones;
        private PictureBox btnCancelar;
        private PictureBox btnEliminar;
        private PictureBox btnGuardar;
        private PictureBox btnRefrescar;
        private Label lblDatos;
        private Panel pnlTitulo;
    }
}
