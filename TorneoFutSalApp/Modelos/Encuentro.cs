using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Encuentro
    {
        public int EncuentroId { get; set; }
        public int JornadaId { get; set; }
        public int EquipoCasaId { get; set; }
        public int EquipoVisitaId { get; set; }
        public DateTime? FechaHora { get; set; }
        public int GolesEquipoCasa { get; set; }
        public int GolesEquipoVisita { get; set; }
        public int EstadoId { get; set; }
        public int? ArbitroId { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
