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

        // Guardar jornada en la base de datos 
        public bool GuardarJornada(Jornada jornada)
        {
            try
            {
                // Para columnas DATE, usar solo el formato de fecha sin hora
                string fechaInicioStr = jornada.FechaInicio.HasValue ? 
                    "'" + jornada.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL";
                
                string fechaFinStr = jornada.FechaFin.HasValue ? 
                    "'" + jornada.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL";

                string sql = "INSERT INTO Jornadas (JornadaId, TorneoId, FaseId, NumeroJornada, FechaInicio, FechaFin, EstadoId) VALUES (" +
                           jornada.JornadaId + ", " + jornada.TorneoId + ", " + jornada.FaseId + ", " + jornada.NumeroJornada + ", " +
                           fechaInicioStr + ", " + fechaFinStr + ", " + jornada.EstadoId + ")";

                ConexionBD conexion = new ConexionBD();
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int result = comando.ExecuteNonQuery();
                conexion.Desconectar();
                
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar jornada: " + ex.Message);
                return false;
            }
        }

        // Actualizar jornada existente
        public bool ActualizarJornada(Jornada jornada)
        {
            try
            {
                // Para columnas DATE, usar solo el formato de fecha sin hora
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
                
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar jornadas del torneo: " + ex.Message);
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
                MessageBox.Show("Error al contar jornadas del torneo: " + ex.Message);
                return 0;
            }
        }
    }
}
