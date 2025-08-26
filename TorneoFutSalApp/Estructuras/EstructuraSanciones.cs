using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraSanciones
    {
        // Método para actualizar el estado de pago de una sanción
        public bool ActualizarEstadoPagoSancionSQL(int sancionId, string nuevoEstado)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string sql = @"
                    UPDATE SancionesAplicadas 
                    SET EstadoPago = '" + nuevoEstado + @"',
                        FechaPago = " + (nuevoEstado == "Pagada" ? "GETDATE()" : "NULL") + @"
                    WHERE SancionId = " + sancionId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int filasAfectadas = comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                if (filasAfectadas > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"? Estado de sanción {sancionId} actualizado a: {nuevoEstado}");
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error actualizando estado de sanción: {ex.Message}");
                return false;
            }
        }

        // Método para obtener información de una sanción por EventoId
        public DataTable ObtenerSancionPorEventoSQL(int eventoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string sql = @"
                    SELECT 
                        sa.SancionId,
                        sa.EventoId,
                        sa.EstadoPago,
                        ts.Nombre as TipoSancion,
                        ms.Monto,
                        j.NombreCompleto as Jugador,
                        eq.Nombre as Equipo
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN TiposSanciones ts ON sa.TipoSancionId = ts.TipoSancionId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    WHERE sa.EventoId = " + eventoId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                
                return dt;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error obteniendo sanción por evento: {ex.Message}");
                return null;
            }
        }

        // Método para obtener SancionId por datos de la fila del DataGridView
        public int ObtenerSancionIdPorDatosSQL(string cedula, string jugador, string equipo, string tipoSancion, decimal monto)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string sql = @"
                    SELECT sa.SancionId
                    FROM SancionesAplicadas sa
                    INNER JOIN EventosPartido ep ON sa.EventoId = ep.EventoId
                    INNER JOIN TiposSanciones ts ON sa.TipoSancionId = ts.TipoSancionId
                    INNER JOIN MontosSanciones ms ON sa.MontoSancionId = ms.MontoSancionId
                    INNER JOIN Jugadores j ON ep.JugadorId = j.JugadorId
                    INNER JOIN Equipos eq ON j.EquipoId = eq.EquipoId
                    WHERE j.Cedula = '" + cedula + @"'
                    AND j.NombreCompleto = '" + jugador.Replace("'", "''") + @"'
                    AND eq.Nombre = '" + equipo.Replace("'", "''") + @"'
                    AND ts.Nombre = '" + tipoSancion.Replace("'", "''") + @"'
                    AND ms.Monto = " + monto;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                object resultado = comando.ExecuteScalar();
                conexion.Desconectar();
                
                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error obteniendo SancionId: {ex.Message}");
                return 0;
            }
        }
    }
}