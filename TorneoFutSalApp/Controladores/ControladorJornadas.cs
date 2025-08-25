using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorJornadas
    {
        private static readonly EstructuraJornadas estructuraJornadas = new EstructuraJornadas();
        private static readonly EstructuraEncuentros estructuraEncuentros = new EstructuraEncuentros();

        // Método principal para generar jornadas desde el botón - CORREGIDO CON FECHAS AUTOMÁTICAS
        public static bool GenerarJornadasTorneo(int torneoId)
        {
            try
            {
                // Verificar que el torneo existe y está en estado "Planificación"
                if (!ValidarTorneoParaGenerarJornadas(torneoId))
                    return false;

                // Obtener ID de fase regular (ya existe en la BD)
                int faseRegularId = ControladorFases.ObtenerIdFaseRegular();

                // Obtener equipos del torneo
                var equiposIds = ObtenerEquiposTorneo(torneoId);
                
                if (equiposIds.Count < 2)
                {
                    MessageBox.Show("Se necesitan al menos 2 equipos para generar jornadas", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Verificar si ya existen jornadas
                if (YaExistenJornadas(torneoId))
                {
                    if (MessageBox.Show("Ya existen jornadas para este torneo. ¿Desea regenerarlas?",
                                      "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        return false;
                    
                    // Eliminar jornadas existentes
                    if (!EliminarJornadasExistentes(torneoId))
                    {
                        MessageBox.Show("Error al eliminar jornadas existentes", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                // Generar emparejamientos todos contra todos
                var emparejamientos = GenerarEmparejamientosTodosContraTodos(equiposIds);

                // NUEVA VALIDACIÓN: Verificar que el fixture completo esté bien construido
                if (!ValidarFixtureCompleto(emparejamientos, equiposIds))
                {
                    MessageBox.Show("Error en la generación del fixture. Revise la configuración del torneo.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Obtener árbitros disponibles
                var arbitros = ObtenerArbitrosDisponibles();

                // CORREGIDO: Obtener configuración automática inteligente
                var configuracion = ObtenerConfiguracionAutomatica(torneoId, emparejamientos.Count);
                DateTime fechaInicioAutomatica = configuracion.fechaInicio;
                TimeSpan horaInicioAutomatica = configuracion.horaInicio;
                int diasEntreJornadasAutomatico = configuracion.diasEntreJornadas;
                int minutosEntreEncuentrosAutomatico = configuracion.minutosEntreEncuentros;

                DateTime fechaFinalEstimada = fechaInicioAutomatica.AddDays(diasEntreJornadasAutomatico * (emparejamientos.Count - 1));

                // Mostrar información del proceso
                int totalJornadas = emparejamientos.Count;
                int totalEncuentros = emparejamientos.Sum(j => j.Count);
                
                string mensaje = $"Se generarán con configuración automática:\n" +
                               $"• {totalJornadas} jornadas\n" +
                               $"• {totalEncuentros} encuentros\n" +
                               $"• {equiposIds.Count} equipos participantes\n" +
                               $"• {arbitros.Count} árbitros disponibles\n" +
                               $"• Fecha inicio: {fechaInicioAutomatica:dd/MM/yyyy}\n" +
                               $"• Hora inicio: {horaInicioAutomatica:hh\\:mm}\n" +
                               $"• Días entre jornadas: {diasEntreJornadasAutomatico}\n" +
                               $"• Minutos entre encuentros: {minutosEntreEncuentrosAutomatico}\n" +
                               $"• Fecha final estimada: {fechaFinalEstimada:dd/MM/yyyy}\n\n" +
                               $"¿Desea continuar?";

                if (MessageBox.Show(mensaje, "Confirmar generación automática", 
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                    return false;

                // CORREGIDO: Crear jornadas y encuentros CON FECHAS AUTOMÁTICAS
                int arbitroIndex = 0;
                DateTime fechaActualJornada = fechaInicioAutomatica.Date;
                
                for (int i = 0; i < emparejamientos.Count; i++)
                {
                    // Calcular fechas de la jornada
                    DateTime fechaInicioJornada = fechaActualJornada;
                    DateTime fechaFinJornada = fechaActualJornada;

                    System.Diagnostics.Debug.WriteLine($"Jornada {i + 1}: {fechaInicioJornada:yyyy-MM-dd}");

                    var jornada = new Jornada
                    {
                        JornadaId = estructuraJornadas.SiguienteIdJornada(),
                        TorneoId = torneoId,
                        FaseId = faseRegularId,
                        NumeroJornada = i + 1,
                        FechaInicio = fechaInicioJornada, // AGREGADO: Asignar fecha a la jornada
                        FechaFin = fechaFinJornada,      // AGREGADO: Asignar fecha a la jornada
                        EstadoId = 1 // Programada
                    };

                    if (!estructuraJornadas.GuardarJornada(jornada))
                    {
                        MessageBox.Show($"Error al guardar jornada {i + 1}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // CORREGIDO: Asignar fechas y horas automáticas a los encuentros
                    DateTime fechaHoraEncuentro = fechaInicioJornada.Date.Add(horaInicioAutomatica);
                    
                    foreach (var (casa, visita) in emparejamientos[i])
                    {
                        System.Diagnostics.Debug.WriteLine($"Encuentro: {casa} vs {visita} - {fechaHoraEncuentro:yyyy-MM-dd HH:mm:ss}");

                        var encuentro = new Encuentro
                        {
                            EncuentroId = estructuraEncuentros.SiguienteIdEncuentro(),
                            JornadaId = jornada.JornadaId,
                            EquipoCasaId = casa,
                            EquipoVisitaId = visita,
                            FechaHora = fechaHoraEncuentro, // AGREGADO: Asignar fecha y hora automática
                            EstadoId = 1, // Programado
                            ArbitroId = arbitros.Count > 0 ? arbitros[arbitroIndex % arbitros.Count] : (int?)null,
                            FechaRegistro = DateTime.Now
                        };

                        if (!estructuraEncuentros.GuardarEncuentro(encuentro))
                        {
                            MessageBox.Show($"Error al guardar encuentro en jornada {i + 1}", "Error",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }

                        arbitroIndex++;
                        
                        // Incrementar hora para el siguiente encuentro
                        fechaHoraEncuentro = fechaHoraEncuentro.AddMinutes(minutosEntreEncuentrosAutomatico);
                        
                        // Si la hora pasa de las 22:00, continuar al día siguiente a la hora inicial
                        if (fechaHoraEncuentro.Hour >= 22)
                        {
                            fechaHoraEncuentro = fechaHoraEncuentro.Date.AddDays(1).Add(horaInicioAutomatica);
                            System.Diagnostics.Debug.WriteLine($"Hora pasó las 22:00, moviendo al día siguiente: {fechaHoraEncuentro:yyyy-MM-dd HH:mm:ss}");
                        }
                    }

                    // Avanzar a la siguiente fecha de jornada
                    fechaActualJornada = fechaActualJornada.AddDays(diasEntreJornadasAutomatico);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar jornadas: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método para generar jornadas con configuración manual de fechas - CORREGIDO
        public static bool GenerarJornadasConFechas(int torneoId, DateTime fechaInicio, TimeSpan horaInicio, 
                                           int diasEntreJornadas, int minutosEntreEncuentros)
        {
            try
            {
                // AGREGADO: Depuración de parámetros recibidos
                System.Diagnostics.Debug.WriteLine($"=== GenerarJornadasConFechas ===");
                System.Diagnostics.Debug.WriteLine($"TorneoId: {torneoId}");
                System.Diagnostics.Debug.WriteLine($"FechaInicio: {fechaInicio:yyyy-MM-dd}");
                System.Diagnostics.Debug.WriteLine($"HoraInicio: {horaInicio}");
                System.Diagnostics.Debug.WriteLine($"DiasEntreJornadas: {diasEntreJornadas}");
                System.Diagnostics.Debug.WriteLine($"MinutosEntreEncuentros: {minutosEntreEncuentros}");

                // Verificar que el torneo existe y está en estado "Planificación"
                if (!ValidarTorneoParaGenerarJornadas(torneoId))
                    return false;

                // Obtener ID de fase regular
                int faseRegularId = ControladorFases.ObtenerIdFaseRegular();

                // Obtener equipos del torneo
                var equiposIds = ObtenerEquiposTorneo(torneoId);
                
                if (equiposIds.Count < 2)
                {
                    MessageBox.Show("Se necesitan al menos 2 equipos para generar jornadas", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Verificar si ya existen jornadas
                if (YaExistenJornadas(torneoId))
                {
                    if (MessageBox.Show("Ya existen jornadas para este torneo. ¿Desea regenerarlas?",
                                      "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        return false;
                    
                    if (!EliminarJornadasExistentes(torneoId))
                    {
                        MessageBox.Show("Error al eliminar jornadas existentes", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                // Generar emparejamientos todos contra todos
                var emparejamientos = GenerarEmparejamientosTodosContraTodos(equiposIds);

                // Verificar que el fixture completo esté bien construido
                if (!ValidarFixtureCompleto(emparejamientos, equiposIds))
                {
                    MessageBox.Show("Error en la generación del fixture. Revise la configuración del torneo.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Obtener árbitros disponibles
                var arbitros = ObtenerArbitrosDisponibles();

                // CORREGIDO: Calcular fecha final estimada de forma segura
                DateTime fechaFinalEstimada = fechaInicio.AddDays(diasEntreJornadas * (emparejamientos.Count - 1));

                // Mostrar información del proceso
                int totalJornadas = emparejamientos.Count;
                int totalEncuentros = emparejamientos.Sum(j => j.Count);
                
                string mensaje = $"Configuración personalizada:\n" +
                               $"• {totalJornadas} jornadas\n" +
                               $"• {totalEncuentros} encuentros\n" +
                               $"• {equiposIds.Count} equipos participantes\n" +
                               $"• {arbitros.Count} árbitros disponibles\n" +
                               $"• Fecha inicio: {fechaInicio:dd/MM/yyyy}\n" +
                               $"• Hora inicio: {horaInicio:hh\\:mm}\n" +
                               $"• Días entre jornadas: {diasEntreJornadas}\n" +
                               $"• Minutos entre encuentros: {minutosEntreEncuentros}\n" +
                               $"• Fecha final estimada: {fechaFinalEstimada:dd/MM/yyyy}\n\n" +
                               $"¿Desea continuar?";

                if (MessageBox.Show(mensaje, "Confirmar generación con fechas personalizadas", 
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                    return false;

                // Crear jornadas y encuentros con fechas personalizadas
                int arbitroIndex = 0;
                DateTime fechaActualJornada = fechaInicio.Date; // CORREGIDO: Asegurar que es solo fecha
                
                for (int i = 0; i < emparejamientos.Count; i++)
                {
                    // CORREGIDO: Calcular fechas de la jornada de forma segura
                    DateTime fechaInicioJornada = fechaActualJornada;
                    DateTime fechaFinJornada = fechaActualJornada; // Para futsal, normalmente es el mismo día

                    System.Diagnostics.Debug.WriteLine($"Jornada {i + 1}: {fechaInicioJornada:yyyy-MM-dd}");

                    var nuevaJornada = new Jornada
                    {
                        JornadaId = estructuraJornadas.SiguienteIdJornada(),
                        TorneoId = torneoId,
                        FaseId = faseRegularId,
                        NumeroJornada = i + 1,
                        FechaInicio = fechaInicioJornada,
                        FechaFin = fechaFinJornada,
                        EstadoId = 1 // Programada
                    };

                    if (!estructuraJornadas.GuardarJornada(nuevaJornada))
                    {
                        MessageBox.Show($"Error al guardar jornada {i + 1}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // CORREGIDO: Asignar fechas y horas específicas de forma segura
                    DateTime fechaHoraEncuentro = fechaInicioJornada.Date.Add(horaInicio);
                    
                    foreach (var (casa, visita) in emparejamientos[i])
                    {
                        System.Diagnostics.Debug.WriteLine($"Encuentro: {casa} vs {visita} - {fechaHoraEncuentro:yyyy-MM-dd HH:mm:ss}");

                        var nuevoEncuentro = new Encuentro
                        {
                            EncuentroId = estructuraEncuentros.SiguienteIdEncuentro(),
                            JornadaId = nuevaJornada.JornadaId,
                            EquipoCasaId = casa,
                            EquipoVisitaId = visita,
                            FechaHora = fechaHoraEncuentro, // Ya es DateTime correcto
                            EstadoId = 1, // Programado
                            ArbitroId = arbitros.Count > 0 ? arbitros[arbitroIndex % arbitros.Count] : (int?)null,
                            FechaRegistro = DateTime.Now
                        };

                        if (!estructuraEncuentros.GuardarEncuentro(nuevoEncuentro))
                        {
                            MessageBox.Show($"Error al guardar encuentro en jornada {i + 1}", "Error",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }

                        arbitroIndex++;
                        
                        // Incrementar hora para el siguiente encuentro
                        fechaHoraEncuentro = fechaHoraEncuentro.AddMinutes(minutosEntreEncuentros);
                        
                        // Si la hora pasa de las 22:00, continuar al día siguiente a la hora inicial
                        if (fechaHoraEncuentro.Hour >= 22)
                        {
                            fechaHoraEncuentro = fechaHoraEncuentro.Date.AddDays(1).Add(horaInicio);
                        }
                    }

                    // Avanzar a la siguiente fecha de jornada
                    fechaActualJornada = fechaActualJornada.AddDays(diasEntreJornadas);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar jornadas con fechas personalizadas: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"Error detallado: {ex}");
                return false;
            }
        }

        // Validar que el torneo esté en condiciones para generar jornadas
        private static bool ValidarTorneoParaGenerarJornadas(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT e.NombreEstado FROM Torneos t " +
                           "INNER JOIN Estados e ON t.EstadoId = e.EstadoId " +
                           "WHERE t.TorneoId = " + torneoId;
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                var resultado = comando.ExecuteScalar();
                conexion.Desconectar();

                if (resultado == null)
                {
                    MessageBox.Show("Torneo no encontrado", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                string estado = resultado.ToString();
                if (estado != "Planificación")
                {
                    MessageBox.Show($"Solo se pueden generar jornadas para torneos en estado 'Planificación'. Estado actual: {estado}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al validar torneo: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener equipos activos del torneo
        private static List<int> ObtenerEquiposTorneo(int torneoId)
        {
            var equipos = new List<int>();
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT EquipoId FROM Equipos WHERE TorneoId = " + torneoId + " AND Activo = 1 ORDER BY EquipoId";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                
                while (reader.Read())
                {
                    equipos.Add(Convert.ToInt32(reader["EquipoId"]));
                }
                
                reader.Close();
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener equipos: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return equipos;
        }

        // Verificar si ya existen jornadas para el torneo
        private static bool YaExistenJornadas(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jornadas WHERE TorneoId = " + torneoId;
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar jornadas existentes: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true; // Por seguridad, asumir que existen
            }
        }

        // Eliminar jornadas y encuentros existentes - MEJORADO CON MÁS INFORMACIÓN
        private static bool EliminarJornadasExistentes(int torneoId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== Iniciando eliminación de jornadas para torneo {torneoId} ===");
                
                ConexionBD conexion = new ConexionBD();
                
                // PASO 1: Eliminar encuentros primero (por FK constraint)
                string sqlEncuentros = "DELETE e FROM Encuentros e " +
                                     "INNER JOIN Jornadas j ON e.JornadaId = j.JornadaId " +
                                     "WHERE j.TorneoId = " + torneoId;
                
                System.Diagnostics.Debug.WriteLine($"SQL Encuentros: {sqlEncuentros}");
                
                SqlCommand cmdEncuentros = new SqlCommand(sqlEncuentros, conexion.Conectar());
                int encuentrosEliminados = cmdEncuentros.ExecuteNonQuery();
                
                System.Diagnostics.Debug.WriteLine($"Encuentros eliminados: {encuentrosEliminados}");
                
                // PASO 2: Eliminar jornadas después
                string sqlJornadas = "DELETE FROM Jornadas WHERE TorneoId = " + torneoId;
                
                System.Diagnostics.Debug.WriteLine($"SQL Jornadas: {sqlJornadas}");
                
                SqlCommand cmdJornadas = new SqlCommand(sqlJornadas, conexion.Conectar());
                int jornadasEliminadas = cmdJornadas.ExecuteNonQuery();
                
                System.Diagnostics.Debug.WriteLine($"Jornadas eliminadas: {jornadasEliminadas}");
                
                conexion.Desconectar();
                
                System.Diagnostics.Debug.WriteLine($"✅ Eliminación completada - Jornadas: {jornadasEliminadas}, Encuentros: {encuentrosEliminados}");
                
                return jornadasEliminadas > 0 || encuentrosEliminados > 0; // Exitoso si se eliminó algo
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error de base de datos al eliminar jornadas: {sqlEx.Message}", "Error de BD",
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"❌ Error SQL en eliminación: {sqlEx}");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar jornadas existentes: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"❌ Error general en eliminación: {ex}");
                return false;
            }
        }

        // Obtener árbitros disponibles
        private static List<int> ObtenerArbitrosDisponibles()
        {
            var arbitros = new List<int>();
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT UsuarioId FROM Usuarios WHERE Rol = 'Arbitro' AND Activo = 1 ORDER BY UsuarioId";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                
                while (reader.Read())
                {
                    arbitros.Add(Convert.ToInt32(reader["UsuarioId"]));
                }
                
                reader.Close();
                conexion.Desconectar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener árbitros: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return arbitros;
        }

        // Generar emparejamientos todos contra todos - CON IDA Y VUELTA
        private static List<List<(int, int)>> GenerarEmparejamientosTodosContraTodos(List<int> equiposIds)
        {
            var emparejamientos = new List<List<(int, int)>>();
            int n = equiposIds.Count;

            System.Diagnostics.Debug.WriteLine($"=== Generando emparejamientos IDA Y VUELTA ===");
            System.Diagnostics.Debug.WriteLine($"Equipos: {string.Join(", ", equiposIds)}");
            System.Diagnostics.Debug.WriteLine($"Cantidad: {n}");

            if (n < 2)
            {
                return emparejamientos;
            }

            // PASO 1: Generar TODOS los enfrentamientos posibles (IDA Y VUELTA)
            var todosLosEnfrentamientos = new List<(int, int)>();
            
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i != j) // Un equipo no puede jugar contra sí mismo
                    {
                        todosLosEnfrentamientos.Add((equiposIds[i], equiposIds[j]));
                        System.Diagnostics.Debug.WriteLine($"Enfrentamiento: {equiposIds[i]} (casa) vs {equiposIds[j]} (visita)");
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine($"Total enfrentamientos a programar (ida y vuelta): {todosLosEnfrentamientos.Count}");

            // PASO 2: Distribuir enfrentamientos en jornadas
            var enfrentamientosPendientes = new List<(int, int)>(todosLosEnfrentamientos);
            int numeroJornada = 1;

            while (enfrentamientosPendientes.Count > 0)
            {
                var jornadaActual = new List<(int, int)>();
                var equiposUsadosEnJornada = new HashSet<int>();

                System.Diagnostics.Debug.WriteLine($"\n--- Armando Jornada {numeroJornada} ---");

                // Tomar enfrentamientos que no tengan equipos repetidos en esta jornada
                for (int i = enfrentamientosPendientes.Count - 1; i >= 0; i--)
                {
                    var (equipo1, equipo2) = enfrentamientosPendientes[i];

                    // Si ninguno de los dos equipos ya está jugando en esta jornada
                    if (!equiposUsadosEnJornada.Contains(equipo1) && !equiposUsadosEnJornada.Contains(equipo2))
                    {
                        jornadaActual.Add((equipo1, equipo2));
                        equiposUsadosEnJornada.Add(equipo1);
                        equiposUsadosEnJornada.Add(equipo2);
                        enfrentamientosPendientes.RemoveAt(i);

                        System.Diagnostics.Debug.WriteLine($"Agregado: {equipo1} (casa) vs {equipo2} (visita)");
                    }
                }

                if (jornadaActual.Count > 0)
                {
                    emparejamientos.Add(jornadaActual);
                    System.Diagnostics.Debug.WriteLine($"Jornada {numeroJornada} completada con {jornadaActual.Count} encuentros");
                    numeroJornada++;
                }
                else
                {
                    // Evitar bucle infinito (esto no debería pasar, pero por seguridad)
                    System.Diagnostics.Debug.WriteLine("ERROR: No se pudieron asignar más encuentros");
                    break;
                }
            }

            System.Diagnostics.Debug.WriteLine($"\n=== RESUMEN IDA Y VUELTA ===");
            System.Diagnostics.Debug.WriteLine($"✅ Total jornadas: {emparejamientos.Count}");
            System.Diagnostics.Debug.WriteLine($"✅ Total encuentros: {emparejamientos.Sum(j => j.Count)}");
            System.Diagnostics.Debug.WriteLine($"✅ Cada equipo jugará: {(n - 1) * 2} partidos ({n - 1} como local, {n - 1} como visitante)");

            return emparejamientos;
        }

        // VALIDACIÓN ACTUALIZADA PARA IDA Y VUELTA
        private static bool ValidarFixtureCompleto(List<List<(int, int)>> emparejamientos, List<int> equiposIds)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== Validación IDA Y VUELTA ===");
                
                int cantidadEquipos = equiposIds.Count;
                var partidosEntre = new Dictionary<string, int>();
                var contadorPorEquipo = new Dictionary<int, int>();
                var contadorLocal = new Dictionary<int, int>();
                var contadorVisitante = new Dictionary<int, int>();

                // Inicializar contadores
                foreach (int equipoId in equiposIds)
                {
                    contadorPorEquipo[equipoId] = 0;
                    contadorLocal[equipoId] = 0;
                    contadorVisitante[equipoId] = 0;
                }

                // Contar enfrentamientos
                foreach (var jornada in emparejamientos)
                {
                    foreach (var (casa, visita) in jornada)
                    {
                        contadorPorEquipo[casa]++;
                        contadorPorEquipo[visita]++;
                        contadorLocal[casa]++;
                        contadorVisitante[visita]++;

                        // Contar enfrentamientos dirigidos (A vs B y B vs A son diferentes)
                        string enfrentamiento = $"{casa}-{visita}";
                        partidosEntre[enfrentamiento] = partidosEntre.GetValueOrDefault(enfrentamiento, 0) + 1;
                    }
                }

                // VALIDACIÓN 1: Cada equipo debe jugar exactamente (n-1)*2 partidos
                bool todosBien = true;
                int partidosEsperadosPorEquipo = (cantidadEquipos - 1) * 2; // Ida y vuelta
                
                System.Diagnostics.Debug.WriteLine($"\n=== Estadísticas por Equipo ===");
                foreach (int equipoId in equiposIds.OrderBy(x => x))
                {
                    int partidosReales = contadorPorEquipo[equipoId];
                    int vecesLocal = contadorLocal[equipoId];
                    int vecesVisitante = contadorVisitante[equipoId];
                    
                    System.Diagnostics.Debug.WriteLine($"Equipo {equipoId}: Total={partidosReales}, Local={vecesLocal}, Visitante={vecesVisitante}");
                    
                    if (partidosReales != partidosEsperadosPorEquipo)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Equipo {equipoId}: {partidosReales} partidos (esperados: {partidosEsperadosPorEquipo})");
                        todosBien = false;
                    }
                    
                    // En ida y vuelta, cada equipo debe jugar exactamente (n-1) veces como local y (n-1) como visitante
                    int partidosEsperadosComoLocal = cantidadEquipos - 1;
                    int partidosEsperadosComoVisitante = cantidadEquipos - 1;
                    
                    if (vecesLocal != partidosEsperadosComoLocal)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Equipo {equipoId}: {vecesLocal} veces local (esperados: {partidosEsperadosComoLocal})");
                        todosBien = false;
                    }
                    
                    if (vecesVisitante != partidosEsperadosComoVisitante)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Equipo {equipoId}: {vecesVisitante} veces visitante (esperados: {partidosEsperadosComoVisitante})");
                        todosBien = false;
                    }
                }

                // VALIDACIÓN 2: Cada enfrentamiento dirigido debe ocurrir exactamente 1 vez
                int enfrentamientosEsperados = cantidadEquipos * (cantidadEquipos - 1); // A vs B y B vs A
                
                System.Diagnostics.Debug.WriteLine($"\n=== Validación de Enfrentamientos Dirigidos ===");
                System.Diagnostics.Debug.WriteLine($"Enfrentamientos esperados: {enfrentamientosEsperados}");
                System.Diagnostics.Debug.WriteLine($"Enfrentamientos reales: {partidosEntre.Count}");
                
                foreach (var kvp in partidosEntre.OrderBy(x => x.Key))
                {
                    if (kvp.Value != 1)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Enfrentamiento {kvp.Key}: {kvp.Value} veces (esperado: 1)");
                        todosBien = false;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"✅ Enfrentamiento {kvp.Key}: 1 vez - OK");
                    }
                }

                if (partidosEntre.Count != enfrentamientosEsperados)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Total enfrentamientos: {partidosEntre.Count} (esperados: {enfrentamientosEsperados})");
                    todosBien = false;
                }

                // VALIDACIÓN 3: Verificar que existen ambas direcciones para cada par
                System.Diagnostics.Debug.WriteLine($"\n=== Verificando Ida y Vuelta ===");
                for (int i = 0; i < equiposIds.Count; i++)
                {
                    for (int j = 0; j < equiposIds.Count; j++)
                    {
                        if (i != j)
                        {
                            string ida = $"{equiposIds[i]}-{equiposIds[j]}";
                            string vuelta = $"{equiposIds[j]}-{equiposIds[i]}";
                            
                            bool existeIda = partidosEntre.ContainsKey(ida) && partidosEntre[ida] == 1;
                            bool existeVuelta = partidosEntre.ContainsKey(vuelta) && partidosEntre[vuelta] == 1;
                            
                            if (!existeIda || !existeVuelta)
                            {
                                System.Diagnostics.Debug.WriteLine($"❌ Falta ida o vuelta entre equipos {equiposIds[i]} y {equiposIds[j]}");
                                todosBien = false;
                            }
                        }
                    }
                }

                if (todosBien)
                {
                    System.Diagnostics.Debug.WriteLine($"\n✅ FIXTURE IDA Y VUELTA VÁLIDO");
                    System.Diagnostics.Debug.WriteLine($"✅ {cantidadEquipos} equipos, {emparejamientos.Count} jornadas, {emparejamientos.Sum(j => j.Count)} encuentros");
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"\n❌ FIXTURE IDA Y VUELTA INVÁLIDO");
                    MessageBox.Show("El fixture de ida y vuelta generado tiene errores. Revise la consola de depuración para detalles.",
                          "Error en fixture", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en validación: {ex.Message}");
                MessageBox.Show($"Error al validar fixture: {ex.Message}",
                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // VALIDACIÓN DE JORNADA SIMPLE - Solo lo esencial
        private static bool ValidarJornada(List<(int casa, int visita)> encuentrosJornada, int numeroJornada)
        {
            var equiposEnJornada = new HashSet<int>();

            foreach (var (casa, visita) in encuentrosJornada)
            {
                // 1. Un equipo no puede jugar contra sí mismo
                if (casa == visita)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Jornada {numeroJornada}: Equipo {casa} juega contra sí mismo");
                    return false;
                }

                // 2. Un equipo no puede aparecer dos veces en la misma jornada
                if (equiposEnJornada.Contains(casa) || equiposEnJornada.Contains(visita))
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Jornada {numeroJornada}: Equipo repetido ({casa} vs {visita})");
                    return false;
                }

                equiposEnJornada.Add(casa);
                equiposEnJornada.Add(visita);
            }

            System.Diagnostics.Debug.WriteLine($"✅ Jornada {numeroJornada}: Válida con {encuentrosJornada.Count} encuentros");
            return true;
        }

        // Método para obtener información de jornadas de un torneo
        public static DataTable ListarJornadasTorneo(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT j.JornadaId, j.NumeroJornada, j.FechaInicio, j.FechaFin, " +
                           "f.Nombre as Fase, e.NombreEstado as Estado, COUNT(en.EncuentroId) as TotalEncuentros " +
                           "FROM Jornadas j " +
                           "LEFT JOIN FasesTorneo f ON j.FaseId = f.FaseId " +
                           "LEFT JOIN Estados e ON j.EstadoId = e.EstadoId " +
                           "LEFT JOIN Encuentros en ON j.JornadaId = en.JornadaId " +
                           "WHERE j.TorneoId = " + torneoId + " " +
                           "GROUP BY j.JornadaId, j.NumeroJornada, j.FechaInicio, j.FechaFin, f.Nombre, e.NombreEstado " +
                           "ORDER BY j.NumeroJornada";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Desconectar();

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar jornadas: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // MÉTODO AUXILIAR: Obtener configuración automática inteligente
        private static (DateTime fechaInicio, TimeSpan horaInicio, int diasEntreJornadas, int minutosEntreEncuentros) 
            ObtenerConfiguracionAutomatica(int torneoId, int totalJornadas)
        {
            DateTime fechaInicio;
            TimeSpan horaInicio;
            int diasEntreJornadas;
            int minutosEntreEncuentros;

            try
            {
                // Intentar obtener fechas del torneo desde la BD
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT FechaInicio, FechaFin FROM Torneos WHERE TorneoId = " + torneoId;
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();

                DateTime? fechaInicioTorneo = null;
                DateTime? fechaFinTorneo = null;

                if (reader.Read())
                {
                    if (reader["FechaInicio"] != DBNull.Value)
                        fechaInicioTorneo = Convert.ToDateTime(reader["FechaInicio"]);
                    if (reader["FechaFin"] != DBNull.Value)
                        fechaFinTorneo = Convert.ToDateTime(reader["FechaFin"]);
                }

                reader.Close();
                conexion.Desconectar();

                // Configurar fecha de inicio
                if (fechaInicioTorneo.HasValue && fechaInicioTorneo.Value > DateTime.Today)
                {
                    fechaInicio = fechaInicioTorneo.Value;
                }
                else
                {
                    fechaInicio = DateTime.Today.AddDays(7); // Próxima semana por defecto
                }

                // Configurar días entre jornadas basado en la duración del torneo
                if (fechaInicioTorneo.HasValue && fechaFinTorneo.HasValue && totalJornadas > 1)
                {
                    TimeSpan duracionTorneo = fechaFinTorneo.Value - fechaInicioTorneo.Value;
                    diasEntreJornadas = Math.Max(1, (int)(duracionTorneo.TotalDays / (totalJornadas - 1)));
                }
                else
                {
                    diasEntreJornadas = 7; // Una semana por defecto
                }

                // Configuración por defecto para hora y minutos
                horaInicio = new TimeSpan(15, 0, 0); // 3:00 PM
                minutosEntreEncuentros = 90; // 90 minutos

                System.Diagnostics.Debug.WriteLine($"Configuración automática calculada:");
                System.Diagnostics.Debug.WriteLine($"- Fecha inicio: {fechaInicio:yyyy-MM-dd}");
                System.Diagnostics.Debug.WriteLine($"- Hora inicio: {horaInicio}");
                System.Diagnostics.Debug.WriteLine($"- Días entre jornadas: {diasEntreJornadas}");
                System.Diagnostics.Debug.WriteLine($"- Minutos entre encuentros: {minutosEntreEncuentros}");

                return (fechaInicio, horaInicio, diasEntreJornadas, minutosEntreEncuentros);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo configuración automática: {ex.Message}");
                
                // Valores por defecto en caso de error
                return (DateTime.Today.AddDays(7), new TimeSpan(15, 0, 0), 7, 90);
            }
        }

        // Método para eliminar todas las jornadas de un torneo
        public static bool EliminarTodasLasJornadasTorneo(int torneoId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== Eliminando jornadas del torneo {torneoId} ===");

                // Verificar que el torneo existe
                if (!ValidarTorneoParaEliminarJornadas(torneoId))
                    return false;

                // Contar jornadas y encuentros existentes
                var info = ObtenerInformacionJornadasTorneo(torneoId);
                
                if (info.totalJornadas == 0)
                {
                    MessageBox.Show("El torneo no tiene jornadas para eliminar", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true; // Técnicamente exitoso, no hay nada que eliminar
                }

                // Mostrar información antes de eliminar
                string mensaje = $"Se eliminarán:\n" +
                               $"• {info.totalJornadas} jornadas\n" +
                               $"• {info.totalEncuentros} encuentros\n" +
                               $"• Del torneo: {info.nombreTorneo}\n\n" +
                               $"Esta acción NO se puede deshacer.\n" +
                               $"¿Está seguro de continuar?";

                if (MessageBox.Show(mensaje, "Confirmar eliminación", 
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return false;

                // Proceder con la eliminación
                bool resultado = EliminarJornadasExistentes(torneoId);
                
                if (resultado)
                {
                    MessageBox.Show($"Se eliminaron exitosamente {info.totalJornadas} jornadas y {info.totalEncuentros} encuentros", 
                                  "Eliminación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Debug.WriteLine($"✅ Eliminación exitosa del torneo {torneoId}");
                }
                else
                {
                    MessageBox.Show("Error al eliminar las jornadas. Algunos registros podrían no haberse eliminado", 
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    System.Diagnostics.Debug.WriteLine($"❌ Error en eliminación del torneo {torneoId}");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar jornadas: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"❌ Error en EliminarTodasLasJornadasTorneo: {ex}");
                return false;
            }
        }

        // Método auxiliar para validar que se pueden eliminar las jornadas
        private static bool ValidarTorneoParaEliminarJornadas(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT t.Nombre, e.NombreEstado FROM Torneos t " +
                   "INNER JOIN Estados e ON t.EstadoId = e.EstadoId " +
                   "WHERE t.TorneoId = " + torneoId;
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                
                if (reader.Read())
                {
                    string nombreTorneo = reader["Nombre"].ToString();
                    string estadoTorneo = reader["NombreEstado"].ToString();
                    
                    reader.Close();
                    conexion.Desconectar();
                    
                    // Validar que el torneo esté en un estado que permita eliminar jornadas
                    if (estadoTorneo == "Finalizado")
                    {
                        if (MessageBox.Show($"El torneo '{nombreTorneo}' está finalizado.\n¿Está seguro de eliminar sus jornadas?",
                                  "Torneo finalizado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                            return false;
                    }
                    else if (estadoTorneo == "En Curso")
                    {
                        if (MessageBox.Show($"El torneo '{nombreTorneo}' está en curso.\n¿Está seguro de eliminar sus jornadas?",
                                  "Torneo en curso", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                            return false;
                    }
                    
                    return true;
                }
                else
                {
                    reader.Close();
                    conexion.Desconectar();
                    MessageBox.Show("Torneo no encontrado", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al validar torneo: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método auxiliar para obtener información de las jornadas antes de eliminar
        private static (int totalJornadas, int totalEncuentros, string nombreTorneo) 
            ObtenerInformacionJornadasTorneo(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT " +
                   "t.Nombre as NombreTorneo, " +
                   "COUNT(DISTINCT j.JornadaId) as TotalJornadas, " +
                   "COUNT(e.EncuentroId) as TotalEncuentros " +
                   "FROM Torneos t " +
                   "LEFT JOIN Jornadas j ON t.TorneoId = j.TorneoId " +
                   "LEFT JOIN Encuentros e ON j.JornadaId = e.JornadaId " +
                   "WHERE t.TorneoId = " + torneoId + " " +
                   "GROUP BY t.TorneoId, t.Nombre";
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                
                if (reader.Read())
                {
                    string nombreTorneo = reader["NombreTorneo"].ToString();
                    int totalJornadas = Convert.ToInt32(reader["TotalJornadas"]);
                    int totalEncuentros = reader["TotalEncuentros"] != DBNull.Value ? 
                                        Convert.ToInt32(reader["TotalEncuentros"]) : 0;
                    
                    reader.Close();
                    conexion.Desconectar();
                    
                    return (totalJornadas, totalEncuentros, nombreTorneo);
                }
                else
                {
                    reader.Close();
                    conexion.Desconectar();
                    return (0, 0, "Torneo no encontrado");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo información de jornadas: {ex.Message}");
                return (0, 0, "Error");
            }
        }

        // Verificar si un torneo tiene jornadas
        public static bool TorneoTieneJornadas(int torneoId)
        {
            try
            {
                return estructuraJornadas.TorneoTieneJornadasSQL(torneoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar jornadas del torneo: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método adicional para obtener la cantidad de jornadas
        public static int ContarJornadasTorneo(int torneoId)
        {
            try
            {
                return estructuraJornadas.ContarJornadasTorneoSQL(torneoId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al contar jornadas del torneo: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
    }
}
