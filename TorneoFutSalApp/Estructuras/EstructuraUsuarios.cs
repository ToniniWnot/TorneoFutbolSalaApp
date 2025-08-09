using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraUsuarios
    {
        // Método para listar todos los usuarios
        public DataTable ListarUsuariosSQL() {

            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT UsuarioId, NombreUsuario, NombreCompleto, Email, Rol, " +
                             "CONVERT(VARCHAR, FechaCreacion, 103) AS FechaCreacion, " +
                             "CONVERT(VARCHAR, UltimoAcceso, 103) AS UltimoAcceso, " +
                             "CASE WHEN Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado " +
                             "FROM Usuarios";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dtUsuarios = new DataTable();
                dtUsuarios.Load(reader);
                conexion.Desconectar();

                return dtUsuarios;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar usuarios desde la base de datos: " + e.Message);
                return null;
            }
        }

        // Método para obtener el siguiente ID de usuario
        public int SiguienteIdUsuario()
        {
            int numero = 1;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT MAX(UsuarioId) AS ID FROM Usuarios";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    numero = Convert.ToInt32(reader["ID"].ToString()) + 1;
                }
                conexion.Desconectar();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener el siguiente ID de usuario: " + e.Message);
            }
            return numero;
        }

        // Método para buscar usuario por ID
        public int BuscarUsuarioSQL(int id)
        {
            int encontrado = 0;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT UsuarioId FROM Usuarios WHERE UsuarioId = " + id;
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    encontrado = Convert.ToInt32(reader["UsuarioId"].ToString());
                }
                conexion.Desconectar();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al buscar usuario: " + e.Message);
            }
            return encontrado;
        }

        // Método para guardar usuario (insertar/actualizar)
        public bool GuardarUsuarioSQL(Usuario u)
        {
            string sql;
            if (BuscarUsuarioSQL(u.UsuarioId) != 0)
            {
                sql = "UPDATE Usuarios SET " +
                      "NombreUsuario = '" + u.NombreUsuario + "', " +
                      "Contrasena = '" + u.Contrasena + "', " +
                      "NombreCompleto = '" + u.NombreCompleto + "', " +
                      "Email = '" + u.Email + "', " +
                      "Rol = '" + u.RolUsuario.ToString() + "', " +
                      "Activo = " + (u.Activo ? 1 : 0) + " " +
                      "WHERE UsuarioId = " + u.UsuarioId;
            }
            else
            {
                sql = "INSERT INTO Usuarios VALUES (" + u.UsuarioId + ", '" +
                      u.NombreUsuario + "', '" + u.Contrasena + "', '" +
                      u.NombreCompleto + "', '" + u.Email + "', '" +
                      u.RolUsuario.ToString() + "', GETDATE(), NULL, " +
                      (u.Activo ? 1 : 0) + ")";
            }

            try
            {
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return cantidad == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar usuario: " + ex.Message);
                return false;
            }
        }

        // Método para eliminar usuario (lógico)
        public bool EliminarUsuarioSQL(int id)
        {
            string sql = "UPDATE Usuarios SET Activo = 0 WHERE UsuarioId = " + id;
            try
            {
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return cantidad == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message);
                return false;
            }
        }

        // Método para validar credenciales
        public int ValidarUsuarioSQL(string nombreUsuario, string contrasena)
        {
            int id = 0;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT UsuarioId FROM Usuarios " +
                             "WHERE NombreUsuario = '" + nombreUsuario + "' " +
                             "AND Contrasena = '" + contrasena + "' " +
                             "AND Activo = 1";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    id = Convert.ToInt32(reader["UsuarioId"].ToString());
                }
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar usuario: " + ex.Message);
            }
            return id;
        }

        // Método para actualizar último acceso
        public bool ActualizarUltimoAccesoSQL(int id)
        {
            string sql = "UPDATE Usuarios SET UltimoAcceso = GETDATE() WHERE UsuarioId = " + id;
            try
            {
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return cantidad == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar último acceso: " + ex.Message);
                return false;
            }
        }

        // Método para verificar nombre de usuario único
        public int VerificarNombreUsuarioSQL(string nombreUsuario, int? idExcluir = null)
        {
            int encontrado = 0;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT UsuarioId FROM Usuarios WHERE NombreUsuario = '" + nombreUsuario + "'";

                if (idExcluir.HasValue)
                {
                    sql += " AND UsuarioId != " + idExcluir.Value;
                }

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    encontrado = Convert.ToInt32(reader["UsuarioId"].ToString());
                }
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar nombre de usuario: " + ex.Message);
            }
            return encontrado;
        }

        // Método para obtener usuario por ID (completo)
        public Usuario ObtenerUsuarioPorIdSQL(int id)
        {
            Usuario usuario = null;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT * FROM Usuarios WHERE UsuarioId = " + id;
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    Type rolEnumType = typeof(RolUsuario);
                    usuario = new Usuario(
                        Convert.ToInt32(reader["UsuarioId"]),
                        reader["NombreUsuario"].ToString(),
                        reader["Contrasena"].ToString(),
                        reader["NombreCompleto"].ToString(),
                        reader["Email"].ToString(),
                        (RolUsuario)Enum.Parse(rolEnumType, reader["Rol"].ToString()),
                        Convert.ToDateTime(reader["FechaCreacion"]),
                        reader["UltimoAcceso"] != DBNull.Value ? Convert.ToDateTime(reader["UltimoAcceso"]) : DateTime.MinValue,
                        Convert.ToBoolean(reader["Activo"])
                    );
                }
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener usuario: " + ex.Message);
            }
            return usuario;
        }

    }
}
