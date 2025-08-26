using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;
using TorneoFutSalApp.UtilidadesVista;
using TorneoFutSalApp.Controladores;

namespace TorneoFutSalApp.Vistas
{
    public partial class GestionUsuariosVista : UserControl
    {
        private DataTable usuariosTable;
        private Usuario usuarioSeleccionado = null;
        private bool esNuevoUsuario = false; 

        public GestionUsuariosVista()
        {
            InitializeComponent();
            ConfigurarComboBoxRol();
        }

        // Método para configurar el ComboBox de roles
        private void ConfigurarComboBoxRol()
        {
            var roles = Enum.GetValues(typeof(RolUsuario))
                           .Cast<RolUsuario>()
                           .Select(r => new { Value = r, Text = ObtenerTextoRol(r) })
                           .ToList();

            cmbRol.DataSource = roles;
            cmbRol.SelectedIndex = 0;
        }

        // Método para obtener el texto del rol en español
        private string ObtenerTextoRol(RolUsuario rol)
        {
            return rol switch
            {
                RolUsuario.Administrador => "Administrador",
                RolUsuario.SubAdministrador => "Sub Administrador",
                RolUsuario.Arbitro => "Árbitro",
                _ => "Sin rol"
            };
        }

        // Método público para refrescar toda la vista
        public void RefrescarVista()
        {
            try
            {
                // Cargar usuarios desde la base de datos
                CargarUsuarios();
                // Limpiar formulario
                LimpiarFormulario();

                // Limpiar selección del DataGridView
                if (dgvUsuarios.Rows.Count > 0)
                {
                    dgvUsuarios.ClearSelection();
                }

                // Actualizar estado de botones
                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al refrescar la vista: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Método para cargar usuarios en el DataGridView
        private void CargarUsuarios()
        {
            try
            {
                usuariosTable = ControladorUsuario.ListarUsuarios();
                dgvUsuarios.DataSource = usuariosTable;

                // Configurar columnas del DataGridView
                if (usuariosTable != null && usuariosTable.Rows.Count > 0)
                {
                    if (dgvUsuarios.Columns.Contains("UsuarioId"))
                        dgvUsuarios.Columns["UsuarioId"].Visible = false;

                    if (dgvUsuarios.Columns.Contains("NombreUsuario"))
                        dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Usuario";

                    if (dgvUsuarios.Columns.Contains("NombreCompleto"))
                        dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre Completo";

                    if (dgvUsuarios.Columns.Contains("Email"))
                        dgvUsuarios.Columns["Email"].HeaderText = "Correo Electrónico";

                    if (dgvUsuarios.Columns.Contains("Rol"))
                        dgvUsuarios.Columns["Rol"].HeaderText = "Rol";

                    if (dgvUsuarios.Columns.Contains("FechaCreacion"))
                        dgvUsuarios.Columns["FechaCreacion"].HeaderText = "Fecha Creación";

                    if (dgvUsuarios.Columns.Contains("UltimoAcceso"))
                        dgvUsuarios.Columns["UltimoAcceso"].HeaderText = "Último Acceso";

                    if (dgvUsuarios.Columns.Contains("Estado"))
                        dgvUsuarios.Columns["Estado"].HeaderText = "Estado";

                    if (dgvUsuarios.Columns.Contains("Activo"))
                        dgvUsuarios.Columns["Activo"].HeaderText = "Estado";

                    // Ocultar la columna de contraseña si existe
                    if (dgvUsuarios.Columns.Contains("Contrasena"))
                        dgvUsuarios.Columns["Contrasena"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Método para limpiar el formulario
        private void LimpiarFormulario()
        {
            txtUsuarioId.Text = "";
            txtNombreUsuario.Text = "";
            txtContrasena.Text = "";
            txtConfirmarContrasena.Text = "";
            txtNombreCompleto.Text = "";
            txtEmail.Text = "";

            if (cmbRol.Items.Count > 0)
            {
                cmbRol.SelectedIndex = 0;
            }

            chkActivo.Checked = true;
            usuarioSeleccionado = null;
            esNuevoUsuario = false;
        }

        // Método para actualizar el estado de los botones
        private void ActualizarEstadoBotones()
        {
            btnEliminar.Enabled = usuarioSeleccionado != null && !esNuevoUsuario;
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnRefrescar.Enabled = true;
        }

        // Método para validar el formulario antes de guardar o actualizar
        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MessageBox.Show("El nombre completo es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCompleto.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("El email es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("La contraseña es requerida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return false;
            }

            if (txtContrasena.Text.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return false;
            }

            if (txtContrasena.Text != txtConfirmarContrasena.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmarContrasena.Focus();
                return false;
            }

            return true;
        }


        // Evento para el botón nuevo identificador
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtUsuarioId.Text = ControladorUsuario.ObtenerSiguienteId().ToString();
            esNuevoUsuario = true;
            usuarioSeleccionado = null;
            ActualizarEstadoBotones();
            txtNombreUsuario.Focus();
        }

        // Evento para el botón guardar
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            // Verificar si el nombre de usuario ya existe (excepto para el usuario actual en edición)
            int? usuarioIdExcluir = esNuevoUsuario ? null : usuarioSeleccionado?.UsuarioId;
            if (ControladorUsuario.ExisteNombreUsuario(txtNombreUsuario.Text, usuarioIdExcluir))
            {
                MessageBox.Show("El nombre de usuario ya existe", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = new Usuario
            {
                UsuarioId = int.Parse(txtUsuarioId.Text),
                NombreUsuario = txtNombreUsuario.Text,
                Contrasena = txtContrasena.Text,
                NombreCompleto = txtNombreCompleto.Text,
                Email = txtEmail.Text,
                RolUsuario = (RolUsuario)cmbRol.SelectedValue,
                Activo = chkActivo.Checked
            };

            bool resultado;
            string mensaje;

            if (esNuevoUsuario)
            {
                resultado = ControladorUsuario.CrearUsuario(
                    usuario.UsuarioId,
                    usuario.NombreUsuario,
                    usuario.Contrasena,
                    usuario.NombreCompleto,
                    usuario.Email,
                    usuario.RolUsuario,
                    usuario.Activo
                );
                mensaje = resultado ? "Usuario creado correctamente" : "Error al crear el usuario";
            }
            else
            {
                resultado = ControladorUsuario.ActualizarUsuario(
                    usuario.UsuarioId,
                    usuario.NombreUsuario,
                    usuario.Contrasena,
                    usuario.NombreCompleto,
                    usuario.Email,
                    usuario.RolUsuario,
                    usuario.Activo
                );
                mensaje = resultado ? "Usuario actualizado correctamente" : "Error al actualizar el usuario";
            }

            if (resultado)
            {
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                LimpiarFormulario();
                ActualizarEstadoBotones();
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para el botón eliminar
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un usuario primero", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (esNuevoUsuario)
            {
                MessageBox.Show("No se puede eliminar un usuario que aún no ha sido guardado", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar al usuario " + usuarioSeleccionado.NombreUsuario + "?",
                              "Confirmar eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ControladorUsuario.EliminarUsuario(usuarioSeleccionado.UsuarioId))
                {
                    MessageBox.Show("Usuario eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                    LimpiarFormulario();
                    ActualizarEstadoBotones();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            ActualizarEstadoBotones();
        }

        // Evento del botón refrescar
        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            RefrescarVista();
        }

        private void GestionUsuariosVista_Load(object sender, EventArgs e)
        {
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlDatos, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);

            // Fondo del DataGridView
            dgvUsuarios.BackgroundColor = Color.FromArgb(30, 41, 59);

            // Color de celdas
            dgvUsuarios.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72); // gris oscuro azulado
            dgvUsuarios.DefaultCellStyle.ForeColor = Color.White; // texto blanco

            // Filas alternas (para un efecto de contraste suave)
            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);

            // Encabezados
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.EnableHeadersVisualStyles = false; // necesario para aplicar color a encabezados

            // bordes de las celdas
            dgvUsuarios.GridColor = Color.FromArgb(100, 116, 139); // gris intermedio

            // Cargar datos al cargar la vista
            RefrescarVista();
        }

        // Evento de la tabla al seleccionar un usuario
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int usuarioId = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["UsuarioId"].Value);
                    usuarioSeleccionado = ControladorUsuario.ObtenerUsuario(usuarioId);

                    if (usuarioSeleccionado != null)
                    {
                        esNuevoUsuario = false; // Estamos editando un usuario existente

                        txtUsuarioId.Text = usuarioSeleccionado.UsuarioId.ToString();
                        txtNombreUsuario.Text = usuarioSeleccionado.NombreUsuario;
                        txtNombreCompleto.Text = usuarioSeleccionado.NombreCompleto;
                        txtEmail.Text = usuarioSeleccionado.Email;
                        cmbRol.SelectedValue = usuarioSeleccionado.RolUsuario;
                        chkActivo.Checked = usuarioSeleccionado.Activo;

                        // Cargar la contraseña pero mostrarla oculta
                        txtContrasena.Text = usuarioSeleccionado.Contrasena;
                        txtConfirmarContrasena.Text = usuarioSeleccionado.Contrasena;

                        ActualizarEstadoBotones();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al seleccionar usuario: " + ex.Message,
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }
    }
}
