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
    public partial class GestionEncuentrosVista : UserControl
    {
        private DataTable encuentrosData;
        private Usuario usuarioActual;

        public GestionEncuentrosVista()
        {
            InitializeComponent();
            usuarioActual = ControladorUsuario.ObtenerUsuarioActual();
            CargarVista();
        }

        private void CargarVista()
        {
            CargarNombreArbitro();
            CargarFiltroEstados();
            RefrescarEncuentros();
        }

        // Cargar el nombre del árbitro logueado
        private void CargarNombreArbitro()
        {
            try
            {
                if (usuarioActual != null)
                {
                    lblNombreArbitro.Text = $"Árbitro: {usuarioActual.NombreCompleto}";
                    System.Diagnostics.Debug.WriteLine($"Usuario cargado: {usuarioActual.NombreCompleto} (ID: {usuarioActual.UsuarioId})");
                }
                else
                {
                    lblNombreArbitro.Text = "Árbitro: No definido";
                    MessageBox.Show("No se pudo obtener la información del usuario logueado", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                lblNombreArbitro.Text = "Árbitro: Error al cargar";
                MessageBox.Show($"Error al cargar información del árbitro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cargar estados de encuentros en el ComboBox
        private void CargarFiltroEstados()
        {
            try
            {
                cmbFiltroEstado.Items.Clear();
                cmbFiltroEstado.Items.Add("Todos");

                // Obtener estados desde la base de datos
                var estadosData = ControladorEncuentros.ListarEstadosEncuentro();
                if (estadosData != null)
                {
                    foreach (DataRow row in estadosData.Rows)
                    {
                        cmbFiltroEstado.Items.Add(row["NombreEstado"].ToString());
                    }
                }

                cmbFiltroEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                // Si falla, usar valores por defecto
                cmbFiltroEstado.Items.AddRange(new[] { "Programado", "En Curso", "Finalizado", "Cancelado" });
                cmbFiltroEstado.SelectedIndex = 0;
                
                MessageBox.Show("Error al cargar estados para filtros: " + ex.Message, "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Refrescar la lista de encuentros
        public void RefrescarEncuentros()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                if (usuarioActual == null)
                {
                    MessageBox.Show("No hay usuario logueado", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Obtener encuentros asignados al árbitro actual
                encuentrosData = ControladorEncuentros.ListarEncuentrosArbitro(usuarioActual.UsuarioId);

                // Limpiar el DataGridView
                dgvEncuentros.DataSource = null;
                dgvEncuentros.Columns.Clear();

                // Asignar datos al DataGridView
                dgvEncuentros.DataSource = encuentrosData;

                // Configurar columnas
                ConfigurarColumnasDataGridView();

                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar encuentros: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // Configurar las columnas del DataGridView
        // Configurar las columnas del DataGridView
        private void ConfigurarColumnasDataGridView()
        {
            if (encuentrosData != null && encuentrosData.Rows.Count > 0)
            {
                // Ocultar columnas innecesarias
                if (dgvEncuentros.Columns.Contains("EncuentroId"))
                    dgvEncuentros.Columns["EncuentroId"].Visible = false;

                if (dgvEncuentros.Columns.Contains("JornadaId"))
                    dgvEncuentros.Columns["JornadaId"].Visible = false;

                if (dgvEncuentros.Columns.Contains("EquipoCasaId"))
                    dgvEncuentros.Columns["EquipoCasaId"].Visible = false;

                if (dgvEncuentros.Columns.Contains("EquipoVisitaId"))
                    dgvEncuentros.Columns["EquipoVisitaId"].Visible = false;

                if (dgvEncuentros.Columns.Contains("ArbitroId"))
                    dgvEncuentros.Columns["ArbitroId"].Visible = false;

                if (dgvEncuentros.Columns.Contains("EstadoId"))
                    dgvEncuentros.Columns["EstadoId"].Visible = false;

                // Configurar headers de columnas
                if (dgvEncuentros.Columns.Contains("NumeroJornada"))
                    dgvEncuentros.Columns["NumeroJornada"].HeaderText = "Jornada";

                if (dgvEncuentros.Columns.Contains("NombreTorneo"))
                    dgvEncuentros.Columns["NombreTorneo"].HeaderText = "Torneo";

                if (dgvEncuentros.Columns.Contains("EquipoCasa"))
                    dgvEncuentros.Columns["EquipoCasa"].HeaderText = "Equipo Casa";

                if (dgvEncuentros.Columns.Contains("EquipoVisita"))
                    dgvEncuentros.Columns["EquipoVisita"].HeaderText = "Equipo Visita";

                if (dgvEncuentros.Columns.Contains("FechaHora"))
                {
                    dgvEncuentros.Columns["FechaHora"].HeaderText = "Fecha y Hora";
                    dgvEncuentros.Columns["FechaHora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }

                if (dgvEncuentros.Columns.Contains("GolesEquipoCasa"))
                    dgvEncuentros.Columns["GolesEquipoCasa"].HeaderText = "Goles Casa";

                if (dgvEncuentros.Columns.Contains("GolesEquipoVisita"))
                    dgvEncuentros.Columns["GolesEquipoVisita"].HeaderText = "Goles Visita";

                if (dgvEncuentros.Columns.Contains("Estado"))
                    dgvEncuentros.Columns["Estado"].HeaderText = "Estado";

                // Configurar anchos de columnas
                if (dgvEncuentros.Columns.Contains("NombreTorneo"))
                    dgvEncuentros.Columns["NombreTorneo"].FillWeight = 20;

                if (dgvEncuentros.Columns.Contains("NumeroJornada"))
                    dgvEncuentros.Columns["NumeroJornada"].FillWeight = 8;

                if (dgvEncuentros.Columns.Contains("EquipoCasa"))
                    dgvEncuentros.Columns["EquipoCasa"].FillWeight = 18;

                if (dgvEncuentros.Columns.Contains("EquipoVisita"))
                    dgvEncuentros.Columns["EquipoVisita"].FillWeight = 18;

                if (dgvEncuentros.Columns.Contains("FechaHora"))
                    dgvEncuentros.Columns["FechaHora"].FillWeight = 15;

                if (dgvEncuentros.Columns.Contains("GolesEquipoCasa"))
                    dgvEncuentros.Columns["GolesEquipoCasa"].FillWeight = 8;

                if (dgvEncuentros.Columns.Contains("GolesEquipoVisita"))
                    dgvEncuentros.Columns["GolesEquipoVisita"].FillWeight = 8;

                if (dgvEncuentros.Columns.Contains("Estado"))
                    dgvEncuentros.Columns["Estado"].FillWeight = 12;

                // Alineación de columnas
                if (dgvEncuentros.Columns.Contains("NumeroJornada"))
                    dgvEncuentros.Columns["NumeroJornada"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (dgvEncuentros.Columns.Contains("GolesEquipoCasa"))
                    dgvEncuentros.Columns["GolesEquipoCasa"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (dgvEncuentros.Columns.Contains("GolesEquipoVisita"))
                    dgvEncuentros.Columns["GolesEquipoVisita"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (dgvEncuentros.Columns.Contains("Estado"))
                    dgvEncuentros.Columns["Estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Aplicar formato condicional de colores
                AplicarFormatoCondicionalEstados();
            }
        }

        // Nuevo método separado para aplicar colores
        private void AplicarFormatoCondicionalEstados()
        {
            try
            {
                // Formato condicional para estado
                foreach (DataGridViewRow row in dgvEncuentros.Rows)
                {
                    if (row.Cells["Estado"] != null && row.Cells["Estado"].Value != null)
                    {
                        var estado = row.Cells["Estado"].Value.ToString();
                        row.Cells["Estado"].Style.BackColor = estado switch
                        {
                            "Programado" => Color.LightBlue,
                            "En Curso" => Color.LightGreen,
                            "Finalizado" => Color.LightGray,
                            "Cancelado" => Color.LightCoral,
                            _ => Color.White
                        };
                        
                        // También aplicar color al texto para mejor contraste
                        row.Cells["Estado"].Style.ForeColor = estado switch
                        {
                            "Programado" => Color.DarkBlue,
                            "En Curso" => Color.DarkGreen,
                            "Finalizado" => Color.Black,
                            "Cancelado" => Color.DarkRed,
                            _ => Color.Black
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error aplicando formato condicional: {ex.Message}");
            }
        }

        // Actualizar el método ActualizarEstadoBotones para ser más robusto
        private void ActualizarEstadoBotones()
        {
            bool tieneSeleccion = dgvEncuentros.SelectedRows.Count > 0;
            btnAbrirEncuentro.Enabled = false;

            if (tieneSeleccion)
            {
                var encuentroIdCell = dgvEncuentros.SelectedRows[0].Cells["EncuentroId"];
                if (encuentroIdCell.Value != null)
                {
                    int encuentroId = Convert.ToInt32(encuentroIdCell.Value);
                    
                    // Verificar que el árbitro tenga permisos y que el encuentro se pueda modificar
                    bool tienePermisos = usuarioActual != null && 
                                       ControladorEncuentros.ArbitroTienePermisos(encuentroId, usuarioActual.UsuarioId);
                    bool puedeModificar = ControladorEncuentros.PuedeModificarEncuentro(encuentroId);
                    
                    btnAbrirEncuentro.Enabled = tienePermisos && puedeModificar;
                    
                    // Cambiar texto del botón según el estado
                    var estadoCell = dgvEncuentros.SelectedRows[0].Cells["Estado"];
                    if (estadoCell.Value != null)
                    {
                        string estado = estadoCell.Value.ToString();
                        btnAbrirEncuentro.Text = estado switch
                        {
                            "Programado" => "Iniciar Encuentro",
                            "En Curso" => "Gestionar Encuentro",
                            "Finalizado" => "Ver Detalles",
                            "Cancelado" => "Encuentro Cancelado",
                            _ => "Abrir Encuentro"
                        };
                    }
                }
            }
            else
            {
                btnAbrirEncuentro.Text = "Abrir Encuentro";
            }
        }

        // Método mejorado para abrir encuentro con validaciones adicionales
        private void btnAbrirEncuentro_Click(object sender, EventArgs e)
        {
            if (dgvEncuentros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un encuentro", "Advertencia",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var encuentroIdCell = dgvEncuentros.SelectedRows[0].Cells["EncuentroId"];
            if (encuentroIdCell.Value == null) return;

            int encuentroId = Convert.ToInt32(encuentroIdCell.Value);

            try
            {
                // Validar permisos del árbitro
                if (usuarioActual == null || !ControladorEncuentros.ArbitroTienePermisos(encuentroId, usuarioActual.UsuarioId))
                {
                    MessageBox.Show("No tiene permisos para gestionar este encuentro", "Acceso denegado",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si se puede modificar
                if (!ControladorEncuentros.PuedeModificarEncuentro(encuentroId))
                {
                    MessageBox.Show("Este encuentro no se puede modificar en su estado actual", "Advertencia",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener información completa del encuentro
                var encuentro = ControladorEncuentros.ObtenerEncuentro(encuentroId);
                
                if (encuentro != null)
                {
                    using (var detalleForm = new DetalleEncuentroVista(encuentro))
                    {
                        if (detalleForm.ShowDialog() == DialogResult.OK)
                        {
                            // Refrescar la lista después de modificar el encuentro
                            RefrescarEncuentros();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la información del encuentro", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el encuentro: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eventos del DataGridView
        private void dgvEncuentros_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }

        // Refrescar datos
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            try
            {
                cmbFiltroEstado.SelectedIndex = 0;
                RefrescarEncuentros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al refrescar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Add this method to your partial class GestionEncuentrosVista (in the code-behind file, e.g., GestionEncuentrosVista.cs)
        private void btnAplicarFiltros_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                if (usuarioActual == null)
                {
                    MessageBox.Show("No hay usuario logueado", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Obtener todos los encuentros del árbitro
                var encuentrosCompletos = ControladorEncuentros.ListarEncuentrosArbitro(usuarioActual.UsuarioId);

                if (encuentrosCompletos == null || encuentrosCompletos.Rows.Count == 0)
                {
                    dgvEncuentros.DataSource = null;
                    dgvEncuentros.Columns.Clear();
                    // REMOVIDO: El MessageBox que mostraba "No hay encuentros disponibles"
                    return;
                }

                // Aplicar filtro por estado
                string estadoSeleccionado = cmbFiltroEstado.SelectedItem?.ToString();
                DataTable encuentrosFiltrados;

                if (string.IsNullOrEmpty(estadoSeleccionado) || estadoSeleccionado == "Todos")
                {
                    // Mostrar todos los encuentros
                    encuentrosFiltrados = encuentrosCompletos.Copy();
                }
                else
                {
                    // Filtrar por estado específico
                    encuentrosFiltrados = encuentrosCompletos.Clone(); // Clona la estructura

                    foreach (DataRow row in encuentrosCompletos.Rows)
                    {
                        if (row["Estado"].ToString() == estadoSeleccionado)
                        {
                            encuentrosFiltrados.ImportRow(row);
                        }
                    }
                }

                // Actualizar la referencia global y mostrar resultados
                encuentrosData = encuentrosFiltrados;
                dgvEncuentros.DataSource = encuentrosData;

                // Reconfigurar columnas después de aplicar filtros
                ConfigurarColumnasDataGridView();
                ActualizarEstadoBotones();

                // REMOVIDO: El MessageBox informativo sobre filtros aplicados
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al aplicar filtros: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // Configuración de la vista al cargar
        private void GestionEncuentrosVista_Load(object sender, EventArgs e)
        {
            // Aplicar estilos visuales
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTabla, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);

            // Configurar estilos del DataGridView
            dgvEncuentros.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvEncuentros.DefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            dgvEncuentros.DefaultCellStyle.ForeColor = Color.White;
            dgvEncuentros.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 85);
            dgvEncuentros.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
            dgvEncuentros.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEncuentros.EnableHeadersVisualStyles = false;
            dgvEncuentros.GridColor = Color.FromArgb(100, 116, 139);
        }

        private void pnlInformacionVista_Paint(object sender, PaintEventArgs e)
        {
            // Método requerido por el designer
        }
    }
}
