using Microsoft.Data.SqlClient; 
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TorneoFutSalApp.Estructuras
{
    internal class ConexionBD
    {
        // Conexion a la base de datos
        SqlConnection con;

        // String de conexion
        String Conector = "Data Source = localhost\\SQLEXPRESS; " +
                          "Initial Catalog = TorneoFutbolSala;" +
                          "User = adminTor;" +
                          "Password = adminTor123;" +
                          "Integrated Security = True;" +
                          "TrustServerCertificate=True;";

        // Constructor de la clase ConexionBD
        public ConexionBD()
        {
            con = new SqlConnection(Conector);
        }

        // Metodo para abrir la conexion
        public SqlConnection Conectar()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                return con;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
                return null;
            }
        }

        // Metodo para cerrar la conexion
        public bool Desconectar()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desconectar: " + ex.Message);
                return false;
            }
        }
    }
}
