using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorFases
    {
        private static readonly EstructuraFases estructuraFases = new EstructuraFases();

        // Método para listar fases
        public static DataTable ListarFasesTorneo()
        {
            try
            {
                return estructuraFases.ListarFasesSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar fases: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Método para obtener el ID de la fase regular
        public static int ObtenerIdFaseRegular()
        {
            try
            {
                return estructuraFases.ObtenerIdFaseRegularSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener fase regular: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1; // Por defecto, asumir que la fase regular es 1
            }
        }

        // Método para verificar si existe una fase regular
        public static bool ExisteFaseRegular()
        {
            try
            {
                return estructuraFases.ExisteFaseRegularSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar fase regular: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
