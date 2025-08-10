using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    /// <summary>
    /// Clase para operaciones directas con la base de datos relacionadas a torneos
    /// </summary>
    public class EstructuraTorneos
    {
        /// <summary>
        /// Obtiene todos los torneos activos de la base de datos
        /// </summary>
        /// <returns>DataTable con los torneos o null si hay error</returns>
        public DataTable ListarTorneosSQL()
        {
            try
            {
                ConexionBD conex = new ConexionBD();
                string sql = "SELECT * FROM Torneos WHERE Activo = 1";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());
                SqlDataReader dr = comando.ExecuteReader();
                DataTable torneos = new DataTable();
                torneos.Load(dr);
                conex.Desconectar();
                return torneos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar torneos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Verifica si un torneo existe en la base de datos
        /// </summary>
        /// <param name="id">ID del torneo a buscar</param>
        /// <returns>True si existe, False si no existe o hay error</returns>
        public bool ExisteTorneoSQL(int id)
        {
            try
            {
                ConexionBD conex = new ConexionBD();
                string sql = "SELECT 1 FROM Torneos WHERE TorneoId = @Id";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());
                comando.Parameters.AddWithValue("@Id", id);
                bool existe = comando.ExecuteScalar() != null;
                conex.Desconectar();
                return existe;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica si ya existe un torneo con el mismo nombre y año
        /// </summary>
        /// <param name="nombre">Nombre del torneo</param>
        /// <param name="ano">Año de realización</param>
        /// <param name="torneoIdExcluir">ID a excluir (para ediciones)</param>
        /// <returns>True si ya existe, False si está disponible</returns>
        public bool NombreTorneoExisteSQL(string nombre, int ano, int? torneoIdExcluir = null)
        {
            try
            {
                ConexionBD conex = new ConexionBD();
                string sql = @"SELECT 1 FROM Torneos 
                             WHERE Nombre = @Nombre AND AnoRealizacion = @Ano AND Activo = 1";

                if (torneoIdExcluir.HasValue)
                    sql += " AND TorneoId != @TorneoId";

                SqlCommand comando = new SqlCommand(sql, conex.Conectar());
                comando.Parameters.AddWithValue("@Nombre", nombre);
                comando.Parameters.AddWithValue("@Ano", ano);

                if (torneoIdExcluir.HasValue)
                    comando.Parameters.AddWithValue("@TorneoId", torneoIdExcluir.Value);

                bool existe = comando.ExecuteScalar() != null;
                conex.Desconectar();
                return existe;
            }
            catch
            {
                return true; // Por seguridad, asumir que existe si hay error
            }
        }

        /// <summary>
        /// Guarda un torneo en la base de datos (inserta o actualiza)
        /// </summary>
        /// <param name="torneo">Datos del torneo</param>
        /// <returns>True si la operación fue exitosa</returns>
        public bool GuardarTorneoSQL(Torneo torneo)
        {
            try
            {
                ConexionBD conex = new ConexionBD();
                string sql;
                bool esNuevo = !ExisteTorneoSQL(torneo.TorneoId);

                if (esNuevo)
                {
                    sql = @"INSERT INTO Torneos 
                          (Nombre, CategoriaEtariaId, CategoriaGeneroId, AnoRealizacion, 
                           FechaInicio, FechaFin, EstadoId, UsuarioCreadorId, Activo) 
                          VALUES 
                          (@Nombre, @CategoriaEtariaId, @CategoriaGeneroId, @AnoRealizacion, 
                           @FechaInicio, @FechaFin, @EstadoId, @UsuarioCreadorId, 1)";
                }
                else
                {
                    sql = @"UPDATE Torneos SET 
                          Nombre = @Nombre,
                          CategoriaEtariaId = @CategoriaEtariaId,
                          CategoriaGeneroId = @CategoriaGeneroId,
                          AnoRealizacion = @AnoRealizacion,
                          FechaInicio = @FechaInicio,
                          FechaFin = @FechaFin,
                          EstadoId = @EstadoId
                          WHERE TorneoId = @TorneoId";
                }

                SqlCommand comando = new SqlCommand(sql, conex.Conectar());

                comando.Parameters.AddWithValue("@Nombre", torneo.Nombre);
                comando.Parameters.AddWithValue("@CategoriaEtariaId", torneo.CategoriaEtariaId);
                comando.Parameters.AddWithValue("@CategoriaGeneroId", torneo.CategoriaGeneroId);
                comando.Parameters.AddWithValue("@AnoRealizacion", torneo.AnoRealizacion);
                comando.Parameters.AddWithValue("@EstadoId", torneo.EstadoId);
                comando.Parameters.AddWithValue("@UsuarioCreadorId", torneo.UsuarioCreadorId);
                comando.Parameters.AddWithValue("@FechaInicio", torneo.FechaInicio ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@FechaFin", torneo.FechaFin ?? (object)DBNull.Value);

                if (!esNuevo)
                {
                    comando.Parameters.AddWithValue("@TorneoId", torneo.TorneoId);
                }

                int resultado = comando.ExecuteNonQuery();
                conex.Desconectar();
                return resultado > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar torneo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Realiza borrado lógico de un torneo
        /// </summary>
        /// <param name="id">ID del torneo a desactivar</param>
        /// <returns>True si la operación fue exitosa</returns>
        public bool EliminarTorneoSQL(int id)
        {
            try
            {
                ConexionBD conex = new ConexionBD();
                string sql = "UPDATE Torneos SET Activo = 0 WHERE TorneoId = @Id";
                SqlCommand comando = new SqlCommand(sql, conex.Conectar());
                comando.Parameters.AddWithValue("@Id", id);
                int resultado = comando.ExecuteNonQuery();
                conex.Desconectar();
                return resultado > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar torneo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
