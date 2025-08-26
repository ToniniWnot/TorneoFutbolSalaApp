using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Equipo
    {
        // Atributos
        private int equipoId;
        private int torneoId;
        private string nombre;
        private string lugarOrigen;
        private DateTime fechaInscripcion;
        private bool activo;

        // Constructores
        public Equipo()
        {
            this.fechaInscripcion = DateTime.Now;
            this.activo = true;
        }

        // Constructor con parámetros
        public Equipo(int equipoId, int torneoId, string nombre,
                     string lugarOrigen, DateTime fechaInscripcion, bool activo)
        {
            this.equipoId = equipoId;
            this.torneoId = torneoId;
            this.nombre = nombre;
            this.lugarOrigen = lugarOrigen;
            this.fechaInscripcion = fechaInscripcion;
            this.activo = activo;
        }

        // Propiedades
        public int EquipoId { get => equipoId; set => equipoId = value; }
        public int TorneoId { get => torneoId; set => torneoId = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string LugarOrigen { get => lugarOrigen; set => lugarOrigen = value; }
        public DateTime FechaInscripcion { get => fechaInscripcion; set => fechaInscripcion = value; }
        public bool Activo { get => activo; set => activo = value; }
    }
}
