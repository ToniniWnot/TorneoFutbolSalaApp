using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Jornada
    {

        // Atributos 
        private int jornadaId;
        private int torneoId;
        private int faseId;
        private int numeroJornada;
        private DateTime? fechaInicio;
        private DateTime? fechaFin;
        private int estadoId;

        // Constructor vacío
        public Jornada()
        {
            EstadoId = 1; // Programada por defecto
        }

        // Constructor con parámetros
        public Jornada(int jornadaId, int torneoId, int faseId, int numeroJornada, 
                      DateTime? fechaInicio, DateTime? fechaFin, int estadoId)
        {
            JornadaId = jornadaId;
            TorneoId = torneoId;
            FaseId = faseId;
            NumeroJornada = numeroJornada;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            EstadoId = estadoId;
        }

        // Propiedades
        public int JornadaId { get => jornadaId; set => jornadaId = value; }
        public int TorneoId { get => torneoId; set => torneoId = value; }
        public int FaseId { get => faseId; set => faseId = value; }
        public int NumeroJornada { get => numeroJornada; set => numeroJornada = value; }
        public DateTime? FechaInicio { get => fechaInicio; set => fechaInicio = value; }
        public DateTime? FechaFin { get => fechaFin; set => fechaFin = value; }
        public int EstadoId { get => estadoId; set => estadoId = value; }
    }
}
