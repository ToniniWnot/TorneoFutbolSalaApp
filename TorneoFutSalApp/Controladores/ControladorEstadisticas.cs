using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorEstadisticas
    {
        private static readonly EstructuraEstadisticas estructura = new EstructuraEstadisticas();

        // Actualizar estadísticas de un encuentro cuando se finaliza
        public static bool ActualizarEstadisticasEncuentro(int encuentroId)
        {
            try
            {
                return estructura.ActualizarEstadisticasEncuentroSQL(encuentroId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estadísticas del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Recalcular todas las estadísticas de un torneo
        public static bool RecalcularEstadisticasTorneo(int torneoId)
        {
            try
            {
                return estructura.RecalcularEstadisticasTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al recalcular estadísticas del torneo: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Inicializar estadísticas para un equipo en un torneo
        public static bool InicializarEstadisticasEquipo(int torneoId, int equipoId, int faseId = 1)
        {
            try
            {
                return estructura.InicializarEstadisticasEquipoSQL(torneoId, equipoId, faseId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar estadísticas del equipo: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Crear automáticamente estadísticas para todos los equipos de un torneo
        public static bool CrearEstadisticasParaTorneo(int torneoId)
        {
            try
            {
                return estructura.CrearEstadisticasParaTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en controlador al crear estadísticas: {ex.Message}");
                return false;
            }
        }

        // Obtener diagnóstico de estadísticas
        public static DataTable ObtenerDiagnosticoEstadisticas(int torneoId)
        {
            try
            {
                return estructura.ObtenerDiagnosticoEstadisticasSQL(torneoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en controlador al obtener diagnóstico: {ex.Message}");
                return null;
            }
        }

        // Contar estadísticas en BD
        public static int ContarEstadisticasTorneo(int torneoId)
        {
            try
            {
                return estructura.ContarEstadisticasTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en controlador al contar estadísticas: {ex.Message}");
                return 0;
            }
        }

        // Método completo para refrescar estadísticas
        public static bool RefrescarEstadisticasCompletas(int torneoId)
        {
            try
            {
                // 1. Crear estadísticas base si no existen
                bool estadisticasCreadas = CrearEstadisticasParaTorneo(torneoId);
                
                // 2. Recalcular estadísticas
                bool recalculadas = RecalcularEstadisticasTorneo(torneoId);
                
                return estadisticasCreadas && recalculadas;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en refrescar estadísticas completas: {ex.Message}");
                return false;
            }
        }

        // Crear sanción automáticamente
        public static bool CrearSancionAutomatica(int eventoId, int tipoEventoId)
        {
            try
            {
                return estructura.CrearSancionAutomaticaSQL(eventoId, tipoEventoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en controlador al crear sanción automática: {ex.Message}");
                return false;
            }
        }

        // Procesar sanciones históricas
        public static bool ProcesarSancionesHistoricas(int torneoId)
        {
            try
            {
                return estructura.ProcesarSancionesHistoricasSQL(torneoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en controlador al procesar sanciones históricas: {ex.Message}");
                return false;
            }
        }
    }
}