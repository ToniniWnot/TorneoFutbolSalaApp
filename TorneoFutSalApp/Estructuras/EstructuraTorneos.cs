using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraTorneos
    {
        // CORREGIDO: Query actualizada para usar EstadoId con JOIN a Estados
        public DataTable ListarTorneosSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT t.TorneoId, t.Nombre, ce.Nombre AS CategoriaEtaria, " +
                            "cg.Nombre AS CategoriaGenero, t.AnoRealizacion, " +
                            "CONVERT(VARCHAR, t.FechaInicio, 103) AS FechaInicio, " +
                            "CONVERT(VARCHAR, t.FechaFin, 103) AS FechaFin, " +
                            "e.NombreEstado AS Estado, " +
                            "u.NombreCompleto AS Creador, " +
                            "CONVERT(VARCHAR, t.FechaCreacion, 103) AS FechaCreacion, " +
                            "CASE WHEN t.Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS EstadoActivo " +
                            "FROM Torneos t " +
                            "INNER JOIN CategoriasEtarias ce ON t.CategoriaEtariaId = ce.CategoriaEtariaId " +
                            "INNER JOIN CategoriasGenero cg ON t.CategoriaGeneroId = cg.CategoriaGeneroId " +
                            "INNER JOIN Estados e ON t.EstadoId = e.EstadoId " +
                            "INNER JOIN Usuarios u ON t.UsuarioCreadorId = u.UsuarioId " +
                            "WHERE t.Activo = 1";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dtTorneos = new DataTable();
                dtTorneos.Load(reader);
                conexion.Desconectar();

                return dtTorneos;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar torneos: " + e.Message);
                return null;
            }
        }

        // CORREGIDO: Buscar torneo con EstadoId
        public Torneo BuscarTorneoSQL(int id)
        {
            Torneo torneo = null;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT * FROM Torneos WHERE TorneoId = " + id;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    torneo = new Torneo(
                        Convert.ToInt32(reader["TorneoId"]),
                        reader["Nombre"].ToString(),
                        Convert.ToInt32(reader["CategoriaEtariaId"]),
                        Convert.ToInt32(reader["CategoriaGeneroId"]),
                        Convert.ToInt32(reader["AnoRealizacion"]),
                        reader["FechaInicio"] != DBNull.Value ? Convert.ToDateTime(reader["FechaInicio"]) : (DateTime?)null,
                        reader["FechaFin"] != DBNull.Value ? Convert.ToDateTime(reader["FechaFin"]) : (DateTime?)null,
                        Convert.ToInt32(reader["EstadoId"]), // CORREGIDO: Usar EstadoId
                        Convert.ToInt32(reader["UsuarioCreadorId"]),
                        Convert.ToDateTime(reader["FechaCreacion"]),
                        Convert.ToBoolean(reader["Activo"])
                    );
                }
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar torneo: " + ex.Message);
            }
            return torneo;
        }

        // CORREGIDO: Método de guardado con EstadoId y manejo de comillas
        public bool GuardarTorneoSQL(Torneo torneo)
        {
            string sql;
            bool esNuevo = BuscarTorneoSQL(torneo.TorneoId) == null;

            if (!esNuevo)
            {
                sql = "UPDATE Torneos SET " +
                      "Nombre = '" + torneo.Nombre.Replace("'", "''") + "', " + 
                      "CategoriaEtariaId = " + torneo.CategoriaEtariaId + ", " +
                      "CategoriaGeneroId = " + torneo.CategoriaGeneroId + ", " +
                      "AnoRealizacion = " + torneo.AnoRealizacion + ", " +
                      "FechaInicio = " + (torneo.FechaInicio != null ? "'" + torneo.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      "FechaFin = " + (torneo.FechaFin != null ? "'" + torneo.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      "EstadoId = " + torneo.EstadoId + ", " + 
                      "Activo = " + (torneo.Activo ? 1 : 0) + " " +
                      "WHERE TorneoId = " + torneo.TorneoId;
            }
            else
            {
                sql = "INSERT INTO Torneos (TorneoId, Nombre, CategoriaEtariaId, CategoriaGeneroId, " +
                      "AnoRealizacion, FechaInicio, FechaFin, EstadoId, UsuarioCreadorId, FechaCreacion, Activo) " +
                      "VALUES (" + torneo.TorneoId + ", '" + torneo.Nombre.Replace("'", "''") + "', " +
                      torneo.CategoriaEtariaId + ", " + torneo.CategoriaGeneroId + ", " + torneo.AnoRealizacion + ", " +
                      (torneo.FechaInicio != null ? "'" + torneo.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      (torneo.FechaFin != null ? "'" + torneo.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      torneo.EstadoId + ", " + 
                      torneo.UsuarioCreadorId + ", GETDATE(), " + (torneo.Activo ? 1 : 0) + ")";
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
                MessageBox.Show("Error al guardar torneo: " + ex.Message);
                return false;
            }
        }

        // Método para eliminar torneo (este ya estaba bien)
        public bool EliminarTorneoSQL(int id)
        {
            string sql = "UPDATE Torneos SET Activo = 0 WHERE TorneoId = " + id;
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
                MessageBox.Show("Error al eliminar torneo: " + ex.Message);
                return false;
            }
        }

        // Método para obtener el siguiente ID de torneo (este ya estaba bien)
        public int SiguienteIdTorneo()
        {
            int numero = 1;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT MAX(TorneoId) AS ID FROM Torneos";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    if (reader["ID"] != DBNull.Value) // MEJORADO: Verificar DBNull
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
    }

    // NUEVA CLASE: Para manejar estados
    public class EstructuraEstados
    {
        public DataTable ListarEstadosTorneoSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId, NombreEstado, Descripcion " +
                             "FROM Estados WHERE TipoEntidad = 'Torneo' AND Activo = 1 " +
                             "ORDER BY EstadoId";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar estados: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // NUEVO: Método para obtener nombre del estado por ID
        public string ObtenerNombreEstadoSQL(int estadoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT NombreEstado FROM Estados WHERE EstadoId = " + estadoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                string nombreEstado = "";
                if (reader.Read())
                {
                    nombreEstado = reader["NombreEstado"].ToString();
                }
                conexion.Desconectar();

                return nombreEstado;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener nombre del estado: " + e.Message);
                return "";
            }
        }

        // NUEVO: Método para obtener ID del estado por nombre
        public int ObtenerIdEstadoSQL(string nombreEstado)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId FROM Estados WHERE NombreEstado = '" + nombreEstado.Replace("'", "''") + "' AND TipoEntidad = 'Torneo'";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                int estadoId = 0;
                if (reader.Read())
                {
                    estadoId = Convert.ToInt32(reader["EstadoId"]);
                }
                conexion.Desconectar();

                return estadoId;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener ID del estado: " + e.Message);
                return 0;
            }
        }
    }
}
