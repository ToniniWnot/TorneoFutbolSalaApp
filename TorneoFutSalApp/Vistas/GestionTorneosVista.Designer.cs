namespace TorneoFutSalApp.Vistas
{
    partial class GestionTorneosVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionTorneosVista));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlInformacionVista = new Panel();
            cmbFiltroEstado = new ComboBox();
            cmbFiltroAnio = new ComboBox();
            btnRefrescar = new PictureBox();
            btnAplicarFiltros = new PictureBox();
            lblEstado = new Label();
            lblFiltrarPorAno = new Label();
            lblTituloVista = new Label();
            pnlTablaDatos = new Panel();
            dgvTorneos = new DataGridView();
            pnlBotones = new Panel();
            btnEliminarJornadas = new PictureBox();
            btnGenerarJornadas = new PictureBox();
            btnEliminar = new PictureBox();
            btnEditarTorneo = new PictureBox();
            btnNuevoTorneo = new PictureBox();
            pnlInformacionVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnAplicarFiltros).BeginInit();
            pnlTablaDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTorneos).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnEliminarJornadas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnGenerarJornadas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEditarTorneo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnNuevoTorneo).BeginInit();
            SuspendLayout();
            // 
            // pnlInformacionVista
            // 
            pnlInformacionVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacionVista.Controls.Add(cmbFiltroEstado);
            pnlInformacionVista.Controls.Add(cmbFiltroAnio);
            pnlInformacionVista.Controls.Add(btnRefrescar);
            pnlInformacionVista.Controls.Add(btnAplicarFiltros);
            pnlInformacionVista.Controls.Add(lblEstado);
            pnlInformacionVista.Controls.Add(lblFiltrarPorAno);
            pnlInformacionVista.Controls.Add(lblTituloVista);
            pnlInformacionVista.Location = new Point(25, 33);
            pnlInformacionVista.Name = "pnlInformacionVista";
            pnlInformacionVista.Size = new Size(740, 120);
            pnlInformacionVista.TabIndex = 1;
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.BackColor = Color.LightGray;
            cmbFiltroEstado.DisplayMember = "Text";
            cmbFiltroEstado.FlatStyle = FlatStyle.Flat;
            cmbFiltroEstado.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(320, 73);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(144, 24);
            cmbFiltroEstado.TabIndex = 29;
            cmbFiltroEstado.ValueMember = "Value";
            // 
            // cmbFiltroAnio
            // 
            cmbFiltroAnio.BackColor = Color.LightGray;
            cmbFiltroAnio.DisplayMember = "Text";
            cmbFiltroAnio.FlatStyle = FlatStyle.Flat;
            cmbFiltroAnio.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbFiltroAnio.FormattingEnabled = true;
            cmbFiltroAnio.Location = new Point(157, 73);
            cmbFiltroAnio.Name = "cmbFiltroAnio";
            cmbFiltroAnio.Size = new Size(84, 24);
            cmbFiltroAnio.TabIndex = 28;
            cmbFiltroAnio.ValueMember = "Value";
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.FromArgb(30, 41, 59);
            btnRefrescar.Image = (Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new Point(598, 68);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Padding = new Padding(5, 0, 0, 0);
            btnRefrescar.Size = new Size(122, 35);
            btnRefrescar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnRefrescar.TabIndex = 27;
            btnRefrescar.TabStop = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnAplicarFiltros
            // 
            btnAplicarFiltros.BackColor = Color.FromArgb(30, 41, 59);
            btnAplicarFiltros.Image = (Image)resources.GetObject("btnAplicarFiltros.Image");
            btnAplicarFiltros.Location = new Point(470, 68);
            btnAplicarFiltros.Name = "btnAplicarFiltros";
            btnAplicarFiltros.Padding = new Padding(5, 0, 0, 0);
            btnAplicarFiltros.Size = new Size(122, 35);
            btnAplicarFiltros.SizeMode = PictureBoxSizeMode.CenterImage;
            btnAplicarFiltros.TabIndex = 26;
            btnAplicarFiltros.TabStop = false;
            btnAplicarFiltros.Click += btnAplicarFiltros_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(250, 73);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(64, 22);
            lblEstado.TabIndex = 8;
            lblEstado.Text = "Estado:";
            // 
            // lblFiltrarPorAno
            // 
            lblFiltrarPorAno.AutoSize = true;
            lblFiltrarPorAno.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFiltrarPorAno.ForeColor = Color.White;
            lblFiltrarPorAno.Location = new Point(37, 73);
            lblFiltrarPorAno.Name = "lblFiltrarPorAno";
            lblFiltrarPorAno.Size = new Size(117, 22);
            lblFiltrarPorAno.TabIndex = 7;
            lblFiltrarPorAno.Text = "Filtrar por año:";
            // 
            // lblTituloVista
            // 
            lblTituloVista.AutoSize = true;
            lblTituloVista.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloVista.ForeColor = Color.White;
            lblTituloVista.Location = new Point(19, 17);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(193, 27);
            lblTituloVista.TabIndex = 3;
            lblTituloVista.Text = "Gestión de Torneos";
            // 
            // pnlTablaDatos
            // 
            pnlTablaDatos.BackColor = Color.FromArgb(30, 41, 59);
            pnlTablaDatos.Controls.Add(dgvTorneos);
            pnlTablaDatos.Location = new Point(25, 173);
            pnlTablaDatos.Name = "pnlTablaDatos";
            pnlTablaDatos.Size = new Size(740, 355);
            pnlTablaDatos.TabIndex = 4;
            // 
            // dgvTorneos
            // 
            dgvTorneos.AllowUserToAddRows = false;
            dgvTorneos.AllowUserToDeleteRows = false;
            dgvTorneos.AllowUserToResizeColumns = false;
            dgvTorneos.AllowUserToResizeRows = false;
            dgvTorneos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTorneos.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvTorneos.BorderStyle = BorderStyle.None;
            dgvTorneos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTorneos.EnableHeadersVisualStyles = false;
            dgvTorneos.GridColor = Color.FromArgb(29, 41, 61);
            dgvTorneos.Location = new Point(19, 24);
            dgvTorneos.MultiSelect = false;
            dgvTorneos.Name = "dgvTorneos";
            dgvTorneos.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle1.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTorneos.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTorneos.RowHeadersVisible = false;
            dgvTorneos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTorneos.Size = new Size(696, 308);
            dgvTorneos.TabIndex = 4;
            dgvTorneos.SelectionChanged += dgvTorneos_SelectionChanged;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnEliminarJornadas);
            pnlBotones.Controls.Add(btnGenerarJornadas);
            pnlBotones.Controls.Add(btnEliminar);
            pnlBotones.Controls.Add(btnEditarTorneo);
            pnlBotones.Controls.Add(btnNuevoTorneo);
            pnlBotones.Location = new Point(25, 549);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(740, 85);
            pnlBotones.TabIndex = 30;
            // 
            // btnEliminarJornadas
            // 
            btnEliminarJornadas.BackColor = Color.FromArgb(30, 41, 59);
            btnEliminarJornadas.Image = (Image)resources.GetObject("btnEliminarJornadas.Image");
            btnEliminarJornadas.Location = new Point(557, 26);
            btnEliminarJornadas.Name = "btnEliminarJornadas";
            btnEliminarJornadas.Padding = new Padding(5, 0, 0, 0);
            btnEliminarJornadas.Size = new Size(168, 35);
            btnEliminarJornadas.SizeMode = PictureBoxSizeMode.CenterImage;
            btnEliminarJornadas.TabIndex = 30;
            btnEliminarJornadas.TabStop = false;
            btnEliminarJornadas.Click += btnEliminarJornadas_Click;
            // 
            // btnGenerarJornadas
            // 
            btnGenerarJornadas.BackColor = Color.FromArgb(30, 41, 59);
            btnGenerarJornadas.Image = (Image)resources.GetObject("btnGenerarJornadas.Image");
            btnGenerarJornadas.Location = new Point(389, 26);
            btnGenerarJornadas.Name = "btnGenerarJornadas";
            btnGenerarJornadas.Padding = new Padding(5, 0, 0, 0);
            btnGenerarJornadas.Size = new Size(168, 35);
            btnGenerarJornadas.SizeMode = PictureBoxSizeMode.CenterImage;
            btnGenerarJornadas.TabIndex = 29;
            btnGenerarJornadas.TabStop = false;
            btnGenerarJornadas.Click += btnGenerarJornadas_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(30, 41, 59);
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.Location = new Point(267, 26);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Padding = new Padding(5, 0, 0, 0);
            btnEliminar.Size = new Size(126, 35);
            btnEliminar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnEliminar.TabIndex = 28;
            btnEliminar.TabStop = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditarTorneo
            // 
            btnEditarTorneo.BackColor = Color.FromArgb(30, 41, 59);
            btnEditarTorneo.Image = (Image)resources.GetObject("btnEditarTorneo.Image");
            btnEditarTorneo.Location = new Point(137, 26);
            btnEditarTorneo.Name = "btnEditarTorneo";
            btnEditarTorneo.Padding = new Padding(5, 0, 0, 0);
            btnEditarTorneo.Size = new Size(122, 35);
            btnEditarTorneo.SizeMode = PictureBoxSizeMode.CenterImage;
            btnEditarTorneo.TabIndex = 27;
            btnEditarTorneo.TabStop = false;
            btnEditarTorneo.Click += btnEditarTorneo_Click;
            // 
            // btnNuevoTorneo
            // 
            btnNuevoTorneo.BackColor = Color.FromArgb(30, 41, 59);
            btnNuevoTorneo.Image = (Image)resources.GetObject("btnNuevoTorneo.Image");
            btnNuevoTorneo.Location = new Point(12, 26);
            btnNuevoTorneo.Name = "btnNuevoTorneo";
            btnNuevoTorneo.Padding = new Padding(5, 0, 0, 0);
            btnNuevoTorneo.Size = new Size(123, 35);
            btnNuevoTorneo.SizeMode = PictureBoxSizeMode.CenterImage;
            btnNuevoTorneo.TabIndex = 26;
            btnNuevoTorneo.TabStop = false;
            btnNuevoTorneo.Click += btnNuevoTorneo_Click;
            // 
            // GestionTorneosVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            Controls.Add(pnlBotones);
            Controls.Add(pnlTablaDatos);
            Controls.Add(pnlInformacionVista);
            Name = "GestionTorneosVista";
            Size = new Size(800, 664);
            Load += GestionTorneosVista_Load;
            pnlInformacionVista.ResumeLayout(false);
            pnlInformacionVista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnAplicarFiltros).EndInit();
            pnlTablaDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTorneos).EndInit();
            pnlBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnEliminarJornadas).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnGenerarJornadas).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEditarTorneo).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnNuevoTorneo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacionVista;
        private Label lblTituloVista;
        private Panel pnlTablaDatos;
        private Label lblEstado;
        private Label lblFiltrarPorAno;
        private PictureBox btnRefrescar;
        private PictureBox btnAplicarFiltros;
        private ComboBox cmbFiltroAnio;
        private ComboBox cmbFiltroEstado;
        private Panel pnlBotones;
        private PictureBox btnEditarTorneo;
        private PictureBox btnNuevoTorneo;
        private PictureBox btnGenerarJornadas;
        private PictureBox btnEliminar;
        private PictureBox btnEliminarJornadas;
        private DataGridView dgvTorneos;
    }
}
