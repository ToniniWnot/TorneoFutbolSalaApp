using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraPosiciones
    {
        // Método para listar posiciones como DataTable (manteniendo tu versión original)
        public DataTable ListarPosicionesSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT PosicionId, Nombre, Descripcion FROM Posiciones WHERE Activo = 1 ORDER BY Nombre";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                return dt;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar posiciones: " + e.Message);
                return null;
            }
        }

        // Nuevo método para listar posiciones como List<Posicion>
        public List<Posicion> ListarPosicionesComoModelo()
        {
            List<Posicion> posiciones = new List<Posicion>();

            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT PosicionId, Nombre, Descripcion, Activo FROM Posiciones WHERE Activo = 1 ORDER BY Nombre";

                using (SqlCommand comando = new SqlCommand(sql, conexion.Conectar()))
                {
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            posiciones.Add(new Posicion(
                                Convert.ToInt32(reader["PosicionId"]),
                                reader["Nombre"].ToString(),
                                reader["Descripcion"].ToString(),
                                Convert.ToBoolean(reader["Activo"]
                                )));

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar posiciones: " + ex.Message);
            }

            return posiciones;
        }

        // Método para obtener una posición específica por ID
        public Posicion ObtenerPosicionPorId(int posicionId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = $"SELECT PosicionId, Nombre, Descripcion, Activo FROM Posiciones WHERE PosicionId = {posicionId}";

                using (SqlCommand comando = new SqlCommand(sql, conexion.Conectar()))
                {
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Posicion(
                                Convert.ToInt32(reader["PosicionId"]),
                                reader["Nombre"].ToString(),
                                reader["Descripcion"].ToString(),
                                Convert.ToBoolean(reader["Activo"])
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener posición: " + ex.Message);
            }

            return null;
        }
    }
}