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
        // Estructura para manejar las Jornadas en la base de datos

        // Método para listar todas las jornadas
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
                MessageBox.Show("Error al obtener ID: " + ex.Message);
                return -1;
            }
        }
        // Metodo para guardar las jornada
        public bool GuardarJornada(Jornada jornada)
        {
            string sql = jornada.JornadaId == 0 ?
                "INSERT INTO Jornadas (JornadaId, TorneoId, FaseId, NumeroJornada, FechaInicio, FechaFin, EstadoId) VALUES (" +
                jornada.JornadaId + ", " + jornada.TorneoId + ", " + jornada.FaseId + ", " + jornada.NumeroJornada + ", " +
                (jornada.FechaInicio.HasValue ? "'" + jornada.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                (jornada.FechaFin.HasValue ? "'" + jornada.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL") + ", " +
                jornada.EstadoId + ")" :
                "UPDATE Jornadas SET FechaInicio = " + (jornada.FechaInicio.HasValue ? "'" + jornada.FechaInicio.Value.ToString("yyyy-MM-dd") + "'" : "NULL") +
                ", FechaFin = " + (jornada.FechaFin.HasValue ? "'" + jornada.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "NULL") +
                ", EstadoId = " + jornada.EstadoId + " WHERE JornadaId = " + jornada.JornadaId;

            try
            {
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
    }
}
