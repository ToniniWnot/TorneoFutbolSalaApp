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
    public partial class EditarTorneoVista : Form
    {
        private Torneo torneo;
        private bool esNuevo;

        public EditarTorneoVista()
        {
            InitializeComponent();
            this.torneo = new Torneo(); 
            this.esNuevo = true; 
            this.lblFormulario.Text = "Nuevo Torneo";
            CargarComboboxes();
            CargarDatos();
            txtNombre.Focus();
        }

        public EditarTorneoVista(Torneo torneo)
        {
            InitializeComponent();
            this.torneo = torneo ?? new Torneo(); 
            this.esNuevo = torneo == null; 
            this.lblFormulario.Text = esNuevo ? "Nuevo Torneo" : "Editar Torneo";
            CargarComboboxes();
            CargarDatos();
            txtNombre.Focus();
        }

        private void CargarComboboxes()
        {
            try
            {
                // Cargar categorías etarias
                var categoriasEtarias = ControladorTorneo.ListarCategoriasEtarias();
                if (categoriasEtarias != null)
                {
                    cmbCategoriaEtaria.DataSource = categoriasEtarias;
                    cmbCategoriaEtaria.DisplayMember = "Nombre";
                    cmbCategoriaEtaria.ValueMember = "CategoriaEtariaId";
                }

                // Cargar categorías de género
                var categoriasGenero = ControladorTorneo.ListarCategoriasGenero();
                if (categoriasGenero != null)
                {
                    cmbCategoriaGenero.DataSource = categoriasGenero;
                    cmbCategoriaGenero.DisplayMember = "Nombre";
                    cmbCategoriaGenero.ValueMember = "CategoriaGeneroId";
                }

                // Cargar estados desde la base de datos
                var estadosTorneo = ControladorTorneo.ListarEstadosTorneo();
                if (estadosTorneo != null)
                {
                    cmbEstado.DataSource = estadosTorneo;
                    cmbEstado.DisplayMember = "NombreEstado";
                    cmbEstado.ValueMember = "EstadoId";
                }
                else
                {
                    // Fallback si no se pueden cargar estados
                    cmbEstado.Items.AddRange(new[] { "Planificación", "En Curso", "Finalizado" });
                }

                // No permitir cambiar estado si no es nuevo torneo
                cmbEstado.Enabled = esNuevo;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos de formulario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            if (!esNuevo && torneo != null)
            {
                txtNombre.Text = torneo.Nombre ?? "";
                numAno.Value = torneo.AnoRealizacion;

                // Verificar si hay datos válidos antes de seleccionar
                if (torneo.CategoriaEtariaId > 0)
                    cmbCategoriaEtaria.SelectedValue = torneo.CategoriaEtariaId;

                if (torneo.CategoriaGeneroId > 0)
                    cmbCategoriaGenero.SelectedValue = torneo.CategoriaGeneroId;

                // Usar EstadoId en lugar de Estado string
                if (torneo.EstadoId > 0)
                    cmbEstado.SelectedValue = torneo.EstadoId;

                chkFechaInicio.Checked = torneo.FechaInicio.HasValue;
                if (torneo.FechaInicio.HasValue)
                    dtpFechaInicio.Value = torneo.FechaInicio.Value;

                chkFechaFin.Checked = torneo.FechaFin.HasValue;
                if (torneo.FechaFin.HasValue)
                    dtpFechaFin.Value = torneo.FechaFin.Value;
            }
            else
            {
                // Valores por defecto para nuevo torneo
                numAno.Value = DateTime.Now.Year;
                if (cmbEstado.Items.Count > 0)
                    cmbEstado.SelectedIndex = 0; // Primer estado disponible

                dtpFechaInicio.Value = DateTime.Now;
                dtpFechaFin.Value = DateTime.Now.AddMonths(3);

                // Establecer valores por defecto para nuevo torneo
                torneo.Activo = true;
                torneo.FechaCreacion = DateTime.Now;
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del torneo es requerido", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (cmbCategoriaEtaria.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una categoría etaria", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoriaEtaria.Focus();
                return false;
            }

            if (cmbCategoriaGenero.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una categoría de género", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoriaGenero.Focus();
                return false;
            }

            // Validar que se haya seleccionado un estado
            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un estado para el torneo", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return false;
            }

            if (chkFechaInicio.Checked && chkFechaFin.Checked && dtpFechaFin.Value < dtpFechaInicio.Value)
            {
                MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaFin.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                // Mapear controles al objeto Torneo
                torneo.Nombre = txtNombre.Text.Trim();
                torneo.AnoRealizacion = (int)numAno.Value;
                torneo.CategoriaEtariaId = (int)cmbCategoriaEtaria.SelectedValue;
                torneo.CategoriaGeneroId = (int)cmbCategoriaGenero.SelectedValue;

                // Usar EstadoId en lugar de Estado string
                torneo.EstadoId = (int)cmbEstado.SelectedValue;

                torneo.FechaInicio = chkFechaInicio.Checked ? dtpFechaInicio.Value : (DateTime?)null;
                torneo.FechaFin = chkFechaFin.Checked ? dtpFechaFin.Value : (DateTime?)null;

                // Solo establecer usuario creador si es nuevo
                if (esNuevo)
                {
                    // Manejo más seguro del usuario actual
                    var usuarioActual = ControladorUsuario.ObtenerUsuarioActual();
                    if (usuarioActual != null)
                    {
                        torneo.UsuarioCreadorId = usuarioActual.UsuarioId;
                    }
                    else
                    {
                        MessageBox.Show("No se pudo obtener el usuario actual", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Asignar ID para nuevo torneo
                    torneo.TorneoId = ControladorTorneo.ObtenerSiguienteId();
                }

                bool resultado = ControladorTorneo.GuardarTorneo(torneo);

                if (resultado)
                {
                    MessageBox.Show(esNuevo ? "Torneo creado correctamente" : "Torneo actualizado correctamente",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el torneo. Verifique los datos e intente nuevamente.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar torneo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkFechaInicio_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaInicio.Enabled = chkFechaInicio.Checked;
            // Si se deshabilita, limpiar el valor
            if (!chkFechaInicio.Checked)
            {
                dtpFechaInicio.Value = DateTime.Now;
            }
        }

        private void chkFechaFin_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaFin.Enabled = chkFechaFin.Checked;
            // Si se deshabilita, limpiar el valor
            if (!chkFechaFin.Checked)
            {
                dtpFechaFin.Value = DateTime.Now.AddMonths(3);
            }
        }

        private void EditarTorneoVista_Load(object sender, EventArgs e)
        {
            BordesUtilidad.HacerEsquinasRedondeadas(pnlTituloVista, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlDatos, 20);
            BordesUtilidad.HacerEsquinasRedondeadas(pnlBotones, 20);
        }
    }
}