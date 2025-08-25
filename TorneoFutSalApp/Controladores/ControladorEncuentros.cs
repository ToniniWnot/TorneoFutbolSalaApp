using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorEncuentros
    {
        private static readonly EstructuraEncuentros estructura = new EstructuraEncuentros();

        // Listar encuentros asignados a un árbitro específico
        public static DataTable ListarEncuentrosArbitro(int arbitroId)
        {
            try
            {
                return estructura.ListarEncuentrosArbitroSQL(arbitroId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar encuentros del árbitro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Listar estados de encuentros
        public static DataTable ListarEstadosEncuentro()
        {
            try
            {
                return estructura.ListarEstadosEncuentroSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar estados de encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Obtener un encuentro específico
        public static Encuentro ObtenerEncuentro(int encuentroId)
        {
            try
            {
                return estructura.ObtenerEncuentroPorIdSQL(encuentroId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Actualizar encuentro
        public static bool ActualizarEncuentro(Encuentro encuentro)
        {
            try
            {
                return estructura.ActualizarEncuentroSQL(encuentro);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Verificar si un encuentro puede ser modificado
        public static bool PuedeModificarEncuentro(int encuentroId)
        {
            try
            {
                return estructura.PuedeModificarEncuentroSQL(encuentroId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar permisos del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener información extendida del encuentro
        public static DataTable ObtenerInformacionExtendidaEncuentro(int encuentroId)
        {
            try
            {
                return estructura.ObtenerInformacionExtendidaEncuentroSQL(encuentroId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener información extendida del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método adicional: Validar que el árbitro tenga permisos sobre el encuentro
        public static bool ArbitroTienePermisos(int encuentroId, int arbitroId)
        {
            try
            {
                var encuentro = estructura.ObtenerEncuentroPorIdSQL(encuentroId);
                return encuentro != null && encuentro.ArbitroId == arbitroId;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al validar permisos del árbitro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método adicional: Cambiar estado del encuentro
        public static bool CambiarEstadoEncuentro(int encuentroId, int nuevoEstadoId)
        {
            try
            {
                var encuentro = estructura.ObtenerEncuentroPorIdSQL(encuentroId);
                if (encuentro != null)
                {
                    encuentro.EstadoId = nuevoEstadoId;
                    return estructura.ActualizarEncuentroSQL(encuentro);
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar estado del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Agregar estos métodos al ControladorEncuentros

        public static int ObtenerTorneoIdPorEncuentro(int encuentroId)
        {
            try
            {
                return estructura.ObtenerTorneoIdPorEncuentroSQL(encuentroId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener torneo por encuentro: {ex.Message}");
                return 0;
            }
        }

        public static DataTable ObtenerEstadisticasEncuentrosTorneo(int torneoId)
        {
            try
            {
                return estructura.ObtenerEstadisticasEncuentrosTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener estadísticas de encuentros: {ex.Message}");
                return null;
            }
        }

        public static bool ActualizarEstadoTorneo(int torneoId, int nuevoEstadoId)
        {
            try
            {
                return estructura.ActualizarEstadoTorneoSQL(torneoId, nuevoEstadoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar estado del torneo: {ex.Message}");
                return false;
            }
        }

        // Agregar este método al ControladorEncuentros existente

        public static int ObtenerEstadoTorneo(int torneoId)
        {
            try
            {
                return estructura.ObtenerEstadoTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener estado del torneo: {ex.Message}");
                return 0;
            }
        }
    }
}
