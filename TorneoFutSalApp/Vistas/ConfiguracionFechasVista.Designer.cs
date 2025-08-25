namespace TorneoFutSalApp.Vistas
{
    partial class ConfiguracionFechasVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfiguracionFechasVista));
            pnlTituloVista = new Panel();
            lblFormulario = new Label();
            pnlDatos = new Panel();
            numMinutosEntreEncuentros = new NumericUpDown();
            label1 = new Label();
            numDiasEntreJornadas = new NumericUpDown();
            dtpHoraInicio = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            lblHoraInicio = new Label();
            lblFechaInicio = new Label();
            lblDiasEntreJornadas = new Label();
            pnlBotones = new Panel();
            btnCancelar = new PictureBox();
            btnAceptar = new PictureBox();
            pnlTituloVista.SuspendLayout();
            pnlDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMinutosEntreEncuentros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiasEntreJornadas).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnAceptar).BeginInit();
            SuspendLayout();
            // 
            // pnlTituloVista
            // 
            pnlTituloVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlTituloVista.Controls.Add(lblFormulario);
            pnlTituloVista.Location = new Point(28, 29);
            pnlTituloVista.Name = "pnlTituloVista";
            pnlTituloVista.Size = new Size(474, 70);
            pnlTituloVista.TabIndex = 33;
            // 
            // lblFormulario
            // 
            lblFormulario.AutoSize = true;
            lblFormulario.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormulario.ForeColor = Color.White;
            lblFormulario.Location = new Point(29, 22);
            lblFormulario.Name = "lblFormulario";
            lblFormulario.Size = new Size(273, 27);
            lblFormulario.TabIndex = 4;
            lblFormulario.Text = "Configurar Fecha y Horarios";
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(30, 41, 59);
            pnlDatos.Controls.Add(numMinutosEntreEncuentros);
            pnlDatos.Controls.Add(label1);
            pnlDatos.Controls.Add(numDiasEntreJornadas);
            pnlDatos.Controls.Add(dtpHoraInicio);
            pnlDatos.Controls.Add(dtpFechaInicio);
            pnlDatos.Controls.Add(lblHoraInicio);
            pnlDatos.Controls.Add(lblFechaInicio);
            pnlDatos.Controls.Add(lblDiasEntreJornadas);
            pnlDatos.Location = new Point(28, 128);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(474, 238);
            pnlDatos.TabIndex = 34;
            // 
            // numMinutosEntreEncuentros
            // 
            numMinutosEntreEncuentros.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numMinutosEntreEncuentros.Location = new Point(216, 172);
            numMinutosEntreEncuentros.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numMinutosEntreEncuentros.Name = "numMinutosEntreEncuentros";
            numMinutosEntreEncuentros.Size = new Size(207, 23);
            numMinutosEntreEncuentros.TabIndex = 29;
            numMinutosEntreEncuentros.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(51, 173);
            label1.Name = "label1";
            label1.Size = new Size(159, 17);
            label1.TabIndex = 28;
            label1.Text = "Minutos entre encuentros:";
            // 
            // numDiasEntreJornadas
            // 
            numDiasEntreJornadas.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numDiasEntreJornadas.Location = new Point(216, 126);
            numDiasEntreJornadas.Name = "numDiasEntreJornadas";
            numDiasEntreJornadas.Size = new Size(207, 23);
            numDiasEntreJornadas.TabIndex = 27;
            numDiasEntreJornadas.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CalendarFont = new Font("Inter", 9F);
            dtpHoraInicio.Enabled = false;
            dtpHoraInicio.Font = new Font("Inter", 9F);
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(216, 81);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(207, 22);
            dtpHoraInicio.TabIndex = 24;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.CalendarFont = new Font("Inter", 9F);
            dtpFechaInicio.Font = new Font("Inter", 9F);
            dtpFechaInicio.Format = DateTimePickerFormat.Custom;
            dtpFechaInicio.Location = new Point(216, 39);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(207, 22);
            dtpFechaInicio.TabIndex = 2;
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraInicio.ForeColor = Color.White;
            lblHoraInicio.Location = new Point(51, 84);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(73, 17);
            lblHoraInicio.TabIndex = 13;
            lblHoraInicio.Text = "Hora Inicio:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaInicio.ForeColor = Color.White;
            lblFechaInicio.Location = new Point(51, 44);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(80, 17);
            lblFechaInicio.TabIndex = 12;
            lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // lblDiasEntreJornadas
            // 
            lblDiasEntreJornadas.AutoSize = true;
            lblDiasEntreJornadas.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiasEntreJornadas.ForeColor = Color.White;
            lblDiasEntreJornadas.Location = new Point(51, 126);
            lblDiasEntreJornadas.Name = "lblDiasEntreJornadas";
            lblDiasEntreJornadas.Size = new Size(125, 17);
            lblDiasEntreJornadas.TabIndex = 9;
            lblDiasEntreJornadas.Text = "Días entre jornadas:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnCancelar);
            pnlBotones.Controls.Add(btnAceptar);
            pnlBotones.Location = new Point(28, 385);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(474, 58);
            pnlBotones.TabIndex = 35;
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
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(30, 41, 59);
            btnAceptar.Image = (Image)resources.GetObject("btnAceptar.Image");
            btnAceptar.Location = new Point(215, 11);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Padding = new Padding(5, 0, 0, 0);
            btnAceptar.Size = new Size(124, 35);
            btnAceptar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnAceptar.TabIndex = 29;
            btnAceptar.TabStop = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // ConfiguracionFechasVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 33, 55);
            ClientSize = new Size(530, 464);
            Controls.Add(pnlBotones);
            Controls.Add(pnlDatos);
            Controls.Add(pnlTituloVista);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ConfiguracionFechasVista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuración Manual de Horarios";
            Load += ConfiguracionFechasVista_Load;
            pnlTituloVista.ResumeLayout(false);
            pnlTituloVista.PerformLayout();
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMinutosEntreEncuentros).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiasEntreJornadas).EndInit();
            pnlBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnAceptar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTituloVista;
        private Label lblFormulario;
        private Panel pnlDatos;
        private NumericUpDown numDiasEntreJornadas;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpFechaInicio;
        private Label lblHoraInicio;
        private Label lblFechaInicio;
        private Label lblDiasEntreJornadas;
        private NumericUpDown numMinutosEntreEncuentros;
        private Label label1;
        private Panel pnlBotones;
        private PictureBox btnCancelar;
        private PictureBox btnAceptar;
    }
}