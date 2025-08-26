using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Posicion
    {
        // Atributos / Propiedades
        public int PosicionId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }

        // Constructor vacío
        public Posicion()
        {
        }

        // Constructor con parámetros
        public Posicion(int posicionId, string nombre, string descripcion, bool activo)
        {
            PosicionId = posicionId;
            Nombre = nombre;
            Descripcion = descripcion;
            Activo = activo;
        }
    }
}
