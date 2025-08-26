using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraJugadores
    {
        // Método para listar jugadores con información relacionada
        public DataTable ListarTodosLosJugadores()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT j.JugadorId, j.EquipoId, t.Nombre AS NombreTorneo, " +
                            "e.Nombre AS NombreEquipo, j.Cedula, j.NombreCompleto, " +
                            "CONVERT(VARCHAR, j.FechaNacimiento, 103) AS FechaNacimiento, " +
                            "ISNULL(p.Nombre, 'Sin posición') AS Posicion, j.NumeroJugador, " +
                            "CONVERT(VARCHAR, j.FechaInscripcion, 103) AS FechaInscripcion, " +
                            "CASE WHEN j.Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado " +
                            "FROM Jugadores j " +
                            "INNER JOIN Equipos e ON j.EquipoId = e.EquipoId " +
                            "INNER JOIN Torneos t ON e.TorneoId = t.TorneoId " +
                            "LEFT JOIN Posiciones p ON j.PosicionId = p.PosicionId " +
                            "WHERE j.Activo = 1 " +
                            "ORDER BY t.Nombre, e.Nombre, j.NombreCompleto";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dtJugadores = new DataTable();
                dtJugadores.Load(reader);
                reader.Close();
                conexion.Desconectar();

                return dtJugadores;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar todos los jugadores: " + ex.Message);
                return null;
            }
        }

        // Método para buscar jugador por ID
        public Jugador BuscarJugadorSQL(int id)
        {
            Jugador jugador = null;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT * FROM Jugadores WHERE JugadorId = " + id;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                if (reader.Read())
                {
                    jugador = new Jugador(
                        Convert.ToInt32(reader["JugadorId"]),
                        Convert.ToInt32(reader["EquipoId"]),
                        reader["Cedula"].ToString(),
                        reader["NombreCompleto"].ToString(),
                        Convert.ToDateTime(reader["FechaNacimiento"]),
                        reader["PosicionId"] != DBNull.Value ? Convert.ToInt32(reader["PosicionId"]) : (int?)null,
                        reader["NumeroJugador"] != DBNull.Value ? Convert.ToInt32(reader["NumeroJugador"]) : (int?)null,
                        Convert.ToDateTime(reader["FechaInscripcion"]),
                        Convert.ToBoolean(reader["Activo"])
                    );
                }
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar jugador: " + ex.Message);
            }
            return jugador;
        }

        // Método para guardar jugador (insertar o actualizar)
        public bool GuardarJugadorSQL(Jugador jugador)
        {
            string sql;
            bool esNuevo = BuscarJugadorSQL(jugador.JugadorId) == null;

            // Escapar comillas simples en textos
            string cedulaEscapada = jugador.Cedula.Replace("'", "''");
            string nombreEscapado = jugador.NombreCompleto.Replace("'", "''");

            if (!esNuevo)
            {
                sql = "UPDATE Jugadores SET " +
                      "EquipoId = " + jugador.EquipoId + ", " +
                      "Cedula = '" + cedulaEscapada + "', " +
                      "NombreCompleto = '" + nombreEscapado + "', " +
                      "FechaNacimiento = '" + jugador.FechaNacimiento.ToString("yyyy-MM-dd") + "', " +
                      "PosicionId = " + (jugador.PosicionId.HasValue ? jugador.PosicionId.ToString() : "NULL") + ", " +
                      "NumeroJugador = " + (jugador.NumeroJugador.HasValue ? jugador.NumeroJugador.ToString() : "NULL") + ", " +
                      "Activo = " + (jugador.Activo ? 1 : 0) + " " +
                      "WHERE JugadorId = " + jugador.JugadorId;
            }
            else
            {
                sql = "INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, " +
                      "PosicionId, NumeroJugador, FechaInscripcion, Activo) VALUES (" +
                      jugador.JugadorId + ", " + jugador.EquipoId + ", '" + cedulaEscapada + "', '" + nombreEscapado + "', '" +
                      jugador.FechaNacimiento.ToString("yyyy-MM-dd") + "', " +
                      (jugador.PosicionId.HasValue ? jugador.PosicionId.ToString() : "NULL") + ", " +
                      (jugador.NumeroJugador.HasValue ? jugador.NumeroJugador.ToString() : "NULL") + ", " +
                      "'" + jugador.FechaInscripcion.ToString("yyyy-MM-dd HH:mm:ss") + "', " + (jugador.Activo ? 1 : 0) + ")";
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
                MessageBox.Show("Error al guardar jugador: " + ex.Message);
                System.Diagnostics.Debug.WriteLine($"Error en GuardarJugadorSQL: {ex}");
                return false;
            }
        }

        // Método para eliminar jugador 
        public bool EliminarJugadorSQL(int id)
        {
            string sql = "UPDATE Jugadores SET Activo = 0 WHERE JugadorId = " + id;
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
                MessageBox.Show("Error al eliminar jugador: " + ex.Message);
                return false;
            }
        }

        // Método para obtener el siguiente ID de jugador
        public int SiguienteIdJugador()
        {
            int numero = 1;
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT ISNULL(MAX(JugadorId), 0) + 1 AS SiguienteId FROM Jugadores";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object resultado = comando.ExecuteScalar();
                conexion.Desconectar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    numero = Convert.ToInt32(resultado);
                }

                System.Diagnostics.Debug.WriteLine($"Siguiente ID de jugador: {numero}");
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener siguiente ID: " + e.Message);
                System.Diagnostics.Debug.WriteLine($"Error en SiguienteIdJugador: {e}");
            }
            return numero;
        }

        // Método para verificar si la cédula ya existe
        public bool CedulaExisteSQL(string cedula, int? jugadorIdExcluir = null)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jugadores WHERE Cedula = '" + cedula.Replace("'", "''") + "' AND Activo = 1";

                if (jugadorIdExcluir.HasValue)
                    sql += " AND JugadorId != " + jugadorIdExcluir.Value;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();

                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar cédula: " + ex.Message);
                return true; // Por seguridad, asumir que existe
            }
        }

        // Método para verificar si el número ya existe en el equipo
        public bool NumeroExisteEnEquipoSQL(int equipoId, int numero, int? jugadorIdExcluir = null)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jugadores WHERE EquipoId = " + equipoId +
                             " AND NumeroJugador = " + numero + " AND Activo = 1";

                if (jugadorIdExcluir.HasValue)
                    sql += " AND JugadorId != " + jugadorIdExcluir.Value;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();

                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar número: " + ex.Message);
                return true;
            }
        }

        // Método para contar jugadores activos en un equipo
        public int ContarJugadoresActivos(int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jugadores WHERE EquipoId = " + equipoId + " AND Activo = 1";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return count;
            }
            catch
            {
                return -1;
            }
        }
        // Método para verificar si el equipo tiene espacio para más jugadores
        public bool EquipoTieneEspacio(int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jugadores WHERE EquipoId = " + equipoId + " AND Activo = 1";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();

                return cantidad < 12; // True si hay espacio
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar espacio en equipo: " + ex.Message);
                return false; // Por seguridad, no permitir agregar si hay error
            }
        }
    }
}