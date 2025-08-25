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

        // Guardar encuentro en la base de datos - CORREGIDO PARA FORMATO USA
        // Este método está correcto porque la tabla Encuentros usa DATETIME2(3)
        public bool GuardarEncuentro(Encuentro encuentro)
        {
            try
            {
                // DEPURACIÓN
                System.Diagnostics.Debug.WriteLine($"=== GuardarEncuentro ===");
                System.Diagnostics.Debug.WriteLine($"FechaHora: {encuentro.FechaHora}");
                System.Diagnostics.Debug.WriteLine($"FechaRegistro: {encuentro.FechaRegistro}");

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

                System.Diagnostics.Debug.WriteLine($"SQL: {sql}");

                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                System.Diagnostics.Debug.WriteLine($"Resultado: {result > 0}");
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar encuentro: " + ex.Message);
                System.Diagnostics.Debug.WriteLine($"Error detallado: {ex}");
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
                System.Diagnostics.Debug.WriteLine($"Listando encuentros para árbitro ID: {arbitroId}");
                
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        e.EncuentroId,
                        e.JornadaId,
                        e.EquipoCasaId,
                        e.EquipoVisitaId,
                        e.FechaHora,
                        e.GolesEquipoCasa,
                        e.GolesEquipoVisita,
                        e.EstadoId,
                        e.ArbitroId,
                        j.NumeroJornada,
                        t.Nombre as NombreTorneo,
                        ec.Nombre as EquipoCasa,
                        ev.Nombre as EquipoVisita,
                        est.NombreEstado as Estado
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Torneos t ON j.TorneoId = t.TorneoId
                    INNER JOIN Equipos ec ON e.EquipoCasaId = ec.EquipoId
                    INNER JOIN Equipos ev ON e.EquipoVisitaId = ev.EquipoId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    WHERE e.ArbitroId = " + arbitroId + @"
                    ORDER BY e.FechaHora ASC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                System.Diagnostics.Debug.WriteLine($"Encuentros encontrados: {dt.Rows.Count}");
                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ListarEncuentrosArbitroSQL: {ex.Message}");
                throw; // Re-lanzar la excepción para que sea manejada en el controlador
            }
        }

        // Listar solo los estados específicos para encuentros
        public DataTable ListarEstadosEncuentroSQL()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Listando estados de encuentros");
                
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId, NombreEstado FROM Estados WHERE TipoEntidad = 'Encuentro' AND Activo = 1 ORDER BY EstadoId";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                System.Diagnostics.Debug.WriteLine($"Estados de encuentro encontrados: {dt.Rows.Count}");
                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ListarEstadosEncuentroSQL: {ex.Message}");
                throw;
            }
        }

        // Obtener un encuentro específico por ID
        public Encuentro ObtenerEncuentroPorIdSQL(int encuentroId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Obteniendo encuentro ID: {encuentroId}");
                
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

                System.Diagnostics.Debug.WriteLine($"Encuentro obtenido: {encuentro != null}");
                return encuentro;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerEncuentroPorIdSQL: {ex.Message}");
                throw;
            }
        }

        // Actualizar un encuentro existente
        public bool ActualizarEncuentroSQL(Encuentro encuentro)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Actualizando encuentro ID: {encuentro.EncuentroId}");
                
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

                System.Diagnostics.Debug.WriteLine($"SQL Update: {sql}");

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();

                System.Diagnostics.Debug.WriteLine($"Filas afectadas: {result}");
                return result > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ActualizarEncuentroSQL: {ex.Message}");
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
                System.Diagnostics.Debug.WriteLine($"Error en PuedeModificarEncuentroSQL: {ex.Message}");
                return false;
            }
        }

        // Método adicional: Obtener información extendida del encuentro
        public DataTable ObtenerInformacionExtendidaEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        e.*,
                        j.NumeroJornada,
                        t.Nombre as NombreTorneo,
                        ec.Nombre as EquipoCasa,
                        ev.Nombre as EquipoVisita,
                        est.NombreEstado as Estado,
                        u.NombreCompleto as NombreArbitro
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Torneos t ON j.TorneoId = t.TorneoId
                    INNER JOIN Equipos ec ON e.EquipoCasaId = ec.EquipoId
                    INNER JOIN Equipos ev ON e.EquipoVisitaId = ev.EquipoId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    LEFT JOIN Usuarios u ON e.ArbitroId = u.UsuarioId
                    WHERE e.EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerInformacionExtendidaEncuentroSQL: {ex.Message}");
                throw;
            }
        }

        // Obtener estadísticas de jugadores para un encuentro
        public DataTable ObtenerEstadisticasJugadoresSQL(int encuentroId, int equipoId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Obteniendo estadísticas para encuentro {encuentroId}, equipo {equipoId}");
                
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        j.JugadorId,
                        j.NombreCompleto,
                        j.NumeroJugador,
                        ISNULL(p.Nombre, 'Sin posición') as Posicion,
                        ISNULL(goles.Total, 0) as Goles,
                        ISNULL(amarillas.Total, 0) as TarjetasAmarillas,
                        ISNULL(rojas.Total, 0) as TarjetasRojas
                    FROM Jugadores j
                    LEFT JOIN Posiciones p ON j.PosicionId = p.PosicionId
                    LEFT JOIN (
                        SELECT ep.JugadorId, COUNT(*) as Total
                        FROM EventosPartido ep
                        INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                        WHERE ep.EncuentroId = " + encuentroId + @" AND te.Nombre = 'Gol'
                        GROUP BY ep.JugadorId
                    ) goles ON j.JugadorId = goles.JugadorId
                    LEFT JOIN (
                        SELECT ep.JugadorId, COUNT(*) as Total
                        FROM EventosPartido ep
                        INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                        WHERE ep.EncuentroId = " + encuentroId + @" AND te.Nombre = 'Tarjeta Amarilla'
                        GROUP BY ep.JugadorId
                    ) amarillas ON j.JugadorId = amarillas.JugadorId
                    LEFT JOIN (
                        SELECT ep.JugadorId, COUNT(*) as Total
                        FROM EventosPartido ep
                        INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                        WHERE ep.EncuentroId = " + encuentroId + @" AND te.Nombre = 'Tarjeta Roja'
                        GROUP BY ep.JugadorId
                    ) rojas ON j.JugadorId = rojas.JugadorId
                    WHERE j.EquipoId = " + equipoId + @" AND j.Activo = 1
                    ORDER BY j.NumeroJugador";

                System.Diagnostics.Debug.WriteLine($"SQL ObtenerEstadisticasJugadores: {sql}");

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                
                System.Diagnostics.Debug.WriteLine($"Estadísticas obtenidas: {dt.Rows.Count} jugadores");
                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerEstadisticasJugadoresSQL: {ex.Message}");
                throw;
            }
        }

        // Obtener TorneoId asociado a un encuentro
        public int ObtenerTorneoIdPorEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT t.TorneoId 
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Torneos t ON j.TorneoId = t.TorneoId
                    WHERE e.EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                var result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerTorneoIdPorEncuentroSQL: {ex.Message}");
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
                        SUM(CASE WHEN est.NombreEstado = 'En Curso' THEN 1 ELSE 0 END) as EncuentrosEnCurso,
                        SUM(CASE WHEN est.NombreEstado = 'Finalizado' THEN 1 ELSE 0 END) as EncuentrosFinalizados,
                        SUM(CASE WHEN est.NombreEstado = 'Programado' THEN 1 ELSE 0 END) as EncuentrosProgramados
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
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
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerEstadisticasEncuentrosTorneoSQL: {ex.Message}");
                throw;
            }
        }

        // Actualizar estado de un torneo
        public bool ActualizarEstadoTorneoSQL(int torneoId, int nuevoEstadoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "UPDATE Torneos SET EstadoId = " + nuevoEstadoId + " WHERE TorneoId = " + torneoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return result > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ActualizarEstadoTorneoSQL: {ex.Message}");
                throw;
            }
        }

        // Agregar este método a la clase EstructuraEncuentros existente
        public int ObtenerEstadoTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EstadoId FROM Torneos WHERE TorneoId = " + torneoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                var result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerEstadoTorneoSQL: {ex.Message}");
                throw;
            }
        }
    }
}