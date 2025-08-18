using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorEquipos
    {
        private static readonly EstructuraEquipos estructuraEquipos = new EstructuraEquipos();
        private static readonly EstructuraTorneos estructuraTorneos = new EstructuraTorneos();

        public static DataTable ListarEquiposCompletos(int torneoId)
        {
            try
            {
                return estructuraEquipos.ListarEquiposCompletosSQL(torneoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar equipos: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static Equipo ObtenerEquipo(int equipoId)
        {
            try
            {
                return estructuraEquipos.BuscarEquipoSQL(equipoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener equipo: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static bool GuardarEquipo(Equipo equipo)
        {
            try
            {
                // Validación básica
                if (string.IsNullOrWhiteSpace(equipo.Nombre))
                {
                    MessageBox.Show("El nombre del equipo es requerido",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(equipo.LugarOrigen))
                {
                    MessageBox.Show("El lugar de origen es requerido",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validar nombre único en torneo
                if (estructuraEquipos.NombreEquipoExisteSQL(equipo.TorneoId, equipo.Nombre,
                    equipo.EquipoId > 0 ? equipo.EquipoId : (int?)null))
                {
                    MessageBox.Show("Ya existe un equipo con ese nombre en el torneo",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Asignar ID si es nuevo equipo
                if (equipo.EquipoId == 0)
                {
                    equipo.EquipoId = estructuraEquipos.SiguienteIdEquipo();
                }

                return estructuraEquipos.GuardarEquipoSQL(equipo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar equipo: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool EliminarEquipo(int equipoId)
        {
            try
            {
                // Validar que no tenga jugadores
                if (!PuedeEliminarEquipo(equipoId))
                {
                    MessageBox.Show("No se puede eliminar el equipo porque tiene jugadores registrados",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                return estructuraEquipos.EliminarEquipoSQL(equipoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar equipo: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static int ObtenerSiguienteId()
        {
            try
            {
                return estructuraEquipos.SiguienteIdEquipo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener siguiente ID: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        public static bool PuedeEliminarEquipo(int equipoId)
        {
            try
            {
                return !estructuraEquipos.TieneJugadoresActivosSQL(equipoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar jugadores: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static int ObtenerTorneoId(int equipoId)
        {
            try
            {
                Equipo equipo = estructuraEquipos.BuscarEquipoSQL(equipoId);
                return equipo?.TorneoId ?? 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener torneo del equipo: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static DataTable ListarEquiposParaCombo(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EquipoId, Nombre FROM Equipos " +
                             "WHERE TorneoId = " + torneoId + " AND Activo = 1 " +
                             "ORDER BY Nombre";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar equipos: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
