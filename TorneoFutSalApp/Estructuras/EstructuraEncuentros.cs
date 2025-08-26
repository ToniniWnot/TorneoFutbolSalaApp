using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraEncuentros
    {
        // Obtener siguiente ID para encuentro
        public int SiguienteIdEncuentro()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT ISNULL(MAX(EncuentroId), 0) + 1 FROM Encuentros";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int id = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return id;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener ID de encuentro: " + ex.Message);
                return -1;
            }
        }

        // Metodo para guardar un nuevo encuentro
        public bool GuardarEncuentro(Encuentro encuentro)
        {
            try
            {
                // CORRECTO: Para DATETIME2(3), usar formato completo con hora
                string fechaHoraStr = encuentro.FechaHora.HasValue ? 
                    "'" + encuentro.FechaHora.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "'" : "NULL";

                string observacionesStr = "'" + (encuentro.Observaciones ?? "").Replace("'", "''") + "'";
                string fechaRegistroStr = "'" + encuentro.FechaRegistro.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "'";

                string sql = "INSERT INTO Encuentros (EncuentroId, JornadaId, EquipoCasaId, EquipoVisitaId, FechaHora, " +
                           "GolesEquipoCasa, GolesEquipoVisita, EstadoId, ArbitroId, Observaciones, FechaRegistro) VALUES (" +
                           encuentro.EncuentroId + ", " + encuentro.JornadaId + ", " + encuentro.EquipoCasaId + ", " + encuentro.EquipoVisitaId + ", " +
                           fechaHoraStr + ", " + encuentro.GolesEquipoCasa + ", " + encuentro.GolesEquipoVisita + ", " + encuentro.EstadoId + ", " +
                           (encuentro.ArbitroId.HasValue ? encuentro.ArbitroId.ToString() : "NULL") + ", " +
                           observacionesStr + ", " + fechaRegistroStr + ")";

                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar encuentro: " + ex.Message);
                return false;
            }
        }

        // Verificar si un equipo juega en una jornada específica
        public bool EquipoJuegaEnJornada(int equipoId, int jornadaId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Encuentros WHERE JornadaId = " + jornadaId +
                           " AND (EquipoCasaId = " + equipoId + " OR EquipoVisitaId = " + equipoId + ")";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar equipo en jornada: " + ex.Message);
                return true; // Por seguridad, asumir que juega
            }
        }

        // Listar encuentros asignados a un árbitro específico
        public DataTable ListarEncuentrosArbitroSQL(int arbitroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT e.EncuentroId, e.JornadaId, e.EquipoCasaId, e.EquipoVisitaId, e.FechaHora, " +
                           "e.GolesEquipoCasa, e.GolesEquipoVisita, e.EstadoId, e.ArbitroId, j.NumeroJornada, " +
                           "t.Nombre as NombreTorneo, ec.Nombre as EquipoCasa, ev.Nombre as EquipoVisita, " +
                           "est.NombreEstado as Estado " +
                           "FROM Encuentros e " +
                           "INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId " +
                           "INNER JOIN Torneos t ON j.TorneoId = t.TorneoId " +
                           "INNER JOIN Equipos ec ON e.EquipoCasaId = ec.EquipoId " +
                           "INNER JOIN Equipos ev ON e.EquipoVisitaId = ev.EquipoId " +
                           "INNER JOIN Estados est ON e.EstadoId = est.EstadoId " +
                           "WHERE e.ArbitroId = " + arbitroId + " " +
                           "ORDER BY e.FechaHora ASC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception ex)
            {
                throw; // Re-lanzar la excepción para que sea manejada en el controlador
            }
        }

        // Listar solo los estados específicos para encuentros
        public DataTable ListarEstadosEncuentroSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId, NombreEstado FROM Estados WHERE TipoEntidad = 'Encuentro' AND Activo = 1 ORDER BY EstadoId";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Obtener un encuentro específico por ID
        public Encuentro ObtenerEncuentroPorIdSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT * FROM Encuentros WHERE EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                Encuentro encuentro = null;
                if (reader.Read())
                {
                    encuentro = new Encuentro
                    {
                        EncuentroId = Convert.ToInt32(reader["EncuentroId"]),
                        JornadaId = Convert.ToInt32(reader["JornadaId"]),
                        EquipoCasaId = Convert.ToInt32(reader["EquipoCasaId"]),
                        EquipoVisitaId = Convert.ToInt32(reader["EquipoVisitaId"]),
                        FechaHora = reader["FechaHora"] != DBNull.Value ? Convert.ToDateTime(reader["FechaHora"]) : (DateTime?)null,
                        GolesEquipoCasa = Convert.ToInt32(reader["GolesEquipoCasa"]),
                        GolesEquipoVisita = Convert.ToInt32(reader["GolesEquipoVisita"]),
                        EstadoId = Convert.ToInt32(reader["EstadoId"]),
                        ArbitroId = reader["ArbitroId"] != DBNull.Value ? Convert.ToInt32(reader["ArbitroId"]) : (int?)null,
                        Observaciones = reader["Observaciones"].ToString(),
                        FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                    };
                }

                reader.Close();
                conexion.Desconectar();

                return encuentro;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Actualizar un encuentro existente
        public bool ActualizarEncuentroSQL(Encuentro encuentro)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                // Usar formato ISO para fechas
                string fechaHoraStr = encuentro.FechaHora.HasValue ? 
                    "'" + encuentro.FechaHora.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "'" : "NULL";
                
                string observacionesStr = "'" + (encuentro.Observaciones ?? "").Replace("'", "''") + "'";

                string sql = "UPDATE Encuentros SET " +
                           "GolesEquipoCasa = " + encuentro.GolesEquipoCasa + ", " +
                           "GolesEquipoVisita = " + encuentro.GolesEquipoVisita + ", " +
                           "EstadoId = " + encuentro.EstadoId + ", " +
                           "FechaHora = " + fechaHoraStr + ", " +
                           "Observaciones = " + observacionesStr + " " +
                           "WHERE EncuentroId = " + encuentro.EncuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return result > 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Método adicional: Verificar si un encuentro puede ser modificado
        public bool PuedeModificarEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT est.NombreEstado FROM Encuentros e " +
                           "INNER JOIN Estados est ON e.EstadoId = est.EstadoId " +
                           "WHERE e.EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                var resultado = comando.ExecuteScalar();
                conexion.Desconectar();

                if (resultado != null)
                {
                    string estado = resultado.ToString();
                    // No se puede modificar si está cancelado o finalizado
                    return estado != "Cancelado" && estado != "Finalizado";
                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        // Obtener información extendida del encuentro
        public DataTable ObtenerInformacionExtendidaEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT e.*, j.NumeroJornada, t.Nombre as NombreTorneo, " +
                           "ec.Nombre as EquipoCasa, ev.Nombre as EquipoVisita, " +
                           "est.NombreEstado as Estado, u.NombreCompleto as NombreArbitro " +
                           "FROM Encuentros e " +
                           "INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId " +
                           "INNER JOIN Torneos t ON j.TorneoId = t.TorneoId " +
                           "INNER JOIN Equipos ec ON e.EquipoCasaId = ec.EquipoId " +
                           "INNER JOIN Equipos ev ON e.EquipoVisitaId = ev.EquipoId " +
                           "INNER JOIN Estados est ON e.EstadoId = est.EstadoId " +
                           "LEFT JOIN Usuarios u ON e.ArbitroId = u.UsuarioId " +
                           "WHERE e.EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Obtener estadísticas de jugadores para un encuentro
        public DataTable ObtenerEstadisticasJugadoresSQL(int encuentroId, int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT j.JugadorId, j.NombreCompleto, j.NumeroJugador, " +
                           "ISNULL(p.Nombre, 'Sin posición') as Posicion, " +
                           "ISNULL(goles.Total, 0) as Goles, " +
                           "ISNULL(amarillas.Total, 0) as TarjetasAmarillas, " +
                           "ISNULL(rojas.Total, 0) as TarjetasRojas " +
                           "FROM Jugadores j " +
                           "LEFT JOIN Posiciones p ON j.PosicionId = p.PosicionId " +
                           "LEFT JOIN ( " +
                           "    SELECT ep.JugadorId, COUNT(*) as Total " +
                           "    FROM EventosPartido ep " +
                           "    INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId " +
                           "    WHERE ep.EncuentroId = " + encuentroId + " AND te.Nombre = 'Gol' " +
                           "    GROUP BY ep.JugadorId " +
                           ") goles ON j.JugadorId = goles.JugadorId " +
                           "LEFT JOIN ( " +
                           "    SELECT ep.JugadorId, COUNT(*) as Total " +
                           "    FROM EventosPartido ep " +
                           "    INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId " +
                           "    WHERE ep.EncuentroId = " + encuentroId + " AND te.Nombre = 'Tarjeta Amarilla' " +
                           "    GROUP BY ep.JugadorId " +
                           ") amarillas ON j.JugadorId = amarillas.JugadorId " +
                           "LEFT JOIN ( " +
                           "    SELECT ep.JugadorId, COUNT(*) as Total " +
                           "    FROM EventosPartido ep " +
                           "    INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId " +
                           "    WHERE ep.EncuentroId = " + encuentroId + " AND te.Nombre = 'Tarjeta Roja' " +
                           "    GROUP BY ep.JugadorId " +
                           ") rojas ON j.JugadorId = rojas.JugadorId " +
                           "WHERE j.EquipoId = " + equipoId + " AND j.Activo = 1 " +
                           "ORDER BY j.NumeroJugador";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                
                return dt;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Obtener TorneoId asociado a un encuentro
        public int ObtenerTorneoIdPorEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT t.TorneoId " +
                           "FROM Encuentros e " +
                           "INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId " +
                           "INNER JOIN Torneos t ON j.TorneoId = t.TorneoId " +
                           "WHERE e.EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                var result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Obtener estadísticas de encuentros de un torneo
        public DataTable ObtenerEstadisticasEncuentrosTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
            SELECT 
                COUNT(*) as TotalEncuentros,
                SUM(CASE WHEN est.NombreEstado = 'Finalizado' THEN 1 ELSE 0 END) as EncuentrosFinalizados,
                SUM(CASE WHEN est.NombreEstado != 'Finalizado' AND est.NombreEstado != 'En Curso' THEN 1 ELSE 0 END) as EncuentrosProgramados,
                SUM(CASE WHEN est.NombreEstado = 'En Curso' THEN 1 ELSE 0 END) as EncuentrosEnCurso,
                SUM(CASE WHEN est.NombreEstado NOT IN ('Finalizado', 'En Curso') THEN 1 ELSE 0 END) as EncuentrosPendientes
            FROM Encuentros e
            INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
            LEFT JOIN Estados est ON e.EstadoId = est.EstadoId
            WHERE j.TorneoId = " + torneoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Método para obtener el ID de un estado por nombre
        public int ObtenerEstadoIdPorNombre(string nombreEstado)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId FROM Estados WHERE NombreEstado = '" + nombreEstado + "' AND TipoEntidad = 'Encuentro'";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object resultado = comando.ExecuteScalar();
                conexion.Desconectar();

                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo ID de estado: {ex.Message}");
                return 0;
            }
        }

        // Método para actualizar estado del torneo
        public bool ActualizarEstadoTorneoSQL(int torneoId, int nuevoEstadoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "UPDATE Torneos SET EstadoId = " + nuevoEstadoId + " WHERE TorneoId = " + torneoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int filasAfectadas = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Método para obtener estado actual del torneo
        public int ObtenerEstadoTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId FROM Torneos WHERE TorneoId = " + torneoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object resultado = comando.ExecuteScalar();
                conexion.Desconectar();

                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}