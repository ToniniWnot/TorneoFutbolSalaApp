using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraFases
    {
        // Listar fases activas como DataTable
        public DataTable ListarFasesSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT FaseId, Nombre, Descripcion, Orden FROM FasesTorneo WHERE Activo = 1 ORDER BY Orden";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();
                
                return dt;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar fases: " + e.Message);
                return null;
            }
        }

        // Obtener el ID de la fase regular
        public int ObtenerIdFaseRegularSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT FaseId FROM FasesTorneo WHERE Nombre = 'Regular' AND Activo = 1";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                var resultado = comando.ExecuteScalar();
                conexion.Desconectar();
                
                if (resultado != null)
                {
                    return Convert.ToInt32(resultado);
                }
                
                return 1; // Por defecto, la fase regular debe ser ID 1
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener ID de fase regular: " + e.Message);
                return 1;
            }
        }

        // Verifica si existe una fase regular activa
        public bool ExisteFaseRegularSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM FasesTorneo WHERE Activo = 1";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                
                return count > 0;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al verificar fases: " + e.Message);
                return false;
            }
        }
    }
}
