using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorJugadores
    {
        private static readonly EstructuraJugadores estructuraJugadores = new EstructuraJugadores();
        private static readonly EstructuraEquipos estructuraEquipos = new EstructuraEquipos();
        private static readonly EstructuraPosiciones estructuraPosiciones = new EstructuraPosiciones();

        // Método para listar todos los jugadores
        public static DataTable ListarTodosLosJugadores()
        {
            try
            {
                return estructuraJugadores.ListarTodosLosJugadores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar todos los jugadores: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Metodo para obtener jugadores por equipo
        public static Jugador ObtenerJugador(int jugadorId)
        {
            try
            {
                return estructuraJugadores.BuscarJugadorSQL(jugadorId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener jugador: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Metodo para guardar un jugador
        public static bool GuardarJugador(Jugador jugador)
        {
            try
            {
                // Validación básica
                if (string.IsNullOrWhiteSpace(jugador.Cedula) || jugador.Cedula.Length < 9)
                {
                    MessageBox.Show("La cédula debe tener al menos 9 caracteres", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(jugador.NombreCompleto))
                {
                    MessageBox.Show("El nombre completo es requerido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validar cédula única
                if (estructuraJugadores.CedulaExisteSQL(jugador.Cedula, jugador.JugadorId > 0 ? jugador.JugadorId : (int?)null))
                {
                    MessageBox.Show("La cédula ya está registrada para otro jugador", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validar número de jugador
                if (jugador.NumeroJugador.HasValue)
                {
                    if (jugador.NumeroJugador < 1 || jugador.NumeroJugador > 99)
                    {
                        MessageBox.Show("El número de jugador debe estar entre 1 y 99", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (estructuraJugadores.NumeroExisteEnEquipoSQL(jugador.EquipoId, jugador.NumeroJugador.Value,
                        jugador.JugadorId > 0 ? jugador.JugadorId : (int?)null))
                    {
                        MessageBox.Show("El número ya está asignado a otro jugador del equipo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                // Asignar ID si es nuevo jugador
                if (jugador.JugadorId == 0)
                {
                    jugador.JugadorId = estructuraJugadores.SiguienteIdJugador();
                }

                return estructuraJugadores.GuardarJugadorSQL(jugador);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar jugador: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para eliminar un jugador
        public static bool EliminarJugador(int jugadorId)
        {
            try
            {
                return estructuraJugadores.EliminarJugadorSQL(jugadorId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar jugador: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Metodo para obtener el siguiente ID de jugador
        public static int ObtenerSiguienteId()
        {
            try
            {
                return estructuraJugadores.SiguienteIdJugador();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener siguiente ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // Método para listar posiciones
        public static DataTable ListarPosiciones()
        {
            try
            {
                return estructuraPosiciones.ListarPosicionesSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar posiciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método para validar la edad del jugador según la categoría
        public static bool ValidarEdadJugador(DateTime fechaNacimiento, int categoriaEtariaId)
        {
            try
            {
                // Obtener la edad máxima de la categoría
                int edadMaxima = estructuraEquipos.ObtenerEdadMaximaCategoria(categoriaEtariaId);
                if (edadMaxima == 0) return true; // Categoría adulta

                // Calcular edad
                int edad = DateTime.Today.Year - fechaNacimiento.Year;
                if (fechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;

                return edad <= edadMaxima;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar edad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para obtener el espacio disponible en un equipo
        public static string ObtenerEspacioEquipo(int equipoId)
        {
            try
            {
                int jugadoresActivos = estructuraJugadores.ContarJugadoresActivos(equipoId);
                return $"Jugadores registrados: {jugadoresActivos}/12";
            }
            catch
            {
                return "No disponible";
            }
        }

        // En EstructuraJugadores.cs
        public static int ContarJugadoresActivos(int equipoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jugadores WHERE EquipoId = " + equipoId + " AND Activo = 1";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return count;
            }
            catch
            {
                return -1;
            }
        }
    }
}
