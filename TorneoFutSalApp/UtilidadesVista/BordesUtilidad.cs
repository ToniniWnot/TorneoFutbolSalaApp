using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.UtilidadesVista
{
    internal class BordesUtilidad
    {
        public static void DibujarBordeAzulOscuro(Control ctrl, PaintEventArgs e)
        {
            // Color: RGB(29, 41, 61)
            Color colorBorde = Color.FromArgb(29, 41, 61);

            // Grosor del borde
            float grosor = 1.5f; // 0.5 no se ve igual de nítido en todos los monitores

            // Rectángulo exacto en el borde del control
            Rectangle rect = new Rectangle(0, 0, ctrl.Width - 1, ctrl.Height - 1);

            using (Pen pen = new Pen(colorBorde, grosor))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset; // Para que no se dibuje fuera
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // Método para dibujar una superior, inferior y lateral derecha
        public static void DibujarBordeTresLados(Control ctrl, PaintEventArgs e)
        {
            Color colorBorde = Color.FromArgb(29, 41, 61);
            float grosor = 1f;

            using (Pen pen = new Pen(colorBorde, grosor))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                // Línea superior
                e.Graphics.DrawLine(pen, 0, 0, ctrl.Width, 0);

                // Línea inferior
                e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);

                // Línea derecha
                e.Graphics.DrawLine(pen, ctrl.Width - 1, 0, ctrl.Width - 1, ctrl.Height);
            }
        }

        // Método para dibujar los laterales y la línea inferior
        public static void DibujarBordesInferiorYLaterales(Control ctrl, PaintEventArgs e)
        {
            Color colorBorde = Color.FromArgb(29, 41, 61);
            float grosor = 1f;

            using (Pen pen = new Pen(colorBorde, grosor))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                // Línea izquierda
                e.Graphics.DrawLine(pen, 0, 0, 0, ctrl.Height);

                // Línea derecha
                e.Graphics.DrawLine(pen, ctrl.Width - 1, 0, ctrl.Width - 1, ctrl.Height);

                // Línea inferior
                e.Graphics.DrawLine(pen, 0, ctrl.Height - 1, ctrl.Width, ctrl.Height - 1);
            }
        }

        // Método para dibujar solo los bordes laterales
        public static void DibujarBordesLaterales(Control ctrl, PaintEventArgs e)
        {
            Color colorBorde = Color.FromArgb(29, 41, 61);
            float grosor = 1f;

            using (Pen pen = new Pen(colorBorde, grosor))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                // Línea izquierda
                e.Graphics.DrawLine(pen, 0, 0, 0, ctrl.Height);

                // Línea derecha
                e.Graphics.DrawLine(pen, ctrl.Width - 1, 0, ctrl.Width - 1, ctrl.Height);
            }
        }

        // Método para hacer las esquinas redondeadas
        public static void HacerEsquinasRedondeadas(Control ctrl, int radio)
        {
            Rectangle bounds = new Rectangle(0, 0, ctrl.Width, ctrl.Height);
            GraphicsPath path = new GraphicsPath();

            // Esquina superior izquierda
            path.AddArc(bounds.X, bounds.Y, radio, radio, 180, 90);
            // Borde superior
            path.AddLine(bounds.X + radio, bounds.Y, bounds.Right - radio, bounds.Y);
            // Esquina superior derecha
            path.AddArc(bounds.Right - radio, bounds.Y, radio, radio, 270, 90);
            // Borde derecho
            path.AddLine(bounds.Right, bounds.Y + radio, bounds.Right, bounds.Bottom - radio);
            // Esquina inferior derecha
            path.AddArc(bounds.Right - radio, bounds.Bottom - radio, radio, radio, 0, 90);
            // Borde inferior
            path.AddLine(bounds.Right - radio, bounds.Bottom, bounds.X + radio, bounds.Bottom);
            // Esquina inferior izquierda
            path.AddArc(bounds.X, bounds.Bottom - radio, radio, radio, 90, 90);
            // Borde izquierdo
            path.AddLine(bounds.X, bounds.Bottom - radio, bounds.X, bounds.Y + radio);

            path.CloseFigure();
            ctrl.Region = new Region(path);
        }
    }
}
