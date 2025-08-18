using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Jugador
    {
        // Atributos
        private int jugadorId;
        private int equipoId;
        private string cedula;
        private string nombreCompleto;
        private DateTime fechaNacimiento;
        private int? posicionId;
        private int? numeroJugador;
        private DateTime fechaInscripcion;
        private bool activo;

        // Constructores
        public Jugador()
        {
            this.fechaInscripcion = DateTime.Now;
            this.activo = true;
        }

        public Jugador(int jugadorId, int equipoId, string cedula, string nombreCompleto,
                     DateTime fechaNacimiento, int? posicionId, int? numeroJugador,
                     DateTime fechaInscripcion, bool activo)
        {
            this.jugadorId = jugadorId;
            this.equipoId = equipoId;
            this.cedula = cedula;
            this.nombreCompleto = nombreCompleto;
            this.fechaNacimiento = fechaNacimiento;
            this.posicionId = posicionId;
            this.numeroJugador = numeroJugador;
            this.fechaInscripcion = fechaInscripcion;
            this.activo = activo;
        }

        // Propiedades
        public int JugadorId { get => jugadorId; set => jugadorId = value; }
        public int EquipoId { get => equipoId; set => equipoId = value; }
        public string Cedula { get => cedula; set => cedula = value; }
        public string NombreCompleto { get => nombreCompleto; set => nombreCompleto = value; }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public int? PosicionId { get => posicionId; set => posicionId = value; }
        public int? NumeroJugador { get => numeroJugador; set => numeroJugador = value; }
        public DateTime FechaInscripcion { get => fechaInscripcion; set => fechaInscripcion = value; }
        public bool Activo { get => activo; set => activo = value; }
    }
}
