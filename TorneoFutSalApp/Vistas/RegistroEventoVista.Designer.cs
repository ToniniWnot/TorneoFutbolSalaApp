namespace TorneoFutSalApp.Vistas
{
    partial class RegistroEventoVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistroEventoVista));
            pnlInformacion = new Panel();
            txtDescripcion = new RichTextBox();
            label1 = new Label();
            lblMinuto = new Label();
            nudMinuto = new NumericUpDown();
            lblEvento = new Label();
            txtNombreJugador = new TextBox();
            lblTitulo = new Label();
            cmbTipoEvento = new ComboBox();
            lblNombre = new Label();
            panel1 = new Panel();
            btnCancelar = new PictureBox();
            btnAceptar = new PictureBox();
            pnlInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinuto).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnAceptar).BeginInit();
            SuspendLayout();
            // 
            // pnlInformacion
            // 
            pnlInformacion.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacion.Controls.Add(txtDescripcion);
            pnlInformacion.Controls.Add(label1);
            pnlInformacion.Controls.Add(lblMinuto);
            pnlInformacion.Controls.Add(nudMinuto);
            pnlInformacion.Controls.Add(lblEvento);
            pnlInformacion.Controls.Add(txtNombreJugador);
            pnlInformacion.Controls.Add(lblTitulo);
            pnlInformacion.Controls.Add(cmbTipoEvento);
            pnlInformacion.Controls.Add(lblNombre);
            pnlInformacion.Location = new Point(25, 26);
            pnlInformacion.Name = "pnlInformacion";
            pnlInformacion.Size = new Size(506, 300);
            pnlInformacion.TabIndex = 32;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescripcion.Location = new Point(184, 195);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(238, 70);
            txtDescripcion.TabIndex = 42;
            txtDescripcion.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(72, 193);
            label1.Name = "label1";
            label1.Size = new Size(102, 22);
            label1.TabIndex = 41;
            label1.Text = "Descripción:";
            // 
            // lblMinuto
            // 
            lblMinuto.AutoSize = true;
            lblMinuto.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMinuto.ForeColor = Color.White;
            lblMinuto.Location = new Point(72, 153);
            lblMinuto.Name = "lblMinuto";
            lblMinuto.Size = new Size(65, 22);
            lblMinuto.TabIndex = 40;
            lblMinuto.Text = "Minuto:";
            // 
            // nudMinuto
            // 
            nudMinuto.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudMinuto.Location = new Point(184, 156);
            nudMinuto.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            nudMinuto.Name = "nudMinuto";
            nudMinuto.Size = new Size(238, 22);
            nudMinuto.TabIndex = 39;
            nudMinuto.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEvento.ForeColor = Color.White;
            lblEvento.Location = new Point(72, 112);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(65, 22);
            lblEvento.TabIndex = 38;
            lblEvento.Text = "Evento:";
            // 
            // txtNombreJugador
            // 
            txtNombreJugador.BackColor = Color.White;
            txtNombreJugador.BorderStyle = BorderStyle.None;
            txtNombreJugador.Font = new Font("Inter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreJugador.ForeColor = Color.Black;
            txtNombreJugador.Location = new Point(184, 78);
            txtNombreJugador.Name = "txtNombreJugador";
            txtNombreJugador.ReadOnly = true;
            txtNombreJugador.Size = new Size(238, 16);
            txtNombreJugador.TabIndex = 37;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(156, 27);
            lblTitulo.TabIndex = 36;
            lblTitulo.Text = "Agregar evento";
            // 
            // cmbTipoEvento
            // 
            cmbTipoEvento.BackColor = Color.LightGray;
            cmbTipoEvento.DisplayMember = "Text";
            cmbTipoEvento.FlatStyle = FlatStyle.Flat;
            cmbTipoEvento.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipoEvento.FormattingEnabled = true;
            cmbTipoEvento.Location = new Point(184, 112);
            cmbTipoEvento.Name = "cmbTipoEvento";
            cmbTipoEvento.Size = new Size(238, 24);
            cmbTipoEvento.TabIndex = 35;
            cmbTipoEvento.ValueMember = "Value";
            cmbTipoEvento.SelectedIndexChanged += cmbTipoEvento_SelectedIndexChanged;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(72, 72);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(73, 22);
            lblNombre.TabIndex = 34;
            lblNombre.Text = "Nombre:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 41, 59);
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(btnAceptar);
            panel1.Location = new Point(25, 343);
            panel1.Name = "panel1";
            panel1.Size = new Size(506, 73);
            panel1.TabIndex = 33;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(30, 41, 59);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(150, 20);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(5, 0, 0, 0);
            btnCancelar.Size = new Size(126, 35);
            btnCancelar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnCancelar.TabIndex = 32;
            btnCancelar.TabStop = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(30, 41, 59);
            btnAceptar.Image = (Image)resources.GetObject("btnAceptar.Image");
            btnAceptar.Location = new Point(12, 20);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Padding = new Padding(5, 0, 0, 0);
            btnAceptar.Size = new Size(124, 35);
            btnAceptar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnAceptar.TabIndex = 31;
            btnAceptar.TabStop = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // RegistroEventoVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(555, 438);
            Controls.Add(panel1);
            Controls.Add(pnlInformacion);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "RegistroEventoVista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de evento";
            Load += RegistroEventoVista_Load;
            pnlInformacion.ResumeLayout(false);
            pnlInformacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinuto).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnAceptar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacion;
        private Panel panel1;
        private ComboBox cmbTipoEvento;
        private Label lblNombre;
        private Label lblTitulo;
        private TextBox txtNombreJugador;
        private Label lblEvento;
        private Label label1;
        private Label lblMinuto;
        private NumericUpDown nudMinuto;
        private RichTextBox txtDescripcion;
        private PictureBox btnCancelar;
        private PictureBox btnAceptar;
    }
}