using Microsoft.Data.SqlClient;
using System;
using System.Data;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraEventos
    {
        // Obtener siguiente ID para evento
        public int SiguienteIdEvento()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT ISNULL(MAX(EventoId), 0) + 1 FROM EventosPartido";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int id = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return id;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener siguiente ID evento: {ex.Message}");
                return -1;
            }
        }

        // Listar tipos de eventos activos
        public DataTable ListarTiposEventosSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT TipoEventoId, Nombre, Descripcion, EsSancionable FROM TiposEventos WHERE Activo = 1 ORDER BY Nombre";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                
                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ListarTiposEventosSQL: {ex.Message}");
                throw;
            }
        }

        // Guardar evento en la base de datos
        public bool GuardarEventoSQL(EventoPartido evento)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string descripcionStr = "'" + (evento.Descripcion ?? "").Replace("'", "''") + "'";
                string fechaRegistroStr = "'" + evento.FechaRegistro.ToString("yyyy-MM-ddTHH:mm:ss.fff") + "'";

                string sql = "INSERT INTO EventosPartido (EventoId, EncuentroId, JugadorId, TipoEventoId, Minuto, Descripcion, FechaRegistro, UsuarioRegistroId) " +
                           "VALUES (" + evento.EventoId + ", " + evento.EncuentroId + ", " + evento.JugadorId + ", " + 
                           evento.TipoEventoId + ", " + evento.Minuto + ", " + descripcionStr + ", " + 
                           fechaRegistroStr + ", " + evento.UsuarioRegistroId + ")";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                return result > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en GuardarEventoSQL: {ex.Message}");
                throw;
            }
        }

        // Listar eventos de un encuentro específico
        public DataTable ListarEventosEncuentroSQL(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
                    SELECT 
                        ep.EventoId,
                        ep.Minuto,
                        te.Nombre as TipoEvento,
                        j.NombreCompleto as NombreJugador,
                        e.Nombre as NombreEquipo,
                        ep.Descripcion,
                        ep.FechaRegistro
                    FROM EventosPartido ep
                    INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos e ON j.EquipoId = e.EquipoId
                    WHERE ep.EncuentroId = " + encuentroId + @"
                    ORDER BY ep.Minuto ASC, ep.FechaRegistro ASC";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                
                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ListarEventosEncuentroSQL: {ex.Message}");
                throw;
            }
        }

        // Obtener estadísticas de jugadores para un encuentro - CORREGIDO
        public DataTable ObtenerEstadisticasJugadoresSQL(int encuentroId, int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = @"
            SELECT 
                j.JugadorId,
                j.NombreCompleto,
                ISNULL(j.NumeroJugador, 0) as NumeroJugador,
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
            ORDER BY ISNULL(j.NumeroJugador, 99), j.NombreCompleto";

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


    }
}