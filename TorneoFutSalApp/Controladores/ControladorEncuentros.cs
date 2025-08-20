using Microsoft.Data.SqlClient;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorEncuentros
    {
        private static readonly EstructuraEncuentros estructuraEncuentros = new EstructuraEncuentros();

        public static bool AsignarArbitroEncuentro(int encuentroId, int arbitroId)
        {
            try
            {
                // Validar que el usuario sea árbitro
                if (!EsUsuarioArbitro(arbitroId))
                {
                    MessageBox.Show("El usuario seleccionado no tiene rol de Árbitro");
                    return false;
                }

                var encuentro = ObtenerEncuentro(encuentroId);
                if (encuentro == null) return false;

                encuentro.ArbitroId = arbitroId;
                return estructuraEncuentros.GuardarEncuentro(encuentro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar árbitro: " + ex.Message);
                return false;
            }
        }

        private static bool EsUsuarioArbitro(int usuarioId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT Rol FROM Usuarios WHERE UsuarioId = " + usuarioId + " AND Activo = 1";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                string rol = comando.ExecuteScalar()?.ToString();
                conexion.Desconectar();
                return rol == "Arbitro";
            }
            catch
            {
                return false;
            }
        }

        private static Encuentro ObtenerEncuentro(int encuentroId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EncuentroId, JornadaId, EquipoCasaId, EquipoVisitaId, " +
                           "FechaHora, GolesEquipoCasa, GolesEquipoVisita, EstadoId, ArbitroId, " +
                           "Observaciones, FechaRegistro " +
                           "FROM Encuentros WHERE EncuentroId = " + encuentroId;

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                Encuentro encuentro = null;

                if (reader.Read())
                {
                    encuentro = new Encuentro
                    {
                        EncuentroId = Convert.ToInt32(reader["EncuentroId"]),
                        JornadaId = Convert.ToInt32(reader["JornadaId"]),
                        EquipoCasaId = Convert.ToInt32(reader["EquipoCasaId"]),
                        EquipoVisitaId = Convert.ToInt32(reader["EquipoVisitaId"]),
                        GolesEquipoCasa = Convert.ToInt32(reader["GolesEquipoCasa"]),
                        GolesEquipoVisita = Convert.ToInt32(reader["GolesEquipoVisita"]),
                        EstadoId = Convert.ToInt32(reader["EstadoId"]),
                        FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                    };

                    // Campos que pueden ser NULL
                    if (reader["FechaHora"] != DBNull.Value)
                        encuentro.FechaHora = Convert.ToDateTime(reader["FechaHora"]);

                    if (reader["ArbitroId"] != DBNull.Value)
                        encuentro.ArbitroId = Convert.ToInt32(reader["ArbitroId"]);

                    if (reader["Observaciones"] != DBNull.Value)
                        encuentro.Observaciones = reader["Observaciones"].ToString();
                }

                conexion.Desconectar();
                return encuentro;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener encuentro: " + ex.Message);
                return null;
            }
        }
    }
}
