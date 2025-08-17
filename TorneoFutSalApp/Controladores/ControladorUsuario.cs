using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorUsuario
    {
        // Propiedad para obtener el usuario actual
        private static Usuario usuarioActual;
        private static readonly EstructuraUsuarios estructura = new EstructuraUsuarios();

        // Método para iniciar sesión
        public static bool IniciarSesion(string nombreUsuario, string contrasena)
        {
            try
            {
                int idUsuario = estructura.ValidarUsuarioSQL(nombreUsuario, contrasena);

                if (idUsuario > 0)
                {
                    usuarioActual = estructura.ObtenerUsuarioPorIdSQL(idUsuario);
                    estructura.ActualizarUltimoAccesoSQL(idUsuario);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message);
                return false;
            }
        }

        // Método para cerrar sesión
        public static void CerrarSesion()
        {
            usuarioActual = null;
        }

        // Método para listar usuarios
        public static DataTable ListarUsuarios()
        {
            try
            {
                return estructura.ListarUsuariosSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar usuarios: " + ex.Message);
                return null;
            }
        }

        public static int ObtenerSiguienteId()
        {
            try
            {
                return estructura.SiguienteIdUsuario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el siguiente ID de usuario: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return -1; // Valor que indica error
            }
        }

        // Método para crear nuevo usuario (con parámetros individuales)
        public static bool CrearUsuario(int idUsuario, string nombreUsuario, string contrasena, string nombreCompleto,
                                      string email, RolUsuario rol, bool activo)
        {
            try
            {
                if (estructura.VerificarNombreUsuarioSQL(nombreUsuario) > 0)
                {
                    MessageBox.Show("El nombre de usuario ya existe");
                    return false;
                }

                Usuario nuevoUsuario = new Usuario
                {
                    UsuarioId = idUsuario,
                    NombreUsuario = nombreUsuario,
                    Contrasena = contrasena,
                    NombreCompleto = nombreCompleto,
                    Email = email,
                    RolUsuario = rol,
                    Activo = activo
                };

                return estructura.GuardarUsuarioSQL(nuevoUsuario);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear usuario: " + ex.Message);
                return false;
            }
        }

        // Método para actualizar usuario (con parámetros individuales)
        public static bool ActualizarUsuario(int usuarioId, string nombreUsuario, string contrasena,
                                           string nombreCompleto, string email, RolUsuario rol, bool activo)
        {
            try
            {
                if (estructura.VerificarNombreUsuarioSQL(nombreUsuario, usuarioId) > 0)
                {
                    MessageBox.Show("El nombre de usuario ya está en uso");
                    return false;
                }

                Usuario usuarioActualizado = new Usuario
                {
                    UsuarioId = usuarioId,
                    NombreUsuario = nombreUsuario,
                    Contrasena = contrasena,
                    NombreCompleto = nombreCompleto,
                    Email = email,
                    RolUsuario = rol,
                    Activo = activo
                };

                return estructura.GuardarUsuarioSQL(usuarioActualizado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar usuario: " + ex.Message);
                return false;
            }
        }

        // Método para eliminar usuario (desactivar)
        public static bool EliminarUsuario(int usuarioId)
        {
            try
            {
                return estructura.EliminarUsuarioSQL(usuarioId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message);
                return false;
            }
        }

        // Método para obtener usuario actual
        public static Usuario ObtenerUsuarioActual()
        {
            return usuarioActual;
        }

        // Método para obtener un usuario por ID
        public static Usuario ObtenerUsuario(int usuarioId)
        {
            try
            {
                return estructura.ObtenerUsuarioPorIdSQL(usuarioId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener usuario: " + ex.Message);
                return null;
            }
        }

        // Método para verificar si un nombre de usuario existe
        public static bool ExisteNombreUsuario(string nombreUsuario, int? usuarioIdExcluir = null)
        {
            try
            {
                return estructura.VerificarNombreUsuarioSQL(nombreUsuario, usuarioIdExcluir) > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar nombre de usuario: " + ex.Message);
                return true;
            }
        }

    }
}
