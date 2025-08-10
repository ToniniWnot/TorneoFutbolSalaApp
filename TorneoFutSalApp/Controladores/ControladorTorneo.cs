using Microsoft.Data.SqlClient;
using System;
using System.Data;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    /// <summary>
    /// Controlador para gestionar todas las operaciones relacionadas con torneos
    /// </summary>
    public static class ControladorTorneo
    {
        private static EstructuraTorneos estructura = new EstructuraTorneos();

        /// <summary>
        /// Obtiene todos los torneos activos
        /// </summary>
        public static DataTable ObtenerTodosTorneos()
        {
            return estructura.ListarTorneosSQL();
        }

        /// <summary>
        /// Guarda un torneo (creación o edición)
        /// </summary>
        /// <param name="torneo">Datos del torneo</param>
        /// <returns>True si se guardó correctamente</returns>
        public static bool GuardarTorneo(Torneo torneo)
        {
            // Validación de nombre único
            if (estructura.NombreTorneoExisteSQL(torneo.Nombre, torneo.AnoRealizacion,
                torneo.TorneoId > 0 ? torneo.TorneoId : (int?)null))
            {
                MessageBox.Show("Ya existe un torneo con ese nombre y año", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validación de fechas
            if (torneo.FechaFin.HasValue && torneo.FechaInicio.HasValue &&
                torneo.FechaFin.Value < torneo.FechaInicio.Value)
            {
                MessageBox.Show("La fecha de fin no puede ser anterior a la de inicio", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return estructura.GuardarTorneoSQL(torneo);
        }

        /// <summary>
        /// Elimina (desactiva) un torneo
        /// </summary>
        /// <param name="id">ID del torneo</param>
        public static bool EliminarTorneo(int id)
        {
            return estructura.EliminarTorneoSQL(id);
        }

        /// <summary>
        /// Busca un torneo por su ID
        /// </summary>
        /// <param name="id">ID del torneo</param>
        /// <returns>Objeto Torneo con los datos o null si no existe</returns>
        public static Torneo BuscarTorneo(int id)
        {
            DataTable dt = new DataTable();
            Torneo torneo = new Torneo();

            try
            {
                ConexionBD conex = new ConexionBD();
                string sql = "SELECT * FROM Torneos WHERE TorneoId = @Id AND Activo = 1";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());
                comando.Parameters.AddWithValue("@Id", id);
                SqlDataReader dr = comando.ExecuteReader();
                dt.Load(dr);
                conex.Desconectar();

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    torneo.TorneoId = Convert.ToInt32(row["TorneoId"]);
                    torneo.Nombre = row["Nombre"].ToString();
                    torneo.CategoriaEtariaId = Convert.ToInt32(row["CategoriaEtariaId"]);
                    torneo.CategoriaGeneroId = Convert.ToInt32(row["CategoriaGeneroId"]);
                    torneo.AnoRealizacion = Convert.ToInt32(row["AnoRealizacion"]);
                    torneo.EstadoId = Convert.ToInt32(row["EstadoId"]);
                    torneo.UsuarioCreadorId = Convert.ToInt32(row["UsuarioCreadorId"]);
                    torneo.FechaInicio = row["FechaInicio"] != DBNull.Value ? Convert.ToDateTime(row["FechaInicio"]) : (DateTime?)null;
                    torneo.FechaFin = row["FechaFin"] != DBNull.Value ? Convert.ToDateTime(row["FechaFin"]) : (DateTime?)null;
                    torneo.Activo = Convert.ToBoolean(row["Activo"]);

                    return torneo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar torneo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        /// <summary>
        /// Verifica si un torneo existe
        /// </summary>
        /// <param name="id">ID del torneo</param>
        public static bool ExisteTorneo(int id)
        {
            return estructura.ExisteTorneoSQL(id);
        }
    }
}