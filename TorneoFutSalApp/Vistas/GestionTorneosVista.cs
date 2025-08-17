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
        private DataTable torneosData;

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
                        cmbFiltroEstado.Items.Add(row["NombreEstado"].ToString());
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

        private void ActualizarEstadoBotones()
        {
            bool tieneSeleccion = dgvTorneos.SelectedRows.Count > 0;
            btnEditarTorneo.Enabled = tieneSeleccion;
            btnEliminar.Enabled = tieneSeleccion;

            // Solo mostrar botón de generar jornadas para torneos en planificación
            if (tieneSeleccion)
            {
                // Verificar que la celda no sea null
                var estadoCell = dgvTorneos.SelectedRows[0].Cells["Estado"];
                if (estadoCell.Value != null)
                {
                    string estado = estadoCell.Value.ToString();
                    btnGenerarJornadas.Enabled = estado == "Planificación";
                    btnGenerarJornadas.Visible = estado == "Planificación";
                }
                else
                {
                    btnGenerarJornadas.Enabled = false;
                    btnGenerarJornadas.Visible = false;
                }
            }
            else
            {
                btnGenerarJornadas.Enabled = false;
                btnGenerarJornadas.Visible = false;
            }
        }

        public void RefrescarLista()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Obtener datos actualizados del controlador
                torneosData = ControladorTorneo.ListarTorneos();

                // Limpiar el DataGridView antes de asignar nuevos datos
                dgvTorneos.DataSource = null;
                dgvTorneos.Columns.Clear();

                // Asignar datos al DataGridView
                dgvTorneos.DataSource = torneosData;

                // Configurar las columnas si hay datos
                if (torneosData != null && torneosData.Rows.Count > 0)
                {
                    // Verificar que las columnas existan antes de configurarlas
                    if (dgvTorneos.Columns.Contains("TorneoId"))
                        dgvTorneos.Columns["TorneoId"].Visible = false;

                    // Esta columna podría no existir en el SELECT
                    if (dgvTorneos.Columns.Contains("UsuarioCreadorId"))
                        dgvTorneos.Columns["UsuarioCreadorId"].Visible = false;

                    if (dgvTorneos.Columns.Contains("Activo"))
                        dgvTorneos.Columns["Activo"].Visible = false;

                    // Ocultar EstadoActivo si existe
                    if (dgvTorneos.Columns.Contains("EstadoActivo"))
                        dgvTorneos.Columns["EstadoActivo"].Visible = false;

                    // Configurar formato de fechas: Verificar existencia
                    if (dgvTorneos.Columns.Contains("FechaInicio"))
                        dgvTorneos.Columns["FechaInicio"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    if (dgvTorneos.Columns.Contains("FechaFin"))
                        dgvTorneos.Columns["FechaFin"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    if (dgvTorneos.Columns.Contains("FechaCreacion"))
                        dgvTorneos.Columns["FechaCreacion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    // Ajustar textos de cabecera - Verificar existencia
                    if (dgvTorneos.Columns.Contains("Nombre"))
                        dgvTorneos.Columns["Nombre"].HeaderText = "Nombre del Torneo";

                    if (dgvTorneos.Columns.Contains("CategoriaEtaria"))
                        dgvTorneos.Columns["CategoriaEtaria"].HeaderText = "Categoría Edad";

                    if (dgvTorneos.Columns.Contains("CategoriaGenero"))
                        dgvTorneos.Columns["CategoriaGenero"].HeaderText = "Categoría Género";

                    if (dgvTorneos.Columns.Contains("AnoRealizacion"))
                        dgvTorneos.Columns["AnoRealizacion"].HeaderText = "Año";

                    if (dgvTorneos.Columns.Contains("FechaInicio"))
                        dgvTorneos.Columns["FechaInicio"].HeaderText = "Inicio";

                    if (dgvTorneos.Columns.Contains("FechaFin"))
                        dgvTorneos.Columns["FechaFin"].HeaderText = "Fin";

                    if (dgvTorneos.Columns.Contains("FechaCreacion"))
                        dgvTorneos.Columns["FechaCreacion"].HeaderText = "Fecha Creación";

                    // Configurar anchos relativos - Verificar existencia
                    if (dgvTorneos.Columns.Contains("Nombre"))
                        dgvTorneos.Columns["Nombre"].FillWeight = 25;
                    if (dgvTorneos.Columns.Contains("CategoriaEtaria"))
                        dgvTorneos.Columns["CategoriaEtaria"].FillWeight = 12;
                    if (dgvTorneos.Columns.Contains("CategoriaGenero"))
                        dgvTorneos.Columns["CategoriaGenero"].FillWeight = 12;
                    if (dgvTorneos.Columns.Contains("AnoRealizacion"))
                        dgvTorneos.Columns["AnoRealizacion"].FillWeight = 8;
                    if (dgvTorneos.Columns.Contains("Estado"))
                        dgvTorneos.Columns["Estado"].FillWeight = 12;
                    if (dgvTorneos.Columns.Contains("Creador"))
                        dgvTorneos.Columns["Creador"].FillWeight = 10;
                    if (dgvTorneos.Columns.Contains("FechaInicio"))
                        dgvTorneos.Columns["FechaInicio"].FillWeight = 10;
                    if (dgvTorneos.Columns.Contains("FechaFin"))
                        dgvTorneos.Columns["FechaFin"].FillWeight = 10;
                    if (dgvTorneos.Columns.Contains("FechaCreacion"))
                        dgvTorneos.Columns["FechaCreacion"].FillWeight = 11;

                    // Configurar alineación de columnas - CORREGIDO: Verificar existencia
                    if (dgvTorneos.Columns.Contains("AnoRealizacion"))
                        dgvTorneos.Columns["AnoRealizacion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    if (dgvTorneos.Columns.Contains("Estado"))
                        dgvTorneos.Columns["Estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Formato condicional para estado
                    foreach (DataGridViewRow row in dgvTorneos.Rows)
                    {
                        if (row.Cells["Estado"] != null && row.Cells["Estado"].Value != null)
                        {
                            var estado = row.Cells["Estado"].Value.ToString();
                            row.Cells["Estado"].Style.BackColor = estado switch
                            {
                                "Planificación" => Color.LightGray,
                                "En Curso" => Color.LightGreen,
                                "Finalizado" => Color.LightCoral,
                                _ => Color.White
                            };
                        }
                    }

                    // Autoajustar altura de filas
                    dgvTorneos.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders);
                }
                else
                {
                    // Mensaje cuando no hay datos
                    dgvTorneos.Columns.Add("Mensaje", "No hay torneos registrados");
                    dgvTorneos.Columns["Mensaje"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                ActualizarEstadoBotones();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Error de base de datos al cargar torneos: " + sqlEx.Message,
                              "Error de BD",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar torneos: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;

                // Restaurar selección si es necesario
                if (dgvTorneos.Rows.Count > 0 && dgvTorneos.SelectedRows.Count == 0)
                {
                    dgvTorneos.Rows[0].Selected = true;
                }
            }
        }

        private void GestionTorneosVista_Load(object sender, EventArgs e)
        {
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTablaDatos, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);

            // Fondo del DataGridView
            dgvTorneos.BackgroundColor = Color.FromArgb(30, 41, 59);

            // Color de celdas
            dgvTorneos.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72); // gris oscuro azulado
            dgvTorneos.DefaultCellStyle.ForeColor = Color.White; // texto blanco

            // Filas alternas (para un efecto de contraste suave)
            dgvTorneos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);

            // Encabezados
            dgvTorneos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgvTorneos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTorneos.EnableHeadersVisualStyles = false; // necesario para aplicar color a encabezados

            // bordes de las celdas
            dgvTorneos.GridColor = Color.FromArgb(100, 116, 139); // gris intermedio
        }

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

        private void btnEditarTorneo_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0) return;

            // Verificar que la celda existe y no es null
            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            if (torneoIdCell.Value == null) return;

            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            var torneo = ControladorTorneo.ObtenerTorneo(torneoId);

            if (torneo != null) // Verificar que se obtuvo el torneo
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0) return;

            // Verificar que las celdas existen y no son null
            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            var nombreCell = dgvTorneos.SelectedRows[0].Cells["Nombre"];

            if (torneoIdCell.Value == null || nombreCell.Value == null) return;

            int torneoId = Convert.ToInt32(torneoIdCell.Value);
            string nombreTorneo = nombreCell.Value.ToString();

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

        private void btnGenerarJornadas_Click(object sender, EventArgs e)
        {
            if (dgvTorneos.SelectedRows.Count == 0) return;

            var torneoIdCell = dgvTorneos.SelectedRows[0].Cells["TorneoId"];
            if (torneoIdCell.Value == null) return;

            int torneoId = Convert.ToInt32(torneoIdCell.Value);

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Lógica para generar jornadas
                // bool resultado = ControladorTorneo.GenerarJornadas(torneoId);

                MessageBox.Show("Funcionalidad de generar jornadas no implementada aún", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                //if (resultado)
                //{
                //    MessageBox.Show("Jornadas generadas exitosamente", "Éxito",
                //        MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    RefrescarLista();
                //}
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

                // Filtrar por estado - CORREGIDO: Usar comillas para strings
                if (cmbFiltroEstado.SelectedIndex > 0)
                {
                    if (!string.IsNullOrEmpty(filtro)) filtro += " AND ";
                    filtro += "Estado = '" + cmbFiltroEstado.SelectedItem.ToString().Replace("'", "''") + "'";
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

                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al limpiar filtros: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}