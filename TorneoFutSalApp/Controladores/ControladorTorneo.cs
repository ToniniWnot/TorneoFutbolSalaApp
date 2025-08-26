using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorTorneo
    {
        private static readonly EstructuraTorneos estructuraTorneos = new EstructuraTorneos();
        private static readonly EstructuraCategorias estructuraCategorias = new EstructuraCategorias();
        private static readonly EstructuraEstados estructuraEstados = new EstructuraEstados();

        // Métodos para listar torneos
        public static DataTable ListarTorneos()
        {
            try
            {
                return estructuraTorneos.ListarTorneosSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar torneos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método para obtener un torneo por ID
        public static Torneo ObtenerTorneo(int torneoId)
        {
            try
            {
                return estructuraTorneos.BuscarTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener torneo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método de guardado mejorado
        public static bool GuardarTorneo(Torneo torneo)
        {
            try
            {
                // Validación básica
                if (string.IsNullOrWhiteSpace(torneo.Nombre))
                {
                    MessageBox.Show("El nombre del torneo es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (torneo.FechaFin.HasValue && torneo.FechaInicio.HasValue &&
                    torneo.FechaFin.Value < torneo.FechaInicio.Value)
                {
                    MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Asignar ID si es nuevo torneo
                if (torneo.TorneoId == 0)
                {
                    torneo.TorneoId = estructuraTorneos.SiguienteIdTorneo();
                }

                return estructuraTorneos.GuardarTorneoSQL(torneo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar torneo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para eliminar un torneo
        public static bool EliminarTorneo(int torneoId)
        {
            try
            {
                return estructuraTorneos.EliminarTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar torneo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para obtener el siguiente ID disponible
        public static int ObtenerSiguienteId()
        {
            try
            {
                return estructuraTorneos.SiguienteIdTorneo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener siguiente ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // Métodos para manejar categorías
        public static DataTable ListarCategoriasEtarias()
        {
            try
            {
                return estructuraCategorias.ListarCategoriasEtariasSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar categorías etarias: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método para listar categorías de género
        public static DataTable ListarCategoriasGenero()
        {
            try
            {
                return estructuraCategorias.ListarCategoriasGeneroSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar categorías de género: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Métodos para manejar estados
        public static DataTable ListarEstadosTorneo()
        {
            try
            {
                return estructuraEstados.ListarEstadosTorneoSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar estados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Métodos para obtener nombre e ID de estado
        public static string ObtenerNombreEstado(int estadoId)
        {
            try
            {
                return estructuraEstados.ObtenerNombreEstadoSQL(estadoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener nombre del estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }

        // Método para obtener ID de estado por nombre
        public static int ObtenerIdEstado(string nombreEstado)
        {
            try
            {
                return estructuraEstados.ObtenerIdEstadoSQL(nombreEstado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener ID del estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
    }
}