namespace TorneoFutSalApp.Vistas
{
    partial class GestionJugadoresVista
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionJugadoresVista));
            pnlInformacionVista = new Panel();
            lblTituloVista = new Label();
            dgvJugadores = new DataGridView();
            btnRefrescar = new PictureBox();
            btnEliminar = new PictureBox();
            btnGuardar = new PictureBox();
            btnCancelar = new PictureBox();
            lblActivo = new Label();
            chkActivo = new CheckBox();
            lblFechaNacimiento = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            txtCedula = new TextBox();
            cmbEquipos = new ComboBox();
            lblEquipo = new Label();
            lblNombre = new Label();
            txtNombreCompleto = new TextBox();
            lblNombreCompleto = new Label();
            cmbPosicion = new ComboBox();
            lblPosicionJugador = new Label();
            numNumeroJugador = new NumericUpDown();
            label1 = new Label();
            pnlBotones = new Panel();
            pnlDatos = new Panel();
            lblDatos = new Label();
            pnlInformacionVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJugadores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNumeroJugador).BeginInit();
            pnlBotones.SuspendLayout();
            pnlDatos.SuspendLayout();
            SuspendLayout();
            // 
            // pnlInformacionVista
            // 
            pnlInformacionVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacionVista.Controls.Add(lblTituloVista);
            pnlInformacionVista.Controls.Add(dgvJugadores);
            pnlInformacionVista.Location = new Point(28, 30);
            pnlInformacionVista.Name = "pnlInformacionVista";
            pnlInformacionVista.Size = new Size(740, 280);
            pnlInformacionVista.TabIndex = 3;
            // 
            // lblTituloVista
            // 
            lblTituloVista.AutoSize = true;
            lblTituloVista.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloVista.ForeColor = Color.White;
            lblTituloVista.Location = new Point(19, 17);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(215, 27);
            lblTituloVista.TabIndex = 3;
            lblTituloVista.Text = "Gestión de Jugadores";
            // 
            // dgvJugadores
            // 
            dgvJugadores.AllowUserToAddRows = false;
            dgvJugadores.AllowUserToDeleteRows = false;
            dgvJugadores.AllowUserToResizeColumns = false;
            dgvJugadores.AllowUserToResizeRows = false;
            dgvJugadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvJugadores.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvJugadores.BorderStyle = BorderStyle.None;
            dgvJugadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJugadores.EnableHeadersVisualStyles = false;
            dgvJugadores.GridColor = Color.FromArgb(29, 41, 61);
            dgvJugadores.Location = new Point(22, 74);
            dgvJugadores.MultiSelect = false;
            dgvJugadores.Name = "dgvJugadores";
            dgvJugadores.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle1.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvJugadores.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvJugadores.RowHeadersVisible = false;
            dgvJugadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJugadores.Size = new Size(696, 184);
            dgvJugadores.TabIndex = 5;
            dgvJugadores.CellClick += DgvJugadores_CellClick;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.FromArgb(30, 41, 59);
            btnRefrescar.Image = (Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new Point(19, 11);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Padding = new Padding(5, 0, 0, 0);
            btnRefrescar.Size = new Size(126, 47);
            btnRefrescar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnRefrescar.TabIndex = 41;
            btnRefrescar.TabStop = false;
            btnRefrescar.Click += BtnRefrescar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(30, 41, 59);
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.Location = new Point(19, 117);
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
            btnGuardar.Location = new Point(19, 64);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(5, 0, 0, 0);
            btnGuardar.Size = new Size(126, 47);
            btnGuardar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnGuardar.TabIndex = 39;
            btnGuardar.TabStop = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(30, 41, 59);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(19, 170);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(5, 0, 0, 0);
            btnCancelar.Size = new Size(126, 47);
            btnCancelar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnCancelar.TabIndex = 38;
            btnCancelar.TabStop = false;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // lblActivo
            // 
            lblActivo.AutoSize = true;
            lblActivo.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActivo.ForeColor = Color.White;
            lblActivo.Location = new Point(49, 258);
            lblActivo.Name = "lblActivo";
            lblActivo.Size = new Size(62, 22);
            lblActivo.TabIndex = 36;
            lblActivo.Text = "Activo:";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(227, 264);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(15, 14);
            chkActivo.TabIndex = 35;
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaNacimiento.ForeColor = Color.White;
            lblFechaNacimiento.Location = new Point(49, 146);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(144, 22);
            lblFechaNacimiento.TabIndex = 34;
            lblFechaNacimiento.Text = "Fecha nacimiento:";
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.CalendarFont = new Font("Inter", 9F);
            dtpFechaNacimiento.Font = new Font("Inter", 9F);
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(227, 148);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(261, 22);
            dtpFechaNacimiento.TabIndex = 33;
            // 
            // txtCedula
            // 
            txtCedula.BackColor = Color.White;
            txtCedula.BorderStyle = BorderStyle.None;
            txtCedula.Font = new Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCedula.ForeColor = Color.Black;
            txtCedula.Location = new Point(227, 86);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(261, 16);
            txtCedula.TabIndex = 30;
            txtCedula.TextChanged += txtCedula_TextChanged;
            // 
            // cmbEquipos
            // 
            cmbEquipos.BackColor = Color.LightGray;
            cmbEquipos.DisplayMember = "Text";
            cmbEquipos.FlatStyle = FlatStyle.Flat;
            cmbEquipos.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEquipos.FormattingEnabled = true;
            cmbEquipos.Location = new Point(227, 47);
            cmbEquipos.Name = "cmbEquipos";
            cmbEquipos.Size = new Size(261, 24);
            cmbEquipos.TabIndex = 29;
            cmbEquipos.ValueMember = "Value";
            cmbEquipos.SelectedIndexChanged += CmbEquipos_SelectedIndexChanged;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipo.ForeColor = Color.White;
            lblEquipo.Location = new Point(49, 45);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(64, 22);
            lblEquipo.TabIndex = 8;
            lblEquipo.Text = "Equipo:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(49, 80);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(66, 22);
            lblNombre.TabIndex = 7;
            lblNombre.Text = "Cédula:";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.BackColor = Color.White;
            txtNombreCompleto.BorderStyle = BorderStyle.None;
            txtNombreCompleto.Font = new Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreCompleto.ForeColor = Color.Black;
            txtNombreCompleto.Location = new Point(227, 117);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(261, 16);
            txtNombreCompleto.TabIndex = 43;
            txtNombreCompleto.TextChanged += txtNombreCompleto_TextChanged;
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreCompleto.ForeColor = Color.White;
            lblNombreCompleto.Location = new Point(49, 111);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(145, 22);
            lblNombreCompleto.TabIndex = 42;
            lblNombreCompleto.Text = "Nombre completo:";
            // 
            // cmbPosicion
            // 
            cmbPosicion.BackColor = Color.LightGray;
            cmbPosicion.DisplayMember = "Text";
            cmbPosicion.FlatStyle = FlatStyle.Flat;
            cmbPosicion.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPosicion.FormattingEnabled = true;
            cmbPosicion.Location = new Point(227, 186);
            cmbPosicion.Name = "cmbPosicion";
            cmbPosicion.Size = new Size(261, 24);
            cmbPosicion.TabIndex = 45;
            cmbPosicion.ValueMember = "Value";
            // 
            // lblPosicionJugador
            // 
            lblPosicionJugador.AutoSize = true;
            lblPosicionJugador.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPosicionJugador.ForeColor = Color.White;
            lblPosicionJugador.Location = new Point(49, 185);
            lblPosicionJugador.Name = "lblPosicionJugador";
            lblPosicionJugador.Size = new Size(77, 22);
            lblPosicionJugador.TabIndex = 44;
            lblPosicionJugador.Text = "Posición:";
            // 
            // numNumeroJugador
            // 
            numNumeroJugador.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numNumeroJugador.Location = new Point(227, 226);
            numNumeroJugador.Name = "numNumeroJugador";
            numNumeroJugador.Size = new Size(261, 23);
            numNumeroJugador.TabIndex = 46;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(49, 224);
            label1.Name = "label1";
            label1.Size = new Size(73, 22);
            label1.TabIndex = 47;
            label1.Text = "Número:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnCancelar);
            pnlBotones.Controls.Add(btnEliminar);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Controls.Add(btnRefrescar);
            pnlBotones.Location = new Point(610, 340);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(158, 295);
            pnlBotones.TabIndex = 43;
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(30, 41, 59);
            pnlDatos.Controls.Add(lblDatos);
            pnlDatos.Controls.Add(label1);
            pnlDatos.Controls.Add(cmbEquipos);
            pnlDatos.Controls.Add(numNumeroJugador);
            pnlDatos.Controls.Add(lblNombre);
            pnlDatos.Controls.Add(cmbPosicion);
            pnlDatos.Controls.Add(lblEquipo);
            pnlDatos.Controls.Add(lblPosicionJugador);
            pnlDatos.Controls.Add(txtCedula);
            pnlDatos.Controls.Add(txtNombreCompleto);
            pnlDatos.Controls.Add(dtpFechaNacimiento);
            pnlDatos.Controls.Add(lblNombreCompleto);
            pnlDatos.Controls.Add(lblFechaNacimiento);
            pnlDatos.Controls.Add(lblActivo);
            pnlDatos.Controls.Add(chkActivo);
            pnlDatos.Location = new Point(28, 340);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(554, 295);
            pnlDatos.TabIndex = 44;
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Font = new Font("Inter", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatos.ForeColor = Color.White;
            lblDatos.Location = new Point(32, 11);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(56, 23);
            lblDatos.TabIndex = 6;
            lblDatos.Text = "Datos";
            // 
            // GestionJugadoresVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            Controls.Add(pnlDatos);
            Controls.Add(pnlBotones);
            Controls.Add(pnlInformacionVista);
            Name = "GestionJugadoresVista";
            Size = new Size(800, 664);
            Load += GestionJugadoresVista_Load;
            pnlInformacionVista.ResumeLayout(false);
            pnlInformacionVista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJugadores).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNumeroJugador).EndInit();
            pnlBotones.ResumeLayout(false);
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacionVista;
        private PictureBox btnRefrescar;
        private PictureBox btnEliminar;
        private PictureBox btnGuardar;
        private PictureBox btnCancelar;
        private Label lblActivo;
        private CheckBox chkActivo;
        private Label lblFechaNacimiento;
        private DateTimePicker dtpFechaNacimiento;
        private TextBox txtLugarOrigen;
        private Label lblLugarDeOrigen;
        private TextBox txtCedula;
        private ComboBox cmbEquipos;
        private Label lblEquipo;
        private Label lblNombre;
        private Label lblTituloVista;
        private TextBox txtNombreCompleto;
        private Label lblNombreCompleto;
        private ComboBox cmbPosicion;
        private Label lblPosicionJugador;
        private NumericUpDown numNumeroJugador;
        private Label label1;
        private Panel pnlBotones;
        private DataGridView dgvJugadores;
        private Panel pnlDatos;
        private Label lblDatos;
    }
}
