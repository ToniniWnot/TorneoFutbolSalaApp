using System;
using System.Drawing;
using System.Windows.Forms;
using TorneoFutSalApp.UtilidadesVista;

namespace TorneoFutSalApp.Vistas
{
    public partial class ConfiguracionFechasVista : Form
    {
        public DateTime FechaInicio { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DiasEntreJornadas { get; set; }
        public int MinutosEntreEncuentros { get; set; }

        public ConfiguracionFechasVista(DateTime fechaInicioTorneo)
        {
            InitializeComponent();
            EstablecerValoresPorDefecto(fechaInicioTorneo);
        }

        private void EstablecerValoresPorDefecto(DateTime fechaInicioTorneo)
        {
            // DEPURACIÓN
            System.Diagnostics.Debug.WriteLine($"=== EstablecerValoresPorDefecto ===");
            System.Diagnostics.Debug.WriteLine($"fechaInicioTorneo recibida: {fechaInicioTorneo}");
            System.Diagnostics.Debug.WriteLine($"fechaInicioTorneo tipo: {fechaInicioTorneo.GetType()}");

            // Establecer fecha de inicio
            if (fechaInicioTorneo > DateTime.Today)
            {
                dtpFechaInicio.Value = fechaInicioTorneo.Date; // Solo la fecha
                System.Diagnostics.Debug.WriteLine($"Usando fecha del torneo: {fechaInicioTorneo.Date}");
            }
            else
            {
                // Si la fecha del torneo ya pasó o no está definida, usar la próxima semana
                DateTime proximaSemana = DateTime.Today.AddDays(7);
                dtpFechaInicio.Value = proximaSemana;
                System.Diagnostics.Debug.WriteLine($"Usando próxima semana: {proximaSemana}");
            }

            // Hora por defecto: 3:00 PM
            DateTime horaDefecto = DateTime.Today.AddHours(15);
            dtpHoraInicio.Value = horaDefecto;

            System.Diagnostics.Debug.WriteLine($"dtpFechaInicio.Value: {dtpFechaInicio.Value}");
            System.Diagnostics.Debug.WriteLine($"dtpHoraInicio.Value: {dtpHoraInicio.Value}");

            // Días entre jornadas: 7 (una semana)
            numDiasEntreJornadas.Value = 7;

            // Minutos entre encuentros: 90 (1.5 horas)
            numMinutosEntreEncuentros.Value = 90;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (dtpFechaInicio.Value.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha de inicio no puede ser anterior a hoy", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Asignar valores
            FechaInicio = dtpFechaInicio.Value.Date; // Solo la fecha, sin hora
            HoraInicio = dtpHoraInicio.Value.TimeOfDay; // Solo la hora como TimeSpan
            DiasEntreJornadas = (int)numDiasEntreJornadas.Value;
            MinutosEntreEncuentros = (int)numMinutosEntreEncuentros.Value;

            // DEPURACIÓN COMPLETA
            System.Diagnostics.Debug.WriteLine($"=== VALORES FINALES ConfiguracionFechasVista ===");
            System.Diagnostics.Debug.WriteLine($"FechaInicio: {FechaInicio} (tipo: {FechaInicio.GetType()})");
            System.Diagnostics.Debug.WriteLine($"HoraInicio: {HoraInicio} (tipo: {HoraInicio.GetType()})");
            System.Diagnostics.Debug.WriteLine($"DiasEntreJornadas: {DiasEntreJornadas}");
            System.Diagnostics.Debug.WriteLine($"MinutosEntreEncuentros: {MinutosEntreEncuentros}");

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ConfiguracionFechasVista_Load(object sender, EventArgs e)
        {
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTituloVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlDatos, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);
        }
    }
}
