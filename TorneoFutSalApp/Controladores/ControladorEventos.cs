using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorEventos
    {
        private static readonly EstructuraEventos estructura = new EstructuraEventos();

        // Listar tipos de eventos
        public static DataTable ListarTiposEventos()
        {
            try
            {
                return estructura.ListarTiposEventosSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar tipos de eventos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Guardar evento
        public static bool GuardarEvento(EventoPartido evento)
        {
            try
            {
                return estructura.GuardarEventoSQL(evento);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar evento: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener siguiente ID
        public static int ObtenerSiguienteId()
        {
            try
            {
                return estructura.SiguienteIdEvento();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener siguiente ID: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // Listar eventos de un encuentro
        public static DataTable ListarEventosEncuentro(int encuentroId)
        {
            try
            {
                return estructura.ListarEventosEncuentroSQL(encuentroId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar eventos del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Obtener estadísticas de jugadores
        public static DataTable ObtenerEstadisticasJugadores(int encuentroId, int equipoId)
        {
            try
            {
                return estructura.ObtenerEstadisticasJugadoresSQL(encuentroId, equipoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener estadísticas de jugadores: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}