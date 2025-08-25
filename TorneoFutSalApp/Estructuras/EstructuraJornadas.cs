using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraJornadas
    {
        // Obtener siguiente ID para jornada
        public int SiguienteIdJornada()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT ISNULL(MAX(JornadaId), 0) + 1 FROM Jornadas";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int id = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return id;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener ID de jornada: " + ex.Message);
                return -1;
            }
        }

        // Guardar jornada en la base de datos - CORREGIDO PARA TIPO DATE
        public bool GuardarJornada(Jornada jornada)
        {
            try
            {
                // DEPURACIÓN
                System.Diagnostics.Debug.WriteLine($"=== GuardarJornada ===");
                System.Diagnostics.Debug.WriteLine($"FechaInicio: {jornada.FechaInicio}");
                System.Diagnostics.Debug.WriteLine($"FechaFin: {jornada.FechaFin}");

                // CORREGIDO: Para columnas DATE, usar solo el formato de fecha sin hora
                string fechaInicioStr = jornada.FechaInicio.HasValue ? 
                    "'" + jornada.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
                
                string fechaFinStr = jornada.FechaFin.HasValue ? 
                    "'" + jornada.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL";

                string sql = "INSERT INTO Jornadas (JornadaId, TorneoId, FaseId, NumeroJornada, FechaInicio, FechaFin, EstadoId) VALUES (" +
                           jornada.JornadaId + ", " + jornada.TorneoId + ", " + jornada.FaseId + ", " + jornada.NumeroJornada + ", " +
                           fechaInicioStr + ", " + fechaFinStr + ", " + jornada.EstadoId + ")";

                System.Diagnostics.Debug.WriteLine($"SQL: {sql}");

                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                System.Diagnostics.Debug.WriteLine($"Resultado: {result > 0}");
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar jornada: " + ex.Message);
                System.Diagnostics.Debug.WriteLine($"Error detallado: {ex}");
                return false;
            }
        }

        // Actualizar jornada existente - CORREGIDO PARA TIPO DATE
        public bool ActualizarJornada(Jornada jornada)
        {
            try
            {
                // CORREGIDO: Para columnas DATE, usar solo el formato de fecha sin hora
                string fechaInicioStr = jornada.FechaInicio.HasValue ? 
                    "'" + jornada.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
                
                string fechaFinStr = jornada.FechaFin.HasValue ? 
                    "'" + jornada.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL";

                string sql = "UPDATE Jornadas SET " +
                           "FechaInicio = " + fechaInicioStr + ", " +
                           "FechaFin = " + fechaFinStr + ", " +
                           "EstadoId = " + jornada.EstadoId + " " +
                           "WHERE JornadaId = " + jornada.JornadaId;

                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar jornada: " + ex.Message);
                return false;
            }
        }

        // Verificar si un torneo tiene jornadas
        public bool TorneoTieneJornadasSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jornadas WHERE TorneoId = " + torneoId;
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                
                System.Diagnostics.Debug.WriteLine($"Torneo {torneoId} tiene {count} jornadas");
                
                return count > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error verificando jornadas del torneo {torneoId}: {ex.Message}");
                return false;
            }
        }

        // Método adicional para obtener la cantidad exacta de jornadas
        public int ContarJornadasTorneoSQL(int torneoId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Jornadas WHERE TorneoId = " + torneoId;
                
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                
                return count;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error contando jornadas del torneo {torneoId}: {ex.Message}");
                return 0;
            }
        }
    }
}
