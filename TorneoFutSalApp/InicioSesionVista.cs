using TorneoFutSalApp.Controladores;
using TorneoFutSalApp.Vistas;

namespace TorneoFutSalApp
{
    public partial class InicioSesionVista : Form
    {
        public InicioSesionVista()
        {
            InitializeComponent();
            txtUsuario.Focus();
        }

        // Cerrar la aplicación al hacer clic en el botón de cerrar
        private void btnCerrarVentana_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Evento para al ingresar los datos pueda el usuario iniciar sesión
        // Validar campos y mostrar mensajes de error si es necesario
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Por favor ingrese su nombre de usuario",
                              "Campo requerido",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Por favor ingrese su contraseña",
                              "Campo requerido",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return;
            }

            // Intentar iniciar sesión
            bool loginExitoso = ControladorUsuario.IniciarSesion(
                txtUsuario.Text.Trim(),
                txtContrasena.Text
            );

            if (loginExitoso)
            {
                // Ocultar formulario de login
                this.Hide();

                // Mostrar menú principal pasando la referencia de este formulario
                MenuPrincipalVista menuPrincipal = new MenuPrincipalVista(this);
                menuPrincipal.FormClosed += (s, args) =>
                {
                    // Solo cerrar si el formulario de login también fue cerrado
                    if (this.IsDisposed)
                        this.Close();
                };
                menuPrincipal.Show();
            }
            else
            {
                MessageBox.Show("Nombre de usuario o contraseña incorrectos",
                              "Error de autenticación",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                txtContrasena.SelectAll();
                txtContrasena.Focus();
            }
        }

        // Permite iniciar sesión presionando Enter en los campos de texto de usuario y contraseña
        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            // Permitir iniciar sesión presionando Enter
            if (e.KeyCode == Keys.Enter)
            {
                btnIniciarSesion_Click(sender, e);
            }
        }

        private void txtContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            // Permitir iniciar sesión presionando Enter
            if (e.KeyCode == Keys.Enter)
            {
                btnIniciarSesion_Click(sender, e);
            }
        }
    }
}
