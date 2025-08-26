using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Torneo
    {
        // Atributos
        private int torneoId;
        private string nombre;
        private int categoriaEtariaId;
        private int categoriaGeneroId;
        private int anoRealizacion;
        private DateTime? fechaInicio;
        private DateTime? fechaFin;
        private int estadoId; 
        private int usuarioCreadorId;
        private DateTime fechaCreacion;
        private bool activo;

        // Constructores
        public Torneo()
        {
            this.activo = true;
            this.fechaCreacion = DateTime.Now;
        }

        // Constructor con parámetros
        public Torneo(int torneoId, string nombre, int categoriaEtariaId, int categoriaGeneroId,
                     int anoRealizacion, DateTime? fechaInicio, DateTime? fechaFin,
                     int estadoId, int usuarioCreadorId, DateTime fechaCreacion, bool activo)
        {
            this.torneoId = torneoId;
            this.nombre = nombre;
            this.categoriaEtariaId = categoriaEtariaId;
            this.categoriaGeneroId = categoriaGeneroId;
            this.anoRealizacion = anoRealizacion;
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
            this.estadoId = estadoId; 
            this.usuarioCreadorId = usuarioCreadorId;
            this.fechaCreacion = fechaCreacion;
            this.activo = activo;
        }

        // Propiedades
        public int TorneoId { get => torneoId; set => torneoId = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int CategoriaEtariaId { get => categoriaEtariaId; set => categoriaEtariaId = value; }
        public int CategoriaGeneroId { get => categoriaGeneroId; set => categoriaGeneroId = value; }
        public int AnoRealizacion { get => anoRealizacion; set => anoRealizacion = value; }
        public DateTime? FechaInicio { get => fechaInicio; set => fechaInicio = value; }
        public DateTime? FechaFin { get => fechaFin; set => fechaFin = value; }
        public int EstadoId { get => estadoId; set => estadoId = value; } 
        public int UsuarioCreadorId { get => usuarioCreadorId; set => usuarioCreadorId = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }
        public bool Activo { get => activo; set => activo = value; }
    }
}