using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TorneoFutSalApp.Controladores;
using TorneoFutSalApp.Modelos;
using TorneoFutSalApp.UtilidadesVista;

namespace TorneoFutSalApp.Vistas
{
    public partial class DetalleEncuentroVista : Form
    {
        private Encuentro encuentroActual;
        private DataTable informacionExtendida;
        private Usuario usuarioActual;
        private int jugadorSeleccionadoId = 0;
        private bool esEquipoLocal = false;

        public DetalleEncuentroVista()
        {
            InitializeComponent();
        }

        public DetalleEncuentroVista(Encuentro encuentro) : this()
        {
            encuentroActual = encuentro;
            usuarioActual = ControladorUsuario.ObtenerUsuarioActual();
            CargarDatosEncuentro();
        }

        private void CargarDatosEncuentro()
        {
            try
            {
                if (encuentroActual == null) return;

                // Obtener información extendida del encuentro
                informacionExtendida = ControladorEncuentros.ObtenerInformacionExtendidaEncuentro(encuentroActual.EncuentroId);
                
                if (informacionExtendida != null && informacionExtendida.Rows.Count > 0)
                {
                    var row = informacionExtendida.Rows[0];
                    
                    // Cargar información básica
                    lblNombreEquipoCasa.Text = row["EquipoCasa"].ToString();
                    lblNombreEquipoVisita.Text = row["EquipoVisita"].ToString();
                    lblNombreDelArbitro.Text = row["NombreArbitro"].ToString();
                    
                    // Cargar fecha y hora
                    if (encuentroActual.FechaHora.HasValue)
                    {
                        dtpFechaHoraEncuentro.Value = encuentroActual.FechaHora.Value;
                    }
                    
                    // Cargar estados en combobox
                    CargarEstados();
                    
                    // Cargar jugadores
                    CargarJugadores();
                    
                    // Cargar eventos
                    CargarEventos();
                    
                    // Actualizar marcador basado en eventos registrados (esto debe ir al final)
                    ActualizarGolesEncuentro();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarEstados()
        {
            try
            {
                var estadosData = ControladorEncuentros.ListarEstadosEncuentro();

                cmbEstadoEncuentro.DisplayMember = "NombreEstado";
                cmbEstadoEncuentro.ValueMember = "EstadoId";
                cmbEstadoEncuentro.DataSource = estadosData;

                // Seleccionar el estado actual
                cmbEstadoEncuentro.SelectedValue = encuentroActual.EstadoId;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar estados: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasManualmente(DataGridView dgv, DataTable dataTable)
        {
            try
            {
                // Limpiar columnas existentes
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;

                // Crear columnas manualmente
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "JugadorId",
                    DataPropertyName = "JugadorId",
                    Visible = false
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "NombreCompleto",
                    DataPropertyName = "NombreCompleto",
                    HeaderText = "Nombre",
                    FillWeight = 35
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "NumeroJugador",
                    DataPropertyName = "NumeroJugador",
                    HeaderText = "Nº",
                    FillWeight = 10,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Posicion",
                    DataPropertyName = "Posicion",
                    HeaderText = "Posición",
                    FillWeight = 20
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Goles",
                    DataPropertyName = "Goles",
                    HeaderText = "Goles",
                    FillWeight = 12,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TarjetasAmarillas",
                    DataPropertyName = "TarjetasAmarillas",
                    HeaderText = "T.A.",
                    FillWeight = 12,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TarjetasRojas",
                    DataPropertyName = "TarjetasRojas",
                    HeaderText = "T.R.",
                    FillWeight = 12,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });

                // Asignar DataSource después de crear las columnas
                dgv.DataSource = dataTable;
                
                System.Diagnostics.Debug.WriteLine($"Columnas manuales creadas para {dgv.Name}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creando columnas manuales: {ex.Message}");
            }
        }

        private void ConfigurarColumnasEventosManualmente(DataGridView dgv, DataTable dataTable)
        {
            try
            {
                // Limpiar columnas existentes
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;

                // Crear columnas manualmente para eventos
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "EventoId",
                    DataPropertyName = "EventoId",
                    Visible = false
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Minuto",
                    DataPropertyName = "Minuto",
                    HeaderText = "Min.",
                    FillWeight = 10,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TipoEvento",
                    DataPropertyName = "TipoEvento",
                    HeaderText = "Evento",
                    FillWeight = 18,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "NombreJugador",
                    DataPropertyName = "NombreJugador",
                    HeaderText = "Jugador",
                    FillWeight = 25
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "NombreEquipo",
                    DataPropertyName = "NombreEquipo",
                    HeaderText = "Equipo",
                    FillWeight = 20
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Descripcion",
                    DataPropertyName = "Descripcion",
                    HeaderText = "Descripción",
                    FillWeight = 27
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "FechaRegistro",
                    DataPropertyName = "FechaRegistro",
                    Visible = false
                });

                // Asignar DataSource después de crear las columnas
                dgv.DataSource = dataTable;
                
                System.Diagnostics.Debug.WriteLine($"Columnas de eventos creadas para {dgv.Name}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creando columnas de eventos: {ex.Message}");
            }
        }

        private void CargarJugadores()
        {
            try
            {
                if (informacionExtendida == null || informacionExtendida.Rows.Count == 0) return;

                var row = informacionExtendida.Rows[0];
                int equipoCasaId = Convert.ToInt32(row["EquipoCasaId"]);
                int equipoVisitaId = Convert.ToInt32(row["EquipoVisitaId"]);

                // Cargar jugadores locales (casa)
                var jugadoresLocales = ControladorEventos.ObtenerEstadisticasJugadores(encuentroActual.EncuentroId, equipoCasaId);
                ConfigurarColumnasManualmente(dgvJugadoresLocales, jugadoresLocales);

                // Cargar jugadores visitantes
                var jugadoresVisitantes = ControladorEventos.ObtenerEstadisticasJugadores(encuentroActual.EncuentroId, equipoVisitaId);
                ConfigurarColumnasManualmente(dgvJugadoresVisitantes, jugadoresVisitantes);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar jugadores: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarEventos()
        {
            try
            {
                var eventosData = ControladorEventos.ListarEventosEncuentro(encuentroActual.EncuentroId);
                ConfigurarColumnasEventosManualmente(dgvEventos, eventosData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar eventos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DetalleEncuentroVista_Load(object sender, EventArgs e)
        {
            // Aplicar estilos visuales
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacion, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlDatos, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);

            // Configurar estilos consistentes para todos los DataGridView
            ConfigurarEstilosDataGridView(dgvJugadoresLocales);
            ConfigurarEstilosDataGridView(dgvJugadoresVisitantes);
            ConfigurarEstilosDataGridView(dgvEventos);

            ActualizarEstadoBotones();
        }

        // Nuevo método para aplicar estilos consistentes a los DataGridView
        private void ConfigurarEstilosDataGridView(DataGridView dgv)
        {
            // Fondo del DataGridView
            dgv.BackgroundColor = Color.FromArgb(30, 41, 59);

            // Color de celdas
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgv.DefaultCellStyle.ForeColor = Color.White;

            // Filas alternas
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);

            // Encabezados
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;

            // Bordes de las celdas
            dgv.GridColor = Color.FromArgb(100, 116, 139);

            // Color de selección
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(59, 130, 246);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            // Estilo adicional
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        private void dgvJugadoresLocales_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvJugadoresLocales.SelectedRows.Count > 0)
            {
                // Limpiar selección del otro DataGridView
                dgvJugadoresVisitantes.ClearSelection();
                
                var jugadorIdCell = dgvJugadoresLocales.SelectedRows[0].Cells["JugadorId"];
                if (jugadorIdCell.Value != null)
                {
                    jugadorSeleccionadoId = Convert.ToInt32(jugadorIdCell.Value);
                    esEquipoLocal = true;
                    ActualizarEstadoBotones();
                }
            }
        }

        private void dgvJugadoresVisitantes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvJugadoresVisitantes.SelectedRows.Count > 0)
            {
                // Limpiar selección del otro DataGridView
                dgvJugadoresLocales.ClearSelection();
                
                var jugadorIdCell = dgvJugadoresVisitantes.SelectedRows[0].Cells["JugadorId"];
                if (jugadorIdCell.Value != null)
                {
                    jugadorSeleccionadoId = Convert.ToInt32(jugadorIdCell.Value);
                    esEquipoLocal = false;
                    ActualizarEstadoBotones();
                }
            }
        }

        private void ActualizarEstadoBotones()
        {
            btnAgregarEvento.Enabled = jugadorSeleccionadoId > 0;
        }

        private void btnAgregarEventos_Click(object sender, EventArgs e)
        {
            if (jugadorSeleccionadoId <= 0)
            {
                MessageBox.Show("Debe seleccionar un jugador", "Advertencia",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Obtener nombre del jugador seleccionado
                string nombreJugador = "";
                DataGridView dgvActivo = esEquipoLocal ? dgvJugadoresLocales : dgvJugadoresVisitantes;
                
                if (dgvActivo.SelectedRows.Count > 0)
                {
                    nombreJugador = dgvActivo.SelectedRows[0].Cells["NombreCompleto"].Value?.ToString() ?? "";
                }

                using (var registroForm = new RegistroEventoVista(encuentroActual.EncuentroId, jugadorSeleccionadoId, nombreJugador))
                {
                    if (registroForm.ShowDialog() == DialogResult.OK)
                    {
                        // Refrescar datos después de agregar evento
                        CargarJugadores();
                        CargarEventos();
                        ActualizarGolesEncuentro();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir registro de evento: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarGolesEncuentro()
        {
            try
            {
                // Contar goles por equipo y actualizar el encuentro
                var eventosData = ControladorEventos.ListarEventosEncuentro(encuentroActual.EncuentroId);
                
                if (eventosData != null && informacionExtendida != null && informacionExtendida.Rows.Count > 0)
                {
                    var row = informacionExtendida.Rows[0];
                    string equipoCasa = row["EquipoCasa"].ToString();
                    string equipoVisita = row["EquipoVisita"].ToString();

                    int golesCasa = 0;
                    int golesVisita = 0;

                    foreach (DataRow eventoRow in eventosData.Rows)
                    {
                        if (eventoRow["TipoEvento"].ToString() == "Gol")
                        {
                            string nombreEquipo = eventoRow["NombreEquipo"].ToString();
                            if (nombreEquipo == equipoCasa)
                                golesCasa++;
                            else if (nombreEquipo == equipoVisita)
                                golesVisita++;
                        }
                        // También contar autogoles como goles para el equipo contrario
                        else if (eventoRow["TipoEvento"].ToString() == "Autogol")
                        {
                            string nombreEquipo = eventoRow["NombreEquipo"].ToString();
                            // Un autogol cuenta como gol para el equipo contrario
                            if (nombreEquipo == equipoCasa)
                                golesVisita++; // Autogol del equipo casa = gol para el visitante
                            else if (nombreEquipo == equipoVisita)
                                golesCasa++; // Autogol del equipo visita = gol para el local
                        }
                    }

                    // Actualizar el encuentro
                    encuentroActual.GolesEquipoCasa = golesCasa;
                    encuentroActual.GolesEquipoVisita = golesVisita;
                    
                    System.Diagnostics.Debug.WriteLine($"=== ACTUALIZANDO MARCADOR ===");
                    System.Diagnostics.Debug.WriteLine($"Goles Casa: {golesCasa}, Goles Visita: {golesVisita}");
                    
                    // Buscar TODOS los controles NumericUpDown y listarlos
                    System.Diagnostics.Debug.WriteLine("=== CONTROLES NUMERICUPDOWN ENCONTRADOS ===");
                    BuscarControlesNumericUpDown(this);
                    
                    // Actualizar los controles NumericUpDown del marcador
                    bool casaActualizado = false;
                    bool visitaActualizado = false;
                    
                    // Intentar diferentes nombres posibles para el equipo casa
                    string[] nombresCasa = { "nudMarcadorEquipoCasa", "nudGolesCasa", "nudEquipoCasa", "nudMarcadorCasa" };
                    foreach (string nombre in nombresCasa)
                    {
                        var control = this.Controls.Find(nombre, true).FirstOrDefault();
                        if (control is NumericUpDown nudCasa)
                        {
                            nudCasa.Value = golesCasa;
                            System.Diagnostics.Debug.WriteLine($"✓ Marcador equipo casa actualizado en {nombre}: {golesCasa}");
                            casaActualizado = true;
                            break;
                        }
                    }
                    
                    // Intentar diferentes nombres posibles para el equipo visita
                    string[] nombresVisita = { "nudMarcadorEquipoVisita", "nudGolesVisita", "nudEquipoVisita", "nudMarcadorVisita" };
                    foreach (string nombre in nombresVisita)
                    {
                        var control = this.Controls.Find(nombre, true).FirstOrDefault();
                        if (control is NumericUpDown nudVisita)
                        {
                            nudVisita.Value = golesVisita;
                            System.Diagnostics.Debug.WriteLine($"✓ Marcador equipo visita actualizado en {nombre}: {golesVisita}");
                            visitaActualizado = true;
                            break;
                        }
                    }
                    
                    if (!casaActualizado)
                    {
                        System.Diagnostics.Debug.WriteLine("❌ Control de marcador equipo casa NO encontrado");
                    }
                    
                    if (!visitaActualizado)
                    {
                        System.Diagnostics.Debug.WriteLine("❌ Control de marcador equipo visita NO encontrado");
                    }
                    
                    // Opcional: También actualizar una etiqueta de marcador si existe
                    string[] nombresEtiqueta = { "lblMarcador", "lblResultado", "lblScore" };
                    foreach (string nombre in nombresEtiqueta)
                    {
                        var control = this.Controls.Find(nombre, true).FirstOrDefault();
                        if (control is Label lblMarcador)
                        {
                            lblMarcador.Text = $"{golesCasa} - {golesVisita}";
                            System.Diagnostics.Debug.WriteLine($"✓ Etiqueta marcador actualizada en {nombre}: {golesCasa} - {golesVisita}");
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar goles: {ex.Message}");
            }
        }

        // Método auxiliar para buscar y listar todos los controles NumericUpDown
        private void BuscarControlesNumericUpDown(Control contenedor, string indent = "")
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is NumericUpDown nud)
                {
                    System.Diagnostics.Debug.WriteLine($"{indent}NumericUpDown encontrado: {nud.Name} (Value: {nud.Value})");
                }
                
                // Buscar recursivamente en contenedores
                if (control.HasChildren)
                {
                    if (control is Panel || control is GroupBox || control is TabPage)
                    {
                        System.Diagnostics.Debug.WriteLine($"{indent}Buscando en contenedor: {control.GetType().Name} - {control.Name}");
                    }
                    BuscarControlesNumericUpDown(control, indent + "  ");
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Actualizar fecha/hora del encuentro
                encuentroActual.FechaHora = dtpFechaHoraEncuentro.Value;

                // Actualizar estado
                if (cmbEstadoEncuentro.SelectedValue != null)
                {
                    encuentroActual.EstadoId = Convert.ToInt32(cmbEstadoEncuentro.SelectedValue);
                }

                // Guardar cambios del encuentro
                if (ControladorEncuentros.ActualizarEncuentro(encuentroActual))
                {
                    // Verificar y actualizar el estado del torneo si es necesario
                    ActualizarEstadoTorneo();

                    MessageBox.Show("Encuentro actualizado correctamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Error al actualizar el encuentro", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoTorneo()
        {
            try
            {
                // Obtener el ID del torneo a través de la jornada
                int torneoId = ControladorEncuentros.ObtenerTorneoIdPorEncuentro(encuentroActual.EncuentroId);

                if (torneoId > 0)
                {
                    // Obtener el estado actual del torneo para comparación
                    var torneoActual = ControladorEncuentros.ObtenerEstadoTorneo(torneoId);
                    
                    // Obtener estadísticas de encuentros del torneo
                    var estadisticas = ControladorEncuentros.ObtenerEstadisticasEncuentrosTorneo(torneoId);

                    if (estadisticas != null && estadisticas.Rows.Count > 0)
                    {
                        var row = estadisticas.Rows[0];
                        int totalEncuentros = Convert.ToInt32(row["TotalEncuentros"]);
                        int encuentrosEnCurso = Convert.ToInt32(row["EncuentrosEnCurso"]);
                        int encuentrosFinalizados = Convert.ToInt32(row["EncuentrosFinalizados"]);
                        int encuentrosProgramados = Convert.ToInt32(row["EncuentrosProgramados"]);

                        System.Diagnostics.Debug.WriteLine($"=== ESTADÍSTICAS TORNEO {torneoId} ===");
                        System.Diagnostics.Debug.WriteLine($"Total: {totalEncuentros}, En Curso: {encuentrosEnCurso}, Finalizados: {encuentrosFinalizados}, Programados: {encuentrosProgramados}");

                        int nuevoEstadoTorneo = 0;
                        string razonCambio = "";

                        // Determinar el nuevo estado del torneo según los IDs correctos
                        if (encuentrosFinalizados == totalEncuentros && totalEncuentros > 0)
                        {
                            // Todos los encuentros están finalizados -> Torneo Finalizado
                            nuevoEstadoTorneo = 3; // Estado "Finalizado"
                            razonCambio = "Todos los encuentros han finalizado";
                        }
                        else if (encuentrosEnCurso > 0 || encuentrosFinalizados > 0)
                        {
                            // Al menos un encuentro está en curso o finalizado -> Torneo Activo
                            nuevoEstadoTorneo = 2; // Estado "Activo" 
                            razonCambio = "Al menos un encuentro está en curso o finalizado";
                        }
                        else if (encuentrosProgramados == totalEncuentros && totalEncuentros > 0)
                        {
                            // Todos los encuentros están programados -> Torneo en Planificación
                            nuevoEstadoTorneo = 1; // Estado "Planificación"
                            razonCambio = "Todos los encuentros están programados";
                        }

                        // Solo actualizar si el estado ha cambiado
                        if (nuevoEstadoTorneo > 0 && nuevoEstadoTorneo != torneoActual)
                        {
                            bool actualizado = ControladorEncuentros.ActualizarEstadoTorneo(torneoId, nuevoEstadoTorneo);

                            if (actualizado)
                            {
                                System.Diagnostics.Debug.WriteLine($"✓ Estado del torneo actualizado de {torneoActual} a {nuevoEstadoTorneo}: {razonCambio}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"❌ Error actualizando estado del torneo");
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"ℹ Estado del torneo se mantiene en {torneoActual}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error actualizando estado del torneo: {ex.Message}");
                // No mostrar error al usuario, solo registrar en debug
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
