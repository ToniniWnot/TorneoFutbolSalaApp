using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Sancion
    {
        // Atributos / Propiedades

        public string Cedula { get; set; }
        public string NombreJugador { get; set; }
        public string NombreEquipo { get; set; }
        public string TipoSancion { get; set; }
        public decimal Monto { get; set; }
        public string EstadoPago { get; set; }
    }
}