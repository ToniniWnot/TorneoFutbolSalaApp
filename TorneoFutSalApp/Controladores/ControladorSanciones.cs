using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorSanciones
    {
        private static readonly EstructuraSanciones estructura = new EstructuraSanciones();

        // Efectuar pago de una sanción
        public static bool EfectuarPagoSancion(int sancionId)
        {
            try
            {
                return estructura.ActualizarEstadoPagoSancionSQL(sancionId, "Pagada");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al efectuar pago de sanción: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Condonar una sanción
        public static bool CondonarSancion(int sancionId)
        {
            try
            {
                return estructura.ActualizarEstadoPagoSancionSQL(sancionId, "Condonada");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al condonar sanción: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Revertir sanción a pendiente
        public static bool RevertirSancionAPendiente(int sancionId)
        {
            try
            {
                return estructura.ActualizarEstadoPagoSancionSQL(sancionId, "Pendiente");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al revertir sanción: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener información de sanción por evento
        public static DataTable ObtenerSancionPorEvento(int eventoId)
        {
            try
            {
                return estructura.ObtenerSancionPorEventoSQL(eventoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener sanción: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Obtener SancionId por datos de la fila
        public static int ObtenerSancionIdPorDatos(string cedula, string jugador, string equipo, string tipoSancion, decimal monto)
        {
            try
            {
                return estructura.ObtenerSancionIdPorDatosSQL(cedula, jugador, equipo, tipoSancion, monto);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo SancionId por datos: {ex.Message}");
                return 0;
            }
        }
    }
}