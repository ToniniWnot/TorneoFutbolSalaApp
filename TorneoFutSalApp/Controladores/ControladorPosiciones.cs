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

        public static DataTable ListarPosicionesDataTable()
        {
            return estructuraPosiciones.ListarPosicionesSQL();
        }

        public static List<Posicion> ListarPosiciones()
        {
            return estructuraPosiciones.ListarPosicionesComoModelo();
        }

        public static Posicion ObtenerPosicion(int posicionId)
        {
            return estructuraPosiciones.ObtenerPosicionPorId(posicionId);
        }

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