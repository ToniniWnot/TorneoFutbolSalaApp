using System;
using System.Drawing;
using System.Windows.Forms;
using TorneoFutSalApp.Controladores;
using TorneoFutSalApp.Modelos;

namespace TorneoFutSalApp.Vistas
{
    public partial class RegistroEventoVista : Form
    {
        private int encuentroId;
        private int jugadorId;
        private string nombreJugador;
        private Usuario usuarioActual;

        public RegistroEventoVista()
        {
            InitializeComponent();
        }

        public RegistroEventoVista(int encuentroId, int jugadorId, string nombreJugador) : this()
        {
            this.encuentroId = encuentroId;
            this.jugadorId = jugadorId;
            this.nombreJugador = nombreJugador;
            this.usuarioActual = ControladorUsuario.ObtenerUsuarioActual();
            
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            try
            {
                // Cargar nombre del jugador (no editable)
                txtNombreJugador.Text = nombreJugador;
                txtNombreJugador.ReadOnly = true;

                // Cargar tipos de eventos
                CargarTiposEventos();

                // Configurar controles
                nudMinuto.Minimum = 0;
                nudMinuto.Maximum = 120;
                nudMinuto.Value = 1;

                txtDescripcion.Text = "";
                txtDescripcion.MaxLength = 200;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar formulario: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTiposEventos()
        {
            try
            {
                var tiposEventos = ControladorEventos.ListarTiposEventos();
                
                if (tiposEventos != null)
                {
                    cmbTipoEvento.DisplayMember = "Nombre";
                    cmbTipoEvento.ValueMember = "TipoEventoId";
                    cmbTipoEvento.DataSource = tiposEventos;
                    
                    if (cmbTipoEvento.Items.Count > 0)
                        cmbTipoEvento.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tipos de eventos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (cmbTipoEvento.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un tipo de evento", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbTipoEvento.Focus();
                    return;
                }

                if (nudMinuto.Value < 0 || nudMinuto.Value > 120)
                {
                    MessageBox.Show("El minuto debe estar entre 0 y 120", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudMinuto.Focus();
                    return;
                }

                if (usuarioActual == null)
                {
                    MessageBox.Show("No se pudo obtener el usuarioActual", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear el evento
                var evento = new EventoPartido
                {
                    EventoId = ControladorEventos.ObtenerSiguienteId(),
                    EncuentroId = encuentroId,
                    JugadorId = jugadorId,
                    TipoEventoId = Convert.ToInt32(cmbTipoEvento.SelectedValue),
                    Minuto = Convert.ToInt32(nudMinuto.Value),
                    Descripcion = txtDescripcion.Text.Trim(),
                    UsuarioRegistroId = usuarioActual.UsuarioId,
                    FechaRegistro = DateTime.Now
                };

                // Guardar el evento
                if (ControladorEventos.GuardarEvento(evento))
                {
                    System.Diagnostics.Debug.WriteLine($"✅ Evento {evento.EventoId} guardado correctamente");
                    
                    // NUEVO: Crear sanción automáticamente si es una tarjeta
                    bool sancionCreada = ControladorEstadisticas.CrearSancionAutomatica(evento.EventoId, evento.TipoEventoId);
                    
                    if (sancionCreada)
                    {
                        System.Diagnostics.Debug.WriteLine($"🟨 Sanción automática procesada para evento {evento.EventoId}");
                    }
                    
                    MessageBox.Show("Evento registrado correctamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar el evento", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar evento: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Validación en tiempo real del tipo de evento
        private void cmbTipoEvento_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipoEvento.SelectedValue != null && cmbTipoEvento.DataSource != null)
                {
                    // Puedes agregar lógica específica según el tipo de evento
                    var tipoEventoId = Convert.ToInt32(cmbTipoEvento.SelectedValue);
                    var tipoEventoNombre = cmbTipoEvento.Text;

                    // Ejemplo: Si es gol, sugerir descripción
                    if (tipoEventoNombre.ToLower().Contains("gol") && string.IsNullOrEmpty(txtDescripcion.Text))
                    {
                        txtDescripcion.Text = "Gol anotado";
                    }
                    else if (tipoEventoNombre.ToLower().Contains("tarjeta") && string.IsNullOrEmpty(txtDescripcion.Text))
                    {
                        txtDescripcion.Text = "Tarjeta mostrada";
                    }
                }
            }
            catch
            {
                // Ignorar errores en este evento
            }
        }

        private void RegistroEventoVista_Load(object sender, EventArgs e)
        {
            txtNombreJugador.Focus();
        }
    }
}
