using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraEquipos
    {
        // Método para listar equipos con información relacionada
        public DataTable ListarEquiposCompletosSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT e.EquipoId, e.Nombre, e.LugarOrigen, " +
                            "COUNT(j.JugadorId) AS CantidadJugadores, " +
                            "CONVERT(VARCHAR, e.FechaInscripcion, 103) AS FechaInscripcion, " +
                            "CASE WHEN e.Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado " +
                            "FROM Equipos e " +
                            "LEFT JOIN Jugadores j ON e.EquipoId = j.EquipoId AND j.Activo = 1 " +
                            "WHERE e.TorneoId = " + torneoId + " AND e.Activo = 1 " +
                            "GROUP BY e.EquipoId, e.Nombre, e.LugarOrigen, e.FechaInscripcion, e.Activo";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dtEquipos = new DataTable();
                dtEquipos.Load(reader);
                conexion.Desconectar();

                return dtEquipos;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar equipos: " + e.Message);
                return null;
            }
        }

        // Método para buscar un equipo por ID
        public Equipo BuscarEquipoSQL(int id)
        {
            Equipo equipo = null;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT * FROM Equipos WHERE EquipoId = " + id;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    equipo = new Equipo(
                        Convert.ToInt32(reader["EquipoId"]),
                        Convert.ToInt32(reader["TorneoId"]),
                        reader["Nombre"].ToString(),
                        reader["LugarOrigen"].ToString(),
                        Convert.ToDateTime(reader["FechaInscripcion"]),
                        Convert.ToBoolean(reader["Activo"])
                    );
                }
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar equipo: " + ex.Message);
            }
            return equipo;
        }

        // Método para guardar equipo (insertar o actualizar)
        public bool GuardarEquipoSQL(Equipo equipo)
        {
            string sql;
            bool esNuevo = BuscarEquipoSQL(equipo.EquipoId) == null;

            // Escapar comillas simples en nombres
            string nombreEscapado = equipo.Nombre.Replace("'", "''");
            string lugarEscapado = equipo.LugarOrigen.Replace("'", "''");

            if (!esNuevo)
            {
                sql = "UPDATE Equipos SET " +
                      "TorneoId = " + equipo.TorneoId + ", " +
                      "Nombre = '" + nombreEscapado + "', " +
                      "LugarOrigen = '" + lugarEscapado + "', " +
                      "Activo = " + (equipo.Activo ? 1 : 0) + " " +
                      "WHERE EquipoId = " + equipo.EquipoId;
            }
            else
            {
                sql = "INSERT INTO Equipos (TorneoId, Nombre, LugarOrigen, FechaInscripcion, Activo) " +
                      "VALUES (" + equipo.TorneoId + ", '" + nombreEscapado + "', '" +
                      lugarEscapado + "', GETDATE(), " + (equipo.Activo ? 1 : 0) + ")";
            }

            try
            {
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int resultado = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return resultado > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar equipo: " + ex.Message);
                return false;
            }
        }

        // Método para eliminar equipo (borrado lógico)
        public bool EliminarEquipoSQL(int id)
        {
            try
            {
                // Verificar si el equipo tiene jugadores activos
                if (TieneJugadoresActivosSQL(id))
                {
                    MessageBox.Show("No se puede eliminar el equipo porque tiene jugadores registrados");
                    return false;
                }

                string sql = "UPDATE Equipos SET Activo = 0 WHERE EquipoId = " + id;
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int resultado = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return resultado > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar equipo: " + ex.Message);
                return false;
            }
        }

        // Método para verificar si un equipo tiene jugadores activos
        public bool TieneJugadoresActivosSQL(int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jugadores WHERE EquipoId = " + equipoId + " AND Activo = 1";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();

                return cantidad > 0;
            }
            catch
            {
                return true; // Por seguridad, asumir que tiene jugadores si hay error
            }
        }

        // Método para verificar si el nombre del equipo ya existe en el torneo
        public bool NombreEquipoExisteSQL(int torneoId, string nombre, int? equipoIdExcluir = null)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Equipos WHERE TorneoId = " + torneoId +
                            " AND Nombre = '" + nombre.Replace("'", "''") + "' AND Activo = 1";

                if (equipoIdExcluir.HasValue)
                    sql += " AND EquipoId != " + equipoIdExcluir.Value;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();

                return cantidad > 0;
            }
            catch
            {
                return true; // Por seguridad, asumir que existe si hay error
            }
        }

        // Método para obtener el siguiente ID de equipo
        public int SiguienteIdEquipo()
        {
            int numero = 1;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT MAX(EquipoId) AS ID FROM Equipos";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    if (reader["ID"] != DBNull.Value)
                    {
                        numero = Convert.ToInt32(reader["ID"]) + 1;
                    }
                }
                conexion.Desconectar();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener siguiente ID: " + e.Message);
            }
            return numero;
        }
        public int ObtenerEdadMaximaCategoria(int categoriaEtariaId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EdadMaxima FROM CategoriasEtarias WHERE CategoriaEtariaId = " + categoriaEtariaId;
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object result = comando.ExecuteScalar();
                conexion.Desconectar();
                return result != null ? Convert.ToInt32(result) : 0; // Retorna 0 si no hay límite
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener edad máxima: " + ex.Message);
                return 0; // Por defecto, no hay restricción si falla
            }
        }
    }
}
