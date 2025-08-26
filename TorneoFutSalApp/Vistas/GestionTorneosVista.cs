using Microsoft.Data.SqlClient;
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
    public partial class GestionTorneosVista : UserControl
    {
        private DataTable? torneosData;

        public GestionTorneosVista()
        {
            InitializeComponent();
            RefrescarLista();
            CargarFiltros();
        }

        // Cargar filtros dinámicamente desde la base de datos
        private void CargarFiltros()
        {
            // Filtro de años
            cmbFiltroAnio.Items.Clear();
            cmbFiltroAnio.Items.Add("Todos");
            for (int year = DateTime.Now.Year - 2; year <= DateTime.Now.Year + 2; year++)
            {
                cmbFiltroAnio.Items.Add(year);
            }
            cmbFiltroAnio.SelectedIndex = 0;

            // Cargar estados desde la base de datos
            cmbFiltroEstado.Items.Clear();
            cmbFiltroEstado.Items.Add("Todos");

            try
            {
                var estadosData = ControladorTorneo.ListarEstadosTorneo();
                if (estadosData != null)
                {
                    foreach (DataRow row in estadosData.Rows)
                    {
                        string? nombreEstado = row["NombreEstado"]?.ToString();
                        if (!string.IsNullOrEmpty(nombreEstado))
                        {
                            cmbFiltroEstado.Items.Add(nombreEstado);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Si falla, usar valores por defecto
                cmbFiltroEstado.Items.AddRange(new[] { "Planificación", "En Curso", "Finalizado" });
                MessageBox.Show("Error al cargar estados para filtros: " + ex.Message, "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            cmbFiltroEstado.SelectedIndex = 0;
        }

        // SOLUCIÓN SIMPLE: Refrescar lista sin complicaciones
        public void RefrescarLista()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Obtener datos actualizados del controlador
                torneosData = ControladorTorneo.ListarTorneos();

                // SÚPER SIMPLE: Solo asignar datos, dejar que el DataGridView maneje las columnas automáticamente
                dgvTorneos.DataSource = torneosData;

                // Configurar solo lo esencial DESPUÉS de asignar datos
                ConfigurarColumnasSimple();

                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar torneos: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // MÉTODO SIMPLE: Configurar solo lo básico
        private void ConfigurarColumnasSimple()
        {
            try
            {
                if (dgvTorneos.Columns.Count == 0) return;

                // Ocultar columnas que no queremos mostrar
                OcultarColumnaSegura("TorneoId");
                OcultarColumnaSegura("UsuarioCreadorId");
                OcultarColumnaSegura("EstadoId");
                OcultarColumnaSegura("Activo");
                OcultarColumnaSegura("EstadoActivo");

                // Cambiar algunos nombres de encabezados básicos
                CambiarEncabezadoSeguro("Nombre", "Nombre del Torneo");
                CambiarEncabezadoSeguro("CategoriaEtaria", "Categoría Edad");
                CambiarEncabezadoSeguro("CategoriaGenero", "Categoría Género");
                CambiarEncabezadoSeguro("AnoRealizacion", "Año");
                CambiarEncabezadoSeguro("FechaInicio", "Inicio");
                CambiarEncabezadoSeguro("FechaFin", "Fin");
                CambiarEncabezadoSeguro("FechaCreacion", "Fecha Creación");

                // Formato básico para fechas
                FormatearFechaSegura("FechaInicio", "dd/MM/yyyy");
                FormatearFechaSegura("FechaFin", "dd/MM/yyyy");
                FormatearFechaSegura("FechaCreacion", "dd/MM/yyyy HH:mm");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error configurando columnas simple: {ex.Message}");
            }
        }

        // MÉTODOS HELPER SÚPER SIMPLES
        private void OcultarColumnaSegura(string nombre)
        {
            try
            {
                if (dgvTorneos.Columns.Contains(nombre))
                {
                    dgvTorneos.Columns[nombre]!.Visible = false;
                }
            }
            catch { }
        }

        private void CambiarEncabezadoSeguro(string nombre, string nuevoTexto)
        {
            try
            {
                if (dgvTorneos.Columns.Contains(nombre))
                {
                    dgvTorneos.Columns[nombre]!.HeaderText = nuevoTexto;
                }
            }
            catch { }
        }

        private void FormatearFechaSegura(string nombre, string formato)
        {
            try
            {
                if (dgvTorneos.Columns.Contains(nombre))
                {
                    var columna = dgvTorneos.Columns[nombre];
                    if (columna != null && columna.DefaultCellStyle != null)
                    {
                        columna.DefaultCellStyle.Format = formato;
                    }
                }
            }
            catch { }
        }

        // Actualizar el estado de los botones según la selección y el estado del torneo
        private void ActualizarEstadoBotones()
        {
            bool tieneSeleccion = dgvTorneos.SelectedRows.Count > 0;
            btnEditarTorneo.Enabled = tieneSeleccion;
            btnEliminar.Enabled = tieneSeleccion;

            if (tieneSeleccion)
            {
                var estadoCell = dgvTorneos.SelectedRows[0].Cells["Estado"];
                if (estadoCell?.Value != null)
                {
                    string? estado = estadoCell.Value.ToString();
                    if (!string.IsNullOrEmpty(estado))
                    {
                        // Botón generar jornadas: solo para torneos en planificación
                        btnGenerarJornadas.Enabled = estado == "Planificación";
                        btnGenerarJornadas.Visible = estado == "Planificación";
                        
                        // Botón eliminar jornadas con más lógica
                        bool tieneJornadas = TorneoTieneJornadas();
                        btnEliminarJornadas.Enabled = tieneJornadas;
                        btnEliminarJornadas.Visible = tieneJornadas;
                        
                        if (tieneJornadas)
                        {
                            int cantidadJornadas = ObtenerCantidadJornadas();
                            btnEliminarJornadas.Text = $"Eliminar Jornadas ({cantidadJornadas})";
                        }
                        else
                        {
                            btnEliminarJornadas.Text = "Eliminar Jornadas";
                        }
                    }
                    else
                    {
                        btnGenerarJornadas.Enabled = false;
                        btnGenerarJornadas.Visible = false;
                        btnEliminarJornadas.Enabled = false;
                        btnEliminarJornadas.Visible = false;
                    }
                }
                else
                {
                    btnGenerarJornadas.Enabled = false;
                    btnGenerarJornadas.Visible = false;
                    btnEliminarJornadas.Enabled = false;
                    btnEliminarJornadas.Visible = false;
                }
            }
            else
            {
                btnGenerarJornadas.Enabled = false;
                btnGenerarJornadas.Visible = false;
                btnEliminarJornadas.Enabled = false;
                btnEliminarJornadas.Visible = false;
            }
        }

        // Método auxiliar para verificar si un torneo tiene jornadas
        private bool TorneoTieneJornadas()
        {
            if (dgvTorneos.SelectedRows.Count == 0) return false;
            
            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            if (torneoIdCell?.Value == null) return false;
            
            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            
            return ControladorJornadas.TorneoTieneJornadas(torneoId);
        }

        // Método adicional para obtener información más detallada
        private int ObtenerCantidadJornadas()
        {
            if (dgvTorneos.SelectedRows.Count == 0) return 0;
            
            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            if (torneoIdCell?.Value == null) return 0;
            
            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            
            return ControladorJornadas.ContarJornadasTorneo(torneoId);
        }

        // Evento de boton nuevo torneo
        private void btnNuevoTorneo_Click(object sender, EventArgs e)
        {
            using (var formEdicion = new EditarTorneoVista())
            {
                if (formEdicion.ShowDialog() == DialogResult.OK)
                {
                    RefrescarLista();
                }
            }
        }

        // Evento de boton editar torneo
        private void btnEditarTorneo_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0) return;

            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            if (torneoIdCell?.Value == null) return;

            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            var torneo = ControladorTorneo.ObtenerTorneo(torneoId);

            if (torneo != null)
            {
                using (var formEdicion = new EditarTorneoVista(torneo))
                {
                    if (formEdicion.ShowDialog() == DialogResult.OK)
                    {
                        RefrescarLista();
                    }
                }
            }
            else
            {
                MessageBox.Show("No se pudo obtener la información del torneo", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento de boton eliminar torneo
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0) return;

            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            var nombreCell = dgvTorneos.SelectedRows[0].Cells["Nombre"];

            if (torneoIdCell?.Value == null || nombreCell?.Value == null) return;

            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            string? nombreTorneo = nombreCell.Value.ToString();

            if (string.IsNullOrEmpty(nombreTorneo)) return;

            if (MessageBox.Show("¿Está seguro de eliminar el torneo " + nombreTorneo + "?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (ControladorTorneo.EliminarTorneo(torneoId))
                    {
                        MessageBox.Show("Torneo eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefrescarLista();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el torneo", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar torneo: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Método para el botón generar jornadas
        private void btnGenerarJornadas_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un torneo", "Advertencia",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            if (torneoIdCell?.Value == null) return;

            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            string nombreTorneo = dgvTorneos.SelectedRows[0].Cells["Nombre"]?.Value?.ToString() ?? "Torneo";

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Preguntar si quiere configurar fechas manualmente
                var pregunta = MessageBox.Show(
                    $"¿Desea configurar manualmente las fechas y horarios para el torneo '{nombreTorneo}'?\n\n" +
                    "Sí: Configurar fechas personalizadas\n" +
                    "No: Usar configuración automática\n" +
                    "Cancelar: Cancelar operación",
                    "Configuración de fechas",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (pregunta == DialogResult.Cancel)
                    return;

                bool configuracionManual = pregunta == DialogResult.Yes;

                if (configuracionManual)
                {
                    DateTime fechaInicioTorneo = DateTime.Today.AddDays(7);

                    var fechaInicioCell = dgvTorneos.SelectedRows[0].Cells["FechaInicio"];
                    if (fechaInicioCell?.Value != null && fechaInicioCell.Value != DBNull.Value)
                    {
                        if (fechaInicioCell.Value is DateTime fechaDirecta)
                        {
                            fechaInicioTorneo = fechaDirecta;
                        }
                        else if (fechaInicioCell.Value is string fechaTexto)
                        {
                            if (!string.IsNullOrEmpty(fechaTexto))
                            {
                                if (DateTime.TryParse(fechaTexto, out DateTime fechaParseada))
                                {
                                    fechaInicioTorneo = fechaParseada;
                                }
                            }
                        }
                    }

                    using (var configForm = new ConfiguracionFechasVista(fechaInicioTorneo))
                    {
                        if (configForm.ShowDialog() != DialogResult.OK)
                            return;

                        bool resultado = ControladorJornadas.GenerarJornadasConFechas(torneoId,
                            configForm.FechaInicio, configForm.HoraInicio,
                            configForm.DiasEntreJornadas, configForm.MinutosEntreEncuentros);

                        if (resultado)
                        {
                            MessageBox.Show("Jornadas generadas exitosamente con fechas personalizadas", "Éxito",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            RefrescarLista();
                        }
                    }
                }
                else
                {
                    bool resultado = ControladorJornadas.GenerarJornadasTorneo(torneoId);

                    if (resultado)
                    {
                        MessageBox.Show("Jornadas generadas exitosamente con fechas automáticas", "Éxito",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefrescarLista();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar jornadas: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // Aplicar filtros de forma robusta
        private void btnAplicarFiltros_Click(object sender, EventArgs e)
        {
            try
            {
                if (torneosData == null) return;

                string filtro = "";

                // Filtrar por año
                if (cmbFiltroAnio.SelectedIndex > 0)
                {
                    filtro = "AnoRealizacion = " + cmbFiltroAnio.SelectedItem;
                }

                // Filtrar por estado
                if (cmbFiltroEstado.SelectedIndex > 0)
                {
                    string? estadoSeleccionado = cmbFiltroEstado.SelectedItem?.ToString();
                    if (!string.IsNullOrEmpty(estadoSeleccionado))
                    {
                        if (!string.IsNullOrEmpty(filtro)) filtro += " AND ";
                        filtro += "Estado = '" + estadoSeleccionado.Replace("'", "''") + "'";
                    }
                }

                // Aplicar filtro
                DataView dv = new DataView(torneosData);
                dv.RowFilter = filtro;
                dgvTorneos.DataSource = dv;

                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al aplicar filtros: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Actualizar estado de botones al cambiar selección
        private void dgvTorneos_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }

        // Limpiar filtros y restaurar la lista original
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            try
            {
                cmbFiltroAnio.SelectedIndex = 0;
                cmbFiltroEstado.SelectedIndex = 0;

                if (torneosData != null)
                {
                    dgvTorneos.DataSource = torneosData;
                }

                dgvTorneos.ClearSelection();
                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al limpiar filtros: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para el botón eliminar jornadas
        private void btnEliminarJornadas_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un torneo", "Advertencia",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            var nombreCell = dgvTorneos.SelectedRows[0].Cells["Nombre"];
            
            if (torneoIdCell?.Value == null || nombreCell?.Value == null)
            {
                MessageBox.Show("Error al obtener información del torneo seleccionado", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            string? nombreTorneo = nombreCell.Value.ToString();
            
            if (string.IsNullOrEmpty(nombreTorneo)) return;

            int cantidadJornadas = ControladorJornadas.ContarJornadasTorneo(torneoId);
            
            if (cantidadJornadas == 0)
            {
                MessageBox.Show("El torneo seleccionado no tiene jornadas para eliminar", "Información",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                string mensajeConfirmacion = $"¿Está seguro de eliminar las {cantidadJornadas} jornadas del torneo '{nombreTorneo}'?\n\n" +
                                   "Esta acción eliminará:\n" +
                                   $"• {cantidadJornadas} jornadas del torneo\n" +
                                   "• Todos los encuentros programados\n" +
                                   "• Esta acción NO se puede deshacer\n\n" +
                                   "¿Desea continuar?";

                if (MessageBox.Show(mensajeConfirmacion, "Confirmar eliminación de jornadas",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    bool resultado = ControladorJornadas.EliminarTodasLasJornadasTorneo(torneoId);

                    if (resultado)
                    {
                        RefrescarLista();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado al eliminar jornadas: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // Solo para compatibilidad con el sistema de refresco
        public void RefrescarDatos()
        {
            RefrescarLista();
        }

        // Estética del control
        private void GestionTorneosVista_Load(object sender, EventArgs e)
        {
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTablaDatos, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);

            // Fondo del DataGridView
            dgvTorneos.BackgroundColor = Color.FromArgb(30, 41, 59);

            // Color de celdas
            dgvTorneos.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvTorneos.DefaultCellStyle.ForeColor = Color.White;

            // Filas alternas
            dgvTorneos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);

            // Encabezados
            dgvTorneos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgvTorneos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTorneos.EnableHeadersVisualStyles = false;

            // bordes de las celdas
            dgvTorneos.GridColor = Color.FromArgb(100, 116, 139);
        }
    }
}