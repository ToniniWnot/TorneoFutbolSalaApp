namespace TorneoFutSalApp.Modelos
{
    public class TipoEvento
    {
        // Atributos / Propiedades
        public int TipoEventoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool EsSancionable { get; set; }
        public bool Activo { get; set; }

        // Constructores
        public TipoEvento()
        {
            Nombre = "";
            Descripcion = "";
            EsSancionable = false;
            Activo = true;
        }

        // Constructor con parámetros
        public TipoEvento(int tipoEventoId, string nombre, string descripcion, bool esSancionable, bool activo)
        {
            TipoEventoId = tipoEventoId;
            Nombre = nombre ?? "";
            Descripcion = descripcion ?? "";
            EsSancionable = esSancionable;
            Activo = activo;
        }
    }
}