using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Jornada
    {
        public int JornadaId { get; set; }
        public int TorneoId { get; set; }
        public int FaseId { get; set; }
        public int NumeroJornada { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int EstadoId { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
