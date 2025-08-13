using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorTorneo
    {
        private static EstructuraTorneos estructura = new EstructuraTorneos();

        // Obtiene todos los torneos activos
        public static DataTable ObtenerTodosTorneos()
        {
            return estructura.ListarTorneosSQL();
        }

        // Guarda un torneo (creación o edición)
        public static bool GuardarTorneo(Torneo t)
        {
            // Validación de nombre único
            if (estructura.NombreTorneoExisteSQL(t.Nombre, t.AnoRealizacion,
                t.TorneoId > 0 ? t.TorneoId : (int?)null))
            {
                MessageBox.Show("Ya existe un torneo con ese nombre y año");
                return false;
            }

            // Validación de fechas
            if (t.FechaFin.HasValue && t.FechaInicio.HasValue &&
                t.FechaFin.Value < t.FechaInicio.Value)
            {
                MessageBox.Show("La fecha de fin no puede ser anterior a la de inicio");
                return false;
            }

            return estructura.GuardarTorneoSQL(t);
        }

        // Elimina (desactiva) un torneo
        public static bool EliminarTorneo(int id)
        {
            return estructura.EliminarTorneoSQL(id);
        }

        // Busca un torneo por su ID
        public static Torneo BuscarTorneo(int id)
        {
            DataTable dt = new DataTable();
            Torneo t = new Torneo();

            try
            {
                string sql = "SELECT * FROM Torneos WHERE TorneoId = " + id + " AND Activo = 1";
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader dr = comando.ExecuteReader();
                dt.Load(dr);
                conexion.Desconectar();

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    t.TorneoId = Convert.ToInt32(row["TorneoId"]);
                    t.Nombre = row["Nombre"].ToString();
                    t.CategoriaEtariaId = Convert.ToInt32(row["CategoriaEtariaId"]);
                    t.CategoriaGeneroId = Convert.ToInt32(row["CategoriaGeneroId"]);
                    t.AnoRealizacion = Convert.ToInt32(row["AnoRealizacion"]);
                    t.EstadoId = Convert.ToInt32(row["EstadoId"]);
                    t.UsuarioCreadorId = Convert.ToInt32(row["UsuarioCreadorId"]);
                    t.FechaInicio = row["FechaInicio"] != DBNull.Value ? Convert.ToDateTime(row["FechaInicio"]) : (DateTime?)null;
                    t.FechaFin = row["FechaFin"] != DBNull.Value ? Convert.ToDateTime(row["FechaFin"]) : (DateTime?)null;
                    t.Activo = Convert.ToBoolean(row["Activo"]);

                    return t;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar torneo: " + ex.Message);
            }

            return null;
        }

        // Verifica si un torneo existe
        public static bool ExisteTorneo(int id)
        {
            return estructura.ExisteTorneoSQL(id);
        }
    }
}