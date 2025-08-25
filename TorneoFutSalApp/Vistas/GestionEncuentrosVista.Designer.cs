namespace TorneoFutSalApp.Vistas
{
    partial class GestionEncuentrosVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionEncuentrosVista));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlInformacionVista = new Panel();
            btnRefrescar = new PictureBox();
            lblTituloVista = new Label();
            lblNombreArbitro = new Label();
            pnlTabla = new Panel();
            cmbFiltroEstado = new ComboBox();
            btnAplicarFiltros = new PictureBox();
            lblEstado = new Label();
            dgvEncuentros = new DataGridView();
            pnlBotones = new Panel();
            btnAbrirEncuentro = new PictureBox();
            pnlInformacionVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).BeginInit();
            pnlTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnAplicarFiltros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEncuentros).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnAbrirEncuentro).BeginInit();
            SuspendLayout();
            // 
            // pnlInformacionVista
            // 
            pnlInformacionVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacionVista.Controls.Add(btnRefrescar);
            pnlInformacionVista.Controls.Add(lblTituloVista);
            pnlInformacionVista.Location = new Point(31, 31);
            pnlInformacionVista.Name = "pnlInformacionVista";
            pnlInformacionVista.Size = new Size(740, 69);
            pnlInformacionVista.TabIndex = 2;
            pnlInformacionVista.Paint += pnlInformacionVista_Paint;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.FromArgb(30, 41, 59);
            btnRefrescar.Image = (Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new Point(671, 17);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Padding = new Padding(5, 0, 0, 0);
            btnRefrescar.Size = new Size(49, 35);
            btnRefrescar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnRefrescar.TabIndex = 33;
            btnRefrescar.TabStop = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // lblTituloVista
            // 
            lblTituloVista.AutoSize = true;
            lblTituloVista.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloVista.ForeColor = Color.White;
            lblTituloVista.Location = new Point(19, 17);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(224, 27);
            lblTituloVista.TabIndex = 3;
            lblTituloVista.Text = "Encuentros Asignados";
            // 
            // lblNombreArbitro
            // 
            lblNombreArbitro.AutoSize = true;
            lblNombreArbitro.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreArbitro.ForeColor = Color.White;
            lblNombreArbitro.Location = new Point(23, 19);
            lblNombreArbitro.Name = "lblNombreArbitro";
            lblNombreArbitro.Size = new Size(150, 22);
            lblNombreArbitro.TabIndex = 8;
            lblNombreArbitro.Text = "nombre_del_arbitro";
            // 
            // pnlTabla
            // 
            pnlTabla.BackColor = Color.FromArgb(30, 41, 59);
            pnlTabla.Controls.Add(cmbFiltroEstado);
            pnlTabla.Controls.Add(btnAplicarFiltros);
            pnlTabla.Controls.Add(lblEstado);
            pnlTabla.Controls.Add(lblNombreArbitro);
            pnlTabla.Controls.Add(dgvEncuentros);
            pnlTabla.Location = new Point(31, 128);
            pnlTabla.Name = "pnlTabla";
            pnlTabla.Size = new Size(740, 417);
            pnlTabla.TabIndex = 9;
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.BackColor = Color.LightGray;
            cmbFiltroEstado.DisplayMember = "Text";
            cmbFiltroEstado.FlatStyle = FlatStyle.Flat;
            cmbFiltroEstado.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(480, 18);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(110, 24);
            cmbFiltroEstado.TabIndex = 32;
            cmbFiltroEstado.ValueMember = "Value";
            // 
            // btnAplicarFiltros
            // 
            btnAplicarFiltros.BackColor = Color.FromArgb(30, 41, 59);
            btnAplicarFiltros.Image = (Image)resources.GetObject("btnAplicarFiltros.Image");
            btnAplicarFiltros.Location = new Point(596, 13);
            btnAplicarFiltros.Name = "btnAplicarFiltros";
            btnAplicarFiltros.Padding = new Padding(5, 0, 0, 0);
            btnAplicarFiltros.Size = new Size(122, 35);
            btnAplicarFiltros.SizeMode = PictureBoxSizeMode.CenterImage;
            btnAplicarFiltros.TabIndex = 31;
            btnAplicarFiltros.TabStop = false;
            btnAplicarFiltros.Click += btnAplicarFiltros_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(410, 18);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(64, 22);
            lblEstado.TabIndex = 30;
            lblEstado.Text = "Estado:";
            // 
            // dgvEncuentros
            // 
            dgvEncuentros.AllowUserToAddRows = false;
            dgvEncuentros.AllowUserToDeleteRows = false;
            dgvEncuentros.AllowUserToResizeColumns = false;
            dgvEncuentros.AllowUserToResizeRows = false;
            dgvEncuentros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEncuentros.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvEncuentros.BorderStyle = BorderStyle.None;
            dgvEncuentros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEncuentros.EnableHeadersVisualStyles = false;
            dgvEncuentros.GridColor = Color.FromArgb(29, 41, 61);
            dgvEncuentros.Location = new Point(22, 62);
            dgvEncuentros.MultiSelect = false;
            dgvEncuentros.Name = "dgvEncuentros";
            dgvEncuentros.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 41, 61);
            dataGridViewCellStyle1.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEncuentros.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEncuentros.RowHeadersVisible = false;
            dgvEncuentros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEncuentros.Size = new Size(696, 333);
            dgvEncuentros.TabIndex = 5;
            dgvEncuentros.SelectionChanged += dgvEncuentros_SelectionChanged;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnAbrirEncuentro);
            pnlBotones.Location = new Point(31, 572);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(740, 63);
            pnlBotones.TabIndex = 9;
            // 
            // btnAbrirEncuentro
            // 
            btnAbrirEncuentro.BackColor = Color.FromArgb(30, 41, 59);
            btnAbrirEncuentro.Image = (Image)resources.GetObject("btnAbrirEncuentro.Image");
            btnAbrirEncuentro.Location = new Point(19, 14);
            btnAbrirEncuentro.Name = "btnAbrirEncuentro";
            btnAbrirEncuentro.Padding = new Padding(5, 0, 0, 0);
            btnAbrirEncuentro.Size = new Size(162, 35);
            btnAbrirEncuentro.SizeMode = PictureBoxSizeMode.AutoSize;
            btnAbrirEncuentro.TabIndex = 27;
            btnAbrirEncuentro.TabStop = false;
            btnAbrirEncuentro.Click += btnAbrirEncuentro_Click;
            // 
            // GestionEncuentrosVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            Controls.Add(pnlBotones);
            Controls.Add(pnlTabla);
            Controls.Add(pnlInformacionVista);
            Name = "GestionEncuentrosVista";
            Size = new Size(800, 664);
            Load += GestionEncuentrosVista_Load;
            pnlInformacionVista.ResumeLayout(false);
            pnlInformacionVista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).EndInit();
            pnlTabla.ResumeLayout(false);
            pnlTabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnAplicarFiltros).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEncuentros).EndInit();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnAbrirEncuentro).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacionVista;
        private ComboBox cmbFiltroAnio;
        private PictureBox btnRefrescar;
        private Label lblNombreArbitro;
        private Label lblTituloVista;
        private Panel pnlTabla;
        private DataGridView dgvEncuentros;
        private Panel pnlBotones;
        private PictureBox btnAbrirEncuentro;
        private ComboBox cmbFiltroEstado;
        private PictureBox btnAplicarFiltros;
        private Label lblEstado;
    }
}
