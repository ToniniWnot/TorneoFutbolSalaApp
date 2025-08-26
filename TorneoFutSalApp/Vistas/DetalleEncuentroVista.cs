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

        // Metodo para cargar estados 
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
                dgv.DataSource = null; // Limpiar primero el DataSource

                // OCULTAR TODAS LAS COLUMNAS ID POSIBLES
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "JugadorId",
                    DataPropertyName = "JugadorId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "EquipoId",
                    DataPropertyName = "EquipoId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "PosicionId",
                    DataPropertyName = "PosicionId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "EncuentroId",
                    DataPropertyName = "EncuentroId",
                    Visible = false // ID OCULTO
                });

                // Configurar columnas visibles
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
                
                // DOBLE VERIFICACIÓN - Asegurar que todos los IDs estén ocultos
                OcultarTodasLasColumnasId(dgv);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creando columnas de jugadores: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasEventosManualmente(DataGridView dgv, DataTable dataTable)
        {
            try
            {
                // Limpiar columnas existentes
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = null;

                // OCULTAR TODAS LAS COLUMNAS ID POSIBLES
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "EventoId",
                    DataPropertyName = "EventoId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "JugadorId",
                    DataPropertyName = "JugadorId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "EncuentroId",
                    DataPropertyName = "EncuentroId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TipoEventoId",
                    DataPropertyName = "TipoEventoId",
                    Visible = false // ID OCULTO
                });

                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "UsuarioRegistroId",
                    DataPropertyName = "UsuarioRegistroId",
                    Visible = false // ID OCULTO
                });

                // Configurar columnas visibles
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
                    Visible = false // FECHA REGISTRO OCULTA
                });

                // Asignar DataSource después de crear las columnas
                dgv.DataSource = dataTable;
        
                // DOBLE VERIFICACIÓN - Asegurar que todos los IDs estén ocultos
                OcultarTodasLasColumnasId(dgv);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creando columnas de eventos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método ocultar todas las columnas ID en DetalleEncuentroVista
        private void OcultarTodasLasColumnasId(DataGridView dgv)
        {
            try
            {
                // Lista completa de posibles nombres de columnas ID que deben estar ocultas
                string[] columnasId = {
                    "Id", "EquipoId", "JugadorId", "TorneoId", "SancionId", 
                    "TipoSancionId", "EventoId", "EncuentroId", "JornadaId",
                    "UsuarioId", "ArbitroId", "EstadisticaId", "FaseId",
                    "CategoriaEtariaId", "CategoriaGeneroId", "PosicionId",
                    "EstadoId", "TipoEventoId", "MontoSancionId", "ContactoId",
                    "UsuarioRegistroId", "EquipoCasaId", "EquipoVisitaId"
                };

                foreach (string nombreColumna in columnasId)
                {
                    if (dgv.Columns.Contains(nombreColumna))
                    {
                        dgv.Columns[nombreColumna].Visible = false;
                    }
                }

                // También ocultar cualquier columna que termine en "Id"
                foreach (DataGridViewColumn columna in dgv.Columns)
                {
                    if (columna.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase) && columna.Visible)
                    {
                        columna.Visible = false;
                    }
                }

                // También ocultar fechas de registro por defecto
                string[] columnasFechaRegistro = { "FechaRegistro", "FechaCreacion", "FechaActualizacion" };
                foreach (string nombreColumna in columnasFechaRegistro)
                {
                    if (dgv.Columns.Contains(nombreColumna))
                    {
                        dgv.Columns[nombreColumna].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ocultar columnas ID: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // Método Load actualizado con limpieza de columnas ID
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

            // Asegurar que todas las columnas ID estén ocultas al cargar
            OcultarTodasLasColumnasId(dgvJugadoresLocales);
            OcultarTodasLasColumnasId(dgvJugadoresVisitantes);
            OcultarTodasLasColumnasId(dgvEventos);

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
                            // ELIMINAR LÍNEA DE DEBUG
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
                            // ELIMINAR LÍNEA DE DEBUG
                            visitaActualizado = true;
                            break;
                        }
                    }
                   
                    // También actualizar una etiqueta de marcador si existe
                    string[] nombresEtiqueta = { "lblMarcador", "lblResultado", "lblScore" };
                    foreach (string nombre in nombresEtiqueta)
                    {
                        var control = this.Controls.Find(nombre, true).FirstOrDefault();
                        if (control is Label lblMarcador)
                        {
                            lblMarcador.Text = $"{golesCasa} - {golesVisita}";
                            // ELIMINAR LÍNEA DE DEBUG
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar goles del encuentro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para buscar y listar todos los controles NumericUpDown
        private void BuscarControlesNumericUpDown(Control contenedor, string indent = "")
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is NumericUpDown nud)
                {
                    // ELIMINAR LÍNEA DE DEBUG
                }
                
                // Buscar recursivamente en contenedores
                if (control.HasChildren)
                {
                    if (control is Panel || control is GroupBox || control is TabPage)
                    {
                        // ELIMINAR LÍNEA DE DEBUG
                    }
                    BuscarControlesNumericUpDown(control, indent + "  ");
                }
            }
        }

        // MEJORAR el método btnGuardar_Click para mejor manejo de errores

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener estado anterior del encuentro
                int estadoAnterior = encuentroActual.EstadoId;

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
                    System.Diagnostics.Debug.WriteLine($"✅ Encuentro {encuentroActual.EncuentroId} actualizado correctamente");

                    // Si el encuentro se marcó como finalizado, actualizar estadísticas
                    bool esFinalizacion = EstadoEsFinalizacion(estadoAnterior, encuentroActual.EstadoId);

                    if (esFinalizacion)
                    {
                        System.Diagnostics.Debug.WriteLine($"🏆 Encuentro finalizado, actualizando estadísticas...");
                        bool estadisticasOk = ControladorEstadisticas.ActualizarEstadisticasEncuentro(encuentroActual.EncuentroId);

                        if (estadisticasOk)
                        {
                            System.Diagnostics.Debug.WriteLine("📊 Estadísticas actualizadas correctamente");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("⚠️ Problemas al actualizar estadísticas");
                        }
                    }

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
                System.Diagnostics.Debug.WriteLine($"❌ Error completo en btnGuardar_Click: {ex}");
            }
        }

        // MÉTODO HELPER: Determinar si el cambio de estado es una finalización
        private bool EstadoEsFinalizacion(int estadoAnterior, int estadoNuevo)
        {
            // Verificar si el estado cambió a "Finalizado"
            // Puedes ajustar esto según los IDs de estado en tu base de datos
            return estadoAnterior != estadoNuevo &&
                   (estadoNuevo == 3 || estadoNuevo == 6); // Asumiendo que 3 o 6 = Finalizado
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
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estado del torneo: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
