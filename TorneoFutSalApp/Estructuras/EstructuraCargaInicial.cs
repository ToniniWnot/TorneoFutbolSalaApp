using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraCargaInicial
    {
        // Verificar si ya se realizó la carga inicial
        public bool YaSeRealizoCargaInicialSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Torneos WHERE Nombre = 'Torneo Futsal Costa Rica 2025'";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error verificando carga inicial: " + ex.Message);
                return true;
            }
        }

        // Ejecutar carga inicial completa - VERSIÓN CORREGIDA POR PASOS
        public bool EjecutarCargaInicialSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                // PASO 1: Estados del sistema
                string sql1 = "INSERT INTO Estados (EstadoId, TipoEntidad, NombreEstado, Descripcion, Activo) VALUES " +
                    "(1, 'Torneo', 'Planificación', 'Torneo en fase de planificación', 1), " +
                    "(2, 'Torneo', 'En Curso', 'Torneo actualmente en desarrollo', 1), " +
                    "(3, 'Torneo', 'Finalizado', 'Torneo completado', 1), " +
                    "(4, 'Encuentro', 'Programado', 'Encuentro programado', 1), " +
                    "(5, 'Encuentro', 'En Curso', 'Encuentro en desarrollo', 1), " +
                    "(6, 'Encuentro', 'Finalizado', 'Encuentro completado', 1), " +
                    "(7, 'Jornada', 'Programada', 'Jornada programada', 1), " +
                    "(8, 'Jornada', 'En Curso', 'Jornada en desarrollo', 1), " +
                    "(9, 'Jornada', 'Finalizada', 'Jornada completada', 1)";

                SqlCommand comando1 = new SqlCommand(sql1, conexion.Conectar());
                comando1.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 2: Categorías Etarias
                string sql2 = "INSERT INTO CategoriasEtarias (CategoriaEtariaId, Nombre, EdadMaxima, Descripcion, Activo) VALUES " +
                    "(1, 'Sub-15', 15, 'Categoría para menores de 15 años', 1), " +
                    "(2, 'Sub-18', 18, 'Categoría para menores de 18 años', 1), " +
                    "(3, 'Libre', 99, 'Categoría sin límite de edad', 1)";

                SqlCommand comando2 = new SqlCommand(sql2, conexion.Conectar());
                comando2.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 3: Categorías de Género
                string sql3 = "INSERT INTO CategoriasGenero (CategoriaGeneroId, Nombre, Descripcion, Activo) VALUES " +
                    "(1, 'Masculino', 'Categoría masculina', 1), " +
                    "(2, 'Femenino', 'Categoría femenina', 1), " +
                    "(3, 'Mixto', 'Categoría mixta', 1)";

                SqlCommand comando3 = new SqlCommand(sql3, conexion.Conectar());
                comando3.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 4: Posiciones de Futbol Sala
                string sql4 = "INSERT INTO Posiciones (PosicionId, Nombre, Descripcion, Activo) VALUES " +
                    "(1, 'Portero', 'Jugador encargado de custodiar la portería', 1), " +
                    "(2, 'Cierre', 'Defensor central que inicia la salida del balón y protege la zona defensiva', 1), " +
                    "(3, 'Ala Izquierda', 'Jugador por banda izquierda que apoya en defensa y ataque', 1), " +
                    "(4, 'Ala Derecha', 'Jugador por banda derecha que apoya en defensa y ataque', 1), " +
                    "(5, 'Pívot', 'Jugador más adelantado, recibe de espaldas y genera ocasiones de gol', 1)";

                SqlCommand comando4 = new SqlCommand(sql4, conexion.Conectar());
                comando4.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 5: Tipos de Eventos
                string sql5 = "INSERT INTO TiposEventos (TipoEventoId, Nombre, Descripcion, EsSancionable, Activo) VALUES " +
                    "(1, 'Gol', 'Gol anotado', 0, 1), " +
                    "(2, 'Tarjeta Amarilla', 'Tarjeta amarilla', 1, 1), " +
                    "(3, 'Tarjeta Roja', 'Tarjeta roja', 1, 1), " +
                    "(4, 'Autogol', 'Gol en propia meta', 0, 1), " +
                    "(5, 'Falta', 'Falta cometida', 0, 1)";

                SqlCommand comando5 = new SqlCommand(sql5, conexion.Conectar());
                comando5.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 6: Tipos de Sanciones (depende de TiposEventos)
                string sql6 = "INSERT INTO TiposSanciones (TipoSancionId, TipoEventoId, Nombre, Descripcion, Activo) VALUES " +
                    "(1, 2, 'Multa Tarjeta Amarilla', 'Multa por tarjeta amarilla', 1), " +
                    "(2, 3, 'Multa Tarjeta Roja', 'Multa por tarjeta roja', 1)";

                SqlCommand comando6 = new SqlCommand(sql6, conexion.Conectar());
                comando6.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 7: Montos de Sanciones (depende de TiposSanciones)
                string sql7 = "INSERT INTO MontosSanciones (MontoSancionId, TipoSancionId, Monto, FechaVigenciaInicio, Activo) VALUES " +
                    "(1, 1, 5000.00, '2025-01-01', 1), " +
                    "(2, 2, 15000.00, '2025-01-01', 1)";

                SqlCommand comando7 = new SqlCommand(sql7, conexion.Conectar());
                comando7.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 8: Fases del Torneo
                string sql8 = "INSERT INTO FasesTorneo (FaseId, Nombre, Descripcion, Orden, Activo) VALUES " +
                    "(1, 'Regular', 'Todos contra todos', 1, 1), " +
                    "(2, 'Octavos', 'Octavos de final', 2, 1), " +
                    "(3, 'Cuartos', 'Cuartos de final', 3, 1), " +
                    "(4, 'Semifinal', 'Semifinales', 4, 1), " +
                    "(5, 'Final', 'Final del torneo', 5, 1)";

                SqlCommand comando8 = new SqlCommand(sql8, conexion.Conectar());
                comando8.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 9: Crear Torneo (usando el usuario admin que ya existe)
                string sql9 = "INSERT INTO Torneos (TorneoId, Nombre, CategoriaEtariaId, CategoriaGeneroId, AnoRealizacion, EstadoId, UsuarioCreadorId, FechaInicio, FechaFin, Activo) VALUES " +
                    "(1, 'Torneo Futsal Costa Rica 2025', 3, 1, 2025, 1, 1, '2025-09-01', '2025-12-01', 1)";

                SqlCommand comando9 = new SqlCommand(sql9, conexion.Conectar());
                comando9.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 10: Crear Equipos
                string sql10 = "INSERT INTO Equipos (EquipoId, TorneoId, Nombre, LugarOrigen, Activo) VALUES " +
                    "(1, 1, 'Leones del Norte', 'San José', 1), " +
                    "(2, 1, 'Tiburones del Pacífico', 'Limón', 1), " +
                    "(3, 1, 'Águilas del Valle', 'Alajuela', 1), " +
                    "(4, 1, 'Guerreros del Sur', 'Cartago', 1), " +
                    "(5, 1, 'Raptors de la Montaña', 'Heredia', 1)";

                SqlCommand comando10 = new SqlCommand(sql10, conexion.Conectar());
                comando10.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 11: Crear Contactos de Equipos
                string sql11 = "INSERT INTO ContactosEquipos (ContactoId, EquipoId, NombreEncargado, Telefono, Email, TipoContacto, Activo) VALUES " +
                    "(1, 1, 'Carlos Méndez Coordinador', '8701-1111', 'leones.norte@gmail.com', 'Principal', 1), " +
                    "(2, 2, 'María Solís Encargada', '8702-2222', 'tiburones.pacifico@hotmail.com', 'Principal', 1), " +
                    "(3, 3, 'José Rojas Manager', '8703-3333', 'aguilas.valle@yahoo.com', 'Principal', 1), " +
                    "(4, 4, 'Ana Vargas Directora', '8704-4444', 'guerreros.sur@outlook.com', 'Principal', 1), " +
                    "(5, 5, 'Luis Herrera Presidente', '8705-5555', 'raptors.montana@gmail.com', 'Principal', 1)";

                SqlCommand comando11 = new SqlCommand(sql11, conexion.Conectar());
                comando11.ExecuteNonQuery();
                conexion.Desconectar();

                // PASO 12: Crear Jugadores
                // Equipo 1
                string sql12a = "INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador, Activo) VALUES " +
                    "(1, 1, '10101001', 'Carlos Méndez', '2003-03-15', 1, 1, 1), " +
                    "(2, 1, '10101002', 'Andrés Solís', '2003-07-20', 2, 2, 1), " +
                    "(3, 1, '10101003', 'José Rojas', '2003-11-02', 3, 3, 1), " +
                    "(4, 1, '10101004', 'Luis Vargas', '2003-05-10', 4, 4, 1), " +
                    "(5, 1, '10101005', 'David Herrera', '2003-09-28', 5, 5, 1)";

                SqlCommand comando12a = new SqlCommand(sql12a, conexion.Conectar());
                comando12a.ExecuteNonQuery();
                conexion.Desconectar();

                // Equipo 2
                string sql12b = "INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador, Activo) VALUES " +
                    "(6, 2, '20202001', 'Javier Campos', '2002-04-11', 1, 1, 1), " +
                    "(7, 2, '20202002', 'Esteban Mora', '2002-08-30', 2, 2, 1), " +
                    "(8, 2, '20202003', 'Felipe Gutiérrez', '2002-12-19', 3, 3, 1), " +
                    "(9, 2, '20202004', 'Ricardo Jiménez', '2002-06-25', 4, 4, 1), " +
                    "(10, 2, '20202005', 'Mauricio Salazar', '2002-10-09', 5, 5, 1)";

                SqlCommand comando12b = new SqlCommand(sql12b, conexion.Conectar());
                comando12b.ExecuteNonQuery();
                conexion.Desconectar();

                // Equipo 3
                string sql12c = "INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador, Activo) VALUES " +
                    "(11, 3, '30303001', 'Fernando Castillo', '2001-01-22', 1, 1, 1), " +
                    "(12, 3, '30303002', 'Rafael Álvarez', '2001-03-17', 2, 2, 1), " +
                    "(13, 3, '30303003', 'Iván Ramírez', '2001-09-29', 3, 3, 1), " +
                    "(14, 3, '30303004', 'Óscar Delgado', '2001-02-05', 4, 4, 1), " +
                    "(15, 3, '30303005', 'Jonathan Pérez', '2001-08-14', 5, 5, 1)";

                SqlCommand comando12c = new SqlCommand(sql12c, conexion.Conectar());
                comando12c.ExecuteNonQuery();
                conexion.Desconectar();

                // Equipo 4
                string sql12d = "INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador, Activo) VALUES " +
                    "(16, 4, '40404001', 'Diego Calderón', '2000-05-01', 1, 1, 1), " +
                    "(17, 4, '40404002', 'Martín Araya', '2000-09-18', 2, 2, 1), " +
                    "(18, 4, '40404003', 'Pablo Chacón', '2000-12-24', 3, 3, 1), " +
                    "(19, 4, '40404004', 'Rodrigo Quesada', '2000-02-11', 4, 4, 1), " +
                    "(20, 4, '40404005', 'Sergio Mora', '2000-11-06', 5, 5, 1)";

                SqlCommand comando12d = new SqlCommand(sql12d, conexion.Conectar());
                comando12d.ExecuteNonQuery();
                conexion.Desconectar();

                // Equipo 5
                string sql12e = "INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador, Activo) VALUES " +
                    "(21, 5, '50505001', 'Manuel Soto', '2003-07-30', 1, 1, 1), " +
                    "(22, 5, '50505002', 'Kevin Rojas', '2003-11-03', 2, 2, 1), " +
                    "(23, 5, '50505003', 'Adrián Jiménez', '2003-04-27', 3, 3, 1), " +
                    "(24, 5, '50505004', 'Cristian Vargas', '2003-10-21', 4, 4, 1), " +
                    "(25, 5, '50505005', 'Julio Fernández', '2003-12-12', 5, 5, 1)";

                SqlCommand comando12e = new SqlCommand(sql12e, conexion.Conectar());
                comando12e.ExecuteNonQuery();
                conexion.Desconectar();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ejecutando carga inicial: " + ex.Message + "\n\nDetalles: " + ex.ToString());
                return false;
            }
        }

        // Verificar integridad de la carga inicial
        public bool VerificarIntegridadCargaInicialSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT " +
                    "(SELECT COUNT(*) FROM Estados WHERE Activo = 1) as Estados, " +
                    "(SELECT COUNT(*) FROM CategoriasEtarias WHERE Activo = 1) as CategoriasEtarias, " +
                    "(SELECT COUNT(*) FROM CategoriasGenero WHERE Activo = 1) as CategoriasGenero, " +
                    "(SELECT COUNT(*) FROM FasesTorneo WHERE Activo = 1) as Fases, " +
                    "(SELECT COUNT(*) FROM Posiciones WHERE Activo = 1) as Posiciones, " +
                    "(SELECT COUNT(*) FROM TiposEventos WHERE Activo = 1) as TiposEventos, " +
                    "(SELECT COUNT(*) FROM TiposSanciones WHERE Activo = 1) as TiposSanciones, " +
                    "(SELECT COUNT(*) FROM MontosSanciones WHERE Activo = 1) as MontosSanciones, " +
                    "(SELECT COUNT(*) FROM Torneos WHERE Nombre = 'Torneo Futsal Costa Rica 2025' AND Activo = 1) as Torneos, " +
                    "(SELECT COUNT(*) FROM Equipos WHERE TorneoId = 1 AND Activo = 1) as Equipos, " +
                    "(SELECT COUNT(*) FROM ContactosEquipos WHERE EquipoId BETWEEN 1 AND 5 AND Activo = 1) as Contactos, " +
                    "(SELECT COUNT(*) FROM Jugadores WHERE EquipoId BETWEEN 1 AND 5 AND Activo = 1) as Jugadores";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                SqlDataReader reader = comando.ExecuteReader();
                
                if (reader.Read())
                {
                    int estados = Convert.ToInt32(reader["Estados"]);
                    int equipos = Convert.ToInt32(reader["Equipos"]);
                    int jugadores = Convert.ToInt32(reader["Jugadores"]);
                    int torneos = Convert.ToInt32(reader["Torneos"]);
                    int contactos = Convert.ToInt32(reader["Contactos"]);
                    int sanciones = Convert.ToInt32(reader["TiposSanciones"]);
                    int montos = Convert.ToInt32(reader["MontosSanciones"]);
                    
                    reader.Close();
                    conexion.Desconectar();
                    
                    // Verificar datos completos
                    return estados >= 9 && equipos == 5 && jugadores == 25 && 
                           torneos == 1 && contactos == 5 && sanciones >= 2 && montos >= 2;
                }
                
                reader.Close();
                conexion.Desconectar();
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error verificando integridad: " + ex.Message);
                return false;
            }
        }

        // Limpiar datos de prueba
        public bool LimpiarDatosPruebaSQL()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                
                string sql = "-- Limpiar en orden correcto respetando foreign keys " +
                    "DELETE FROM EventosPartido WHERE EncuentroId IN (SELECT EncuentroId FROM Encuentros WHERE JornadaId IN (SELECT JornadaId FROM Jornadas WHERE TorneoId = 1)); " +
                    "DELETE FROM SancionesAplicadas WHERE EventoId IN (SELECT EventoId FROM EventosPartido WHERE EncuentroId IN (SELECT EncuentroId FROM Encuentros WHERE JornadaId IN (SELECT JornadaId FROM Jornadas WHERE TorneoId = 1))); " +
                    "DELETE FROM EstadisticasEquipos WHERE TorneoId = 1; " +
                    "DELETE FROM Encuentros WHERE JornadaId IN (SELECT JornadaId FROM Jornadas WHERE TorneoId = 1); " +
                    "DELETE FROM Jornadas WHERE TorneoId = 1; " +
                    "DELETE FROM Jugadores WHERE EquipoId IN (SELECT EquipoId FROM Equipos WHERE TorneoId = 1); " +
                    "DELETE FROM ContactosEquipos WHERE EquipoId IN (SELECT EquipoId FROM Equipos WHERE TorneoId = 1); " +
                    "DELETE FROM Equipos WHERE TorneoId = 1; " +
                    "DELETE FROM Torneos WHERE Nombre = 'Torneo Futsal Costa Rica 2025';";

                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int filasAfectadas = comando.ExecuteNonQuery();
                conexion.Desconectar();

                return filasAfectadas >= 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error limpiando datos de prueba: " + ex.Message);
                return false;
            }
        }
    }
}