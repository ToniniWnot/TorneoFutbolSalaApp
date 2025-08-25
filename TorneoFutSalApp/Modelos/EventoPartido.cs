using System;

namespace TorneoFutSalApp.Modelos
{
    public class EventoPartido
    {
        public int EventoId { get; set; }
        public int EncuentroId { get; set; }
        public int JugadorId { get; set; }
        public int TipoEventoId { get; set; }
        public int Minuto { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int UsuarioRegistroId { get; set; }

        public EventoPartido()
        {
            FechaRegistro = DateTime.Now;
            Descripcion = "";
        }

        public EventoPartido(int eventoId, int encuentroId, int jugadorId, int tipoEventoId, 
                           int minuto, string descripcion, int usuarioRegistroId)
        {
            EventoId = eventoId;
            EncuentroId = encuentroId;
            JugadorId = jugadorId;
            TipoEventoId = tipoEventoId;
            Minuto = minuto;
            Descripcion = descripcion ?? "";
            UsuarioRegistroId = usuarioRegistroId;
            FechaRegistro = DateTime.Now;
        }
    }
}