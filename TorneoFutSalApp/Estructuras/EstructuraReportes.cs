using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraReportes
    {
        // Metodo para obtener la tabla de posiciones
        public DataTable ObtenerTablaPosiciones(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        ROW_NUMBER() OVER (ORDER BY e.Puntos DESC, e.DiferenciaGoles DESC, e.GolesFavor DESC) as Posicion,
                        eq.Nombre as Equipo,
                        e.PartidosJugados as PJ,
                        e.PartidosGanados as PG,
                        e.PartidosEmpatados as PE,
                        e.PartidosPerdidos as PP,
                        e.GolesFavor as GF,
                        e.GolesContra as GC,
                        e.DiferenciaGoles as DG,
                        e.Puntos as Pts
                    FROM EstadisticasEquipos e
                    INNER JOIN Equipos eq ON e.EquipoId = eq.EquipoId
                    WHERE e.TorneoId = " + torneoId + @"
                    ORDER BY e.Puntos DESC, e.DiferenciaGoles DESC, e.GolesFavor DESC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener tabla de posiciones: " + ex.Message);
                return null;
            }
        }

        // Metodo para obtener los top goleadores 
        public DataTable ObtenerTopGoleadores(int torneoId, int top = 10)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT TOP " + top + @"
                        ROW_NUMBER() OVER (ORDER BY COUNT(ep.EventoId) DESC) as Posicion,
                        j.Cedula,
                        j.NombreCompleto as Jugador,
                        eq.Nombre as Equipo,
                        COUNT(ep.EventoId) as Goles
                    FROM EventosPartido ep
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                    WHERE te.Nombre = 'Gol' AND eq.TorneoId = " + torneoId + @"
                    GROUP BY j.Cedula, j.NombreCompleto, eq.Nombre
                    ORDER BY Goles DESC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener top goleadores: " + ex.Message);
                return null;
            }
        }

        // Obtener sanciones 
        public DataTable ObtenerSanciones(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT j.Cedula, j.NombreCompleto as Jugador, eq.Nombre as Equipo, " +
                           "ts.Nombre as Sancion, ms.Monto, sa.EstadoPago " +
                           "FROM SancionesAplicadas sa " +
                           "INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId " +
                           "INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId " +
                           "INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId " +
                           "INNER JOIN TiposSanciones ts ON sa.TipoSancionId = ts.TipoSancionId " +
                           "INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId " +
                           "WHERE eq.TorneoId = " + torneoId + " " +
                           "ORDER BY eq.Nombre, j.NombreCompleto";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener sanciones: " + ex.Message);
                return null;
            }
        }

        // Obtener sanciones por equipo
        public DataTable ObtenerSancionesPorEquipo(int torneoId, int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        j.Cedula,
                        j.NombreCompleto as Jugador,
                        ts.Nombre as Sancion,
                        ms.Monto,
                        sa.EstadoPago
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    INNER JOIN TiposSanciones ts ON sa.TipoSancionId = ts.TipoSancionId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    WHERE eq.TorneoId = " + torneoId + " AND eq.EquipoId = " + equipoId + @"
                    ORDER BY j.NombreCompleto";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener sanciones por equipo: " + ex.Message);
                return null;
            }
        }

        // Obtener totales de sanciones
        public decimal ObtenerTotalSancionesPendientes(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        ISNULL(SUM(ms.Monto), 0) as TotalPendiente
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    WHERE eq.TorneoId = " + torneoId + @" 
                    AND sa.EstadoPago = 'Pendiente'";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToDecimal(result) : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular total de sanciones pendientes: " + ex.Message);
                return 0;
            }
        }

        // Obtener totales de sanciones pagadas
        public decimal ObtenerTotalSancionesPagadas(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        ISNULL(SUM(ms.Monto), 0) as TotalPagado
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    WHERE eq.TorneoId = " + torneoId + @" 
                    AND sa.EstadoPago = 'Pagada'";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToDecimal(result) : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular total de sanciones pagadas: " + ex.Message);
                return 0;
            }
        }

        // Obtener totales de sanciones condonadas
        public DataTable ObtenerResumenSancionesPorEquipo(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        eq.Nombre as Equipo,
                        COUNT(sa.SancionId) as CantidadSanciones,
                        SUM(CASE WHEN sa.EstadoPago = 'Pendiente' THEN ms.Monto ELSE 0 END) as Pendiente,
                        SUM(CASE WHEN sa.EstadoPago = 'Pagada' THEN ms.Monto ELSE 0 END) as Pagado,
                        SUM(CASE WHEN sa.EstadoPago = 'Condonada' THEN ms.Monto ELSE 0 END) as Condonado
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    WHERE eq.TorneoId = " + torneoId + @"
                    GROUP BY eq.Nombre
                    ORDER BY Pendiente DESC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener resumen de sanciones por equipo: " + ex.Message);
                return null;
            }
        }

        // Método para obtener total de goles real
        public int ObtenerTotalGolesDelTorneo(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT ISNULL(SUM(e.GolesEquipoCasa + e.GolesEquipoVisita), 0) as TotalGoles
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    WHERE j.TorneoId = " + torneoId + @" AND est.NombreEstado = 'Finalizado'";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener total de goles: " + ex.Message);
                return 0;
            }
        }

        // Método para obtener total de encuentros finalizados
        public int ObtenerTotalEncuentrosFinalizados(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT COUNT(*) as TotalEncuentros
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    WHERE j.TorneoId = " + torneoId + @" AND est.NombreEstado = 'Finalizado'";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object result = comando.ExecuteScalar();
                conexion.Desconectar();

                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener total de encuentros: " + ex.Message);
                return 0;
            }
        }

        // Método para diagnóstico completo de datos del torneo
        public DataTable DiagnosticarDatosTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    -- Diagnóstico completo del torneo
                    SELECT 
                        'RESUMEN GENERAL' as Categoria,
                        'Total Equipos' as Descripcion,
                        CAST(COUNT(DISTINCT eq.EquipoId) as VARCHAR(50)) as Valor
                    FROM Equipos eq 
                    WHERE eq.TorneoId = " + torneoId + @" AND eq.Activo = 1
                    
                    UNION ALL
                    
                    SELECT 
                        'RESUMEN GENERAL' as Categoria,
                        'Total Encuentros' as Descripcion,
                        CAST(COUNT(e.EncuentroId) as VARCHAR(50)) as Valor
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    WHERE j.TorneoId = " + torneoId + @"
                    
                    UNION ALL
                    
                    SELECT 
                        'RESUMEN GENERAL' as Categoria,
                        'Encuentros Finalizados' as Descripcion,
                        CAST(COUNT(e.EncuentroId) as VARCHAR(50)) as Valor
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    WHERE j.TorneoId = " + torneoId + @" AND est.NombreEstado = 'Finalizado'
                    
                    UNION ALL
                    
                    SELECT 
                        'RESUMEN GENERAL' as Categoria,
                        'Total Goles' as Descripcion,
                        CAST(ISNULL(SUM(e.GolesEquipoCasa + e.GolesEquipoVisita), 0) as VARCHAR(50)) as Valor
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    WHERE j.TorneoId = " + torneoId + @" AND est.NombreEstado = 'Finalizado'
                    
                    UNION ALL
                    
                    SELECT 
                        'ESTADÍSTICAS' as Categoria,
                        'Equipos con Estadísticas' as Descripcion,
                        CAST(COUNT(ee.EquipoId) as VARCHAR(50)) as Valor
                    FROM EstadisticasEquipos ee
                    WHERE ee.TorneoId = " + torneoId + @"
                    
                    UNION ALL
                    
                    SELECT 
                        'ESTADÍSTICAS' as Categoria,
                        'Total Puntos Otorgados' as Descripcion,
                        CAST(ISNULL(SUM(ee.Puntos), 0) as VARCHAR(50)) as Valor
                    FROM EstadisticasEquipos ee
                    WHERE ee.TorneoId = " + torneoId + @"
                    
                    ORDER BY Categoria, Descripcion";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al diagnosticar datos del torneo: " + ex.Message);
                return null;
            }
        }

        // Método para obtener encuentros detallados del torneo (para diagnóstico)
        public DataTable ObtenerEncuentrosDetalladosSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        e.EncuentroId,
                        j.NumeroJornada as Jornada,
                        casa.Nombre as EquipoCasa,
                        e.GolesEquipoCasa as GolesCasa,
                        visita.Nombre as EquipoVisita,
                        e.GolesEquipoVisita as GolesVisita,
                        ISNULL(est.NombreEstado, 'Sin Estado') as Estado,
                        e.FechaHora as FechaEncuentro
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Equipos casa ON e.EquipoCasaId = casa.EquipoId
                    INNER JOIN Equipos visita ON e.EquipoVisitaId = visita.EquipoId
                    LEFT JOIN Estados est ON e.EstadoId = est.EstadoId
                    WHERE j.TorneoId = " + torneoId + @"
                    ORDER BY j.NumeroJornada, e.FechaHora";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener encuentros detallados: " + ex.Message);
                return null;
            }
        }

        // Método para verificar integridad de datos del torneo
        public bool VerificarIntegridadDatosTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    -- Verificar si hay encuentros finalizados sin estadísticas
                    SELECT COUNT(*) as ProblemasIntegridad
                    FROM Encuentros e
                    INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId
                    INNER JOIN Estados est ON e.EstadoId = est.EstadoId
                    LEFT JOIN EstadisticasEquipos ee1 ON j.TorneoId = ee1.TorneoId AND e.EquipoCasaId = ee1.EquipoId
                    LEFT JOIN EstadisticasEquipos ee2 ON j.TorneoId = ee2.TorneoId AND e.EquipoVisitaId = ee2.EquipoId
                    WHERE j.TorneoId = " + torneoId + @" 
                    AND est.NombreEstado = 'Finalizado'
                    AND (ee1.EquipoId IS NULL OR ee2.EquipoId IS NULL)";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int problemas = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();

                return problemas == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar integridad: " + ex.Message);
                return false;
            }
        }
    }
}
