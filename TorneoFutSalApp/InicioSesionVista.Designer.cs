namespace TorneoFutSalApp
{
    partial class InicioSesionVista
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InicioSesionVista));
            btnIniciarSesion = new PictureBox();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            btnCerrarVentana = new PictureBox();
            pictureBox4 = new PictureBox();
            txtContrasena = new TextBox();
            pictureBox3 = new PictureBox();
            txtUsuario = new TextBox();
            pictureBox6 = new PictureBox();
            pictureBox2 = new PictureBox();
            ptbAppNombre = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)btnIniciarSesion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnCerrarVentana).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbAppNombre).BeginInit();
            SuspendLayout();
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.Cursor = Cursors.Hand;
            btnIniciarSesion.Image = (Image)resources.GetObject("btnIniciarSesion.Image");
            btnIniciarSesion.Location = new Point(124, 366);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(190, 50);
            btnIniciarSesion.SizeMode = PictureBoxSizeMode.StretchImage;
            btnIniciarSesion.TabIndex = 1;
            btnIniciarSesion.TabStop = false;
            btnIniciarSesion.Click += btnIniciarSesion_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(165, 55);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(105, 105);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnCerrarVentana);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(txtContrasena);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(btnIniciarSesion);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(401, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 477);
            panel1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Inter Light", 11.25F);
            label2.ForeColor = Color.FromArgb(156, 163, 175);
            label2.Location = new Point(175, 263);
            label2.Name = "label2";
            label2.Size = new Size(90, 22);
            label2.TabIndex = 11;
            label2.Text = "Contraseña";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter Light", 11.25F);
            label1.ForeColor = Color.FromArgb(156, 163, 175);
            label1.Location = new Point(188, 187);
            label1.Name = "label1";
            label1.Size = new Size(64, 22);
            label1.TabIndex = 10;
            label1.Text = "Usuario";
            // 
            // btnCerrarVentana
            // 
            btnCerrarVentana.Cursor = Cursors.Hand;
            btnCerrarVentana.Image = (Image)resources.GetObject("btnCerrarVentana.Image");
            btnCerrarVentana.Location = new Point(367, 12);
            btnCerrarVentana.Name = "btnCerrarVentana";
            btnCerrarVentana.Size = new Size(20, 20);
            btnCerrarVentana.SizeMode = PictureBoxSizeMode.StretchImage;
            btnCerrarVentana.TabIndex = 9;
            btnCerrarVentana.TabStop = false;
            btnCerrarVentana.Click += btnCerrarVentana_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(30, 41, 59);
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(111, 292);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(24, 23);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.FromArgb(30, 41, 59);
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Cursor = Cursors.IBeam;
            txtContrasena.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContrasena.ForeColor = Color.FromArgb(156, 163, 175);
            txtContrasena.Location = new Point(140, 294);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '•';
            txtContrasena.Size = new Size(181, 19);
            txtContrasena.TabIndex = 6;
            txtContrasena.KeyDown += txtContrasena_KeyDown;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(30, 41, 59);
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(111, 216);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(24, 23);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(30, 41, 59);
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Cursor = Cursors.IBeam;
            txtUsuario.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.ForeColor = Color.FromArgb(156, 163, 175);
            txtUsuario.Location = new Point(140, 219);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(181, 16);
            txtUsuario.TabIndex = 3;
            txtUsuario.KeyDown += txtUsuario_KeyDown;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(105, 286);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(229, 34);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 12;
            pictureBox6.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(105, 210);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(229, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            // 
            // ptbAppNombre
            // 
            ptbAppNombre.Image = (Image)resources.GetObject("ptbAppNombre.Image");
            ptbAppNombre.Location = new Point(-217, -69);
            ptbAppNombre.Name = "ptbAppNombre";
            ptbAppNombre.Size = new Size(658, 646);
            ptbAppNombre.SizeMode = PictureBoxSizeMode.StretchImage;
            ptbAppNombre.TabIndex = 0;
            ptbAppNombre.TabStop = false;
            // 
            // InicioSesionVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(800, 475);
            Controls.Add(ptbAppNombre);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "InicioSesionVista";
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)btnIniciarSesion).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnCerrarVentana).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbAppNombre).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox btnIniciarSesion;
        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox txtUsuario;
        private PictureBox pictureBox4;
        private TextBox txtContrasena;
        private PictureBox pictureBox3;
        private PictureBox ptbAppNombre;
        private PictureBox btnCerrarVentana;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox6;
        private PictureBox pictureBox2;
    }
}
