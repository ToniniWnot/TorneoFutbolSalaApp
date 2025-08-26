using System;
using System.Windows.Forms;
using TorneoFutSalApp.Estructuras;

namespace TorneoFutSalApp.Controladores
{
    public static class ControladorCargaInicial
    {
        private static readonly EstructuraCargaInicial estructura = new EstructuraCargaInicial();

        // Verificar si ya se realizó la carga inicial
        public static bool YaSeRealizoCargaInicial()
        {
            try
            {
                return estructura.YaSeRealizoCargaInicialSQL();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error verificando carga inicial: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true; // Por seguridad, asumir que ya se realizó
            }
        }

        // Ejecutar carga inicial completa del sistema
        public static bool EjecutarCargaInicialCompleta()
        {
            try
            {
                // Verificar si ya se ejecutó
                if (YaSeRealizoCargaInicial())
                {
                    MessageBox.Show("La carga inicial ya fue realizada previamente.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                // Confirmar con el usuario
                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro de ejecutar la carga inicial del sistema?\n\n" +
                    "Esto creará:\n" +
                    "• Estados del sistema (9 estados)\n" +
                    "• Categorías etarias (Sub-15, Sub-18, Libre)\n" +
                    "• Categorías de género (Masculino, Femenino, Mixto)\n" +
                    "• Fases de torneo (5 fases)\n" +
                    "• Posiciones de fútbol sala (5 posiciones específicas)\n" +
                    "• Tipos de eventos y sanciones\n" +
                    "• Torneo Futsal Costa Rica 2025\n" +
                    "• 5 equipos costarricenses con contactos\n" +
                    "• 25 jugadores (5 por equipo)\n\n" +
                    "Esta operación solo se puede realizar una vez.",
                    "Confirmar Carga Inicial",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.No)
                    return false;

                // Mostrar progreso
                using (var progressForm = new Form())
                {
                    progressForm.Text = "Carga Inicial - Futsal CR 2025";
                    progressForm.Size = new System.Drawing.Size(450, 180);
                    progressForm.StartPosition = FormStartPosition.CenterParent;
                    progressForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    progressForm.MaximizeBox = false;
                    progressForm.MinimizeBox = false;

                    var lblProgress = new Label
                    {
                        Text = "Ejecutando carga inicial...\n\nCreando Torneo Futsal Costa Rica 2025...",
                        Dock = DockStyle.Fill,
                        TextAlign = System.Drawing.ContentAlignment.MiddleCenter
                    };
                    progressForm.Controls.Add(lblProgress);

                    progressForm.Show();
                    progressForm.Refresh();

                    // Ejecutar carga inicial
                    bool resultado = estructura.EjecutarCargaInicialSQL();

                    progressForm.Close();

                    if (resultado)
                    {
                        // Verificar integridad
                        bool integridadOK = estructura.VerificarIntegridadCargaInicialSQL();

                        if (integridadOK)
                        {
                            MessageBox.Show(
                                "¡Carga inicial completada exitosamente!\n\n" +
                                "Se han creado:\n" +
                                "• Torneo Futsal Costa Rica 2025\n" +
                                "• 5 equipos costarricenses\n" +
                                "• 25 jugadores con posiciones específicas\n" +
                                "• Sistema completo de sanciones\n" +
                                "• Datos maestros del sistema\n\n" +
                                "¡El sistema está listo para generar jornadas!",
                                "Carga Inicial Exitosa",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show(
                                "La carga inicial se ejecutó pero algunos datos pueden estar incompletos.\n" +
                                "Verifique manualmente los datos creados.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "Error durante la carga inicial.\n" +
                            "Por favor, revise los datos e intente nuevamente.",
                            "Error en Carga Inicial",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ejecutando carga inicial: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Ejecutar carga inicial completa del sistema con callback para refresco
        public static bool EjecutarCargaInicialCompleta(Action callbackRefrescoVistas = null)
        {
            try
            {
                // Verificar si ya se ejecutó
                if (YaSeRealizoCargaInicial())
                {
                    MessageBox.Show("La carga inicial ya fue realizada previamente.", "Información",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                // Confirmar con el usuario
                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro de ejecutar la carga inicial del sistema?\n\n" +
                    "Esto creará:\n" +
                    "• Estados del sistema (9 estados)\n" +
                    "• Categorías etarias (Sub-15, Sub-18, Libre)\n" +
                    "• Categorías de género (Masculino, Femenino, Mixto)\n" +
                    "• Fases de torneo (5 fases)\n" +
                    "• Posiciones de fútbol sala (5 posiciones específicas)\n" +
                    "• Tipos de eventos y sanciones\n" +
                    "• Torneo Futsal Costa Rica 2025\n" +
                    "• 5 equipos costarricenses con contactos\n" +
                    "• 25 jugadores (5 por equipo)\n\n" +
                    "Esta operación solo se puede realizar una vez.",
                    "Confirmar Carga Inicial",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.No)
                    return false;

                // Mostrar progreso
                using (var progressForm = new Form())
                {
                    progressForm.Text = "Carga Inicial - Futsal CR 2025";
                    progressForm.Size = new System.Drawing.Size(450, 180);
                    progressForm.StartPosition = FormStartPosition.CenterParent;
                    progressForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    progressForm.MaximizeBox = false;
                    progressForm.MinimizeBox = false;

                    var lblProgress = new Label
                    {
                        Text = "Ejecutando carga inicial...\n\nCreando Torneo Futsal Costa Rica 2025...",
                        Dock = DockStyle.Fill,
                        TextAlign = System.Drawing.ContentAlignment.MiddleCenter
                    };
                    progressForm.Controls.Add(lblProgress);

                    progressForm.Show();
                    progressForm.Refresh();

                    // Ejecutar carga inicial
                    bool resultado = estructura.EjecutarCargaInicialSQL();

                    progressForm.Close();

                    if (resultado)
                    {
                        // Verificar integridad
                        bool integridadOK = estructura.VerificarIntegridadCargaInicialSQL();

                        if (integridadOK)
                        {
                            MessageBox.Show(
                                "¡Carga inicial completada exitosamente!\n\n" +
                                "Se han creado:\n" +
                                "• Torneo Futsal Costa Rica 2025\n" +
                                "• 5 equipos costarricenses\n" +
                                "• 25 jugadores con posiciones específicas\n" +
                                "• Sistema completo de sanciones\n" +
                                "• Datos maestros del sistema\n\n" +
                                "¡El sistema está listo para generar jornadas!",
                                "Carga Inicial Exitosa",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // *** EJECUTAR CALLBACK PARA REFRESCAR VISTAS ***
                            callbackRefrescoVistas?.Invoke();

                            return true;
                        }
                        else
                        {
                            MessageBox.Show(
                                "La carga inicial se ejecutó pero algunos datos pueden estar incompletos.\n" +
                                "Verifique manualmente los datos creados.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "Error durante la carga inicial.\n" +
                            "Por favor, revise los datos e intente nuevamente.",
                            "Error en Carga Inicial",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ejecutando carga inicial: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Limpiar datos de prueba para poder ejecutar carga inicial nuevamente
        public static bool LimpiarDatosPrueba()
        {
            try
            {
                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro de limpiar los datos de prueba?\n\n" +
                    "Esto eliminará:\n" +
                    "• El Torneo Futsal Costa Rica 2025\n" +
                    "• Los 5 equipos de prueba y sus contactos\n" +
                    "• Los 25 jugadores de prueba\n" +
                    "• Todas las jornadas y encuentros generados\n" +
                    "• Eventos y estadísticas relacionadas\n\n" +
                    "Los datos maestros se mantendrán.\n\n" +
                    "¿Desea continuar?",
                    "Confirmar Limpieza de Datos de Prueba",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmacion == DialogResult.No)
                    return false;

                bool resultado = estructura.LimpiarDatosPruebaSQL();

                if (resultado)
                {
                    MessageBox.Show(
                        "¡Datos de prueba limpiados exitosamente!\n\n" +
                        "Ahora puede ejecutar la carga inicial nuevamente.",
                        "Limpieza Completada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return true;
                }
                else
                {
                    MessageBox.Show(
                        "Error durante la limpieza de datos.\n" +
                        "Algunos datos podrían no haberse eliminado correctamente.",
                        "Error en Limpieza",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error limpiando datos de prueba: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener resumen de la carga inicial
        public static string ObtenerResumenCargaInicial()
        {
            try
            {
                if (!YaSeRealizoCargaInicial())
                    return "Carga inicial no realizada";

                bool integridad = estructura.VerificarIntegridadCargaInicialSQL();
                return integridad ? 
                    "Torneo Futsal Costa Rica 2025 creado (5 equipos, 25 jugadores)" : 
                    "Carga inicial incompleta";
            }
            catch (Exception ex)
            {
                return "Error verificando carga inicial: " + ex.Message;
            }
        }
    }
}