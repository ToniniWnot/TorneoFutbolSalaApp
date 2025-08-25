using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorReportes
    {
        private static readonly EstructuraReportes estructuraReportes = new EstructuraReportes();
        // Metodo para generar tabla de posiciones
        public static DataTable GenerarTablaPosiciones(int torneoId)
        {
            try
            {
                return estructuraReportes.ObtenerTablaPosiciones(torneoId);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al generar tabla de posiciones: " + ex.Message);
                return null;
            }
        }
        // Metodo para generar top goleadores
        public static DataTable GenerarTopGoleadores(int torneoId, int top = 10)
        {
            try
            {
                return estructuraReportes.ObtenerTopGoleadores(torneoId, top);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al generar top goleadores: " + ex.Message);
                return null;
            }
        }
        // Metodo para generar reporte de sanciones
        public static DataTable GenerarReporteSanciones(int torneoId)
        {
            try
            {
                return estructuraReportes.ObtenerSanciones(torneoId);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al generar reporte de sanciones: " + ex.Message);
                return null;
            }
        }
        // Metodo para generar sanciones por equipo
        public static DataTable GenerarSancionesPorEquipo(int torneoId, int equipoId)
        {
            try
            {
                return estructuraReportes.ObtenerSancionesPorEquipo(torneoId, equipoId);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al generar sanciones por equipo: " + ex.Message);
                return null;
            }
        }
        // Metodo para obtener totales de sanciones
        public static decimal ObtenerTotalSancionesPendientes(int torneoId)
        {
            try
            {
                return estructuraReportes.ObtenerTotalSancionesPendientes(torneoId);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al calcular total de sanciones pendientes: " + ex.Message);
                return 0;
            }
        }
        // Metodo para obtener totales de sanciones pagadas
        public static decimal ObtenerTotalSancionesPagadas(int torneoId)
        {
            try
            {
                return estructuraReportes.ObtenerTotalSancionesPagadas(torneoId);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al calcular total de sanciones pagadas: " + ex.Message);
                return 0;
            }
        }
        // Metodo para generar resumen de sanciones por equipo
        public static DataTable GenerarResumenSancionesPorEquipo(int torneoId)
        {
            try
            {
                return estructuraReportes.ObtenerResumenSancionesPorEquipo(torneoId);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al generar resumen de sanciones por equipo: " + ex.Message);
                return null;
            }
        }
        // Metodo para obtener total general de sanciones
        public static decimal ObtenerTotalSancionesGenerales(int torneoId)
        {
            try
            {
                decimal pendientes = ObtenerTotalSancionesPendientes(torneoId);
                decimal pagadas = ObtenerTotalSancionesPagadas(torneoId);
                return pendientes + pagadas;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al calcular total general de sanciones: " + ex.Message);
                return 0;
            }
        }
        // se puede implementa si me dice o si lo ve necesario!!
        public static DataTable ObtenerEstadisticasCompletasTorneo(int torneoId)
        {
            try
            {
                // Puedes implementar un método que combine varios reportes
                // o crear uno nuevo en EstructuraReportes según necesites
                return null;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error al obtener estadísticas completas: " + ex.Message);
                return null;
            }
        }
    }
}
