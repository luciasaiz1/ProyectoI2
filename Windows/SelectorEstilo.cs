using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Windows
{
    // Ventana para elegir el estilo visual de la aplicación.
    // Muestra una tarjeta de vista previa por cada tema; el usuario hace click en una y pulsa "Aplicar".
    // El formulario se crea todo por código (no tiene Designer).
    public class SelectorEstilo : Form
    {
        // ATRIBUTOS
        private Estilo estiloActual = new Estilo();
        private string temaElegido;
        private List<Panel> tarjetas = new List<Panel>();

        private FlowLayoutPanel panel_tarjetas = new FlowLayoutPanel();
        private Label label_titulo = new Label();
        private Button button_aplicar = new Button();
        private Button button_cancelar = new Button();

        // CONSTRUCTOR
        public SelectorEstilo()
        {
            temaElegido = estiloActual.GetNombre();
            CrearControles();
            estiloActual.AplicarATodo(this);
        }

        // MÉTODOS

        private void CrearControles()
        {
            this.Text = "Personalizar estilo";
            this.ClientSize = new Size(880, 330);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            label_titulo.Text = "Elige el estilo de la aplicación:";
            label_titulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label_titulo.BackColor = Color.Transparent;
            label_titulo.AutoSize = true;
            label_titulo.Location = new Point(20, 15);

            panel_tarjetas.Location = new Point(15, 60);
            panel_tarjetas.Size = new Size(850, 190);
            panel_tarjetas.BackColor = Color.Transparent;

            Estilo nombres = new Estilo("Claro");
            foreach (string tema in nombres.GetNombresTemas())
            {
                Panel tarjeta = CrearTarjeta(tema);
                tarjetas.Add(tarjeta);
                panel_tarjetas.Controls.Add(tarjeta);
            }

            button_aplicar.Text = "Aplicar";
            button_aplicar.Size = new Size(140, 40);
            button_aplicar.Location = new Point(560, 270);
            button_aplicar.BackColor = Color.FromArgb(15, 44, 89);   // se convierte en el color de acento del tema
            button_aplicar.ForeColor = Color.White;
            button_aplicar.Click += button_aplicar_Click;

            button_cancelar.Text = "Cancelar";
            button_cancelar.Size = new Size(140, 40);
            button_cancelar.Location = new Point(715, 270);
            button_cancelar.BackColor = Color.White;
            button_cancelar.Click += button_cancelar_Click;

            this.Controls.Add(label_titulo);
            this.Controls.Add(panel_tarjetas);
            this.Controls.Add(button_aplicar);
            this.Controls.Add(button_cancelar);
        }

        // Crea la tarjeta de vista previa de un tema (un mini formulario pintado con sus colores)
        private Panel CrearTarjeta(string tema)
        {
            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(155, 175);
            tarjeta.Margin = new Padding(6);
            tarjeta.Tag = tema;                 // guardamos el nombre del tema en la tarjeta
            tarjeta.Cursor = Cursors.Hand;
            tarjeta.Paint += tarjeta_Paint;
            tarjeta.Click += tarjeta_Click;
            return tarjeta;
        }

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
