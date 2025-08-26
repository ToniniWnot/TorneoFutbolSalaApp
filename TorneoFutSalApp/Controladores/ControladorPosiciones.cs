using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorPosiciones
    {
        private static readonly EstructuraPosiciones estructuraPosiciones = new EstructuraPosiciones();

        // Métodos para listar posiciones
        public static DataTable ListarPosicionesDataTable()
        {
            return estructuraPosiciones.ListarPosicionesSQL();
        }

        // Método para listar posiciones como lista de modelos
        public static List<Posicion> ListarPosiciones()
        {
            return estructuraPosiciones.ListarPosicionesComoModelo();
        }

        // Método para obtener una posición por ID
        public static Posicion ObtenerPosicion(int posicionId)
        {
            return estructuraPosiciones.ObtenerPosicionPorId(posicionId);
        }

        // Método para validar si una posición existe y está activa
        public static bool ValidarPosicion(int posicionId)
        {
            try
            {
                var posicion = estructuraPosiciones.ObtenerPosicionPorId(posicionId);
                return posicion != null && posicion.Activo;
            }
            catch
            {
                return false;
            }
        }
    }
}