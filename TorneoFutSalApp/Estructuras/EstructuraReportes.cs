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

        public DataTable ObtenerSanciones(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        j.Cedula,
                        j.NombreCompleto as Jugador,
                        eq.Nombre as Equipo,
                        ts.Nombre as Sancion,
                        ms.Monto,
                        sa.EstadoPago
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    INNER JOIN TiposSanciones ts ON sa.TipoSancionId = ts.TipoSancionId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    WHERE eq.TorneoId = " + torneoId + @"
                    ORDER BY eq.Nombre, j.NombreCompleto";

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
    }
}
