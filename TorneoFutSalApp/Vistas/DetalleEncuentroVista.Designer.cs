namespace TorneoFutSalApp.Vistas
{
    partial class DetalleEncuentroVista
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetalleEncuentroVista));
            pnlInformacion = new Panel();
            lblNombreDelArbitro = new Label();
            lblArbitro = new Label();
            cmbEstadoEncuentro = new ComboBox();
            lblEstadoEncuentro = new Label();
            dtpFechaHoraEncuentro = new DateTimePicker();
            lblFechaYHora = new Label();
            lblNombreEquipoVisita = new Label();
            nudMarcadorEquipoVisita = new NumericUpDown();
            lblVs = new Label();
            nudMarcadorEquipoCasa = new NumericUpDown();
            lblNombreEquipoCasa = new Label();
            lblTitulo = new Label();
            pnlDatos = new Panel();
            tabDetalles = new TabControl();
            tbpJugadoresLocales = new TabPage();
            pnlJugadoresLocal = new Panel();
            dgvJugadoresLocales = new DataGridView();
            tbpJugadoresVisitantes = new TabPage();
            pnlJugadoresVisitantes = new Panel();
            dgvJugadoresVisitantes = new DataGridView();
            tbpEventos = new TabPage();
            pnlEventos = new Panel();
            dgvEventos = new DataGridView();
            pnlBotones = new Panel();
            btnAgregarEvento = new PictureBox();
            btnCancelar = new PictureBox();
            btnGuardar = new PictureBox();
            pnlInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMarcadorEquipoVisita).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMarcadorEquipoCasa).BeginInit();
            pnlDatos.SuspendLayout();
            tabDetalles.SuspendLayout();
            tbpJugadoresLocales.SuspendLayout();
            pnlJugadoresLocal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJugadoresLocales).BeginInit();
            tbpJugadoresVisitantes.SuspendLayout();
            pnlJugadoresVisitantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJugadoresVisitantes).BeginInit();
            tbpEventos.SuspendLayout();
            pnlEventos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEventos).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnAgregarEvento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).BeginInit();
            SuspendLayout();
            // 
            // pnlInformacion
            // 
            pnlInformacion.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacion.Controls.Add(lblNombreDelArbitro);
            pnlInformacion.Controls.Add(lblArbitro);
            pnlInformacion.Controls.Add(cmbEstadoEncuentro);
            pnlInformacion.Controls.Add(lblEstadoEncuentro);
            pnlInformacion.Controls.Add(dtpFechaHoraEncuentro);
            pnlInformacion.Controls.Add(lblFechaYHora);
            pnlInformacion.Controls.Add(lblNombreEquipoVisita);
            pnlInformacion.Controls.Add(nudMarcadorEquipoVisita);
            pnlInformacion.Controls.Add(lblVs);
            pnlInformacion.Controls.Add(nudMarcadorEquipoCasa);
            pnlInformacion.Controls.Add(lblNombreEquipoCasa);
            pnlInformacion.Controls.Add(lblTitulo);
            pnlInformacion.Location = new Point(25, 28);
            pnlInformacion.Name = "pnlInformacion";
            pnlInformacion.Size = new Size(563, 206);
            pnlInformacion.TabIndex = 31;
            // 
            // lblNombreDelArbitro
            // 
            lblNombreDelArbitro.AutoSize = true;
            lblNombreDelArbitro.Font = new Font("Inter", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreDelArbitro.ForeColor = Color.White;
            lblNombreDelArbitro.Location = new Point(101, 164);
            lblNombreDelArbitro.Name = "lblNombreDelArbitro";
            lblNombreDelArbitro.Size = new Size(132, 18);
            lblNombreDelArbitro.TabIndex = 35;
            lblNombreDelArbitro.Text = "nombre_del_arbitro";
            // 
            // lblArbitro
            // 
            lblArbitro.AutoSize = true;
            lblArbitro.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArbitro.ForeColor = Color.White;
            lblArbitro.Location = new Point(30, 160);
            lblArbitro.Name = "lblArbitro";
            lblArbitro.Size = new Size(65, 22);
            lblArbitro.TabIndex = 34;
            lblArbitro.Text = "Árbitro:";
            // 
            // cmbEstadoEncuentro
            // 
            cmbEstadoEncuentro.BackColor = Color.LightGray;
            cmbEstadoEncuentro.DisplayMember = "Text";
            cmbEstadoEncuentro.FlatStyle = FlatStyle.Flat;
            cmbEstadoEncuentro.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstadoEncuentro.FormattingEnabled = true;
            cmbEstadoEncuentro.Location = new Point(390, 114);
            cmbEstadoEncuentro.Name = "cmbEstadoEncuentro";
            cmbEstadoEncuentro.Size = new Size(138, 24);
            cmbEstadoEncuentro.TabIndex = 33;
            cmbEstadoEncuentro.ValueMember = "Value";
            // 
            // lblEstadoEncuentro
            // 
            lblEstadoEncuentro.AutoSize = true;
            lblEstadoEncuentro.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoEncuentro.ForeColor = Color.White;
            lblEstadoEncuentro.Location = new Point(320, 114);
            lblEstadoEncuentro.Name = "lblEstadoEncuentro";
            lblEstadoEncuentro.Size = new Size(64, 22);
            lblEstadoEncuentro.TabIndex = 11;
            lblEstadoEncuentro.Text = "Estado:";
            // 
            // dtpFechaHoraEncuentro
            // 
            dtpFechaHoraEncuentro.CalendarFont = new Font("Inter", 9F);
            dtpFechaHoraEncuentro.Enabled = false;
            dtpFechaHoraEncuentro.Font = new Font("Inter", 9F);
            dtpFechaHoraEncuentro.Format = DateTimePickerFormat.Custom;
            dtpFechaHoraEncuentro.Location = new Point(145, 115);
            dtpFechaHoraEncuentro.Name = "dtpFechaHoraEncuentro";
            dtpFechaHoraEncuentro.Size = new Size(148, 22);
            dtpFechaHoraEncuentro.TabIndex = 10;
            // 
            // lblFechaYHora
            // 
            lblFechaYHora.AutoSize = true;
            lblFechaYHora.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaYHora.ForeColor = Color.White;
            lblFechaYHora.Location = new Point(30, 114);
            lblFechaYHora.Name = "lblFechaYHora";
            lblFechaYHora.Size = new Size(109, 22);
            lblFechaYHora.TabIndex = 9;
            lblFechaYHora.Text = "Fecha y hora:";
            // 
            // lblNombreEquipoVisita
            // 
            lblNombreEquipoVisita.AutoSize = true;
            lblNombreEquipoVisita.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreEquipoVisita.ForeColor = Color.White;
            lblNombreEquipoVisita.Location = new Point(346, 60);
            lblNombreEquipoVisita.Name = "lblNombreEquipoVisita";
            lblNombreEquipoVisita.Size = new Size(73, 22);
            lblNombreEquipoVisita.TabIndex = 8;
            lblNombreEquipoVisita.Text = ":Equipo2";
            // 
            // nudMarcadorEquipoVisita
            // 
            nudMarcadorEquipoVisita.Enabled = false;
            nudMarcadorEquipoVisita.Location = new Point(303, 60);
            nudMarcadorEquipoVisita.Name = "nudMarcadorEquipoVisita";
            nudMarcadorEquipoVisita.Size = new Size(35, 23);
            nudMarcadorEquipoVisita.TabIndex = 7;
            // 
            // lblVs
            // 
            lblVs.AutoSize = true;
            lblVs.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVs.ForeColor = Color.White;
            lblVs.Location = new Point(277, 60);
            lblVs.Name = "lblVs";
            lblVs.Size = new Size(16, 22);
            lblVs.TabIndex = 6;
            lblVs.Text = "|";
            // 
            // nudMarcadorEquipoCasa
            // 
            nudMarcadorEquipoCasa.Enabled = false;
            nudMarcadorEquipoCasa.Location = new Point(229, 60);
            nudMarcadorEquipoCasa.Name = "nudMarcadorEquipoCasa";
            nudMarcadorEquipoCasa.Size = new Size(35, 23);
            nudMarcadorEquipoCasa.TabIndex = 5;
            // 
            // lblNombreEquipoCasa
            // 
            lblNombreEquipoCasa.AutoSize = true;
            lblNombreEquipoCasa.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreEquipoCasa.ForeColor = Color.White;
            lblNombreEquipoCasa.Location = new Point(40, 61);
            lblNombreEquipoCasa.Name = "lblNombreEquipoCasa";
            lblNombreEquipoCasa.Size = new Size(69, 22);
            lblNombreEquipoCasa.TabIndex = 4;
            lblNombreEquipoCasa.Text = "Equipo1:";
            lblNombreEquipoCasa.TextAlign = ContentAlignment.TopRight;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(158, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(256, 27);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Información del encuentro";
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(30, 41, 59);
            pnlDatos.Controls.Add(tabDetalles);
            pnlDatos.Location = new Point(25, 256);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(563, 228);
            pnlDatos.TabIndex = 36;
            // 
            // tabDetalles
            // 
            tabDetalles.Controls.Add(tbpJugadoresLocales);
            tabDetalles.Controls.Add(tbpJugadoresVisitantes);
            tabDetalles.Controls.Add(tbpEventos);
            tabDetalles.Location = new Point(3, 3);
            tabDetalles.Name = "tabDetalles";
            tabDetalles.SelectedIndex = 0;
            tabDetalles.Size = new Size(557, 222);
            tabDetalles.TabIndex = 0;
            // 
            // tbpJugadoresLocales
            // 
            tbpJugadoresLocales.Controls.Add(pnlJugadoresLocal);
            tbpJugadoresLocales.Location = new Point(4, 24);
            tbpJugadoresLocales.Name = "tbpJugadoresLocales";
            tbpJugadoresLocales.Padding = new Padding(3);
            tbpJugadoresLocales.Size = new Size(549, 194);
            tbpJugadoresLocales.TabIndex = 0;
            tbpJugadoresLocales.Text = "Jugadores Locales";
            tbpJugadoresLocales.UseVisualStyleBackColor = true;
            // 
            // pnlJugadoresLocal
            // 
            pnlJugadoresLocal.BackColor = Color.FromArgb(15, 23, 42);
            pnlJugadoresLocal.Controls.Add(dgvJugadoresLocales);
            pnlJugadoresLocal.Location = new Point(0, 0);
            pnlJugadoresLocal.Name = "pnlJugadoresLocal";
            pnlJugadoresLocal.Size = new Size(549, 198);
            pnlJugadoresLocal.TabIndex = 0;
            // 
            // dgvJugadoresLocales
            // 
            dgvJugadoresLocales.AllowUserToAddRows = false;
            dgvJugadoresLocales.AllowUserToDeleteRows = false;
            dgvJugadoresLocales.AllowUserToResizeColumns = false;
            dgvJugadoresLocales.AllowUserToResizeRows = false;
            dgvJugadoresLocales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvJugadoresLocales.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvJugadoresLocales.BorderStyle = BorderStyle.None;
            dgvJugadoresLocales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJugadoresLocales.EnableHeadersVisualStyles = false;
            dgvJugadoresLocales.GridColor = Color.FromArgb(29, 41, 61);
            dgvJugadoresLocales.Location = new Point(0, 0);
            dgvJugadoresLocales.MultiSelect = false;
            dgvJugadoresLocales.Name = "dgvJugadoresLocales";
            dgvJugadoresLocales.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle1.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvJugadoresLocales.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvJugadoresLocales.RowHeadersVisible = false;
            dgvJugadoresLocales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJugadoresLocales.Size = new Size(549, 194);
            dgvJugadoresLocales.TabIndex = 5;
            dgvJugadoresLocales.SelectionChanged += dgvJugadoresLocales_SelectionChanged;
            // 
            // tbpJugadoresVisitantes
            // 
            tbpJugadoresVisitantes.Controls.Add(pnlJugadoresVisitantes);
            tbpJugadoresVisitantes.Location = new Point(4, 24);
            tbpJugadoresVisitantes.Name = "tbpJugadoresVisitantes";
            tbpJugadoresVisitantes.Padding = new Padding(3);
            tbpJugadoresVisitantes.Size = new Size(549, 194);
            tbpJugadoresVisitantes.TabIndex = 1;
            tbpJugadoresVisitantes.Text = "Jugadores Visitantes";
            tbpJugadoresVisitantes.UseVisualStyleBackColor = true;
            // 
            // pnlJugadoresVisitantes
            // 
            pnlJugadoresVisitantes.BackColor = Color.FromArgb(15, 23, 42);
            pnlJugadoresVisitantes.Controls.Add(dgvJugadoresVisitantes);
            pnlJugadoresVisitantes.Location = new Point(0, -2);
            pnlJugadoresVisitantes.Name = "pnlJugadoresVisitantes";
            pnlJugadoresVisitantes.Size = new Size(549, 198);
            pnlJugadoresVisitantes.TabIndex = 1;
            // 
            // dgvJugadoresVisitantes
            // 
            dgvJugadoresVisitantes.AllowUserToAddRows = false;
            dgvJugadoresVisitantes.AllowUserToDeleteRows = false;
            dgvJugadoresVisitantes.AllowUserToResizeColumns = false;
            dgvJugadoresVisitantes.AllowUserToResizeRows = false;
            dgvJugadoresVisitantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvJugadoresVisitantes.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvJugadoresVisitantes.BorderStyle = BorderStyle.None;
            dgvJugadoresVisitantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJugadoresVisitantes.EnableHeadersVisualStyles = false;
            dgvJugadoresVisitantes.GridColor = Color.FromArgb(29, 41, 61);
            dgvJugadoresVisitantes.Location = new Point(0, 2);
            dgvJugadoresVisitantes.MultiSelect = false;
            dgvJugadoresVisitantes.Name = "dgvJugadoresVisitantes";
            dgvJugadoresVisitantes.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle2.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvJugadoresVisitantes.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvJugadoresVisitantes.RowHeadersVisible = false;
            dgvJugadoresVisitantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJugadoresVisitantes.Size = new Size(549, 194);
            dgvJugadoresVisitantes.TabIndex = 6;
            dgvJugadoresVisitantes.SelectionChanged += dgvJugadoresVisitantes_SelectionChanged;
            // 
            // tbpEventos
            // 
            tbpEventos.BackColor = Color.FromArgb(30, 41, 59);
            tbpEventos.Controls.Add(pnlEventos);
            tbpEventos.Location = new Point(4, 24);
            tbpEventos.Name = "tbpEventos";
            tbpEventos.Size = new Size(549, 194);
            tbpEventos.TabIndex = 2;
            tbpEventos.Text = "Eventos";
            // 
            // pnlEventos
            // 
            pnlEventos.BackColor = Color.FromArgb(15, 23, 42);
            pnlEventos.Controls.Add(dgvEventos);
            pnlEventos.Location = new Point(0, -2);
            pnlEventos.Name = "pnlEventos";
            pnlEventos.Size = new Size(549, 196);
            pnlEventos.TabIndex = 1;
            // 
            // dgvEventos
            // 
            dgvEventos.AllowUserToAddRows = false;
            dgvEventos.AllowUserToDeleteRows = false;
            dgvEventos.AllowUserToResizeColumns = false;
            dgvEventos.AllowUserToResizeRows = false;
            dgvEventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEventos.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvEventos.BorderStyle = BorderStyle.None;
            dgvEventos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEventos.EnableHeadersVisualStyles = false;
            dgvEventos.GridColor = Color.FromArgb(29, 41, 61);
            dgvEventos.Location = new Point(0, 2);
            dgvEventos.MultiSelect = false;
            dgvEventos.Name = "dgvEventos";
            dgvEventos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle3.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvEventos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvEventos.RowHeadersVisible = false;
            dgvEventos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEventos.Size = new Size(549, 194);
            dgvEventos.TabIndex = 6;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnAgregarEvento);
            pnlBotones.Controls.Add(btnCancelar);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Location = new Point(25, 504);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(563, 63);
            pnlBotones.TabIndex = 37;
            // 
            // btnAgregarEvento
            // 
            btnAgregarEvento.BackColor = Color.FromArgb(30, 41, 59);
            btnAgregarEvento.Image = (Image)resources.GetObject("btnAgregarEvento.Image");
            btnAgregarEvento.Location = new Point(271, 14);
            btnAgregarEvento.Name = "btnAgregarEvento";
            btnAgregarEvento.Padding = new Padding(5, 0, 0, 0);
            btnAgregarEvento.Size = new Size(149, 35);
            btnAgregarEvento.SizeMode = PictureBoxSizeMode.AutoSize;
            btnAgregarEvento.TabIndex = 29;
            btnAgregarEvento.TabStop = false;
            btnAgregarEvento.Click += btnAgregarEventos_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(30, 41, 59);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(144, 14);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(5, 0, 0, 0);
            btnCancelar.Size = new Size(130, 35);
            btnCancelar.SizeMode = PictureBoxSizeMode.AutoSize;
            btnCancelar.TabIndex = 28;
            btnCancelar.TabStop = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(30, 41, 59);
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.Location = new Point(19, 14);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(5, 0, 0, 0);
            btnGuardar.Size = new Size(130, 35);
            btnGuardar.SizeMode = PictureBoxSizeMode.AutoSize;
            btnGuardar.TabIndex = 27;
            btnGuardar.TabStop = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // DetalleEncuentroVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(616, 595);
            Controls.Add(pnlBotones);
            Controls.Add(pnlDatos);
            Controls.Add(pnlInformacion);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "DetalleEncuentroVista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detalles del encuentro";
            Load += DetalleEncuentroVista_Load;
            pnlInformacion.ResumeLayout(false);
            pnlInformacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMarcadorEquipoVisita).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMarcadorEquipoCasa).EndInit();
            pnlDatos.ResumeLayout(false);
            tabDetalles.ResumeLayout(false);
            tbpJugadoresLocales.ResumeLayout(false);
            pnlJugadoresLocal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvJugadoresLocales).EndInit();
            tbpJugadoresVisitantes.ResumeLayout(false);
            pnlJugadoresVisitantes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvJugadoresVisitantes).EndInit();
            tbpEventos.ResumeLayout(false);
            pnlEventos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEventos).EndInit();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnAgregarEvento).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacion;
        private Label lblTitulo;
        private Label lblNombreEquipoCasa;
        private Label lblNombreEquipoVisita;
        private NumericUpDown nudMarcadorEquipoVisita;
        private Label lblVs;
        private NumericUpDown nudMarcadorEquipoCasa;
        private Label lblFechaYHora;
        private DateTimePicker dtpFechaHoraEncuentro;
        private Label lblEstadoEncuentro;
        private ComboBox cmbEstadoEncuentro;
        private Label lblNombreDelArbitro;
        private Label lblArbitro;
        private Panel pnlDatos;
        private TabControl tabDetalles;
        private TabPage tbpJugadoresLocales;
        private TabPage tbpJugadoresVisitantes;
        private TabPage tbpEventos;
        private Panel pnlJugadoresLocal;
        private Panel pnlJugadoresVisitantes;
        private Panel pnlEventos;
        private Panel pnlBotones;
        private PictureBox btnGuardar;
        private PictureBox btnCancelar;
        private DataGridView dgvJugadoresLocales;
        private DataGridView dgvJugadoresVisitantes;
        private DataGridView dgvEventos;
        private PictureBox btnAgregarEvento;
    }
}