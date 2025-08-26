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
using TorneoFutSalApp.UtilidadesVista;

namespace TorneoFutSalApp.Vistas
{
    public partial class GestionReportesEstadisticasVista : UserControl
    {
        private int torneoSeleccionado = 0;
        private int equipoSeleccionado = 0;

        public GestionReportesEstadisticasVista()
        {
            InitializeComponent();
            CargarVista();
        }

        private void CargarVista()
        {
            CargarTorneos();
            CargarEquipos();
            ConfigurarControles();
            ActualizarReportes();
        }

        // Metodo para cargar torneos en el ComboBox
        private void CargarTorneos()
        {
            try
            {
                var torneosData = ControladorTorneo.ListarTorneos();
                
                cmbTorneos.DisplayMember = "Nombre";
                cmbTorneos.ValueMember = "TorneoId";
                cmbTorneos.DataSource = torneosData;
                
                if (cmbTorneos.Items.Count > 0)
                {
                    cmbTorneos.SelectedIndex = 0;
                    torneoSeleccionado = Convert.ToInt32(cmbTorneos.SelectedValue);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar torneos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Metodo para cargar equipos en el ComboBox
        private void CargarEquipos()
        {
            try
            {
                if (torneoSeleccionado > 0)
                {
                    var equiposData = ControladorEquipos.ListarEquiposPorTorneo(torneoSeleccionado);
                    
                    // Agregar opción "Todos"
                    DataTable equiposConTodos = new DataTable();
                    equiposConTodos.Columns.Add("EquipoId", typeof(int));
                    equiposConTodos.Columns.Add("Nombre", typeof(string));
                    
                    DataRow filaTodos = equiposConTodos.NewRow();
                    filaTodos["EquipoId"] = 0;
                    filaTodos["Nombre"] = "Todos los equipos";
                    equiposConTodos.Rows.Add(filaTodos);
                    
                    if (equiposData != null)
                    {
                        foreach (DataRow row in equiposData.Rows)
                        {
                            DataRow nuevaFila = equiposConTodos.NewRow();
                            nuevaFila["EquipoId"] = row["EquipoId"];
                            nuevaFila["Nombre"] = row["Nombre"];
                            equiposConTodos.Rows.Add(nuevaFila);
                        }
                    }
                    
                    cmbEquipos.DisplayMember = "Nombre";
                    cmbEquipos.ValueMember = "EquipoId";
                    cmbEquipos.DataSource = equiposConTodos;
                    cmbEquipos.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar equipos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Configurar controles y eventos
        private void ConfigurarControles()
        {
            // Configurar NumericUpDown para top goleadores
            nudTopGoleadores.Minimum = 5;
            nudTopGoleadores.Maximum = 50;
            nudTopGoleadores.Value = 10;
            nudTopGoleadores.Enabled = true;

            // Suscribir eventos
            cmbTorneos.SelectedIndexChanged += CmbTorneos_SelectedIndexChanged!;
            cmbEquipos.SelectedIndexChanged += CmbEquipos_SelectedIndexChanged!;
            btnAplicarFiltro.Click += BtnAplicarFiltro_Click!;
            btnRefrescar.Click += BtnRefrescar_Click!;
            
            // NUEVO: Agregar evento para el botón de efectuar pago
            try
            {
                var btnEfectuarPago = this.Controls.Find("btnEfectuarPagoSancion", true).FirstOrDefault() as Button;
                if (btnEfectuarPago != null)
                {
                    btnEfectuarPago.Click += BtnEfectuarPagoSancion_Click!;
                    System.Diagnostics.Debug.WriteLine("✅ Evento de pago de sanción configurado");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ No se pudo configurar botón de pago: {ex.Message}");
            }
        }

        // Evento para cambio de torneo seleccionado
        private void CmbTorneos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTorneos.SelectedValue != null && int.TryParse(cmbTorneos.SelectedValue.ToString(), out int torneo))
            {
                torneoSeleccionado = torneo;
                CargarEquipos();
                ActualizarReportes();
            }
        }

        // Evento para cambio de equipo seleccionado
        private void CmbEquipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEquipos.SelectedValue != null && int.TryParse(cmbEquipos.SelectedValue.ToString(), out int equipo))
            {
                equipoSeleccionado = equipo;
                ActualizarReportes();
            }
        }

        // Evento para aplicar filtros y actualizar reportes
        private void BtnAplicarFiltro_Click(object sender, EventArgs e)
        {
            ActualizarReportes();
        }

        // EVENTO PRINCIPAL: Refrescar datos con diagnóstico desde estructura
        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            try
            {
                if (torneoSeleccionado <= 0)
                {
                    MessageBox.Show("Debe seleccionar un torneo válido.", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Cursor.Current = Cursors.WaitCursor;
                
                System.Diagnostics.Debug.WriteLine($"🔄 === REFRESCANDO TORNEO {torneoSeleccionado} ===");
                
                // 1. Verificar encuentros finalizados
                int encuentrosFinalizados = ControladorReportes.ObtenerTotalEncuentrosFinalizados(torneoSeleccionado);
                System.Diagnostics.Debug.WriteLine($"🏆 Encuentros finalizados: {encuentrosFinalizados}");
                
                if (encuentrosFinalizados == 0)
                {
                    MessageBox.Show("No hay encuentros finalizados en este torneo.\nFinalice al menos un encuentro para generar estadísticas.", 
                                  "Sin Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarReportes();
                    return;
                }
                
                // 2. Refrescar estadísticas completas
                System.Diagnostics.Debug.WriteLine("🔄 Refrescando estadísticas completas...");
                bool exitoso = ControladorEstadisticas.RefrescarEstadisticasCompletas(torneoSeleccionado);
                System.Diagnostics.Debug.WriteLine($"🔄 Refrescar exitoso: {(exitoso ? "✅" : "❌")}");
                
                // 2.5 NUEVO: Procesar sanciones históricas para eventos de tarjetas existentes
                System.Diagnostics.Debug.WriteLine("🟨 Procesando sanciones históricas...");
                bool sancionesHistoricas = ControladorEstadisticas.ProcesarSancionesHistoricas(torneoSeleccionado);
                System.Diagnostics.Debug.WriteLine($"🟨 Sanciones históricas procesadas: {(sancionesHistoricas ? "✅" : "❌")}");
                
                // 3. Verificar estadísticas creadas
                int estadisticasCreadas = ControladorEstadisticas.ContarEstadisticasTorneo(torneoSeleccionado);
                System.Diagnostics.Debug.WriteLine($"📊 Total estadísticas en BD: {estadisticasCreadas}");
                
                // 4. Mostrar diagnóstico
                MostrarDiagnosticoDesdeControlador();
                
                // 5. Actualizar vistas
                ActualizarReportes();
                
                // 6. Mostrar resultado
                if (estadisticasCreadas > 0)
                {
                    MessageBox.Show($"Estadísticas y sanciones actualizadas correctamente.\n{estadisticasCreadas} equipos con datos procesados.", 
                                  "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudieron generar estadísticas.\nVerifique que haya encuentros finalizados correctamente.", 
                                  "Sin Estadísticas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en refrescar: {ex.Message}");
                MessageBox.Show($"Error al refrescar: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // AGREGAR método para mostrar diagnóstico USANDO CONTROLADOR
        private void MostrarDiagnosticoDesdeControlador()
        {
            try
            {
                if (torneoSeleccionado <= 0) return;
                
                // Obtener diagnóstico DESDE EL CONTROLADOR
                var diagnostico = ControladorEstadisticas.ObtenerDiagnosticoEstadisticas(torneoSeleccionado);
                
                if (diagnostico != null && diagnostico.Rows.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"📊 === ESTADÍSTICAS ACTUALES TORNEO {torneoSeleccionado} ===");
                    foreach (DataRow row in diagnostico.Rows)
                    {
                        string equipo = row["Equipo"].ToString() ?? "";
                        int pj = Convert.ToInt32(row["PJ"]);
                        int pg = Convert.ToInt32(row["PG"]);
                        int pe = Convert.ToInt32(row["PE"]);
                        int pp = Convert.ToInt32(row["PP"]);
                        int gf = Convert.ToInt32(row["GF"]);
                        int gc = Convert.ToInt32(row["GC"]);
                        int pts = Convert.ToInt32(row["Pts"]);
                        
                        System.Diagnostics.Debug.WriteLine($"   {equipo}: PJ={pj}, PG={pg}, PE={pe}, PP={pp}, GF={gf}, GC={gc}, Pts={pts}");
                    }
                    System.Diagnostics.Debug.WriteLine("📊 === FIN ESTADÍSTICAS ===");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ No se encontraron estadísticas para mostrar");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error mostrando diagnóstico: {ex.Message}");
            }
        }

        // AGREGAR método para F12
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F12)
            {
                BtnRefrescar_Click(this, EventArgs.Empty);
                return true;
            }
            
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ACTUALIZAR el método ActualizarReportes para incluir logging
        private void ActualizarReportes()
        {
            if (torneoSeleccionado <= 0) return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                System.Diagnostics.Debug.WriteLine($"🔄 Actualizando reportes para torneo {torneoSeleccionado}");

                // Actualizar cada pestaña
                ActualizarTablaPosiciones();
                ActualizarTopGoleadores();
                ActualizarSanciones();
                ActualizarResumenSanciones();
                ActualizarEstadisticasGenerales();
                
                System.Diagnostics.Debug.WriteLine("✅ Todos los reportes actualizados");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error actualizando reportes: {ex.Message}");
                MessageBox.Show($"Error al actualizar reportes: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        // Metodo para actualizar tabla de posiciones
        private void ActualizarTablaPosiciones()
        {
            try
            {
                var tablaPosiciones = ControladorReportes.GenerarTablaPosiciones(torneoSeleccionado);
                
                int filas = tablaPosiciones?.Rows.Count ?? 0;
                System.Diagnostics.Debug.WriteLine($"📊 Tabla de posiciones obtenida: {filas} equipos");
                if (filas == 0)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ No hay datos en la tabla de posiciones");
                }

                ConfigurarDataGridViewTablaPosiciones(dgvTablaPosiciones, tablaPosiciones);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en tabla de posiciones: {ex.Message}");
            }
        }

        // Metodo para actualizar top goleadores
        private void ActualizarTopGoleadores()
        {
            try
            {
                int top = Convert.ToInt32(nudTopGoleadores.Value);
                var topGoleadores = ControladorReportes.GenerarTopGoleadores(torneoSeleccionado, top);
                
                int filas = topGoleadores?.Rows.Count ?? 0;
                System.Diagnostics.Debug.WriteLine($"⚽ Top goleadores obtenidos: {filas} jugadores");
                
                ConfigurarDataGridViewTopGoleadores(dgvTopGoleadores, topGoleadores);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en top goleadores: {ex.Message}");
            }
        }

        // Metodo para actualizar sanciones
        private void ActualizarSanciones()
        {
            try
            {
                DataTable? sanciones;
                if (equipoSeleccionado > 0)
                {
                    sanciones = ControladorReportes.GenerarSancionesPorEquipo(torneoSeleccionado, equipoSeleccionado);
                }
                else
                {
                    sanciones = ControladorReportes.GenerarReporteSanciones(torneoSeleccionado);
                }
                
                int filas = sanciones?.Rows.Count ?? 0;
                System.Diagnostics.Debug.WriteLine($"🟨 Sanciones obtenidas: {filas} registros");
                
                ConfigurarDataGridViewSanciones(dgvSanciones, sanciones);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en sanciones: {ex.Message}");
            }
        }

        // Metodo para actualizar resumen de sanciones por equipo
        private void ActualizarResumenSanciones()
        {
            try
            {
                var resumenSanciones = ControladorReportes.GenerarResumenSancionesPorEquipo(torneoSeleccionado);
                
                int filas = resumenSanciones?.Rows.Count ?? 0;
                System.Diagnostics.Debug.WriteLine($"📋 Resumen sanciones obtenido: {filas} equipos");
                
                ConfigurarDataGridViewResumen(dgvResumen, resumenSanciones);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en resumen sanciones: {ex.Message}");
            }
        }

        // Metodo para actualizar estadisticas generales
        private void ActualizarEstadisticasGenerales()
        {
            try
            {
                // Obtener estadísticas reales directamente de la base de datos
                var tablaPosiciones = ControladorReportes.GenerarTablaPosiciones(torneoSeleccionado);
                
                int totalEquipos = tablaPosiciones?.Rows.Count ?? 0;
                int totalEncuentros = ControladorReportes.ObtenerTotalEncuentrosFinalizados(torneoSeleccionado);
                int totalGoles = ControladorReportes.ObtenerTotalGolesTorneo(torneoSeleccionado);
                decimal totalSanciones = ControladorReportes.ObtenerTotalSancionesGenerales(torneoSeleccionado);

                // Actualizar labels
                lblTotalEquipos.Text = $"Equipos: {totalEquipos}";
                lblTotalEncuentros.Text = $"Partidos: {totalEncuentros}";
                lblTotalGoles.Text = $"Goles: {totalGoles}";
                lblCantidadMonetariaTotalSanciones.Text = $"Sanciones: ₡{totalSanciones:N0}";
                
                System.Diagnostics.Debug.WriteLine($"📈 Estadísticas generales: {totalEquipos} equipos, {totalEncuentros} partidos, {totalGoles} goles, ₡{totalSanciones:N0} sanciones");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error en estadísticas generales: {ex.Message}");
                
                // Valores por defecto en caso de error
                lblTotalEquipos.Text = "Equipos: 0";
                lblTotalEncuentros.Text = "Partidos: 0";
                lblTotalGoles.Text = "Goles: 0";
                lblCantidadMonetariaTotalSanciones.Text = "Sanciones: ₡0";
            }
        }

        // Configuraciones específicas para cada DataGridView
        private void ConfigurarDataGridViewTablaPosiciones(DataGridView dgv, DataTable? dataTable)
        {
            try
            {
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = null;

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    // Configurar columnas manualmente
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Posicion",
                        DataPropertyName = "Posicion",
                        HeaderText = "Pos",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Equipo",
                        DataPropertyName = "Equipo",
                        HeaderText = "Equipo",
                        FillWeight = 25
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "PJ",
                        DataPropertyName = "PJ",
                        HeaderText = "PJ",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "PG",
                        DataPropertyName = "PG",
                        HeaderText = "PG",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "PE",
                        DataPropertyName = "PE",
                        HeaderText = "PE",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "PP",
                        DataPropertyName = "PP",
                        HeaderText = "PP",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "GF",
                        DataPropertyName = "GF",
                        HeaderText = "GF",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "GC",
                        DataPropertyName = "GC",
                        HeaderText = "GC",
                        FillWeight = 8,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "DG",
                        DataPropertyName = "DG",
                        HeaderText = "DG",
                        FillWeight = 9,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Pts",
                        DataPropertyName = "Pts",
                        HeaderText = "Pts",
                        FillWeight = 10,
                        DefaultCellStyle = new DataGridViewCellStyle { 
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            Font = new Font("Inter", 9F, FontStyle.Bold)
                        }
                    });

                    dgv.DataSource = dataTable;
                }
                else
                {
                    // Mostrar mensaje cuando no hay datos
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Mensaje",
                        HeaderText = "Estado",
                        Width = dgv.Width - 50,
                        ReadOnly = true,
                        DefaultCellStyle = new DataGridViewCellStyle 
                        { 
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            ForeColor = Color.Yellow
                        }
                    });
                    dgv.Rows.Add("No hay datos de estadísticas disponibles. Finalice al menos un encuentro.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error configurando tabla posiciones: {ex.Message}");
            }
        }

        private void ConfigurarDataGridViewTopGoleadores(DataGridView dgv, DataTable? dataTable)
        {
            try
            {
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = null;

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Posicion",
                        DataPropertyName = "Posicion",
                        HeaderText = "Pos",
                        FillWeight = 10,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Cedula",
                        DataPropertyName = "Cedula",
                        HeaderText = "Cédula",
                        FillWeight = 20
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Jugador",
                        DataPropertyName = "Jugador",
                        HeaderText = "Jugador",
                        FillWeight = 30
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Equipo",
                        DataPropertyName = "Equipo",
                        HeaderText = "Equipo",
                        FillWeight = 25
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Goles",
                        DataPropertyName = "Goles",
                        HeaderText = "Goles",
                        FillWeight = 15,
                        DefaultCellStyle = new DataGridViewCellStyle { 
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            Font = new Font("Inter", 9F, FontStyle.Bold)
                        }
                    });

                    dgv.DataSource = dataTable;
                }
                else
                {
                    // Mostrar mensaje cuando no hay datos
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Mensaje",
                        HeaderText = "Estado",
                        Width = dgv.Width - 50,
                        ReadOnly = true,
                        DefaultCellStyle = new DataGridViewCellStyle 
                        { 
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            ForeColor = Color.Yellow
                        }
                    });
                    dgv.Rows.Add("No hay goleadores registrados aún.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error configurando top goleadores: {ex.Message}");
            }
        }

        // ACTUALIZAR el método ConfigurarDataGridViewSanciones para mostrar colores según estado

private void ConfigurarDataGridViewSanciones(DataGridView dgv, DataTable? dataTable)
{
    try
    {
        dgv.Columns.Clear();
        dgv.AutoGenerateColumns = false;
        dgv.DataSource = null;

        if (dataTable != null && dataTable.Rows.Count > 0)
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cedula",
                DataPropertyName = "Cedula",
                HeaderText = "Cédula",
                FillWeight = 18
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Jugador",
                DataPropertyName = "Jugador",
                HeaderText = "Jugador",
                FillWeight = 25
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Equipo",
                DataPropertyName = "Equipo",
                HeaderText = "Equipo",
                FillWeight = 20
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Sancion",
                DataPropertyName = "Sancion",
                HeaderText = "Sanción",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Monto",
                DataPropertyName = "Monto",
                HeaderText = "Monto",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle { 
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "₡#,##0"
                }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EstadoPago",
                DataPropertyName = "EstadoPago",
                HeaderText = "Estado",
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgv.DataSource = dataTable;
            
            // NUEVO: Aplicar colores según el estado de pago
            foreach (DataGridViewRow row in dgv.Rows)
            {
                string estado = row.Cells["EstadoPago"].Value?.ToString()?.ToLower() ?? "";
                
                switch (estado)
                {
                    case "pagada":
                        row.DefaultCellStyle.BackColor = Color.FromArgb(34, 197, 94); // Verde
                        row.DefaultCellStyle.ForeColor = Color.White;
                        break;
                    case "condonada":
                        row.DefaultCellStyle.BackColor = Color.FromArgb(59, 130, 246); // Azul
                        row.DefaultCellStyle.ForeColor = Color.White;
                        break;
                    case "pendiente":
                        row.DefaultCellStyle.BackColor = Color.FromArgb(239, 68, 68); // Rojo
                        row.DefaultCellStyle.ForeColor = Color.White;
                        break;
                }
            }
        }
        else
        {
            // Mostrar mensaje cuando no hay datos
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Mensaje",
                HeaderText = "Estado",
                Width = dgv.Width - 50,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle 
                { 
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    ForeColor = Color.Yellow
                }
            });
            dgv.Rows.Add("No hay sanciones registradas.");
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"❌ Error configurando sanciones: {ex.Message}");
    }
}

        private void ConfigurarDataGridViewResumen(DataGridView dgv, DataTable? dataTable)
        {
            try
            {
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = null;

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Equipo",
                        DataPropertyName = "Equipo",
                        HeaderText = "Equipo",
                        FillWeight = 25
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "CantidadSanciones",
                        DataPropertyName = "CantidadSanciones",
                        HeaderText = "Cantidad",
                        FillWeight = 15,
                        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Pendiente",
                        DataPropertyName = "Pendiente",
                        HeaderText = "Pendiente",
                        FillWeight = 20,
                        DefaultCellStyle = new DataGridViewCellStyle { 
                            Alignment = DataGridViewContentAlignment.MiddleRight,
                            Format = "₡#,##0"
                        }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Pagado",
                        DataPropertyName = "Pagado",
                        HeaderText = "Pagado",
                        FillWeight = 20,
                        DefaultCellStyle = new DataGridViewCellStyle { 
                            Alignment = DataGridViewContentAlignment.MiddleRight,
                            Format = "₡#,##0"
                        }
                    });

                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Condonado",
                        DataPropertyName = "Condonado",
                        HeaderText = "Condonado",
                        FillWeight = 20,
                        DefaultCellStyle = new DataGridViewCellStyle { 
                            Alignment = DataGridViewContentAlignment.MiddleRight,
                            Format = "₡#,##0"
                        }
                    });

                    dgv.DataSource = dataTable;
                }
                else
                {
                    // Mostrar mensaje cuando no hay datos
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Mensaje",
                        HeaderText = "Estado",
                        Width = dgv.Width - 50,
                        ReadOnly = true,
                        DefaultCellStyle = new DataGridViewCellStyle 
                        { 
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            ForeColor = Color.Yellow
                        }
                    });
                    dgv.Rows.Add("No hay resumen de sanciones disponible.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error configurando resumen: {ex.Message}");
            }
        }

        // Evento Load del UserControl para aplicar estilos visuales
        private void GestionReportesEstadisticasVista_Load(object sender, EventArgs e)
        {
            // Aplicar estilos visuales
            BordesUtilidad.HacerEsquinasRedondeadas(pnlInformacionVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);

            // Configurar estilos consistentes para todos los DataGridView
            ConfigurarEstilosDataGridView(dgvTablaPosiciones);
            ConfigurarEstilosDataGridView(dgvTopGoleadores);
            ConfigurarEstilosDataGridView(dgvSanciones);
            ConfigurarEstilosDataGridView(dgvResumen);
        }

        // Método para configurar estilos visuales consistentes en DataGridView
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

            // Configuración adicional para mejor apariencia
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }

        // EVENTO: Efectuar pago de sanción
        private void BtnEfectuarPagoSancion_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que hay una fila seleccionada
                if (dgvSanciones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar una sanción para efectuar el pago.", "Seleccionar Sanción",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var filaSeleccionada = dgvSanciones.SelectedRows[0];
                
                // Obtener datos de la fila seleccionada
                string cedula = filaSeleccionada.Cells["Cedula"].Value?.ToString() ?? "";
                string jugador = filaSeleccionada.Cells["Jugador"].Value?.ToString() ?? "";
                string equipo = filaSeleccionada.Cells["Equipo"].Value?.ToString() ?? "";
                string tipoSancion = filaSeleccionada.Cells["Sancion"].Value?.ToString() ?? "";
                string estadoActual = filaSeleccionada.Cells["EstadoPago"].Value?.ToString() ?? "";
                
                // Obtener monto
                decimal monto = 0;
                var montoCell = filaSeleccionada.Cells["Monto"].Value;
                if (montoCell != null && decimal.TryParse(montoCell.ToString(), out decimal montoTemp))
                {
                    monto = montoTemp;
                }

                // Verificar que no esté ya pagada
                if (estadoActual.ToLower() == "pagada")
                {
                    MessageBox.Show("Esta sanción ya está marcada como pagada.", "Sanción Pagada",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Confirmar el pago
                var confirmacion = MessageBox.Show(
                    $"¿Confirma que desea marcar como PAGADA la siguiente sanción?\n\n" +
                    $"Jugador: {jugador}\n" +
                    $"Equipo: {equipo}\n" +
                    $"Sanción: {tipoSancion}\n" +
                    $"Monto: ₡{monto:N0}\n" +
                    $"Estado actual: {estadoActual}",
                    "Confirmar Pago de Sanción",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes)
                    return;

                // Obtener SancionId
                int sancionId = ControladorSanciones.ObtenerSancionIdPorDatos(cedula, jugador, equipo, tipoSancion, monto);
                
                if (sancionId <= 0)
                {
                    MessageBox.Show("No se pudo identificar la sanción en la base de datos.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Efectuar el pago
                if (ControladorSanciones.EfectuarPagoSancion(sancionId))
                {
                    MessageBox.Show("Pago efectuado correctamente.", "Pago Exitoso",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Refrescar las vistas de sanciones
                    ActualizarSanciones();
                    ActualizarResumenSanciones();
                    ActualizarEstadisticasGenerales();
                    
                    System.Diagnostics.Debug.WriteLine($"✅ Pago efectuado para sanción {sancionId} - Jugador: {jugador}");
                }
                else
                {
                    MessageBox.Show("Error al efectuar el pago de la sanción.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar pago de sanción: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"❌ Error en pago de sanción: {ex.Message}");
            }
        }

        // MÉTODO ADICIONAL: Condonar sanción (opcional)
        private void BtnCondonarSancion_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSanciones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar una sanción para condonar.", "Seleccionar Sanción",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var filaSeleccionada = dgvSanciones.SelectedRows[0];
                
                string cedula = filaSeleccionada.Cells["Cedula"].Value?.ToString() ?? "";
                string jugador = filaSeleccionada.Cells["Jugador"].Value?.ToString() ?? "";
                string equipo = filaSeleccionada.Cells["Equipo"].Value?.ToString() ?? "";
                string tipoSancion = filaSeleccionada.Cells["Sancion"].Value?.ToString() ?? "";
                string estadoActual = filaSeleccionada.Cells["EstadoPago"].Value?.ToString() ?? "";
                
                decimal monto = 0;
                var montoCell = filaSeleccionada.Cells["Monto"].Value;
                if (montoCell != null && decimal.TryParse(montoCell.ToString(), out decimal montoTemp))
                {
                    monto = montoTemp;
                }

                if (estadoActual.ToLower() == "condonada")
                {
                    MessageBox.Show("Esta sanción ya está condonada.", "Sanción Condonada",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var confirmacion = MessageBox.Show(
                    $"¿Confirma que desea CONDONAR la siguiente sanción?\n\n" +
                    $"Jugador: {jugador}\n" +
                    $"Equipo: {equipo}\n" +
                    $"Sanción: {tipoSancion}\n" +
                    $"Monto: ₡{monto:N0}\n" +
                    $"Estado actual: {estadoActual}",
                    "Confirmar Condonación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion != DialogResult.Yes)
                    return;

                int sancionId = ControladorSanciones.ObtenerSancionIdPorDatos(cedula, jugador, equipo, tipoSancion, monto);
                
                if (sancionId <= 0)
                {
                    MessageBox.Show("No se pudo identificar la sanción en la base de datos.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (ControladorSanciones.CondonarSancion(sancionId))
                {
                    MessageBox.Show("Sanción condonada correctamente.", "Condonación Exitosa",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    ActualizarSanciones();
                    ActualizarResumenSanciones();
                    ActualizarEstadisticasGenerales();
                    
                    System.Diagnostics.Debug.WriteLine($"✅ Sanción {sancionId} condonada - Jugador: {jugador}");
                }
                else
                {
                    MessageBox.Show("Error al condonar la sanción.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al condonar sanción: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
