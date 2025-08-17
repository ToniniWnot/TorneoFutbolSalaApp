namespace TorneoFutSalApp.Vistas
{
    partial class GestionUsuariosVista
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionUsuariosVista));
            pnlInformacionVista = new Panel();
            dgvUsuarios = new DataGridView();
            lblTituloVista = new Label();
            pnlDatos = new Panel();
            btnNuevo = new PictureBox();
            chkActivo = new CheckBox();
            cmbRol = new ComboBox();
            txtEmail = new TextBox();
            txtConfirmarContrasena = new TextBox();
            txtContrasena = new TextBox();
            txtNombreCompleto = new TextBox();
            txtNombreUsuario = new TextBox();
            txtUsuarioId = new TextBox();
            lblActivo = new Label();
            label3 = new Label();
            lblEmail = new Label();
            lblNombre = new Label();
            sssss = new Label();
            lblContrasena = new Label();
            lblUsuario = new Label();
            lblId = new Label();
            label1 = new Label();
            pnlBotones = new Panel();
            btnRefrescar = new PictureBox();
            btnCancelar = new PictureBox();
            btnEliminar = new PictureBox();
            btnGuardar = new PictureBox();
            pnlInformacionVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            pnlDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnNuevo).BeginInit();
            pnlBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).BeginInit();
            SuspendLayout();
            // 
            // pnlInformacionVista
            // 
            pnlInformacionVista.BackColor = Color.FromArgb(30, 41, 59);
            pnlInformacionVista.Controls.Add(dgvUsuarios);
            pnlInformacionVista.Controls.Add(lblTituloVista);
            pnlInformacionVista.Location = new Point(32, 32);
            pnlInformacionVista.Name = "pnlInformacionVista";
            pnlInformacionVista.Size = new Size(740, 300);
            pnlInformacionVista.TabIndex = 0;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AllowUserToResizeColumns = false;
            dgvUsuarios.AllowUserToResizeRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.GridColor = Color.FromArgb(29, 41, 61);
            dgvUsuarios.Location = new Point(21, 72);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(696, 205);
            dgvUsuarios.TabIndex = 4;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            // 
            // lblTituloVista
            // 
            lblTituloVista.AutoSize = true;
            lblTituloVista.Font = new Font("Inter", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloVista.ForeColor = Color.White;
            lblTituloVista.Location = new Point(19, 17);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(199, 27);
            lblTituloVista.TabIndex = 3;
            lblTituloVista.Text = "Gestión de Usuarios";
            // 
            // pnlDatos
            // 
            pnlDatos.BackColor = Color.FromArgb(30, 41, 59);
            pnlDatos.Controls.Add(btnNuevo);
            pnlDatos.Controls.Add(chkActivo);
            pnlDatos.Controls.Add(cmbRol);
            pnlDatos.Controls.Add(txtEmail);
            pnlDatos.Controls.Add(txtConfirmarContrasena);
            pnlDatos.Controls.Add(txtContrasena);
            pnlDatos.Controls.Add(txtNombreCompleto);
            pnlDatos.Controls.Add(txtNombreUsuario);
            pnlDatos.Controls.Add(txtUsuarioId);
            pnlDatos.Controls.Add(lblActivo);
            pnlDatos.Controls.Add(label3);
            pnlDatos.Controls.Add(lblEmail);
            pnlDatos.Controls.Add(lblNombre);
            pnlDatos.Controls.Add(sssss);
            pnlDatos.Controls.Add(lblContrasena);
            pnlDatos.Controls.Add(lblUsuario);
            pnlDatos.Controls.Add(lblId);
            pnlDatos.Controls.Add(label1);
            pnlDatos.Location = new Point(32, 349);
            pnlDatos.Name = "pnlDatos";
            pnlDatos.Size = new Size(591, 280);
            pnlDatos.TabIndex = 1;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(30, 41, 59);
            btnNuevo.Image = (Image)resources.GetObject("btnNuevo.Image");
            btnNuevo.Location = new Point(296, 62);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(24, 24);
            btnNuevo.SizeMode = PictureBoxSizeMode.StretchImage;
            btnNuevo.TabIndex = 22;
            btnNuevo.TabStop = false;
            btnNuevo.Click += BtnNuevo_Click;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(403, 151);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(15, 14);
            chkActivo.TabIndex = 21;
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // cmbRol
            // 
            cmbRol.BackColor = Color.LightGray;
            cmbRol.DisplayMember = "Text";
            cmbRol.FlatStyle = FlatStyle.Flat;
            cmbRol.Font = new Font("Inter", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(401, 106);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(164, 24);
            cmbRol.TabIndex = 20;
            cmbRol.ValueMember = "Value";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Inter", 8.25F);
            txtEmail.ForeColor = Color.Black;
            txtEmail.Location = new Point(401, 68);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(164, 14);
            txtEmail.TabIndex = 19;
            // 
            // txtConfirmarContrasena
            // 
            txtConfirmarContrasena.BackColor = Color.White;
            txtConfirmarContrasena.BorderStyle = BorderStyle.None;
            txtConfirmarContrasena.Font = new Font("Inter", 8.25F);
            txtConfirmarContrasena.ForeColor = Color.Black;
            txtConfirmarContrasena.Location = new Point(186, 238);
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.PasswordChar = '•';
            txtConfirmarContrasena.Size = new Size(134, 14);
            txtConfirmarContrasena.TabIndex = 18;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.White;
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Font = new Font("Inter", 8.25F);
            txtContrasena.ForeColor = Color.Black;
            txtContrasena.Location = new Point(126, 193);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '•';
            txtContrasena.Size = new Size(194, 14);
            txtContrasena.TabIndex = 17;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.BackColor = Color.White;
            txtNombreCompleto.BorderStyle = BorderStyle.None;
            txtNombreCompleto.Font = new Font("Inter", 8.25F);
            txtNombreCompleto.ForeColor = Color.Black;
            txtNombreCompleto.Location = new Point(163, 152);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(157, 14);
            txtNombreCompleto.TabIndex = 16;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.BackColor = Color.White;
            txtNombreUsuario.BorderStyle = BorderStyle.None;
            txtNombreUsuario.Font = new Font("Inter", 8.25F);
            txtNombreUsuario.ForeColor = Color.Black;
            txtNombreUsuario.Location = new Point(104, 111);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(216, 14);
            txtNombreUsuario.TabIndex = 15;
            // 
            // txtUsuarioId
            // 
            txtUsuarioId.BackColor = Color.White;
            txtUsuarioId.BorderStyle = BorderStyle.None;
            txtUsuarioId.Enabled = false;
            txtUsuarioId.Font = new Font("Inter", 8.25F);
            txtUsuarioId.ForeColor = Color.Black;
            txtUsuarioId.Location = new Point(133, 68);
            txtUsuarioId.Name = "txtUsuarioId";
            txtUsuarioId.ReadOnly = true;
            txtUsuarioId.Size = new Size(157, 14);
            txtUsuarioId.TabIndex = 14;
            // 
            // lblActivo
            // 
            lblActivo.AutoSize = true;
            lblActivo.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActivo.ForeColor = Color.White;
            lblActivo.Location = new Point(352, 148);
            lblActivo.Name = "lblActivo";
            lblActivo.Size = new Size(49, 17);
            lblActivo.TabIndex = 13;
            lblActivo.Text = "Activo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(352, 108);
            label3.Name = "label3";
            label3.Size = new Size(30, 17);
            label3.TabIndex = 12;
            label3.Text = "Rol:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(352, 65);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(43, 17);
            lblEmail.TabIndex = 11;
            lblEmail.Text = "Email:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(41, 148);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(116, 17);
            lblNombre.TabIndex = 10;
            lblNombre.Text = "Nombre completo:";
            // 
            // sssss
            // 
            sssss.AutoSize = true;
            sssss.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            sssss.ForeColor = Color.White;
            sssss.Location = new Point(41, 235);
            sssss.Name = "sssss";
            sssss.Size = new Size(139, 17);
            sssss.TabIndex = 9;
            sssss.Text = "Confirmar contraseña:";
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContrasena.ForeColor = Color.White;
            lblContrasena.Location = new Point(41, 190);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(79, 17);
            lblContrasena.TabIndex = 8;
            lblContrasena.Text = "Contraseña:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(41, 108);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(57, 17);
            lblUsuario.TabIndex = 7;
            lblUsuario.Text = "Usuario:";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Inter", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.White;
            lblId.Location = new Point(41, 65);
            lblId.Name = "lblId";
            lblId.Size = new Size(86, 17);
            lblId.TabIndex = 6;
            lblId.Text = "Identificador:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(21, 22);
            label1.Name = "label1";
            label1.Size = new Size(52, 22);
            label1.TabIndex = 5;
            label1.Text = "Datos";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(30, 41, 59);
            pnlBotones.Controls.Add(btnRefrescar);
            pnlBotones.Controls.Add(btnCancelar);
            pnlBotones.Controls.Add(btnEliminar);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Location = new Point(641, 349);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(131, 280);
            pnlBotones.TabIndex = 2;
            // 
            // btnRefrescar
            // 
            btnRefrescar.BackColor = Color.FromArgb(30, 41, 59);
            btnRefrescar.Image = (Image)resources.GetObject("btnRefrescar.Image");
            btnRefrescar.Location = new Point(4, 131);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Padding = new Padding(5, 0, 0, 0);
            btnRefrescar.Size = new Size(125, 35);
            btnRefrescar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnRefrescar.TabIndex = 26;
            btnRefrescar.TabStop = false;
            btnRefrescar.Click += BtnRefrescar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(30, 41, 59);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(4, 90);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(5, 0, 0, 0);
            btnCancelar.Size = new Size(125, 35);
            btnCancelar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnCancelar.TabIndex = 25;
            btnCancelar.TabStop = false;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(30, 41, 59);
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.Location = new Point(4, 49);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Padding = new Padding(5, 0, 0, 0);
            btnEliminar.Size = new Size(125, 35);
            btnEliminar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnEliminar.TabIndex = 24;
            btnEliminar.TabStop = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(30, 41, 59);
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.Location = new Point(5, 8);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(5, 0, 0, 0);
            btnGuardar.Size = new Size(125, 35);
            btnGuardar.SizeMode = PictureBoxSizeMode.CenterImage;
            btnGuardar.TabIndex = 23;
            btnGuardar.TabStop = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // GestionUsuariosVista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            Controls.Add(pnlBotones);
            Controls.Add(pnlDatos);
            Controls.Add(pnlInformacionVista);
            Name = "GestionUsuariosVista";
            Size = new Size(800, 664);
            Load += GestionUsuariosVista_Load;
            pnlInformacionVista.ResumeLayout(false);
            pnlInformacionVista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            pnlDatos.ResumeLayout(false);
            pnlDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnNuevo).EndInit();
            pnlBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnRefrescar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEliminar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnGuardar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInformacionVista;
        private Panel pnlDatos;
        private Panel pnlBotones;
        private DataGridView dgvUsuarios;
        private Label lblTituloVista;
        private Label label1;
        private Label lblEmail;
        private Label lblNombre;
        private Label sssss;
        private Label lblContrasena;
        private Label lblUsuario;
        private Label lblId;
        private Label lblActivo;
        private Label label3;
        private TextBox txtContrasena;
        private TextBox txtNombreCompleto;
        private TextBox txtNombreUsuario;
        private TextBox txtUsuarioId;
        private ComboBox cmbRol;
        private TextBox txtEmail;
        private TextBox txtConfirmarContrasena;
        private CheckBox chkActivo;
        private PictureBox btnNuevo;
        private PictureBox btnRefrescar;
        private PictureBox btnCancelar;
        private PictureBox btnEliminar;
        private PictureBox btnGuardar;
    }
}
