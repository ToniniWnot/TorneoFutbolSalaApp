using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraEstadisticas
    {
        // Actualizar estadísticas cuando se finaliza un encuentro
        public bool ActualizarEstadisticasEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                // Sistema de puntos estándar de fútbol
                string sql = "-- Obtener información del encuentro " +
                    "DECLARE @TorneoId INT, @EquipoCasaId INT, @EquipoVisitaId INT, @GolesCasa INT, @GolesVisita INT, @FaseId INT = 1; " +
                    "SELECT @TorneoId = t.TorneoId, @EquipoCasaId = e.EquipoCasaId, @EquipoVisitaId = e.EquipoVisitaId, " +
                    "@GolesCasa = e.GolesEquipoCasa, @GolesVisita = e.GolesEquipoVisita " +
                    "FROM Encuentros e " +
                    "INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId " +
                    "INNER JOIN Torneos t ON j.TorneoId = t.TorneoId " +
                    "WHERE e.EncuentroId = " + encuentroId + "; " +
                    "-- Crear estadísticas si no existen " +
                    "IF NOT EXISTS (SELECT 1 FROM EstadisticasEquipos WHERE TorneoId = @TorneoId AND EquipoId = @EquipoCasaId AND FaseId = @FaseId) " +
                    "BEGIN " +
                    "INSERT INTO EstadisticasEquipos (EstadisticaId, TorneoId, EquipoId, FaseId, PartidosJugados, PartidosGanados, PartidosEmpatados, PartidosPerdidos, GolesFavor, GolesContra, Puntos) " +
                    "SELECT (SELECT ISNULL(MAX(EstadisticaId), 0) + 1 FROM EstadisticasEquipos), @TorneoId, @EquipoCasaId, @FaseId, 0, 0, 0, 0, 0, 0, 0; " +
                    "END " +
                    "IF NOT EXISTS (SELECT 1 FROM EstadisticasEquipos WHERE TorneoId = @TorneoId AND EquipoId = @EquipoVisitaId AND FaseId = @FaseId) " +
                    "BEGIN " +
                    "INSERT INTO EstadisticasEquipos (EstadisticaId, TorneoId, EquipoId, FaseId, PartidosJugados, PartidosGanados, PartidosEmpatados, PartidosPerdidos, GolesFavor, GolesContra, Puntos) " +
                    "SELECT (SELECT ISNULL(MAX(EstadisticaId), 0) + 2 FROM EstadisticasEquipos), @TorneoId, @EquipoVisitaId, @FaseId, 0, 0, 0, 0, 0, 0, 0; " +
                    "END " +
                    "-- SISTEMA DE PUNTOS CORREGIDO " +
                    "-- Actualizar estadísticas del equipo casa " +
                    "UPDATE EstadisticasEquipos " +
                    "SET " +
                    "PartidosJugados = PartidosJugados + 1, " +
                    "PartidosGanados = PartidosGanados + CASE WHEN @GolesCasa > @GolesVisita THEN 1 ELSE 0 END, " +
                    "PartidosEmpatados = PartidosEmpatados + CASE WHEN @GolesCasa = @GolesVisita THEN 1 ELSE 0 END, " +
                    "PartidosPerdidos = PartidosPerdidos + CASE WHEN @GolesCasa < @GolesVisita THEN 1 ELSE 0 END, " +
                    "GolesFavor = GolesFavor + @GolesCasa, " +
                    "GolesContra = GolesContra + @GolesVisita, " +
                    "Puntos = Puntos + CASE " +
                    "WHEN @GolesCasa > @GolesVisita THEN 3 " +
                    "WHEN @GolesCasa = @GolesVisita THEN 1 " +
                    "ELSE 0 " +
                    "END, " +
                    "FechaActualizacion = GETDATE() " +
                    "WHERE TorneoId = @TorneoId AND EquipoId = @EquipoCasaId AND FaseId = @FaseId; " +
                    "-- Actualizar estadísticas del equipo visita " +
                    "UPDATE EstadisticasEquipos " +
                    "SET " +
                    "PartidosJugados = PartidosJugados + 1, " +
                    "PartidosGanados = PartidosGanados + CASE WHEN @GolesVisita > @GolesCasa THEN 1 ELSE 0 END, " +
                    "PartidosEmpatados = PartidosEmpatados + CASE WHEN @GolesVisita = @GolesCasa THEN 1 ELSE 0 END, " +
                    "PartidosPerdidos = PartidosPerdidos + CASE WHEN @GolesVisita < @GolesCasa THEN 1 ELSE 0 END, " +
                    "GolesFavor = GolesFavor + @GolesVisita, " +
                    "GolesContra = GolesContra + @GolesCasa, " +
                    "Puntos = Puntos + CASE " +
                    "WHEN @GolesVisita > @GolesCasa THEN 3 " +
                    "WHEN @GolesVisita = @GolesCasa THEN 1 " +
                    "ELSE 0 " +
                    "END, " +
                    "FechaActualizacion = GETDATE() " +
                    "WHERE TorneoId = @TorneoId AND EquipoId = @EquipoVisitaId AND FaseId = @FaseId; " +
                    "-- Debug: Mostrar qué se actualizó " +
                    "SELECT " +
                    "'Encuentro procesado:' as Mensaje, " +
                    "@TorneoId as TorneoId, " +
                    "@EquipoCasaId as EquipoCasaId, " +
                    "@EquipoVisitaId as EquipoVisitaId, " +
                    "@GolesCasa as GolesCasa, " +
                    "@GolesVisita as GolesVisita, " +
                    "CASE " +
                    "WHEN @GolesCasa > @GolesVisita THEN 'Casa gana (+3 pts)' " +
                    "WHEN @GolesCasa = @GolesVisita THEN 'Empate (+1 pt c/u)' " +
                    "ELSE 'Visita gana (+3 pts)' " +
                    "END as Resultado;";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int filasAfectadas = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return filasAfectadas >= 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estadísticas del encuentro: " + ex.Message);
                throw;
            }
        }

        // Metodo para recalcular todas las estadísticas de un torneo - CORREGIDO
        public bool RecalcularEstadisticasTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string sql = @"
                    -- Limpiar estadísticas existentes del torneo específico
                    DELETE FROM EstadisticasEquipos WHERE TorneoId = " + torneoId + @";
                    
                    -- Recrear estadísticas para todos los equipos del torneo con datos correctos
                    INSERT INTO EstadisticasEquipos 
                    (EstadisticaId, TorneoId, EquipoId, FaseId, PartidosJugados, PartidosGanados, PartidosEmpatados, PartidosPerdidos, GolesFavor, GolesContra, Puntos)
                    SELECT 
                        (SELECT ISNULL(MAX(EstadisticaId), 0) FROM EstadisticasEquipos) + ROW_NUMBER() OVER (ORDER BY eq.EquipoId) as EstadisticaId,
                        " + torneoId + @" as TorneoId,
                        eq.EquipoId,
                        1 as FaseId,
                        ISNULL(stats.PartidosJugados, 0) as PartidosJugados,
                        ISNULL(stats.PartidosGanados, 0) as PartidosGanados,
                        ISNULL(stats.PartidosEmpatados, 0) as PartidosEmpatados,
                        ISNULL(stats.PartidosPerdidos, 0) as PartidosPerdidos,
                        ISNULL(stats.GolesFavor, 0) as GolesFavor,
                        ISNULL(stats.GolesContra, 0) as GolesContra,
                        ISNULL(stats.Puntos, 0) as Puntos
                    FROM Equipos eq
                    LEFT JOIN (
                        -- Combinar estadísticas de casa y visita
                        SELECT 
                            ISNULL(casa_stats.EquipoId, visita_stats.EquipoId) as EquipoId,
                            ISNULL(casa_stats.PartidosJugados, 0) + ISNULL(visita_stats.PartidosJugados, 0) as PartidosJugados,
                            ISNULL(casa_stats.PartidosGanados, 0) + ISNULL(visita_stats.PartidosGanados, 0) as PartidosGanados,
                            ISNULL(casa_stats.PartidosEmpatados, 0) + ISNULL(visita_stats.PartidosEmpatados, 0) as PartidosEmpatados,
                            ISNULL(casa_stats.PartidosPerdidos, 0) + ISNULL(visita_stats.PartidosPerdidos, 0) as PartidosPerdidos,
                            ISNULL(casa_stats.GolesFavor, 0) + ISNULL(visita_stats.GolesFavor, 0) as GolesFavor,
                            ISNULL(casa_stats.GolesContra, 0) + ISNULL(visita_stats.GolesContra, 0) as GolesContra,
                            ISNULL(casa_stats.Puntos, 0) + ISNULL(visita_stats.Puntos, 0) as Puntos
                        FROM (
                            -- Estadísticas como equipo casa
                            SELECT 
                                e.EquipoCasaId as EquipoId,
                                COUNT(*) as PartidosJugados,
                                SUM(CASE WHEN e.GolesEquipoCasa > e.GolesEquipoVisita THEN 1 ELSE 0 END) as PartidosGanados,
                                SUM(CASE WHEN e.GolesEquipoCasa = e.GolesEquipoVisita THEN 1 ELSE 0 END) as PartidosEmpatados,
                                SUM(CASE WHEN e.GolesEquipoCasa < e.GolesEquipoVisita THEN 1 ELSE 0 END) as PartidosPerdidos,
                                SUM(e.GolesEquipoCasa) as GolesFavor,
                                SUM(e.GolesEquipoVisita) as GolesContra,
                                SUM(CASE 
                                    WHEN e.GolesEquipoCasa > e.GolesEquipoVisita THEN 3  -- Victoria = 3 pts
                                    WHEN e.GolesEquipoCasa = e.GolesEquipoVisita THEN 1  -- Empate = 1 pt
                                    ELSE 0                                               -- Derrota = 0 pts
                                END) as Puntos
                            FROM Encuentros e
                            INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                            INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                            WHERE j.TorneoId = " + torneoId + @" AND est.NombreEstado = 'Finalizado'
                            GROUP BY e.EquipoCasaId
                        ) casa_stats
                        FULL OUTER JOIN (
                            -- Estadísticas como equipo visita
                            SELECT 
                                e.EquipoVisitaId as EquipoId,
                                COUNT(*) as PartidosJugados,
                                SUM(CASE WHEN e.GolesEquipoVisita > e.GolesEquipoCasa THEN 1 ELSE 0 END) as PartidosGanados,
                                SUM(CASE WHEN e.GolesEquipoVisita = e.GolesEquipoCasa THEN 1 ELSE 0 END) as PartidosEmpatados,
                                SUM(CASE WHEN e.GolesEquipoVisita < e.GolesEquipoCasa THEN 1 ELSE 0 END) as PartidosPerdidos,
                                SUM(e.GolesEquipoVisita) as GolesFavor,
                                SUM(e.GolesEquipoCasa) as GolesContra,
                                SUM(CASE 
                                    WHEN e.GolesEquipoVisita > e.GolesEquipoCasa THEN 3  -- Victoria = 3 pts
                                    WHEN e.GolesEquipoVisita = e.GolesEquipoCasa THEN 1  -- Empate = 1 pt
                                    ELSE 0                                               -- Derrota = 0 pts
                                END) as Puntos
                            FROM Encuentros e
                            INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                            INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                            WHERE j.TorneoId = " + torneoId + @" AND est.NombreEstado = 'Finalizado'
                            GROUP BY e.EquipoVisitaId
                        ) visita_stats ON casa_stats.EquipoId = visita_stats.EquipoId
                    ) stats ON eq.EquipoId = stats.EquipoId
                    WHERE eq.TorneoId = " + torneoId + @" AND eq.Activo = 1;";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                System.Diagnostics.Debug.WriteLine($"? Estadísticas recalculadas para torneo {torneoId}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error recalculando estadísticas: {ex.Message}");
                return false;
            }
        }

        // Metodo para inicializar estadísticas para un equipo específico en un torneo y fase
        public bool InicializarEstadisticasEquipoSQL(int torneoId, int equipoId, int faseId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string sql = "IF NOT EXISTS (SELECT 1 FROM EstadisticasEquipos WHERE TorneoId = " + torneoId + " AND EquipoId = " + equipoId + " AND FaseId = " + faseId + ") " +
                    "BEGIN " +
                    "INSERT INTO EstadisticasEquipos (EstadisticaId, TorneoId, EquipoId, FaseId, PartidosJugados, PartidosGanados, PartidosEmpatados, PartidosPerdidos, GolesFavor, GolesContra, Puntos) " +
                    "SELECT (SELECT ISNULL(MAX(EstadisticaId), 0) + 1 FROM EstadisticasEquipos), " + torneoId + ", " + equipoId + ", " + faseId + ", 0, 0, 0, 0, 0, 0, 0 " +
                    "END";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int filasAfectadas = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return filasAfectadas >= 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar estadísticas del equipo: " + ex.Message);
                throw;
            }
        }

        // Método para crear estadísticas vacías para todos los equipos de un torneo - CORREGIDO
        public bool CrearEstadisticasParaTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                // Primero verificar si ya existen estadísticas
                string sqlVerificar = "SELECT COUNT(*) FROM EstadisticasEquipos WHERE TorneoId = " + torneoId;
                SqlCommand cmdVerificar = new SqlCommand(sqlVerificar, conexion.Conectar());
                int existentes = Convert.ToInt32(cmdVerificar.ExecuteScalar());
                conexion.Desconectar();
                
                if (existentes > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"? Ya existen {existentes} estadísticas para torneo {torneoId}");
                    return true;
                }
                
                // Crear estadísticas vacías SIN incluir DiferenciaGoles (es columna calculada)
                string sql = @"
                    INSERT INTO EstadisticasEquipos 
                    (EstadisticaId, TorneoId, EquipoId, FaseId, PartidosJugados, PartidosGanados, PartidosEmpatados, PartidosPerdidos, GolesFavor, GolesContra, Puntos)
                    SELECT 
                        (SELECT ISNULL(MAX(EstadisticaId), 0) FROM EstadisticasEquipos) + ROW_NUMBER() OVER (ORDER BY e.EquipoId),
                        " + torneoId + @",
                        e.EquipoId,
                        1,  -- FaseId por defecto
                        0, 0, 0, 0, 0, 0, 0
                    FROM Equipos e
                    WHERE e.TorneoId = " + torneoId + @" AND e.Activo = 1";
        
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int filasInsertadas = comando.ExecuteNonQuery();
                conexion.Desconectar();
        
                System.Diagnostics.Debug.WriteLine($"? Estadísticas creadas para {filasInsertadas} equipos del torneo {torneoId}");
                return filasInsertadas > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error creando estadísticas para torneo: {ex.Message}");
                return false;
            }
        }

        // Método para obtener diagnóstico de estadísticas de un torneo
        public DataTable ObtenerDiagnosticoEstadisticasSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        eq.Nombre as Equipo,
                        ISNULL(ee.PartidosJugados, 0) as PJ,
                        ISNULL(ee.PartidosGanados, 0) as PG,
                        ISNULL(ee.PartidosEmpatados, 0) as PE,
                        ISNULL(ee.PartidosPerdidos, 0) as PP,
                        ISNULL(ee.GolesFavor, 0) as GF,
                        ISNULL(ee.GolesContra, 0) as GC,
                        ISNULL(ee.Puntos, 0) as Pts
                    FROM Equipos eq
                    LEFT JOIN EstadisticasEquipos ee ON eq.EquipoId = ee.EquipoId AND ee.TorneoId = " + torneoId + @"
                    WHERE eq.TorneoId = " + torneoId + @" AND eq.Activo = 1
                    ORDER BY ISNULL(ee.Puntos, 0) DESC, (ISNULL(ee.GolesFavor, 0) - ISNULL(ee.GolesContra, 0)) DESC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener diagnóstico de estadísticas: " + ex.Message);
                return null;
            }
        }

        // Método para verificar cantidad de estadísticas en BD
        public int ContarEstadisticasTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM EstadisticasEquipos WHERE TorneoId = " + torneoId;
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return cantidad;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error contando estadísticas: {ex.Message}");
                return 0;
            }
        }

        // Método para crear sanción automáticamente cuando se registra un evento de tarjeta
        public bool CrearSancionAutomaticaSQL(int eventoId, int tipoEventoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();

                // Verificar si el evento genera sanción
                string sqlVerificar = @"
            SELECT te.Nombre
            FROM TiposEventos te
            WHERE te.TipoEventoId = " + tipoEventoId;

                SqlCommand cmdVerificar = new SqlCommand(sqlVerificar, conexion.Conectar());
                string tipoEvento = cmdVerificar.ExecuteScalar()?.ToString() ?? "";
                conexion.Desconectar();

                // Solo crear sanción para tarjetas
                if (!tipoEvento.ToLower().Contains("tarjeta"))
                {
                    return true; // No es error, simplemente no genera sanción
                }

                // Obtener el siguiente ID para la sanción
                string sqlMaxId = "SELECT ISNULL(MAX(SancionId), 0) + 1 FROM SancionesAplicadas";
                SqlCommand cmdMaxId = new SqlCommand(sqlMaxId, conexion.Conectar());
                int nuevoSancionId = Convert.ToInt32(cmdMaxId.ExecuteScalar());
                conexion.Desconectar();

                // Determinar tipo de sanción según el evento
                int tipoSancionId;
                int montoSancionId;

                if (tipoEvento.ToLower().Contains("amarilla"))
                {
                    tipoSancionId = 1; // Tarjeta Amarilla
                    montoSancionId = 1; // Monto para amarilla (ej: ?5000)
                }
                else if (tipoEvento.ToLower().Contains("roja"))
                {
                    tipoSancionId = 2; // Tarjeta Roja  
                    montoSancionId = 2; // Monto para roja (ej: ?15000)
                }
                else
                {
                    return true; // No es una tarjeta conocida
                }

                // Crear la sanción
                string sqlCrearSancion = @"
            INSERT INTO SancionesAplicadas 
            (SancionId, EventoId, TipoSancionId, MontoSancionId, EstadoPago, FechaAplicacion)
            VALUES 
            (" + nuevoSancionId + ", " + eventoId + ", " + tipoSancionId + ", " + montoSancionId + ", 'Pendiente', GETDATE())";

                SqlCommand cmdCrear = new SqlCommand(sqlCrearSancion, conexion.Conectar());
                int filasAfectadas = cmdCrear.ExecuteNonQuery();
                conexion.Desconectar();

                if (filasAfectadas > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"? Sanción automática creada para evento {eventoId} - Tipo: {tipoEvento}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error creando sanción automática: {ex.Message}");
                return false;
            }
        }

        // Método para procesar sanciones de eventos existentes (reparar datos históricos)
        public bool ProcesarSancionesHistoricasSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();

                // Buscar eventos de tarjetas que NO tienen sanción
                string sql = @"
                            SELECT DISTINCT ep.EventoId, ep.TipoEventoId, te.Nombre as TipoEvento
                            FROM EventosPartido ep
                            INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                            INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                            INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                            LEFT JOIN SancionesAplicadas sa ON ep.EventoId = sa.EventoId
                            WHERE eq.TorneoId = " + torneoId + @"
                            AND (te.Nombre LIKE '%tarjeta%' OR te.Nombre LIKE '%Tarjeta%')
                            AND sa.SancionId IS NULL";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                List<(int eventoId, int tipoEventoId, string tipoEvento)> eventosSinSancion = new List<(int, int, string)>();

                while (reader.Read())
                {
                    int eventoId = Convert.ToInt32(reader["EventoId"]);
                    int tipoEventoId = Convert.ToInt32(reader["TipoEventoId"]);
                    string tipoEvento = reader["TipoEvento"].ToString() ?? "";

                    eventosSinSancion.Add((eventoId, tipoEventoId, tipoEvento));
                }

                reader.Close();
                conexion.Desconectar();

                // Crear sanciones para cada evento de tarjeta
                int sancionesCreadas = 0;
                foreach (var evento in eventosSinSancion)
                {
                    if (CrearSancionAutomaticaSQL(evento.eventoId, evento.tipoEventoId))
                    {
                        sancionesCreadas++;
                        System.Diagnostics.Debug.WriteLine($"?? Sanción histórica creada: Evento {evento.eventoId} - {evento.tipoEvento}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"? Procesamiento histórico completo: {sancionesCreadas} sanciones creadas para torneo {torneoId}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error procesando sanciones históricas: {ex.Message}");
                return false;
            }
        }
    }
}