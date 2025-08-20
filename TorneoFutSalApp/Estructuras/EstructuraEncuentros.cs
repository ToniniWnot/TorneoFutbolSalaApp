using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Estructuras
{
    public class EstructuraEncuentros
    {
        // Estructura para manejar los Encuentros en la base de datos

        // Método para listar todos los encuentros
        public int SiguienteIdEncuentro()
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT ISNULL(MAX(EncuentroId), 0) + 1 FROM Encuentros";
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
        // Metodo para guardar los encuentros
        public bool GuardarEncuentro(Encuentro encuentro)
        {
            string sql = encuentro.EncuentroId == 0 ?
                "INSERT INTO Encuentros (EncuentroId, JornadaId, EquipoCasaId, EquipoVisitaId, FechaHora, EstadoId, ArbitroId) VALUES (" +
                encuentro.EncuentroId + ", " + encuentro.JornadaId + ", " + encuentro.EquipoCasaId + ", " + encuentro.EquipoVisitaId + ", " +
                (encuentro.FechaHora.HasValue ? "'" + encuentro.FechaHora.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'" : "NULL") + ", " +
                encuentro.EstadoId + ", " + (encuentro.ArbitroId.HasValue ? encuentro.ArbitroId.ToString() : "NULL") + ")" :
                "UPDATE Encuentros SET FechaHora = " + (encuentro.FechaHora.HasValue ? "'" + encuentro.FechaHora.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'" : "NULL") +
                ", ArbitroId = " + (encuentro.ArbitroId.HasValue ? encuentro.ArbitroId.ToString() : "NULL") +
                ", EstadoId = " + encuentro.EstadoId + " WHERE EncuentroId = " + encuentro.EncuentroId;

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
                MessageBox.Show("Error al guardar encuentro: " + ex.Message);
                return false;
            }
        }
        // Metodo para definir que equipo juega en una jornada
        public bool EquipoJuegaEnJornada(int equipoId, int jornadaId)
        {
            try
            {
                ConexionBD conexion = new ConexionBD();
                string sql = "SELECT COUNT(*) FROM Encuentros WHERE JornadaId = " + jornadaId +
                           " AND (EquipoCasaId = " + equipoId + " OR EquipoVisitaId = " + equipoId + ")";
                SqlCommand comando = new SqlCommand(sql, conexion.Conectar());
                int count = Convert.ToInt32(comando.ExecuteScalar());
                conexion.Desconectar();
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar equipo: " + ex.Message);
                return true;
            }
        }
    }
}