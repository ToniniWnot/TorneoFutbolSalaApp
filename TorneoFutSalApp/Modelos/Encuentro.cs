using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Encuentro
    {
        // Atributos
        private int encuentroId;
        private int jornadaId;
        private int equipoCasaId;
        private int equipoVisitaId;
        private DateTime? fechaHora;
        private int golesEquipoCasa;
        private int golesEquipoVisita;
        private int estadoId;
        private int? arbitroId;
        private string observaciones;
        private DateTime fechaRegistro;

        // Constructor vacío
        public Encuentro()
        {
            GolesEquipoCasa = 0;
            GolesEquipoVisita = 0;
            EstadoId = 1; // Programado por defecto
            FechaRegistro = DateTime.Now;
            Observaciones = "";
        }

        // Constructor con parámetros
        public Encuentro(int encuentroId, int jornadaId, int equipoCasaId, int equipoVisitaId,
                        DateTime? fechaHora, int golesEquipoCasa, int golesEquipoVisita,
                        int estadoId, int? arbitroId, string observaciones, DateTime fechaRegistro)
        {
            EncuentroId = encuentroId;
            JornadaId = jornadaId;
            EquipoCasaId = equipoCasaId;
            EquipoVisitaId = equipoVisitaId;
            FechaHora = fechaHora;
            GolesEquipoCasa = golesEquipoCasa;
            GolesEquipoVisita = golesEquipoVisita;
            EstadoId = estadoId;
            ArbitroId = arbitroId;
            Observaciones = observaciones ?? "";
            FechaRegistro = fechaRegistro;
        }

        // Propiedades

        public int EncuentroId { get => encuentroId; set => encuentroId = value; }
        public int JornadaId { get => jornadaId; set => jornadaId = value; }
        public int EquipoCasaId { get => equipoCasaId; set => equipoCasaId = value; }
        public int EquipoVisitaId { get => equipoVisitaId; set => equipoVisitaId = value; }
        public DateTime? FechaHora { get => fechaHora; set => fechaHora = value; }
        public int GolesEquipoCasa { get => golesEquipoCasa; set => golesEquipoCasa = value; }
        public int GolesEquipoVisita { get => golesEquipoVisita; set => golesEquipoVisita = value; }
        public int EstadoId { get => estadoId; set => estadoId = value; }
        public int? ArbitroId { get => arbitroId; set => arbitroId = value; }
        public string Observaciones { get => observaciones; set => observaciones = value; }
        public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }
    }
}
