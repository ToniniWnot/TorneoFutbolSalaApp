using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class CategoriaEtaria
    {
        // Atributos / Propiedades
        public int CategoriaEtariaId { get; set; }
        public string Nombre { get; set; }
        public int EdadMaxima { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
