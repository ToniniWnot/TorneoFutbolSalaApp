using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    /// <summary>
    /// Modelo que representa un torneo de fútbol sala
    /// </summary>
    public class Torneo
    {
        public int TorneoId { get; set; }

        /// <summary>Nombre del torneo (máx. 150 caracteres)</summary>
        public string Nombre { get; set; }

        /// <summary>ID de la categoría etaria (relación con tabla CategoriasEtarias)</summary>
        public int CategoriaEtariaId { get; set; }

        /// <summary>ID de la categoría de género (relación con tabla CategoriasGenero)</summary>
        public int CategoriaGeneroId { get; set; }

        /// <summary>Año de realización del torneo</summary>
        public int AnoRealizacion { get; set; }

        /// <summary>Fecha de inicio (opcional)</summary>
        public DateTime? FechaInicio { get; set; }

        /// <summary>Fecha de finalización (opcional)</summary>
        public DateTime? FechaFin { get; set; }

        /// <summary>ID del estado actual (relación con tabla Estados)</summary>
        public int EstadoId { get; set; }

        /// <summary>ID del usuario creador (relación con tabla Usuarios)</summary>
        public int UsuarioCreadorId { get; set; }

        /// <summary>Indica si el torneo está activo (borrado lógico)</summary>
        public bool Activo { get; set; } = true;

        public Torneo()
        {
            FechaInicio = null;
            FechaFin = null;
            Activo = true;
        }
    }
}