using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    internal class CategoriaEtaria
    {
        public int CategoriaEtariaId { get; set; }
        public string Nombre { get; set; }
        public int EdadMaxima { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
