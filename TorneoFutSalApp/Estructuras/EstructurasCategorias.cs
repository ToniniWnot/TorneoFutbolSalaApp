using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraCategorias
    {

        // Método para listar categorías etarias desde la base de datos
        public DataTable ListarCategoriasEtariasSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT CategoriaEtariaId, Nombre, EdadMaxima, Descripcion " +
                             "FROM CategoriasEtarias WHERE Activo = 1 ORDER BY EdadMaxima";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar categorías etarias: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método para listar categorías de género desde la base de datos
        public DataTable ListarCategoriasGeneroSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT CategoriaGeneroId, Nombre, Descripcion " +
                             "FROM CategoriasGenero WHERE Activo = 1 ORDER BY Nombre";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar categorías de género: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
