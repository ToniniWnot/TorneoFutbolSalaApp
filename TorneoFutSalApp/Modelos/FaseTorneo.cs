using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class FaseTorneo
    {

        // Atributos
        public int FaseId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Orden { get; set; }
        public bool Activo { get; set; }

        // Constructor vacío
        public FaseTorneo()
        {
            Activo = true;
        }

        // Constructor con parámetros
        public FaseTorneo(int faseId, string nombre, string descripcion, int orden, bool activo)
        {
            FaseId = faseId;
            Nombre = nombre;
            Descripcion = descripcion;
            Orden = orden;
            Activo = activo;
        }
    }
}
