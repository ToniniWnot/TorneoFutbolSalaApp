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
    public partial class MenuPrincipalVista : Form
    {
        private bool mouseDown;
        private Point ultimaUbicacion;
        private InicioSesionVista formularioLogin; // Referencia al formulario de login

        // Constructor que recibe referencia al formulario de login
        public MenuPrincipalVista(InicioSesionVista loginForm)
        {
            InitializeComponent();
            formularioLogin = loginForm;
            CargarInformacionUsuario();
            ConfigurarInterfazSegunRol();
        }

        // Método para cargar la información del usuario logueado
        private void CargarInformacionUsuario()
        {
            try
            {
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null)
                {
                    lblUsuarioLogeado.Text = usuarioActual.NombreCompleto;
                    lblRolUsuarioLogeado.Text = ObtenerTextoRol(usuarioActual.RolUsuario);
                }
                else
                {
                    lblUsuarioLogeado.Text = "Usuario no identificado";
                    lblRolUsuarioLogeado.Text = "Sin rol";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar información del usuario: " + ex.Message);
                lblUsuarioLogeado.Text = "Error al cargar usuario";
                lblRolUsuarioLogeado.Text = "Error";
            }
        }

        // Método para configurar la interfaz según el rol del usuario
        private void ConfigurarInterfazSegunRol()
        {
            try
            {
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null)
                {
                    // Verificar si el usuario es administrador
                    bool esAdministrador = usuarioActual.RolUsuario == RolUsuario.Administrador;

                    // Mostrar/ocultar el botón de usuarios según el rol
                    pnlBoton4.Visible = esAdministrador;
                    btnUsuarios.Visible = esAdministrador;

                    // NUEVO: Mostrar/ocultar botón de carga inicial
                    bool mostrarCargaInicial = esAdministrador && !ControladorCargaInicial.YaSeRealizoCargaInicial();
                    pnlBoton7.Visible = mostrarCargaInicial;
                    btnCargaInicial.Visible = mostrarCargaInicial;

                    // Si no es administrador, asegurar que la vista de gestión de usuarios esté oculta
                    if (!esAdministrador)
                    {
                        gestionUsuariosVista.Visible = false;
                    }
                }
                else
                {
                    // Si no hay usuario, ocultar botones de administrador
                    pnlBoton4.Visible = false;
                    btnUsuarios.Visible = false;
                    pnlBoton7.Visible = false;
                    btnCargaInicial.Visible = false;
                    gestionUsuariosVista.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar interfaz: " + ex.Message);
                pnlBoton4.Visible = false;
                btnUsuarios.Visible = false;
                pnlBoton7.Visible = false;
                btnCargaInicial.Visible = false;
                gestionUsuariosVista.Visible = false;
            }
        }

        // Método para obtener el texto del rol en español
        private string ObtenerTextoRol(RolUsuario rol)
        {
            return rol switch
            {
                RolUsuario.Administrador => "Administrador",
                RolUsuario.SubAdministrador => "Sub Administrador",
                RolUsuario.Arbitro => "Árbitro",
                _ => "Sin rol"
            };
        }

        // Evento para el botón de usuarios - mostrar/ocultar gestión de usuarios
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario tenga permisos de administrador
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null && usuarioActual.RolUsuario == RolUsuario.Administrador)
                {
                    // Alternar la visibilidad de la gestión de usuarios
                    gestionUsuariosVista.Visible = !gestionUsuariosVista.Visible;

                    // Si se está mostrando, asegurar que esté en el frente
                    if (gestionUsuariosVista.Visible)
                    {
                        gestionUsuariosVista.BringToFront();
                        gestionUsuariosVista.Dock = DockStyle.Fill;
                    }
                }
                else
                {
                    MessageBox.Show("No tiene permisos para acceder a la gestión de usuarios.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar gestión de usuarios: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Evento para cerrar sesión y volver al login
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                // Confirmar si el usuario desea cerrar sesión
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro que desea cerrar sesión?",
                    "Confirmar cierre de sesión",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    // Cerrar sesión en el controlador
                    ControladorUsuario.CerrarSesion();

                    // Si tenemos referencia al formulario de login, lo mostramos
                    if (formularioLogin != null && !formularioLogin.IsDisposed)
                    {
                        // Limpiar los campos del formulario de login
                        LimpiarCamposLogin();

                        // Mostrar el formulario de login
                        formularioLogin.Show();
                        formularioLogin.BringToFront();
                    }
                    else
                    {
                        // Si no tenemos referencia o está disposed, crear uno nuevo
                        InicioSesionVista loginForm = new InicioSesionVista();
                        loginForm.Show();
                    }

                    // Cerrar el formulario actual
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar sesión: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para limpiar los campos del formulario de login
        private void LimpiarCamposLogin()
        {
            if (formularioLogin != null && !formularioLogin.IsDisposed)
            {
                // Usar Invoke para acceder a los controles del formulario desde otro hilo si es necesario
                formularioLogin.Invoke(new Action(() =>
                {
                    // Limpiar campos de texto (asumiendo que se llaman txtUsuario y txtContrasena)
                    var txtUsuario = formularioLogin.Controls.Find("txtUsuario", true).FirstOrDefault() as TextBox;
                    var txtContrasena = formularioLogin.Controls.Find("txtContrasena", true).FirstOrDefault() as TextBox;

                    if (txtUsuario != null) txtUsuario.Clear();
                    if (txtContrasena != null) txtContrasena.Clear();

                    // Enfocar el campo de usuario
                    txtUsuario?.Focus();
                }));
            }
        }

        // Metodo de boton para mostrar/ocultar la gestion de torneos
        private void btnTorneos_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario tenga permisos de árbitro
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null && (usuarioActual.RolUsuario == RolUsuario.Administrador))
                {
                    // Alternar la visibilidad de la gestión de torneos
                    if (gestionTorneosVista != null)
                    {
                        gestionTorneosVista.Visible = !gestionTorneosVista.Visible;

                        // Si se está mostrando, asegurar que esté en el frente
                        if (gestionTorneosVista.Visible)
                        {
                            gestionTorneosVista.BringToFront();
                            gestionTorneosVista.Dock = DockStyle.Fill;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No tiene permisos para acceder a la gestión de torneos.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar gestión de torneos: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Metodo de boton para mostrar/ocultar la gestion de equipos
        private void btnEquipos_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario tenga permisos de árbitro
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null && (usuarioActual.RolUsuario == RolUsuario.Administrador ||
                    usuarioActual.RolUsuario == RolUsuario.SubAdministrador))
                {
                    // Alternar la visibilidad de la gestión de torneos
                    if (gestionEquiposVista != null)
                    {
                        gestionEquiposVista.Visible = !gestionEquiposVista.Visible;

                        // Si se está mostrando, asegurar que esté en el frente
                        if (gestionEquiposVista.Visible)
                        {
                            gestionEquiposVista.BringToFront();
                            gestionEquiposVista.Dock = DockStyle.Fill;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No tiene permisos para acceder a la gestión de equipos.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar gestión de equipos: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Metodo de boton para mostrar/ocultar la gestion de jugadores
        private void btnJugadores_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario tenga permisos de árbitro
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null && (usuarioActual.RolUsuario == RolUsuario.Administrador ||
                    usuarioActual.RolUsuario == RolUsuario.SubAdministrador))
                {
                    // Alternar la visibilidad de la gestión de torneos
                    if (gestionJugadoresVista != null)
                    {
                        gestionJugadoresVista.Visible = !gestionJugadoresVista.Visible;

                        // Si se está mostrando, asegurar que esté en el frente
                        if (gestionJugadoresVista.Visible)
                        {
                            gestionJugadoresVista.BringToFront();
                            gestionJugadoresVista.Dock = DockStyle.Fill;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No tiene permisos para acceder a la gestión de jugadores.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar gestión de jugadores: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // Metodo de boton para mostrar/ocultar la gestion de encuentros
        private void btnEncuentros_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario tenga permisos de árbitro
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null && (usuarioActual.RolUsuario == RolUsuario.Administrador ||
                    usuarioActual.RolUsuario == RolUsuario.Arbitro))
                {
                    // Alternar la visibilidad de la gestión de torneos
                    if (gestionEncuentrosVista != null)
                    {
                        gestionEncuentrosVista.Visible = !gestionEncuentrosVista.Visible;

                        // Si se está mostrando, asegurar que esté en el frente
                        if (gestionEncuentrosVista.Visible)
                        {
                            gestionEncuentrosVista.BringToFront();
                            gestionEncuentrosVista.Dock = DockStyle.Fill;
                        }
                    }
                }

                else
                {
                    MessageBox.Show("No tiene permisos para acceder a la gestión de encuentros.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar gestión de encuentros: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }

        }

        // Metodo de boton para mostrar/ocultar la gestion de reportes y estadisticas
        private void btnEstadisticasYReportes_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario tenga permisos de árbitro
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual != null && (usuarioActual.RolUsuario == RolUsuario.Administrador ||
                    usuarioActual.RolUsuario == RolUsuario.SubAdministrador))
                {
                    // Alternar la visibilidad de la gestión de torneos
                    if (gestionReportesEstadisticasVista != null)
                    {
                        gestionReportesEstadisticasVista.Visible = !gestionReportesEstadisticasVista.Visible;

                        // Si se está mostrando, asegurar que esté en el frente
                        if (gestionReportesEstadisticasVista.Visible)
                        {
                            gestionReportesEstadisticasVista.BringToFront();
                            gestionReportesEstadisticasVista.Dock = DockStyle.Fill;
                        }
                    }
                }

                else
                {
                    MessageBox.Show("No tiene permisos para acceder a la gestión de reportes y estadísticas.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar gestión de reportes y estadísticas: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnCargaInicial_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que el usuario sea administrador
                Usuario usuarioActual = ControladorUsuario.ObtenerUsuarioActual();

                if (usuarioActual == null || usuarioActual.RolUsuario != RolUsuario.Administrador)
                {
                    MessageBox.Show("Solo los administradores pueden ejecutar la carga inicial.",
                                  "Acceso denegado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si ya se realizó la carga inicial
                if (ControladorCargaInicial.YaSeRealizoCargaInicial())
                {
                    // Ocultar el botón permanentemente
                    pnlBoton7.Visible = false;
                    btnCargaInicial.Visible = false;

                    MessageBox.Show("La carga inicial ya fue realizada previamente.\n" +
                                  "El botón se ocultará automáticamente.",
                                  "Información",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    return;
                }

                // Ejecutar carga inicial
                bool resultado = ControladorCargaInicial.EjecutarCargaInicialCompleta();

                if (resultado)
                {
                    // Ocultar el botón después de una ejecución exitosa
                    pnlBoton7.Visible = false;
                    btnCargaInicial.Visible = false;

                    MessageBox.Show("¡Carga inicial completada!\n" +
                                  "El botón se ha ocultado automáticamente.\n\n" +
                                  "Las vistas se refrescarán automáticamente...",
                                  "Éxito",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);

                    // *** NUEVO: REFRESCAR TODAS LAS VISTAS AUTOMÁTICAMENTE ***
                    RefrescarTodasLasVistas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en carga inicial: " + ex.Message,
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        // VERSIÓN MEJORADA del método RefrescarTodasLasVistas con diagnósticos
        public void RefrescarTodasLasVistas()
        {
            try
            {
                int vistasRefrescadas = 0;
                var errores = new List<string>();

                // Refrescar vista de usuarios si existe
                if (gestionUsuariosVista != null)
                {
                    try
                    {
                        var metodoRefrescar = gestionUsuariosVista.GetType().GetMethod("RefrescarVista");
                        if (metodoRefrescar != null)
                        {
                            metodoRefrescar.Invoke(gestionUsuariosVista, null);
                            vistasRefrescadas++;
                            System.Diagnostics.Debug.WriteLine("✅ Vista de usuarios refrescada");
                        }
                    }
                    catch (Exception ex) 
                    { 
                        errores.Add("Usuarios: " + ex.Message);
                        System.Diagnostics.Debug.WriteLine("❌ Error en vista de usuarios: " + ex.Message);
                    }
                }

                // Refrescar vista de torneos si existe - CORREGIDO
                if (gestionTorneosVista != null)
                {
                    try
                    {
                        var metodoRefrescar = gestionTorneosVista.GetType().GetMethod("RefrescarLista");
                        if (metodoRefrescar != null)
                        {
                            metodoRefrescar.Invoke(gestionTorneosVista, null);
                            vistasRefrescadas++;
                            System.Diagnostics.Debug.WriteLine("✅ Vista de torneos refrescada");
                        }
                    }
                    catch (Exception ex) 
                    { 
                        errores.Add("Torneos: " + ex.Message);
                        System.Diagnostics.Debug.WriteLine("❌ Error en vista de torneos: " + ex.Message);
                    }
                }

                // Refrescar vista de equipos si existe
                if (gestionEquiposVista != null)
                {
                    try
                    {
                        var metodoRefrescar = gestionEquiposVista.GetType().GetMethod("RefrescarVista");
                        if (metodoRefrescar != null)
                        {
                            metodoRefrescar.Invoke(gestionEquiposVista, null);
                            vistasRefrescadas++;
                            System.Diagnostics.Debug.WriteLine("✅ Vista de equipos refrescada");
                        }
                    }
                    catch (Exception ex) 
                    { 
                        errores.Add("Equipos: " + ex.Message);
                        System.Diagnostics.Debug.WriteLine("❌ Error en vista de equipos: " + ex.Message);
                    }
                }

                // Refrescar vista de jugadores si existe - MEJORADO CON DIAGNÓSTICOS
                if (gestionJugadoresVista != null)
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine("🔍 Iniciando refresco de vista de jugadores...");
                        
                        // Primero verificar cuántas posiciones hay en la BD
                        var posicionesData = ControladorJugadores.ListarPosiciones();
                        int cantidadPosiciones = posicionesData?.Rows.Count ?? 0;
                        System.Diagnostics.Debug.WriteLine($"📊 Posiciones disponibles en BD: {cantidadPosiciones}");

                        // Luego refrescar la vista completa
                        var metodoRefrescar = gestionJugadoresVista.GetType().GetMethod("RefrescarVista");
                        if (metodoRefrescar != null)
                        {
                            metodoRefrescar.Invoke(gestionJugadoresVista, null);
                            vistasRefrescadas++;
                            System.Diagnostics.Debug.WriteLine("✅ Vista de jugadores refrescada");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("❌ No se encontró método RefrescarVista en vista de jugadores");
                        }
                    }
                    catch (Exception ex) 
                    { 
                        errores.Add("Jugadores: " + ex.Message);
                        System.Diagnostics.Debug.WriteLine("❌ Error en vista de jugadores: " + ex.Message);
                    }
                }

                // Refrescar vista de encuentros si existe
                if (gestionEncuentrosVista != null)
                {
                    try
                    {
                        var metodoRefrescar = gestionEncuentrosVista.GetType().GetMethod("RefrescarVista");
                        if (metodoRefrescar != null)
                        {
                            metodoRefrescar.Invoke(gestionEncuentrosVista, null);
                            vistasRefrescadas++;
                            System.Diagnostics.Debug.WriteLine("✅ Vista de encuentros refrescada");
                        }
                        else
                        {
                            var metodoCargar = gestionEncuentrosVista.GetType().GetMethod("CargarDatos");
                            if (metodoCargar != null)
                            {
                                metodoCargar.Invoke(gestionEncuentrosVista, null);
                                vistasRefrescadas++;
                                System.Diagnostics.Debug.WriteLine("✅ Vista de encuentros cargada");
                            }
                        }
                    }
                    catch (Exception ex) 
                    { 
                        errores.Add("Encuentros: " + ex.Message);
                        System.Diagnostics.Debug.WriteLine("❌ Error en vista de encuentros: " + ex.Message);
                    }
                }

                // Refrescar vista de reportes y estadísticas si existe
                if (gestionReportesEstadisticasVista != null)
                {
                    try
                    {
                        var metodoCargar = gestionReportesEstadisticasVista.GetType().GetMethod("CargarVista");
                        if (metodoCargar != null)
                        {
                            metodoCargar.Invoke(gestionReportesEstadisticasVista, null);
                            vistasRefrescadas++;
                            System.Diagnostics.Debug.WriteLine("✅ Vista de reportes refrescada");
                        }
                    }
                    catch (Exception ex) 
                    { 
                        errores.Add("Reportes: " + ex.Message);
                        System.Diagnostics.Debug.WriteLine("❌ Error en vista de reportes: " + ex.Message);
                    }
                }

                // Reconfigurar interfaz según el rol (en caso de que haya cambiado algo)
                ConfigurarInterfazSegunRol();

                // Mensaje de confirmación con detalles
                string mensaje = $"Refresco completado: {vistasRefrescadas} vistas actualizadas.";
                if (errores.Count > 0)
                {
                    mensaje += $"\n\nErrores encontrados:\n{string.Join("\n", errores)}";
                }

                MessageBox.Show(mensaje, 
                              errores.Count > 0 ? "Refresco Parcial" : "Vistas Actualizadas",
                              MessageBoxButtons.OK,
                              errores.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                System.Diagnostics.Debug.WriteLine($"🎯 Refresco completado: {vistasRefrescadas} vistas, {errores.Count} errores");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico al refrescar las vistas: " + ex.Message,
                              "Error de Refresco",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine("💥 Error crítico en refresco: " + ex.Message);
            }
        }


        // Eventos para pintar bordes personalizados y redibujar al cambiar tamaño al redimensionar la ventana

        private void pnlBarraApp_Paint(object sender, PaintEventArgs e)
        {
            // Dibuja el borde azul oscuro con el método de utilidad
            BordesUtilidad.DibujarBordeAzulOscuro((Control)sender, e);
        }

        private void pnlBarraApp_Resize(object sender, EventArgs e)
        {
            // Redibuja el borde al cambiar el tamaño
            pnlBarraSuperior.Invalidate();
        }

        //

        private void pnlInformacionMenu_Paint(object sender, PaintEventArgs e)
        {
            // Dibuja el borde azul oscuro con el método de utilidad
            BordesUtilidad.DibujarBordesInferiorYLaterales((Control)sender, e);
        }

        private void pnlInformacionMenu_Resize(object sender, EventArgs e)
        {
            // Redibuja el borde al cambiar el tamaño
            pnlCerrarSesion.Invalidate();
        }

        //

        private void pnlOpcionesMenu_Paint(object sender, PaintEventArgs e)
        {
            // Dibuja el borde azul oscuro con el método de utilidad
            BordesUtilidad.DibujarBordesInferiorYLaterales((Control)sender, e);
        }

        private void pnlOpcionesMenu_Resize(object sender, EventArgs e)
        {
            // Redibuja el borde al cambiar el tamaño
            pnlInformacionMenu.Invalidate();
        }

        //

        private void pnlBarraOpciones_Paint(object sender, PaintEventArgs e)
        {
            // Dibuja el borde azul oscuro con el método de utilidad
            BordesUtilidad.DibujarBordeAzulOscuro((Control)sender, e);
        }

        private void pnlBarraOpciones_Resize(object sender, EventArgs e)
        {
            // Redibuja el borde al cambiar el tamaño
            pnlBarraOpciones.Invalidate();
        }

        //

        private void pnlCerrarSesion_Paint(object sender, PaintEventArgs e)
        {
            // Dibuja el borde azul oscuro con el método de utilidad
            BordesUtilidad.DibujarBordesInferiorYLaterales((Control)sender, e);
        }

        private void pnlCerrarSesion_Resize(object sender, EventArgs e)
        {
            // Redibuja el borde al cambiar el tamaño
            pnlOpcionesMenu.Invalidate();
        }

        // 

        private void pnlAccionesVentana_Paint(object sender, PaintEventArgs e)
        {
            // Dibuja el borde azul oscuro con el método de utilidad
            BordesUtilidad.DibujarBordeTresLados((Control)sender, e);
        }

        private void pnlAccionesVentana_Resize(object sender, EventArgs e)
        {
            // Redibuja el borde al cambiar el tamaño
            pnlAccionesVentana.Invalidate();
        }

        // 

        private void pnlBoton1_Paint(object sender, PaintEventArgs e)
        {
            BordesUtilidad.DibujarBordesLaterales((Control)sender, e);
        }

        private void pnlBoton1_Resize(object sender, EventArgs e)
        {
            pnlBoton1.Invalidate();
        }

        //

        private void pnlBoton2_Paint(object sender, PaintEventArgs e)
        {
            BordesUtilidad.DibujarBordesLaterales((Control)sender, e);
        }

        private void pnlBoton2_Resize(object sender, EventArgs e)
        {
            pnlBoton2.Invalidate();
        }

        // 

        private void pnlBoton3_Paint(object sender, PaintEventArgs e)
        {
            BordesUtilidad.DibujarBordesLaterales((Control)sender, e);
        }

        private void pnlBoton3_Resize(object sender, EventArgs e)
        {
            pnlBoton3.Invalidate();
        }

        // 

        private void pnlBoton4_Paint(object sender, PaintEventArgs e)
        {
            BordesUtilidad.DibujarBordesLaterales((Control)sender, e);
        }

        private void pnlBoton4_Resize(object sender, EventArgs e)
        {
            pnlBoton4.Invalidate();
        }

        private void pnlBoton5_Paint(object sender, PaintEventArgs e)
        {
            BordesUtilidad.DibujarBordesLaterales((Control)sender, e);
        }

        private void pnlBoton5_Resize(object sender, EventArgs e)
        {
            pnlBoton5.Invalidate();
        }

        private void pnlBoton6_Paint(object sender, PaintEventArgs e)
        {
            BordesUtilidad.DibujarBordesLaterales((Control)sender, e);
        }

        private void pnlBoton6_Resize(object sender, EventArgs e)
        {
            pnlBoton6.Invalidate();
        }


        // Evento para cerrar la aplicación
        private void btnCerrarVentana_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Evento para maximizar la ventana
        private void btnExpandirVentana_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                WindowState = FormWindowState.Maximized;
            }
        }

        // Evento para minimizar la ventana
        private void btnMinimizarVentana_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        // Eventos para arrastrar la ventana
        private void pnlBarraSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;
            ultimaUbicacion = e.Location;
        }

        // Evento para mover la ventana al arrastrar la barra superior
        private void pnlBarraSuperior_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown)
            {
                this.Location = new Point(
                    (this.Location.X - ultimaUbicacion.X) + e.X,
                    (this.Location.Y - ultimaUbicacion.Y) + e.Y);
                this.Update();
            }
        }

        // Evento para soltar el botón del mouse al arrastrar la barra superior
        private void pnlBarraSuperior_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }
    }
}
