using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Windows
{
    // Ventana para elegir el estilo visual de la aplicación.
    // Muestra vista previa por cada tema; el usuario hace click en una y pulsa "Aplicar".
    // Los controles están en SelectorEstilo.Designer.cs.
    public partial class SelectorEstilo : Form
    {
        // ATRIBUTOS
        private Estilo estiloActual = new Estilo();
        private string temaElegido;
        private List<Panel> tarjetas = new List<Panel>();


        // CONSTRUCTOR
        public SelectorEstilo()
        {
            InitializeComponent(); 

            // Guardamos las tarjetas (una por tema) para poder repintarlas al elegir una
            foreach (Control c in panel_tarjetas.Controls)
            {
                tarjetas.Add((Panel)c);
            }

            estiloActual.AplicarATodo(this);
        }

        // MÉTODOS

        private void tarjeta_Paint(object sender, PaintEventArgs e)
        {
            Panel tarjeta = (Panel)sender;
            string tema = (string)tarjeta.Tag;
            Estilo vista = new Estilo(tema);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Todas las medidas son proporcionales al tamaño de la tarjeta,
            // así se ve bien aunque Windows cambie la escala de la ventana
            int w = tarjeta.Width;
            int h = tarjeta.Height;
            int margen = w / 14;
            int anchoBoton = w - 2 * margen;
            int altoBoton = h / 7;

            StringFormat centrado = new StringFormat();
            centrado.Alignment = StringAlignment.Center;
            centrado.LineAlignment = StringAlignment.Center;

            Font letraPequena = new Font("Segoe UI", 8F);
            Font letraNombre = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Fondo del tema (liso o degradado), ocupa la parte de arriba
            vista.PintarFondo(g, new Rectangle(0, 0, w, h * 78 / 100));

            // Barra de título de ejemplo
            Rectangle barra = new Rectangle(0, 0, w, h / 8);
            using (SolidBrush b = new SolidBrush(vista.GetAcento()))
                g.FillRectangle(b, barra);
            using (SolidBrush b = new SolidBrush(vista.GetAcentoTexto()))
                g.DrawString("Deconflicting", letraPequena, b, barra, centrado);

            // Texto de ejemplo
            Rectangle zonaTexto = new Rectangle(0, h * 15 / 100, w, altoBoton);
            using (SolidBrush b = new SolidBrush(vista.GetTexto()))
                g.DrawString("Texto de ejemplo", letraPequena, b, zonaTexto, centrado);

            // Botón normal de ejemplo
            Rectangle boton = new Rectangle(margen, h * 33 / 100, anchoBoton, altoBoton);
            using (SolidBrush b = new SolidBrush(vista.GetBoton()))
                g.FillRectangle(b, boton);
            using (Pen p = new Pen(vista.GetAcento()))
                g.DrawRectangle(p, boton);
            using (SolidBrush b = new SolidBrush(vista.GetBotonTexto()))
                g.DrawString("Botón", letraPequena, b, boton, centrado);

            // Botón principal de ejemplo
            Rectangle principal = new Rectangle(margen, h * 54 / 100, anchoBoton, altoBoton);
            using (SolidBrush b = new SolidBrush(vista.GetAcento()))
                g.FillRectangle(b, principal);
            using (SolidBrush b = new SolidBrush(vista.GetAcentoTexto()))
                g.DrawString("Principal", letraPequena, b, principal, centrado);

            // Nombre del tema debajo
            Rectangle zonaNombre = new Rectangle(0, h * 78 / 100, w, h * 22 / 100);
            using (SolidBrush b = new SolidBrush(this.ForeColor))
                g.DrawString(tema, letraNombre, b, zonaNombre, centrado);

            // Marco: más grueso y de color si es la tarjeta elegida
            bool elegida = tema == temaElegido;
            using (Pen marco = new Pen(elegida ? Color.DeepPink : Color.Gray, elegida ? 4 : 1))
                g.DrawRectangle(marco, 1, 1, w - 3, h - 3);

            letraPequena.Dispose();
            letraNombre.Dispose();
        }

        private void tarjeta_Click(object sender, EventArgs e)
        {
            temaElegido = (string)((Panel)sender).Tag;
            foreach (Panel t in tarjetas)
            {
                t.Invalidate();   // repinta todas para mover el marco a la elegida
            }
        }

        private void button_aplicar_Click(object sender, EventArgs e)
        {
            Estilo nuevo = new Estilo(temaElegido);
            nuevo.GuardarComoTemaActual();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button_cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
