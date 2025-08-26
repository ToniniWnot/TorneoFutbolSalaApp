namespace TorneoFutSalApp.Vistas
{
    partial class GestionReportesEstadisticasVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionReportesEstadisticasVista));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlInformacionVista = new Panel();
            btnAplicarFiltro = new PictureBox();
            lblNombreEquipoVisita = new Label();
            nudTopGoleadores = new NumericUpDown();
            cmbEquipos = new ComboBox();
            lblEquipo = new Label();
            cmbTorneos = new ComboBox();
            lblTorneo = new Label();
            lblTituloVista = new Label();
            panel1 = new Panel();
            pnlBotones = new Panel();
            btnRefrescar = new PictureBox();
            lblCantidadMonetariaTotalSanciones = new Label();
            lblTotalGoles = new Label();
            lblTotalEncuentros = new Label();
            lblTotalEquipos = new Label();
            tabDetalles = new TabControl();
            tbpTablaPosiciones = new TabPage();
            pnlTablaPosiciones = new Panel();
            dgvTablaPosiciones = new DataGridView();
            tbpTopGoleadores = new TabPage();
            pnlTopGoleadores = new Panel();
            dgvTopGoleadores = new DataGridView();
            tbpSanciones = new TabPage();
            btnEfectuarPagoSanción = new PictureBox();
            pnlSanciones = new Panel();
            dgvSanciones = new DataGridView();
            tbpResumen = new TabPage();
            pnlResumen = new Panel();
            dgvResumen = new DataGridView();
            pnlInformacionVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnAplicarFiltro).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTopGoleadores).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).BeginInit();
            tabDetalles.SuspendLayout();
            tbpTablaPosiciones.SuspendLayout();
            pnlTablaPosiciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTablaPosiciones).BeginInit();
            tbpTopGoleadores.SuspendLayout();
            pnlTopGoleadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopGoleadores).BeginInit();
            tbpSanciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnEfectuarPagoSanción).BeginInit();
            pnlSanciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanciones).BeginInit();
            tbpResumen.SuspendLayout();
            pnlResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResumen).BeginInit();
            SuspendLayout();
            // 
            // pnlInformacionVista
            // 
            pnlInformacionVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacionVista.Controls.Add(btnAplicarFiltro);
            pnlInformacionVista.Controls.Add(lblNombreEquipoVisita);
            pnlInformacionVista.Controls.Add(nudTopGoleadores);
            pnlInformacionVista.Controls.Add(cmbEquipos);
            pnlInformacionVista.Controls.Add(lblEquipo);
            pnlInformacionVista.Controls.Add(cmbTorneos);
            pnlInformacionVista.Controls.Add(lblTorneo);
            pnlInformacionVista.Controls.Add(lblTituloVista);
            pnlInformacionVista.Location = new Point(30, 29);
            pnlInformacionVista.Name = "pnlInformacionVista";
            pnlInformacionVista.Size = new Size(740, 170);
            pnlInformacionVista.TabIndex = 3;
            // 
            // btnAplicarFiltro
            // 
            btnAplicarFiltro.BackColor = Color.FromArgb(30, 41, 59);
            btnAplicarFiltro.Image = (Image)resources.GetObject("btnAplicarFiltro.Image");
            btnAplicarFiltro.Location = new Point(602, 108);
            btnAplicarFiltro.Name = "btnAplicarFiltro";
            btnAplicarFiltro.Size = new Size(115, 35);
            btnAplicarFiltro.SizeMode = PictureBoxSizeMode.AutoSize;
            btnAplicarFiltro.TabIndex = 28;
            btnAplicarFiltro.TabStop = false;
            btnAplicarFiltro.Click += BtnAplicarFiltro_Click;
            // 
            // lblNombreEquipoVisita
            // 
            lblNombreEquipoVisita.AutoSize = true;
            lblNombreEquipoVisita.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreEquipoVisita.ForeColor = Color.White;
            lblNombreEquipoVisita.Location = new Point(40, 118);
            lblNombreEquipoVisita.Name = "lblNombreEquipoVisita";
            lblNombreEquipoVisita.Size = new Size(42, 22);
            lblNombreEquipoVisita.TabIndex = 38;
            lblNombreEquipoVisita.Text = "Top:";
            // 
            // nudTopGoleadores
            // 
            nudTopGoleadores.Enabled = false;
            nudTopGoleadores.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudTopGoleadores.Location = new Point(110, 118);
            nudTopGoleadores.Name = "nudTopGoleadores";
            nudTopGoleadores.Size = new Size(161, 25);
            nudTopGoleadores.TabIndex = 37;
            // 
            // cmbEquipos
            // 
            cmbEquipos.BackColor = Color.LightGray;
            cmbEquipos.DisplayMember = "Text";
            cmbEquipos.FlatStyle = FlatStyle.Flat;
            cmbEquipos.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEquipos.FormattingEnabled = true;
            cmbEquipos.Location = new Point(364, 67);
            cmbEquipos.Name = "cmbEquipos";
            cmbEquipos.Size = new Size(161, 24);
            cmbEquipos.TabIndex = 36;
            cmbEquipos.ValueMember = "Value";
            cmbEquipos.SelectedIndexChanged += CmbEquipos_SelectedIndexChanged;
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipo.ForeColor = Color.White;
            lblEquipo.Location = new Point(294, 67);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(64, 22);
            lblEquipo.TabIndex = 35;
            lblEquipo.Text = "Equipo:";
            // 
            // cmbTorneos
            // 
            cmbTorneos.BackColor = Color.LightGray;
            cmbTorneos.DisplayMember = "Text";
            cmbTorneos.FlatStyle = FlatStyle.Flat;
            cmbTorneos.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTorneos.FormattingEnabled = true;
            cmbTorneos.Location = new Point(110, 65);
            cmbTorneos.Name = "cmbTorneos";
            cmbTorneos.Size = new Size(161, 24);
            cmbTorneos.TabIndex = 34;
            cmbTorneos.ValueMember = "Value";
            cmbTorneos.SelectedIndexChanged += CmbTorneos_SelectedIndexChanged;
            // 
            // lblTorneo
            // 
            lblTorneo.AutoSize = true;
            lblTorneo.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTorneo.ForeColor = Color.White;
            lblTorneo.Location = new Point(40, 65);
            lblTorneo.Name = "lblTorneo";
            lblTorneo.Size = new Size(66, 22);
            lblTorneo.TabIndex = 33;
            lblTorneo.Text = "Torneo:";
            // 
            // lblTituloVista
            // 
            lblTituloVista.AutoSize = true;
            lblTituloVista.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloVista.ForeColor = Color.White;
            lblTituloVista.Location = new Point(19, 17);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(225, 27);
            lblTituloVista.TabIndex = 3;
            lblTituloVista.Text = "Estadísticas y reportes";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 41, 59);
            panel1.Location = new Point(30, 227);
            panel1.Name = "panel1";
            panel1.Size = new Size(740, 260);
            panel1.TabIndex = 4;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnRefrescar);
            pnlBotones.Controls.Add(lblCantidadMonetariaTotalSanciones);
            pnlBotones.Controls.Add(lblTotalGoles);
            pnlBotones.Controls.Add(lblTotalEncuentros);
            pnlBotones.Controls.Add(lblTotalEquipos);
            pnlBotones.Location = new Point(30, 514);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(740, 122);
            pnlBotones.TabIndex = 10;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.FromArgb(30, 41, 59);
            btnRefrescar.Image = (Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new Point(40, 69);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(125, 35);
            btnRefrescar.SizeMode = PictureBoxSizeMode.AutoSize;
            btnRefrescar.TabIndex = 43;
            btnRefrescar.TabStop = false;
            btnRefrescar.Click += BtnRefrescar_Click;
            // 
            // lblCantidadMonetariaTotalSanciones
            // 
            lblCantidadMonetariaTotalSanciones.AutoSize = true;
            lblCantidadMonetariaTotalSanciones.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidadMonetariaTotalSanciones.ForeColor = Color.White;
            lblCantidadMonetariaTotalSanciones.Location = new Point(565, 26);
            lblCantidadMonetariaTotalSanciones.Name = "lblCantidadMonetariaTotalSanciones";
            lblCantidadMonetariaTotalSanciones.Size = new Size(122, 22);
            lblCantidadMonetariaTotalSanciones.TabIndex = 46;
            lblCantidadMonetariaTotalSanciones.Text = "TotalSanciones";
            // 
            // lblTotalGoles
            // 
            lblTotalGoles.AutoSize = true;
            lblTotalGoles.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalGoles.ForeColor = Color.White;
            lblTotalGoles.Location = new Point(406, 26);
            lblTotalGoles.Name = "lblTotalGoles";
            lblTotalGoles.Size = new Size(87, 22);
            lblTotalGoles.TabIndex = 45;
            lblTotalGoles.Text = "TotalGoles";
            // 
            // lblTotalEncuentros
            // 
            lblTotalEncuentros.AutoSize = true;
            lblTotalEncuentros.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEncuentros.ForeColor = Color.White;
            lblTotalEncuentros.Location = new Point(209, 26);
            lblTotalEncuentros.Name = "lblTotalEncuentros";
            lblTotalEncuentros.Size = new Size(128, 22);
            lblTotalEncuentros.TabIndex = 44;
            lblTotalEncuentros.Text = "TotalEncuentros";
            // 
            // lblTotalEquipos
            // 
            lblTotalEquipos.AutoSize = true;
            lblTotalEquipos.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEquipos.ForeColor = Color.White;
            lblTotalEquipos.Location = new Point(40, 26);
            lblTotalEquipos.Name = "lblTotalEquipos";
            lblTotalEquipos.Size = new Size(103, 22);
            lblTotalEquipos.TabIndex = 43;
            lblTotalEquipos.Text = "TotalEquipos";
            // 
            // tabDetalles
            // 
            tabDetalles.Controls.Add(tbpTablaPosiciones);
            tabDetalles.Controls.Add(tbpTopGoleadores);
            tabDetalles.Controls.Add(tbpSanciones);
            tabDetalles.Controls.Add(tbpResumen);
            tabDetalles.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabDetalles.Location = new Point(30, 227);
            tabDetalles.Name = "tabDetalles";
            tabDetalles.SelectedIndex = 0;
            tabDetalles.Size = new Size(740, 260);
            tabDetalles.TabIndex = 1;
            // 
            // tbpTablaPosiciones
            // 
            tbpTablaPosiciones.Controls.Add(pnlTablaPosiciones);
            tbpTablaPosiciones.Location = new Point(4, 26);
            tbpTablaPosiciones.Name = "tbpTablaPosiciones";
            tbpTablaPosiciones.Padding = new Padding(3);
            tbpTablaPosiciones.Size = new Size(732, 230);
            tbpTablaPosiciones.TabIndex = 0;
            tbpTablaPosiciones.Text = "Tabla de posiciones";
            tbpTablaPosiciones.UseVisualStyleBackColor = true;
            // 
            // pnlTablaPosiciones
            // 
            pnlTablaPosiciones.BackColor = Color.FromArgb(15, 23, 42);
            pnlTablaPosiciones.Controls.Add(dgvTablaPosiciones);
            pnlTablaPosiciones.Location = new Point(0, 0);
            pnlTablaPosiciones.Name = "pnlTablaPosiciones";
            pnlTablaPosiciones.Size = new Size(732, 294);
            pnlTablaPosiciones.TabIndex = 0;
            // 
            // dgvTablaPosiciones
            // 
            dgvTablaPosiciones.AllowUserToAddRows = false;
            dgvTablaPosiciones.AllowUserToDeleteRows = false;
            dgvTablaPosiciones.AllowUserToResizeColumns = false;
            dgvTablaPosiciones.AllowUserToResizeRows = false;
            dgvTablaPosiciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTablaPosiciones.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvTablaPosiciones.BorderStyle = BorderStyle.None;
            dgvTablaPosiciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTablaPosiciones.EnableHeadersVisualStyles = false;
            dgvTablaPosiciones.GridColor = Color.FromArgb(29, 41, 61);
            dgvTablaPosiciones.Location = new Point(0, 0);
            dgvTablaPosiciones.MultiSelect = false;
            dgvTablaPosiciones.Name = "dgvTablaPosiciones";
            dgvTablaPosiciones.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle1.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTablaPosiciones.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTablaPosiciones.RowHeadersVisible = false;
            dgvTablaPosiciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTablaPosiciones.Size = new Size(732, 230);
            dgvTablaPosiciones.TabIndex = 5;
            // 
            // tbpTopGoleadores
            // 
            tbpTopGoleadores.Controls.Add(pnlTopGoleadores);
            tbpTopGoleadores.Location = new Point(4, 26);
            tbpTopGoleadores.Name = "tbpTopGoleadores";
            tbpTopGoleadores.Padding = new Padding(3);
            tbpTopGoleadores.Size = new Size(732, 230);
            tbpTopGoleadores.TabIndex = 1;
            tbpTopGoleadores.Text = "Top Goleadores";
            tbpTopGoleadores.UseVisualStyleBackColor = true;
            // 
            // pnlTopGoleadores
            // 
            pnlTopGoleadores.BackColor = Color.FromArgb(15, 23, 42);
            pnlTopGoleadores.Controls.Add(dgvTopGoleadores);
            pnlTopGoleadores.Location = new Point(0, -2);
            pnlTopGoleadores.Name = "pnlTopGoleadores";
            pnlTopGoleadores.Size = new Size(733, 297);
            pnlTopGoleadores.TabIndex = 1;
            // 
            // dgvTopGoleadores
            // 
            dgvTopGoleadores.AllowUserToAddRows = false;
            dgvTopGoleadores.AllowUserToDeleteRows = false;
            dgvTopGoleadores.AllowUserToResizeColumns = false;
            dgvTopGoleadores.AllowUserToResizeRows = false;
            dgvTopGoleadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopGoleadores.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvTopGoleadores.BorderStyle = BorderStyle.None;
            dgvTopGoleadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopGoleadores.EnableHeadersVisualStyles = false;
            dgvTopGoleadores.GridColor = Color.FromArgb(29, 41, 61);
            dgvTopGoleadores.Location = new Point(0, 1);
            dgvTopGoleadores.MultiSelect = false;
            dgvTopGoleadores.Name = "dgvTopGoleadores";
            dgvTopGoleadores.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle2.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTopGoleadores.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTopGoleadores.RowHeadersVisible = false;
            dgvTopGoleadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopGoleadores.Size = new Size(732, 294);
            dgvTopGoleadores.TabIndex = 6;
            // 
            // tbpSanciones
            // 
            tbpSanciones.BackColor = Color.FromArgb(30, 41, 59);
            tbpSanciones.Controls.Add(btnEfectuarPagoSanción);
            tbpSanciones.Controls.Add(pnlSanciones);
            tbpSanciones.Location = new Point(4, 26);
            tbpSanciones.Name = "tbpSanciones";
            tbpSanciones.Size = new Size(732, 230);
            tbpSanciones.TabIndex = 2;
            tbpSanciones.Text = "Sanciones";
            // 
            // btnEfectuarPagoSanción
            // 
            btnEfectuarPagoSanción.BackColor = Color.FromArgb(30, 41, 59);
            btnEfectuarPagoSanción.Image = (Image)resources.GetObject("btnEfectuarPagoSanción.Image");
            btnEfectuarPagoSanción.Location = new Point(14, 184);
            btnEfectuarPagoSanción.Name = "btnEfectuarPagoSanción";
            btnEfectuarPagoSanción.Size = new Size(200, 35);
            btnEfectuarPagoSanción.SizeMode = PictureBoxSizeMode.AutoSize;
            btnEfectuarPagoSanción.TabIndex = 47;
            btnEfectuarPagoSanción.TabStop = false;
            btnEfectuarPagoSanción.Click += BtnEfectuarPagoSancion_Click;
            // 
            // pnlSanciones
            // 
            pnlSanciones.BackColor = Color.FromArgb(15, 23, 42);
            pnlSanciones.Controls.Add(dgvSanciones);
            pnlSanciones.Location = new Point(0, -2);
            pnlSanciones.Name = "pnlSanciones";
            pnlSanciones.Size = new Size(732, 177);
            pnlSanciones.TabIndex = 1;
            // 
            // dgvSanciones
            // 
            dgvSanciones.AllowUserToAddRows = false;
            dgvSanciones.AllowUserToDeleteRows = false;
            dgvSanciones.AllowUserToResizeColumns = false;
            dgvSanciones.AllowUserToResizeRows = false;
            dgvSanciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanciones.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvSanciones.BorderStyle = BorderStyle.None;
            dgvSanciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanciones.EnableHeadersVisualStyles = false;
            dgvSanciones.GridColor = Color.FromArgb(29, 41, 61);
            dgvSanciones.Location = new Point(0, 3);
            dgvSanciones.MultiSelect = false;
            dgvSanciones.Name = "dgvSanciones";
            dgvSanciones.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle3.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvSanciones.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvSanciones.RowHeadersVisible = false;
            dgvSanciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanciones.Size = new Size(732, 171);
            dgvSanciones.TabIndex = 6;
            // 
            // tbpResumen
            // 
            tbpResumen.Controls.Add(pnlResumen);
            tbpResumen.Location = new Point(4, 26);
            tbpResumen.Name = "tbpResumen";
            tbpResumen.Size = new Size(732, 230);
            tbpResumen.TabIndex = 3;
            tbpResumen.Text = "Resumen";
            tbpResumen.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(15, 23, 42);
            pnlResumen.Controls.Add(dgvResumen);
            pnlResumen.Location = new Point(0, -1);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(733, 297);
            pnlResumen.TabIndex = 2;
            // 
            // dgvResumen
            // 
            dgvResumen.AllowUserToAddRows = false;
            dgvResumen.AllowUserToDeleteRows = false;
            dgvResumen.AllowUserToResizeColumns = false;
            dgvResumen.AllowUserToResizeRows = false;
            dgvResumen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResumen.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvResumen.BorderStyle = BorderStyle.None;
            dgvResumen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResumen.EnableHeadersVisualStyles = false;
            dgvResumen.GridColor = Color.FromArgb(29, 41, 61);
            dgvResumen.Location = new Point(0, 1);
            dgvResumen.MultiSelect = false;
            dgvResumen.Name = "dgvResumen";
            dgvResumen.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle4.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvResumen.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvResumen.RowHeadersVisible = false;
            dgvResumen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResumen.Size = new Size(732, 294);
            dgvResumen.TabIndex = 6;
            // 
            // GestionReportesEstadisticasVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            Controls.Add(tabDetalles);
            Controls.Add(pnlBotones);
            Controls.Add(panel1);
            Controls.Add(pnlInformacionVista);
            Name = "GestionReportesEstadisticasVista";
            Size = new Size(800, 664);
            Load += GestionReportesEstadisticasVista_Load;
            pnlInformacionVista.ResumeLayout(false);
            pnlInformacionVista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnAplicarFiltro).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTopGoleadores).EndInit();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).EndInit();
            tabDetalles.ResumeLayout(false);
            tbpTablaPosiciones.ResumeLayout(false);
            pnlTablaPosiciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTablaPosiciones).EndInit();
            tbpTopGoleadores.ResumeLayout(false);
            pnlTopGoleadores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopGoleadores).EndInit();
            tbpSanciones.ResumeLayout(false);
            tbpSanciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnEfectuarPagoSanción).EndInit();
            pnlSanciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSanciones).EndInit();
            tbpResumen.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResumen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacionVista;
        private Label lblTituloVista;
        private Panel panel1;
        private Panel pnlBotones;
        private ComboBox cmbEquipos;
        private Label lblEquipo;
        private ComboBox cmbTorneos;
        private Label lblTorneo;
        private Label lblNombreEquipoVisita;
        private NumericUpDown nudTopGoleadores;
        private PictureBox btnAplicarFiltro;
        private TabControl tabDetalles;
        private TabPage tbpTablaPosiciones;
        private Panel pnlTablaPosiciones;
        private DataGridView dgvTablaPosiciones;
        private TabPage tbpTopGoleadores;
        private Panel pnlTopGoleadores;
        private TabPage tbpSanciones;
        private Panel pnlSanciones;
        private TabPage tbpResumen;
        private Panel pnlResumen;
        private Label lblTotalEquipos;
        private DataGridView dgvTopGoleadores;
        private DataGridView dgvSanciones;
        private DataGridView dgvResumen;
        private Label lblTotalEncuentros;
        private PictureBox btnRefrescar;
        private Label lblCantidadMonetariaTotalSanciones;
        private Label lblTotalGoles;
        private PictureBox btnEfectuarPagoSanción;
    }
}
