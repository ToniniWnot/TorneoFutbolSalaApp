using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraTorneos
    {
        // Método para obtener todos los torneos activos
        public DataTable ListarTorneosSQL()
        {
            DataTable torneos = new DataTable();

            try
            {
                string sql = "SELECT * FROM Torneos WHERE Activo = 1";
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader dr = comando.ExecuteReader();
                torneos.Load(dr);
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar torneos: " + ex.Message);
            }

            return torneos;
        }

        // Método para verificar si un torneo existe
        public bool ExisteTorneoSQL(int id)
        {
            bool existe = false;

            try
            {
                string sql = "SELECT 1 FROM Torneos WHERE TorneoId = " + id;
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                existe = comando.ExecuteScalar() != null;
                conexion.Desconectar();
            }
            catch
            {
                existe = false;
            }

            return existe;
        }

        // Método para verificar si existe un torneo con mismo nombre y año
        public bool NombreTorneoExisteSQL(string nombre, int ano, int? torneoIdExcluir = null)
        {
            bool existe = false;

            try
            {
                string sql = "SELECT 1 FROM Torneos WHERE Nombre = '" + nombre +
                            "' AND AnoRealizacion = " + ano + " AND Activo = 1";

                if (torneoIdExcluir.HasValue)
                {
                    sql += " AND TorneoId != " + torneoIdExcluir.Value;
                }

                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                existe = comando.ExecuteScalar() != null;
                conexion.Desconectar();
            }
            catch
            {
                existe = true; // Por seguridad, asumir que existe si hay error
            }

            return existe;
        }

        // Método para guardar torneo (insertar/actualizar)
        public bool GuardarTorneoSQL(Torneo t)
        {
            string sql;

            if (ExisteTorneoSQL(t.TorneoId))
            {
                // UPDATE
                sql = "UPDATE Torneos SET " +
                      "Nombre = '" + t.Nombre + "', " +
                      "CategoriaEtariaId = " + t.CategoriaEtariaId + ", " +
                      "CategoriaGeneroId = " + t.CategoriaGeneroId + ", " +
                      "AnoRealizacion = " + t.AnoRealizacion + ", " +
                      "FechaInicio = " + (t.FechaInicio.HasValue ? "'" + t.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      "FechaFin = " + (t.FechaFin.HasValue ? "'" + t.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      "EstadoId = " + t.EstadoId + " " +
                      "WHERE TorneoId = " + t.TorneoId;
            }
            else
            {
                // INSERT
                sql = "INSERT INTO Torneos (Nombre, CategoriaEtariaId, CategoriaGeneroId, AnoRealizacion, FechaInicio, FechaFin, EstadoId, UsuarioCreadorId, Activo) VALUES (" +
                      "'" + t.Nombre + "', " +
                      t.CategoriaEtariaId + ", " +
                      t.CategoriaGeneroId + ", " +
                      t.AnoRealizacion + ", " +
                      (t.FechaInicio.HasValue ? "'" + t.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      (t.FechaFin.HasValue ? "'" + t.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                      t.EstadoId + ", " +
                      t.UsuarioCreadorId + ", 1)";
            }

            try
            {
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int cantidad = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return cantidad == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar torneo: " + ex.Message);
                return false;
            }
        }

        // Método para eliminar (desactivar) un torneo
        public bool EliminarTorneoSQL(int id)
        {
            try
            {
                string sql = "UPDATE Torneos SET Activo = 0 WHERE TorneoId = " + id;
                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int resultado = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return resultado == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar torneo: " + ex.Message);
                return false;
            }
        }
    }
}   