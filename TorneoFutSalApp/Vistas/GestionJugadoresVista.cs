using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TorneoFutSalApp.Controladores;
using TorneoFutSalApp.Estructuras;
using TorneoFutSalApp.Modelos;
using TorneoFutSalApp.UtilidadesVista;

namespace TorneoFutSalApp.Vistas
{
    public partial class GestionJugadoresVista : UserControl
    {
        private DataTable jugadoresTable;
        private Jugador jugadorSeleccionado = null;
        private bool esNuevoJugador = false;
        private int equipoIdActual = 0;

        public GestionJugadoresVista()
        {
            InitializeComponent();
            ConfigurarComboBoxEquipos();
            ConfigurarComboBoxPosiciones();
        }

        // Propiedad para establecer el equipo actual desde la vista padre
        public int EquipoIdActual
        {
            get => equipoIdActual;
            set
            {
                equipoIdActual = value;
                if (value > 0)
                {
                    cmbEquipos.SelectedValue = value;
                    RefrescarVista();
                }
            }
        }

        // Método para configurar el ComboBox de equipos
        private void ConfigurarComboBoxEquipos()
        {
            try
            {
                // Guardar selección actual si existe
                int equipoSeleccionadoAntes = 0;
                if (cmbEquipos.SelectedValue != null && int.TryParse(cmbEquipos.SelectedValue.ToString(), out int valorActual))
                {
                    equipoSeleccionadoAntes = valorActual;
                }

                // Desconectar temporalmente el evento para evitar disparos durante la reconfiguración
                cmbEquipos.SelectedIndexChanged -= CmbEquipos_SelectedIndexChanged;

                DataTable equiposTable = ControladorEquipos.ListarTodosLosEquipos();

                if (equiposTable != null && equiposTable.Rows.Count > 0)
                {
                    // Crear una tabla completa con opción por defecto
                    DataTable tablaCompleta = new DataTable();
                    tablaCompleta.Columns.Add("EquipoId", typeof(int));
                    tablaCompleta.Columns.Add("NombreCompleto", typeof(string));

                    // Agregar opción por defecto
                    DataRow filaVacia = tablaCompleta.NewRow();
                    filaVacia["EquipoId"] = 0;
                    filaVacia["NombreCompleto"] = "Seleccione un equipo";
                    tablaCompleta.Rows.Add(filaVacia);

                    // Agregar los equipos con formato "Torneo - Equipo"
                    foreach (DataRow row in equiposTable.Rows)
                    {
                        DataRow nuevaFila = tablaCompleta.NewRow();
                        nuevaFila["EquipoId"] = row["EquipoId"];
                        nuevaFila["NombreCompleto"] = $"{row["NombreTorneo"]} - {row["Nombre"]}";
                        tablaCompleta.Rows.Add(nuevaFila);
                    }

                    cmbEquipos.DataSource = tablaCompleta;
                    cmbEquipos.DisplayMember = "NombreCompleto";
                    cmbEquipos.ValueMember = "EquipoId";

                    // Intentar restaurar la selección anterior
                    bool seleccionRestaurada = false;
                    if (equipoSeleccionadoAntes > 0)
                    {
                        foreach (DataRow row in tablaCompleta.Rows)
                        {
                            if (Convert.ToInt32(row["EquipoId"]) == equipoSeleccionadoAntes)
                            {
                                cmbEquipos.SelectedValue = equipoSeleccionadoAntes;
                                seleccionRestaurada = true;
                                break;
                            }
                        }
                    }

                    // Si no se pudo restaurar la selección, usar el índice 0
                    if (!seleccionRestaurada)
                    {
                        cmbEquipos.SelectedIndex = 0;
                    }
                }
                else
                {
                    // Si no hay equipos
                    DataTable tablaVacia = new DataTable();
                    tablaVacia.Columns.Add("EquipoId", typeof(int));
                    tablaVacia.Columns.Add("NombreCompleto", typeof(string));

                    DataRow filaVacia = tablaVacia.NewRow();
                    filaVacia["EquipoId"] = 0;
                    filaVacia["NombreCompleto"] = "No hay equipos disponibles";
                    tablaVacia.Rows.Add(filaVacia);

                    cmbEquipos.DataSource = tablaVacia;
                    cmbEquipos.DisplayMember = "NombreCompleto";
                    cmbEquipos.ValueMember = "EquipoId";
                    cmbEquipos.SelectedIndex = 0;
                }

                // Reconectar el evento
                cmbEquipos.SelectedIndexChanged += CmbEquipos_SelectedIndexChanged;

                System.Diagnostics.Debug.WriteLine($"ComboBox de equipos actualizado. Total: {equiposTable?.Rows.Count ?? 0} equipos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar equipos: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Reconectar el evento incluso si hay error
                cmbEquipos.SelectedIndexChanged += CmbEquipos_SelectedIndexChanged;
            }
        }

        // Método para configurar el ComboBox de posiciones
        private void ConfigurarComboBoxPosiciones()
        {
            try
            {
                DataTable posicionesTable = ControladorJugadores.ListarPosiciones();

                if (posicionesTable != null && posicionesTable.Rows.Count > 0)
                {
                    // Crear una tabla completa con opción por defecto
                    DataTable tablaCompleta = new DataTable();
                    tablaCompleta.Columns.Add("PosicionId", typeof(int));
                    tablaCompleta.Columns.Add("Nombre", typeof(string));

                    // Agregar opción por defecto
                    DataRow filaVacia = tablaCompleta.NewRow();
                    filaVacia["PosicionId"] = DBNull.Value;
                    filaVacia["Nombre"] = "Sin posición";
                    tablaCompleta.Rows.Add(filaVacia);

                    // Agregar las posiciones de la base de datos
                    foreach (DataRow row in posicionesTable.Rows)
                    {
                        DataRow nuevaFila = tablaCompleta.NewRow();
                        nuevaFila["PosicionId"] = row["PosicionId"];
                        nuevaFila["Nombre"] = row["Nombre"];
                        tablaCompleta.Rows.Add(nuevaFila);
                    }

                    cmbPosicion.DataSource = tablaCompleta;
                    cmbPosicion.DisplayMember = "Nombre";
                    cmbPosicion.ValueMember = "PosicionId";
                    cmbPosicion.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar posiciones: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método público para refrescar toda la vista 
        public void RefrescarVista()
        {
            try
            {
                // NUEVO: Reconfigurar posiciones por si hay nuevas después de carga inicial
                ConfigurarComboBoxPosiciones();

                // Reconfigurar ComboBox de equipos para obtener cambios recientes
                ConfigurarComboBoxEquipos();

                // Cargar jugadores desde la base de datos
                CargarJugadores();
                // Limpiar formulario
                LimpiarFormulario();

                // Limpiar selección del DataGridView
                if (dgvJugadores.Rows.Count > 0)
                {
                    dgvJugadores.ClearSelection();
                }

                // Actualizar estado de botones
                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al refrescar la vista: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Método para cargar jugadores en el DataGridView
        private void CargarJugadores()
        {
            try
            {
                // Llamamos al controlador para obtener la lista de jugadores
                jugadoresTable = ControladorJugadores.ListarTodosLosJugadores();
                dgvJugadores.DataSource = jugadoresTable;

                // Configurar columnas del DataGridView
                if (jugadoresTable != null && jugadoresTable.Rows.Count > 0)
                {
                    if (dgvJugadores.Columns.Contains("JugadorId"))
                        dgvJugadores.Columns["JugadorId"].Visible = false;

                    if (dgvJugadores.Columns.Contains("EquipoId"))
                        dgvJugadores.Columns["EquipoId"].Visible = false;

                    if (dgvJugadores.Columns.Contains("Estado"))
                        dgvJugadores.Columns["Estado"].Visible = false;

                    // Mostrar nombre del equipo y torneo
                    if (dgvJugadores.Columns.Contains("NombreEquipo"))
                        dgvJugadores.Columns["NombreEquipo"].HeaderText = "Equipo";

                    if (dgvJugadores.Columns.Contains("NombreTorneo"))
                        dgvJugadores.Columns["NombreTorneo"].HeaderText = "Torneo";

                    if (dgvJugadores.Columns.Contains("Cedula"))
                        dgvJugadores.Columns["Cedula"].HeaderText = "Cédula";

                    if (dgvJugadores.Columns.Contains("NombreCompleto"))
                        dgvJugadores.Columns["NombreCompleto"].HeaderText = "Nombre Completo";

                    if (dgvJugadores.Columns.Contains("FechaNacimiento"))
                        dgvJugadores.Columns["FechaNacimiento"].HeaderText = "F. Nacimiento";

                    if (dgvJugadores.Columns.Contains("Posicion"))
                        dgvJugadores.Columns["Posicion"].HeaderText = "Posición";

                    if (dgvJugadores.Columns.Contains("NumeroJugador"))
                        dgvJugadores.Columns["NumeroJugador"].HeaderText = "Número";

                    if (dgvJugadores.Columns.Contains("FechaInscripcion"))
                        dgvJugadores.Columns["FechaInscripcion"].HeaderText = "F. Inscripción";

                    if (dgvJugadores.Columns.Contains("NombreTorneo"))
                        dgvJugadores.Columns["NombreTorneo"].Width = 100;

                    if (dgvJugadores.Columns.Contains("NombreEquipo"))
                        dgvJugadores.Columns["NombreEquipo"].Width = 100;

                    if (dgvJugadores.Columns.Contains("Cedula"))
                        dgvJugadores.Columns["Cedula"].Width = 70;

                    if (dgvJugadores.Columns.Contains("NombreCompleto"))
                        dgvJugadores.Columns["NombreCompleto"].Width = 160;

                    if (dgvJugadores.Columns.Contains("FechaNacimiento"))
                        dgvJugadores.Columns["FechaNacimiento"].Width = 70;

                    if (dgvJugadores.Columns.Contains("Posicion"))
                        dgvJugadores.Columns["Posicion"].Width = 60;

                    if (dgvJugadores.Columns.Contains("NumeroJugador"))
                        dgvJugadores.Columns["NumeroJugador"].Width = 60;  

                    if (dgvJugadores.Columns.Contains("FechaInscripcion"))
                        dgvJugadores.Columns["FechaInscripcion"].Width = 66; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar jugadores: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }


        // Método para limpiar el formulario 
        private void LimpiarFormulario()
        {
            txtCedula.Text = "";
            txtNombreCompleto.Text = "";
            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-18); // Edad por defecto 18 años
            cmbPosicion.SelectedIndex = 0; // "Sin posición"
            numNumeroJugador.Value = 1;
            chkActivo.Checked = true;
            jugadorSeleccionado = null;
            esNuevoJugador = true;
        }

        // Método para actualizar el estado de los botones
        private void ActualizarEstadoBotones()
        {
            bool hayEquipoSeleccionado = cmbEquipos.SelectedValue != null && Convert.ToInt32(cmbEquipos.SelectedValue) > 0;
            bool hayJugadorSeleccionado = jugadorSeleccionado != null;
            bool cedulaCompleta = !string.IsNullOrWhiteSpace(txtCedula.Text) && txtCedula.Text.Length >= 9;
            bool nombreCompleto = !string.IsNullOrWhiteSpace(txtNombreCompleto.Text);
            bool formularioCompleto = cedulaCompleta && nombreCompleto;

            // Botón Guardar: Diferentes condiciones para nuevo vs editar
            if (esNuevoJugador)
            {
                btnGuardar.Enabled = hayEquipoSeleccionado && formularioCompleto;
                btnGuardar.Text = "Crear Jugador";
            }
            else
            {
                btnGuardar.Enabled = hayJugadorSeleccionado && formularioCompleto;
                btnGuardar.Text = "Actualizar Jugador";
            }

            // Botón Eliminar: Solo si hay jugador seleccionado Y NO es nuevo
            btnEliminar.Enabled = hayJugadorSeleccionado && !esNuevoJugador;

            // Botón Cancelar: Solo si hay cambios o jugador seleccionado
            btnCancelar.Enabled = formularioCompleto || hayJugadorSeleccionado;

            // Botón Refrescar: Siempre habilitado
            btnRefrescar.Enabled = true;
        }

        // Método para validar el formulario
        private bool ValidarFormulario()
        {
            if (cmbEquipos.SelectedValue == null || Convert.ToInt32(cmbEquipos.SelectedValue) <= 0)
            {
                MessageBox.Show("Debe seleccionar un equipo", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEquipos.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCedula.Text) || txtCedula.Text.Length < 9)
            {
                MessageBox.Show("La cédula debe tener al menos 9 caracteres", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MessageBox.Show("El nombre completo es requerido", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCompleto.Focus();
                return false;
            }

            if (dtpFechaNacimiento.Value >= DateTime.Now)
            {
                MessageBox.Show("La fecha de nacimiento debe ser anterior a hoy", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaNacimiento.Focus();
                return false;
            }

            // Validar edad mínima (ejemplo: mayor a 16 años)
            int edad = DateTime.Today.Year - dtpFechaNacimiento.Value.Year;
            if (dtpFechaNacimiento.Value.Date > DateTime.Today.AddYears(-edad)) edad--;

            if (edad < 16)
            {
                MessageBox.Show("El jugador debe tener al menos 16 años", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaNacimiento.Focus();
                return false;
            }

            return true;
        }

        // Evento para el botón guardar
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                int jugadorId;
                if (esNuevoJugador)
                {
                    jugadorId = ControladorJugadores.ObtenerSiguienteId();
                    if (jugadorId <= 0)
                    {
                        MessageBox.Show("Error al obtener ID para el nuevo jugador", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    jugadorId = jugadorSeleccionado.JugadorId;
                }

                // En el método BtnGuardar_Click, línea con error:
                var jugador = new Jugador
                {
                    JugadorId = jugadorId,
                    EquipoId = Convert.ToInt32(cmbEquipos.SelectedValue),
                    Cedula = txtCedula.Text.Trim(),
                    NombreCompleto = txtNombreCompleto.Text.Trim(),
                    FechaNacimiento = dtpFechaNacimiento.Value,
                    PosicionId = cmbPosicion.SelectedValue == DBNull.Value ? (int?)null : Convert.ToInt32(cmbPosicion.SelectedValue),
                    NumeroJugador = numNumeroJugador.Value == 0 ? (int?)null : (int)numNumeroJugador.Value,
                    FechaInscripcion = DateTime.Now,
                    Activo = chkActivo.Checked
                };

                bool resultado = ControladorJugadores.GuardarJugador(jugador);
                string mensaje = esNuevoJugador ?
                    (resultado ? "Jugador creado correctamente" : "Error al crear el jugador") :
                    (resultado ? "Jugador actualizado correctamente" : "Error al actualizar el jugador");

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefrescarVista();
                }
                else
                {
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el jugador: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para el botón eliminar
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (jugadorSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un jugador de la lista para poder eliminarlo", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (esNuevoJugador)
            {
                MessageBox.Show("No se puede eliminar un jugador que aún no ha sido guardado", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar el jugador '" + jugadorSeleccionado.NombreCompleto + "'?",
                              "Confirmar eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ControladorJugadores.EliminarJugador(jugadorSeleccionado.JugadorId))
                {
                    MessageBox.Show("Jugador eliminado correctamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefrescarVista();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el jugador", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Evento para el botón cancelar
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            ActualizarEstadoBotones();
            if (dgvJugadores.Rows.Count > 0)
            {
                dgvJugadores.ClearSelection();
            }
            txtCedula.Focus();
        }

        // Evento del botón refrescar
        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            RefrescarVista();
        }

        // Evento de cambio de equipo en el ComboBox
        private void CmbEquipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEquipos.SelectedValue != null && int.TryParse(cmbEquipos.SelectedValue.ToString(), out int equipoId))
            {
                equipoIdActual = equipoId;
            }

            ActualizarEstadoBotones();
        }

        // Evento de carga de la vista
        private void GestionJugadoresVista_Load(object sender, EventArgs e)
        {
            // Aplicar estilos de bordes redondeados
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlDatos, 20);

            // Fondo del DataGridView
            dgvJugadores.BackgroundColor = Color.FromArgb(30, 41, 59);

            // Color de celdas
            dgvJugadores.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvJugadores.DefaultCellStyle.ForeColor = Color.White;

            // Filas alternas
            dgvJugadores.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);

            // Encabezados
            dgvJugadores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgvJugadores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvJugadores.EnableHeadersVisualStyles = false;

            // Bordes de las celdas
            dgvJugadores.GridColor = Color.FromArgb(100, 116, 139);

            // CARGAR DATOS INICIAL
            RefrescarVista();
        }

        // Evento de clic en celda del DataGridView
        private void DgvJugadores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int jugadorId = Convert.ToInt32(dgvJugadores.Rows[e.RowIndex].Cells["JugadorId"].Value);
                    jugadorSeleccionado = ControladorJugadores.ObtenerJugador(jugadorId);

                    if (jugadorSeleccionado != null)
                    {
                        esNuevoJugador = false;

                        // Cargar datos del jugador seleccionado en los controles
                        cmbEquipos.SelectedValue = jugadorSeleccionado.EquipoId;
                        txtCedula.Text = jugadorSeleccionado.Cedula;
                        txtNombreCompleto.Text = jugadorSeleccionado.NombreCompleto;
                        dtpFechaNacimiento.Value = jugadorSeleccionado.FechaNacimiento;

                        if (jugadorSeleccionado.PosicionId.HasValue)
                            cmbPosicion.SelectedValue = jugadorSeleccionado.PosicionId.Value;
                        else
                            cmbPosicion.SelectedIndex = 0; // "Sin posición"

                        numNumeroJugador.Value = jugadorSeleccionado.NumeroJugador ?? 0;
                        chkActivo.Checked = jugadorSeleccionado.Activo;

                        ActualizarEstadoBotones();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al seleccionar jugador: " + ex.Message,
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }

        private void txtNombreCompleto_TextChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }

        // Método público para reconfigurar posiciones (necesario después de carga inicial)
        public void RefrescarPosiciones()
        {
            try
            {
                ConfigurarComboBoxPosiciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al refrescar posiciones: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
