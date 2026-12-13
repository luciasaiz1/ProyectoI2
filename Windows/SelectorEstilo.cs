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

            // Fondo del tema (liso o degradado)
            Rectangle zona = new Rectangle(0, 0, tarjeta.Width, 135);
            vista.PintarFondo(g, zona);

            // Barra de título de ejemplo
            using (SolidBrush b = new SolidBrush(vista.GetAcento()))
                g.FillRectangle(b, 0, 0, tarjeta.Width, 22);
            using (SolidBrush b = new SolidBrush(vista.GetAcentoTexto()))
                g.DrawString("Deconflicting", new Font("Segoe UI", 8F, FontStyle.Bold), b, 6, 4);

            // Texto y botones de ejemplo
            using (SolidBrush b = new SolidBrush(vista.GetTexto()))
                g.DrawString("Texto de ejemplo", new Font("Segoe UI", 8.5F), b, 10, 35);

            using (SolidBrush b = new SolidBrush(vista.GetBoton()))
                g.FillRectangle(b, 10, 62, 135, 24);
            using (Pen p = new Pen(vista.GetAcento()))
                g.DrawRectangle(p, 10, 62, 135, 24);
            using (SolidBrush b = new SolidBrush(vista.GetBotonTexto()))
                g.DrawString("Botón", new Font("Segoe UI", 8.5F), b, 58, 66);

            using (SolidBrush b = new SolidBrush(vista.GetAcento()))
                g.FillRectangle(b, 10, 96, 135, 24);
            using (SolidBrush b = new SolidBrush(vista.GetAcentoTexto()))
                g.DrawString("Principal", new Font("Segoe UI", 8.5F), b, 52, 100);

            // Nombre del tema debajo
            using (SolidBrush b = new SolidBrush(this.ForeColor))
                g.DrawString(tema, new Font("Segoe UI", 10F, FontStyle.Bold), b, 6, 145);

            // Marco: más grueso y de color si es la tarjeta elegida
            bool elegida = tema == temaElegido;
            using (Pen marco = new Pen(elegida ? Color.DeepPink : Color.Gray, elegida ? 5 : 1))
                g.DrawRectangle(marco, 1, 1, tarjeta.Width - 3, tarjeta.Height - 3);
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
