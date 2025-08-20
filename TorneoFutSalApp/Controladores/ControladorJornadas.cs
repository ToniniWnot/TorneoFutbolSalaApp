using Microsoft.Data.SqlClient;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorJornadas
    {
        private static readonly EstructuraJornadas estructuraJornadas = new EstructuraJornadas();
        private static readonly EstructuraEncuentros estructuraEncuentros = new EstructuraEncuentros();

        public static bool GenerarJornadasTorneo(int torneoId, List<int> equiposIds)
        {
            if (equiposIds.Count < 2)
            {
                MessageBox.Show("Se necesitan al menos 2 equipos para generar jornadas");
                return false;
            }

            // Algoritmo de todos contra todos
            var emparejamientos = GenerarEmparejamientos(equiposIds);

            // Crear jornadas
            for (int i = 0; i < emparejamientos.Count; i++)
            {
                var jornada = new Jornada
                {
                    JornadaId = estructuraJornadas.SiguienteIdJornada(),
                    TorneoId = torneoId,
                    FaseId = 1, // Fase Regular
                    NumeroJornada = i + 1,
                    EstadoId = 1, // Programada
                    FechaCreacion = DateTime.Now
                };

                if (!estructuraJornadas.GuardarJornada(jornada))
                    return false;

                // Guardar encuentros de la jornada
                foreach (var (casa, visita) in emparejamientos[i])
                {
                    var encuentro = new Encuentro
                    {
                        EncuentroId = estructuraEncuentros.SiguienteIdEncuentro(),
                        JornadaId = jornada.JornadaId,
                        EquipoCasaId = casa,
                        EquipoVisitaId = visita,
                        EstadoId = 1, // Programado
                        FechaRegistro = DateTime.Now
                    };

                    if (!estructuraEncuentros.GuardarEncuentro(encuentro))
                        return false;
                }
            }

            return true;
        }

        private static List<List<(int, int)>> GenerarEmparejamientos(List<int> equiposIds)
        {
            var emparejamientos = new List<List<(int, int)>>();
            int n = equiposIds.Count;

            // Algoritmo round-robin para todos contra todos
            for (int jornada = 0; jornada < n - 1; jornada++)
            {
                var jornadaActual = new List<(int, int)>();

                for (int i = 0; i < n / 2; i++)
                {
                    int casa = equiposIds[i];
                    int visita = equiposIds[n - 1 - i];

                    // Alternar localía
                    if (jornada % 2 == 0)
                        jornadaActual.Add((casa, visita));
                    else
                        jornadaActual.Add((visita, casa));
                }

                emparejamientos.Add(jornadaActual);

                // Rotar equipos
                int ultimo = equiposIds[n - 1];
                equiposIds.RemoveAt(n - 1);
                equiposIds.Insert(1, ultimo);
            }

            return emparejamientos;
        }
    }
}
