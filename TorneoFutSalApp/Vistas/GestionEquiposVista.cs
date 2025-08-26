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
using TorneoFutSalApp.Modelos;
using TorneoFutSalApp.UtilidadesVista;

namespace TorneoFutSalApp.Vistas
{
    public partial class GestionEquiposVista : UserControl
    {
        private DataTable? equiposTable;
        private Equipo? equipoSeleccionado = null; // CORREGIDO: Agregar ?
        private bool esNuevoEquipo = false;
        private int torneoIdActual = 0;

        // Constructor
        public GestionEquiposVista()
        {
            InitializeComponent();
            ConfigurarComboBoxTorneos();
        }

        // Propiedad para establecer el torneo actual desde la vista padre
        public int TorneoIdActual
        {
            get => torneoIdActual;
            set
            {
                torneoIdActual = value;
                if (value > 0)
                {
                    cmbTorneos.SelectedValue = value;
                    RefrescarVista();
                }
            }
        }

        // Método para configurar el ComboBox de torneos - CORREGIDO
        private void ConfigurarComboBoxTorneos()
        {
            try
            {
                // Guardar selección actual si existe
                int torneoSeleccionadoAntes = 0;
                if (cmbTorneos.SelectedValue != null && int.TryParse(cmbTorneos.SelectedValue.ToString(), out int valorActual))
                {
                    torneoSeleccionadoAntes = valorActual;
                }

                // Desconectar temporalmente el evento para evitar disparos durante la reconfiguración
                cmbTorneos.SelectedIndexChanged -= CmbTorneos_SelectedIndexChanged!; // CORREGIDO: Agregar !

                DataTable? torneosTable = ControladorTorneo.ListarTorneos();

                if (torneosTable != null && torneosTable.Rows.Count > 0)
                {
                    // Crear una fila vacía para "Seleccione un torneo"
                    DataTable tablaCompleta = new DataTable();
                    tablaCompleta.Columns.Add("TorneoId", typeof(int));
                    tablaCompleta.Columns.Add("Nombre", typeof(string));

                    // Agregar opción por defecto
                    DataRow filaVacia = tablaCompleta.NewRow();
                    filaVacia["TorneoId"] = 0;
                    filaVacia["Nombre"] = "Seleccione un torneo";
                    tablaCompleta.Rows.Add(filaVacia);

                    // Agregar los torneos de la base de datos
                    foreach (DataRow row in torneosTable.Rows)
                    {
                        DataRow nuevaFila = tablaCompleta.NewRow();
                        nuevaFila["TorneoId"] = row["TorneoId"];
                        nuevaFila["Nombre"] = row["Nombre"];
                        tablaCompleta.Rows.Add(nuevaFila);
                    }

                    cmbTorneos.DataSource = tablaCompleta;
                    cmbTorneos.DisplayMember = "Nombre";
                    cmbTorneos.ValueMember = "TorneoId";

                    // Intentar restaurar la selección anterior
                    bool seleccionRestaurada = false;
                    if (torneoSeleccionadoAntes > 0)
                    {
                        foreach (DataRow row in tablaCompleta.Rows)
                        {
                            if (Convert.ToInt32(row["TorneoId"]) == torneoSeleccionadoAntes)
                            {
                                cmbTorneos.SelectedValue = torneoSeleccionadoAntes;
                                seleccionRestaurada = true;
                                break;
                            }
                        }
                    }

                    // Si no se pudo restaurar la selección, usar el índice 0
                    if (!seleccionRestaurada)
                    {
                        cmbTorneos.SelectedIndex = 0;
                    }
                }
                else
                {
                    // Si no hay torneos, solo mostrar la opción vacía
                    DataTable tablaVacia = new DataTable();
                    tablaVacia.Columns.Add("TorneoId", typeof(int));
                    tablaVacia.Columns.Add("Nombre", typeof(string));

                    DataRow filaVacia = tablaVacia.NewRow();
                    filaVacia["TorneoId"] = 0;
                    filaVacia["Nombre"] = "No hay torneos disponibles";
                    tablaVacia.Rows.Add(filaVacia);

                    cmbTorneos.DataSource = tablaVacia;
                    cmbTorneos.DisplayMember = "Nombre";
                    cmbTorneos.ValueMember = "TorneoId";
                    cmbTorneos.SelectedIndex = 0;
                }

                // Reconectar el evento
                cmbTorneos.SelectedIndexChanged += CmbTorneos_SelectedIndexChanged!; // CORREGIDO: Agregar !

                System.Diagnostics.Debug.WriteLine($"ComboBox de torneos actualizado. Total: {torneosTable?.Rows.Count ?? 0} torneos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar torneos: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Reconectar el evento incluso si hay error
                cmbTorneos.SelectedIndexChanged += CmbTorneos_SelectedIndexChanged!; // CORREGIDO: Agregar !
            }
        }

        // Método para limpiar el formulario - CORREGIDO
        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtLugarOrigen.Text = "";
            dtpFechaInscripcion.Value = DateTime.Now;
            chkActivo.Checked = true;
            equipoSeleccionado = null; // CORREGIDO: Ahora es nullable
            esNuevoEquipo = true;

            // Actualizar botones después de limpiar
            ActualizarEstadoBotones();
        }

        // CORREGIR el método del evento - FIRMA CORREGIDA
        private void CmbTorneos_SelectedIndexChanged(object? sender, EventArgs e) // CORREGIDO: object? sender
        {
            if (cmbTorneos.SelectedValue != null && int.TryParse(cmbTorneos.SelectedValue.ToString(), out int torneoId))
            {
                torneoIdActual = torneoId;
            }

            // Actualizar botones cada vez que cambie la selección
            ActualizarEstadoBotones();
        }

        // Resto de métodos sin cambios... (mantener los métodos originales)

        // Método público para refrescar toda la vista 
        public void RefrescarVista()
        {
            try
            {
                // Reconfigurar ComboBox de torneos para obtener cambios recientes
                ConfigurarComboBoxTorneos();

                // Cargar equipos desde la base de datos
                CargarEquipos();
                // Limpiar formulario
                LimpiarFormulario();

                // Limpiar selección del DataGridView
                if (dgvEquipos.Rows.Count > 0)
                {
                    dgvEquipos.ClearSelection();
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

        // Método para cargar equipos en el DataGridView 
        private void CargarEquipos()
        {
            try
            {
                // Cargar todos los equipos, no solo del torneo actual
                equiposTable = ControladorEquipos.ListarTodosLosEquipos();
                dgvEquipos.DataSource = equiposTable;

                // Configurar columnas del DataGridView
                if (equiposTable != null && equiposTable.Rows.Count > 0)
                {
                    if (dgvEquipos.Columns.Contains("EquipoId"))
                        dgvEquipos.Columns["EquipoId"].Visible = false;

                    if (dgvEquipos.Columns.Contains("TorneoId"))
                        dgvEquipos.Columns["TorneoId"].Visible = false;

                    //  Mostrar nombre del torneo
                    if (dgvEquipos.Columns.Contains("NombreTorneo"))
                        dgvEquipos.Columns["NombreTorneo"].HeaderText = "Torneo";

                    if (dgvEquipos.Columns.Contains("Nombre"))
                        dgvEquipos.Columns["Nombre"].HeaderText = "Nombre del Equipo";

                    if (dgvEquipos.Columns.Contains("LugarOrigen"))
                        dgvEquipos.Columns["LugarOrigen"].HeaderText = "Lugar de Origen";

                    if (dgvEquipos.Columns.Contains("CantidadJugadores"))
                        dgvEquipos.Columns["CantidadJugadores"].HeaderText = "Jugadores";

                    if (dgvEquipos.Columns.Contains("FechaInscripcion"))
                        dgvEquipos.Columns["FechaInscripcion"].HeaderText = "Fecha Inscripción";

                    if (dgvEquipos.Columns.Contains("Estado"))
                        dgvEquipos.Columns["Estado"].HeaderText = "Estado";

                    // Ajustar ancho de columnas
                    if (dgvEquipos.Columns.Contains("NombreTorneo"))
                        dgvEquipos.Columns["NombreTorneo"].Width = 130;

                    if (dgvEquipos.Columns.Contains("Nombre"))
                        dgvEquipos.Columns["Nombre"].Width = 100;

                    if (dgvEquipos.Columns.Contains("LugarOrigen"))
                        dgvEquipos.Columns["LugarOrigen"].Width = 150;

                    if (dgvEquipos.Columns.Contains("FechaInscripcion"))
                        dgvEquipos.Columns["FechaInscripcion"].Width = 100;

                    if (dgvEquipos.Columns.Contains("CantidadJugadores"))
                        dgvEquipos.Columns["CantidadJugadores"].Width = 80;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar equipos: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Método para actualizar el estado de los botones
        private void ActualizarEstadoBotones()
        {
            bool hayTorneoSeleccionado = cmbTorneos.SelectedValue != null && Convert.ToInt32(cmbTorneos.SelectedValue) > 0;
            bool hayEquipoSeleccionado = equipoSeleccionado != null;
            bool formularioCompleto = !string.IsNullOrWhiteSpace(txtNombre.Text) &&
                                     !string.IsNullOrWhiteSpace(txtLugarOrigen.Text);

            // Botón Guardar: Habilitado solo si hay torneo seleccionado Y el formulario está completo
            btnGuardar.Enabled = hayTorneoSeleccionado && formularioCompleto;

            // Botón Eliminar: Habilitado solo si hay equipo seleccionado Y NO es nuevo equipo
            btnEliminar.Enabled = hayEquipoSeleccionado && !esNuevoEquipo;

            // Botón Cancelar: Habilitado solo si hay datos en el formulario O hay equipo seleccionado
            btnCancelar.Enabled = formularioCompleto || hayEquipoSeleccionado || !esNuevoEquipo;

            // Botón Refrescar: Siempre habilitado
            btnRefrescar.Enabled = true;
        }

        // Método para validar el formulario 
        private bool ValidarFormulario()
        {
            // Validar que se haya seleccionado un torneo en el ComboBox
            if (cmbTorneos.SelectedValue == null || Convert.ToInt32(cmbTorneos.SelectedValue) <= 0)
            {
                MessageBox.Show("Debe seleccionar un torneo", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTorneos.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del equipo es requerido", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (txtNombre.Text.Length > 100)
            {
                MessageBox.Show("El nombre del equipo no puede exceder 100 caracteres", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLugarOrigen.Text))
            {
                MessageBox.Show("El lugar de origen es requerido", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLugarOrigen.Focus();
                return false;
            }

            if (txtLugarOrigen.Text.Length > 100)
            {
                MessageBox.Show("El lugar de origen no puede exceder 100 caracteres", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLugarOrigen.Focus();
                return false;
            }

            if (dtpFechaInscripcion.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de inscripción no puede ser futura", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaInscripcion.Focus();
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
                int equipoId;
                if (esNuevoEquipo)
                {
                    equipoId = ControladorEquipos.ObtenerSiguienteId();
                    if (equipoId <= 0)
                    {
                        MessageBox.Show("Error al obtener ID para el nuevo equipo", "Error",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    equipoId = equipoSeleccionado!.EquipoId; // CORREGIDO: Usar ! porque sabemos que no es null
                }

                var equipo = new Equipo
                {
                    EquipoId = equipoId,
                    TorneoId = Convert.ToInt32(cmbTorneos.SelectedValue),
                    Nombre = txtNombre.Text.Trim(),
                    LugarOrigen = txtLugarOrigen.Text.Trim(),
                    FechaInscripcion = dtpFechaInscripcion.Value,
                    Activo = chkActivo.Checked
                };

                bool resultado = ControladorEquipos.GuardarEquipo(equipo);
                string mensaje = esNuevoEquipo ?
                    (resultado ? "Equipo creado correctamente" : "Error al crear el equipo") :
                    (resultado ? "Equipo actualizado correctamente" : "Error al actualizar el equipo");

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
                MessageBox.Show("Error al guardar el equipo: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para el botón eliminar
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (equipoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un equipo de la lista para poder eliminarlo", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (esNuevoEquipo)
            {
                MessageBox.Show("No se puede eliminar un equipo que aún no ha sido guardado", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si el equipo puede ser eliminado
            if (!ControladorEquipos.PuedeEliminarEquipo(equipoSeleccionado.EquipoId))
            {
                MessageBox.Show("No se puede eliminar el equipo porque tiene jugadores registrados", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar el equipo '" + equipoSeleccionado.Nombre + "'?",
                              "Confirmar eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ControladorEquipos.EliminarEquipo(equipoSeleccionado.EquipoId))
                {
                    MessageBox.Show("Equipo eliminado correctamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefrescarVista();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el equipo", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Evento para el botón cancelar
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            ActualizarEstadoBotones();
            if (dgvEquipos.Rows.Count > 0)
            {
                dgvEquipos.ClearSelection();
            }
            txtNombre.Focus();
        }

        // Evento del botón refrescar
        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            RefrescarVista();
        }

        // Evento de carga de la vista
        private void GestionEquiposVista_Load(object sender, EventArgs e)
        {
            // Aplicar estilos de bordes redondeados
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTabla, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTitulo, 20);

            // Fondo del DataGridView
            dgvEquipos.BackgroundColor = Color.FromArgb(30, 41, 59);

            // Color de celdas
            dgvEquipos.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvEquipos.DefaultCellStyle.ForeColor = Color.White;

            // Filas alternas
            dgvEquipos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);

            // Encabezados
            dgvEquipos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgvEquipos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEquipos.EnableHeadersVisualStyles = false;

            // Bordes de las celdas
            dgvEquipos.GridColor = Color.FromArgb(100, 116, 139);

            RefrescarVista();
        }

        // Evento de clic en celda del DataGridView 
        private void DgvEquipos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int equipoId = Convert.ToInt32(dgvEquipos.Rows[e.RowIndex].Cells["EquipoId"].Value);
                    equipoSeleccionado = ControladorEquipos.ObtenerEquipo(equipoId);

                    if (equipoSeleccionado != null)
                    {
                        esNuevoEquipo = false;

                        // Cargar datos del equipo seleccionado en los controles
                        cmbTorneos.SelectedValue = equipoSeleccionado.TorneoId;
                        txtNombre.Text = equipoSeleccionado.Nombre;
                        txtLugarOrigen.Text = equipoSeleccionado.LugarOrigen;
                        dtpFechaInscripcion.Value = equipoSeleccionado.FechaInscripcion;
                        chkActivo.Checked = equipoSeleccionado.Activo;

                        // Actualizar botones después de cargar datos
                        ActualizarEstadoBotones();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al seleccionar equipo: " + ex.Message,
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }

        private void txtLugarOrigen_TextChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }
    }
}