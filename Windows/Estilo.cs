using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Windows
{
    // Gestiona el ESTILO VISUAL de toda la aplicación (temas de colores).
    // - El tema elegido se guarda en el fichero "estilo.txt" (junto al .exe),
    //   así cada formulario que hace "new Estilo()" usa el mismo tema, y se recuerda al volver a abrir el programa.
    // - AplicarATodo(form) recorre todos los controles del formulario y les pone los colores del tema.
    // - PintarFondo(...) pinta el fondo: color liso o degradado según el tema.
    public class Estilo
    {
        // ATRIBUTOS
        private string nombre;
        private Color fondo1;          // color de fondo (arriba si es degradado)
        private Color fondo2;          // color de abajo del degradado (igual a fondo1 si es liso)
        private bool degradado;
        private Color panel;           // cajas de información, tablas
        private Color texto;           // texto normal
        private Color boton;           // botones normales
        private Color botonTexto;
        private Color acento;          // botones principales, cabeceras, títulos (antes azul marino)
        private Color acentoTexto;
        private Color campo;           // cajas de texto, desplegables
        private Color campoTexto;

        private string ficheroEstilo = Path.Combine(Application.StartupPath, "estilo.txt");
        private Color azulMarinoOriginal = Color.FromArgb(15, 44, 89);   // color principal del diseño original

        // CONSTRUCTORES

        // Usa el tema guardado (o "Claro" si todavía no se ha elegido ninguno)
        public Estilo()
        {
            string guardado = "Claro";
            try
            {
                if (File.Exists(ficheroEstilo))
                {
                    guardado = File.ReadAllText(ficheroEstilo).Trim();
                }
            }
            catch (Exception)
            {
                // Si no se puede leer el fichero, usamos el tema claro
            }
            CargarTema(guardado);
        }

        // Usa un tema concreto (para las vistas previas del selector)
        public Estilo(string nombreTema)
        {
            CargarTema(nombreTema);
        }

        // MÉTODOS

        // Nombres de todos los temas disponibles
        public string[] GetNombresTemas()
        {
            return new string[] { "Claro", "Oscuro", "Degradado rosa", "Cielo", "Radar" };
        }

        public string GetNombre() { return nombre; }
        public Color GetFondo1() { return fondo1; }
        public Color GetFondo2() { return fondo2; }
        public Color GetTexto() { return texto; }
        public Color GetBoton() { return boton; }
        public Color GetBotonTexto() { return botonTexto; }
        public Color GetAcento() { return acento; }
        public Color GetAcentoTexto() { return acentoTexto; }

        // Define los colores de cada tema
        private void CargarTema(string nombreTema)
        {
            nombre = nombreTema;
            degradado = false;

            if (nombreTema == "Oscuro")
            {
                fondo1 = Color.FromArgb(30, 30, 36);
                panel = Color.FromArgb(48, 48, 58);
                texto = Color.FromArgb(235, 235, 240);
                boton = Color.FromArgb(62, 62, 75);
                botonTexto = Color.White;
                acento = Color.FromArgb(90, 110, 200);
                acentoTexto = Color.White;
                campo = Color.FromArgb(55, 55, 66);
                campoTexto = Color.White;
            }
            else if (nombreTema == "Degradado rosa")
            {
                degradado = true;
                fondo1 = Color.FromArgb(255, 228, 240);
                fondo2 = Color.FromArgb(247, 150, 196);
                panel = Color.FromArgb(255, 240, 247);
                texto = Color.FromArgb(95, 25, 65);
                boton = Color.FromArgb(255, 248, 252);
                botonTexto = Color.FromArgb(150, 30, 95);
                acento = Color.FromArgb(214, 51, 132);
                acentoTexto = Color.White;
                campo = Color.White;
                campoTexto = Color.FromArgb(95, 25, 65);
            }
            else if (nombreTema == "Cielo")
            {
                degradado = true;
                fondo1 = Color.FromArgb(225, 242, 255);
                fondo2 = Color.FromArgb(120, 175, 230);
                panel = Color.FromArgb(240, 248, 255);
                texto = Color.FromArgb(15, 44, 89);
                boton = Color.White;
                botonTexto = Color.FromArgb(15, 44, 89);
                acento = Color.FromArgb(30, 100, 180);
                acentoTexto = Color.White;
                campo = Color.White;
                campoTexto = Color.FromArgb(15, 44, 89);
            }
            else if (nombreTema == "Radar")
            {
                fondo1 = Color.FromArgb(8, 22, 14);
                panel = Color.FromArgb(14, 38, 24);
                texto = Color.FromArgb(120, 255, 150);
                boton = Color.FromArgb(20, 55, 33);
                botonTexto = Color.FromArgb(150, 255, 170);
                acento = Color.FromArgb(40, 150, 80);
                acentoTexto = Color.Black;
                campo = Color.FromArgb(18, 45, 28);
                campoTexto = Color.FromArgb(150, 255, 170);
            }
            else   // "Claro" (el diseño original)
            {
                nombre = "Claro";
                fondo1 = Color.FromArgb(240, 240, 240);
                panel = Color.FromArgb(225, 225, 228);
                texto = Color.Black;
                boton = Color.White;
                botonTexto = Color.Black;
                acento = azulMarinoOriginal;
                acentoTexto = Color.White;
                campo = Color.White;
                campoTexto = Color.Black;
            }

            if (!degradado)
            {
                fondo2 = fondo1;
            }
        }

        // Guarda el tema elegido para que lo usen todas las ventanas (y la próxima vez que se abra el programa)
        public void GuardarComoTemaActual()
        {
            try
            {
                File.WriteAllText(ficheroEstilo, nombre);
            }
            catch (Exception)
            {
                MessageBox.Show("No se ha podido guardar el estilo elegido.", "Estilo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Pinta el fondo de una zona: color liso o degradado vertical
        public void PintarFondo(Graphics g, Rectangle zona)
        {
            if (zona.Width == 0 || zona.Height == 0)
                return; // No hay nada que pintar

            if (degradado)
            {
                using (LinearGradientBrush pincel = new LinearGradientBrush(zona, fondo1, fondo2, LinearGradientMode.Vertical))
                {
                    g.FillRectangle(pincel, zona);
                }
            }
            else
            {
                using (SolidBrush pincel = new SolidBrush(fondo1))
                {
                    g.FillRectangle(pincel, zona);
                }
            }
        }

        // Aplica el tema a un formulario y a todos sus controles
        public void AplicarATodo(Form form)
        {
            // El tema "Claro" es el diseño original: no tocamos nada
            if (nombre == "Claro")
            {
                return;
            }

            form.BackColor = fondo1;
            form.ForeColor = texto;

            // El fondo (liso o degradado) se pinta en el evento Paint; al cambiar de tamaño se vuelve a pintar
            form.Paint -= Form_Paint;
            form.Paint += Form_Paint;
            form.Resize -= Form_Resize;
            form.Resize += Form_Resize;

            AplicarAControles(form.Controls);
            form.Invalidate(true);
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Form form = (Form)sender;
            PintarFondo(e.Graphics, form.ClientRectangle);
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            ((Form)sender).Invalidate();
        }

        // Recorre los controles (y los controles de dentro de cada uno) y les pone los colores del tema
        private void AplicarAControles(Control.ControlCollection controles)
        {
            foreach (Control c in controles)
            {
                if (c is PictureBox)
                {
                    continue;   // las imágenes (mapa, aviones, tutorial) no se tocan
                }
                else if (c is Button)
                {
                    EstilizarBoton((Button)c);
                }
                else if (c is DataGridView)
                {
                    EstilizarTabla((DataGridView)c);
                }
                else if (c is TextBox || c is ComboBox || c is NumericUpDown || c is ListBox)
                {
                    c.BackColor = campo;
                    c.ForeColor = campoTexto;
                }
                else if (c is LinkLabel)
                {
                    ((LinkLabel)c).LinkColor = acento;
                    c.BackColor = Color.Transparent;
                }
                else if (c is Label || c is CheckBox || c is RadioButton)
                {
                    EstilizarEtiqueta(c);
                }
                else if (c is MenuStrip)
                {
                    EstilizarMenu((MenuStrip)c);
                }
                else if (c is Panel || c is GroupBox)   // incluye TableLayoutPanel y FlowLayoutPanel
                {
                    EstilizarPanel(c);
                }

                // Los controles que contienen otros controles (paneles...) se recorren también
                if (c.HasChildren)
                {
                    AplicarAControles(c.Controls);
                }
            }
        }
        private void EstilizarMenu(MenuStrip menu)
        {
            menu.BackColor = Color.Transparent;

            // Color al pasar el ratón: mezcla suave del fondo del desplegable con el acento
            Color seleccion = Mezclar(campo, acento, 0.35);
            menu.Renderer = new ToolStripProfessionalRenderer(new ColoresMenu(campo, seleccion, acento));
            ((ToolStripProfessionalRenderer)menu.Renderer).RoundedEdges = false;

            foreach (ToolStripItem item in menu.Items)
            {
                if (Parecido(item.BackColor, azulMarinoOriginal))
                {
                    item.BackColor = acento;      // ej. el menú "Opciones"
                    item.ForeColor = acentoTexto;
                }
                EstilizarDesplegable(item);
            }
        }

        // Pone colores a las opciones del desplegable (y a los submenús, si los hay)
        private void EstilizarDesplegable(ToolStripItem item)
        {
            ToolStripMenuItem menuItem = item as ToolStripMenuItem;
            if (menuItem == null)
            {
                return;
            }

            foreach (ToolStripItem hijo in menuItem.DropDownItems)
            {
                hijo.BackColor = campo;
                hijo.ForeColor = campoTexto;
                EstilizarDesplegable(hijo);
            }
        }

        // Mezcla dos colores: cantidadB = 0 devuelve a, 1 devuelve b
        private Color Mezclar(Color a, Color b, double cantidadB)
        {
            int r = (int)(a.R + (b.R - a.R) * cantidadB);
            int g = (int)(a.G + (b.G - a.G) * cantidadB);
            int bl = (int)(a.B + (b.B - a.B) * cantidadB);
            return Color.FromArgb(r, g, bl);
        }

        // Tabla de colores del menú según el tema
        private class ColoresMenu : ProfessionalColorTable
        {
            private Color fondo;
            private Color seleccion;
            private Color borde;

            public ColoresMenu(Color fondo, Color seleccion, Color borde)
            {
                this.fondo = fondo;
                this.seleccion = seleccion;
                this.borde = borde;
            }

            public override Color ToolStripDropDownBackground { get { return fondo; } }
            public override Color ImageMarginGradientBegin { get { return fondo; } }
            public override Color ImageMarginGradientMiddle { get { return fondo; } }
            public override Color ImageMarginGradientEnd { get { return fondo; } }
            public override Color MenuBorder { get { return borde; } }
            public override Color MenuItemBorder { get { return borde; } }
            public override Color MenuItemSelected { get { return seleccion; } }
            public override Color MenuItemSelectedGradientBegin { get { return seleccion; } }
            public override Color MenuItemSelectedGradientEnd { get { return seleccion; } }
            public override Color MenuItemPressedGradientBegin { get { return borde; } }
            public override Color MenuItemPressedGradientMiddle { get { return borde; } }
            public override Color MenuItemPressedGradientEnd { get { return borde; } }
            public override Color SeparatorDark { get { return borde; } }
            public override Color SeparatorLight { get { return fondo; } }
        }

        private void EstilizarBoton(Button b)
        {
            // Botones con icono (play, mover, deshacer...): solo un fondo suave para que el icono se vea
            if (b.BackgroundImage != null || b.Image != null)
            {
                b.BackColor = Color.Transparent;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.Transparent;
                b.FlatAppearance.MouseDownBackColor = Color.Transparent;
                b.UseVisualStyleBackColor = false;
                return;
            }

            if (Parecido(b.BackColor, azulMarinoOriginal))
            {
                // Botón principal (el azul marino del diseño original) -> color de acento del tema
                b.BackColor = acento;
                b.ForeColor = acentoTexto;
            }
            else if (EsNeutro(b.BackColor))
            {
                // Botones normales (blancos o grises)
                b.BackColor = boton;
                b.ForeColor = botonTexto;
            }
            else
            {
                // Botones con un color con significado (ej. rojo de zonas restringidas): se mantienen
                return;
            }

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = acento;
            b.UseVisualStyleBackColor = false;
        }

        private void EstilizarTabla(DataGridView t)
        {
            t.EnableHeadersVisualStyles = false;
            t.BackgroundColor = panel;
            t.GridColor = EsOscuro(panel) ? Color.FromArgb(80, 80, 90) : Color.FromArgb(200, 200, 205);
            t.DefaultCellStyle.BackColor = campo;
            t.DefaultCellStyle.ForeColor = campoTexto;
            t.DefaultCellStyle.SelectionBackColor = acento;
            t.DefaultCellStyle.SelectionForeColor = acentoTexto;
            t.ColumnHeadersDefaultCellStyle.BackColor = acento;
            t.ColumnHeadersDefaultCellStyle.ForeColor = acentoTexto;
            t.RowHeadersDefaultCellStyle.BackColor = panel;
        }

        private void EstilizarEtiqueta(Control c)
        {
            if (c.BackColor == Color.Transparent)
            {
                // Solo cambiamos el texto si era un color "normal" (negro/gris); los rojos de alerta se mantienen
                if (EsNeutro(c.ForeColor))
                {
                    c.ForeColor = texto;
                }
            }
            else if (Parecido(c.BackColor, azulMarinoOriginal))
            {
                c.BackColor = acento;          // ej. el título azul del menú principal
                c.ForeColor = acentoTexto;
            }
            else if (EsNeutro(c.BackColor))
            {
                c.BackColor = panel;           // ej. las cajas grises de "Mis datos" y "Conflictos"
                if (EsNeutro(c.ForeColor))
                {
                    c.ForeColor = texto;
                }
            }
        }

        private void EstilizarPanel(Control p)
        {
            Color original = p.BackColor;

            if (original == Color.Transparent || original == SystemColors.Control || Parecido(original, Color.FromArgb(240, 240, 240)))
            {
                p.BackColor = Color.Transparent;   // deja ver el fondo (y el degradado)
            }
            else if (Parecido(original, azulMarinoOriginal))
            {
                p.BackColor = acento;
            }
            else if (EsNeutro(original) && !EsOscuro(original))
            {
                p.BackColor = panel;               // cajas grises claras
            }
            // Otros colores (ej. el fondo oscuro del radar) se mantienen
        }

        // ---------- Funciones de ayuda para comparar colores ----------

        // Gris/blanco/negro: los tres canales parecidos
        private bool EsNeutro(Color c)
        {
            int max = Math.Max(c.R, Math.Max(c.G, c.B));
            int min = Math.Min(c.R, Math.Min(c.G, c.B));
            return max - min < 40;
        }

        private bool EsOscuro(Color c)
        {
            return (c.R * 299 + c.G * 587 + c.B * 114) / 1000 < 110;
        }

        private bool Parecido(Color a, Color b)
        {
            return Math.Abs(a.R - b.R) < 12 && Math.Abs(a.G - b.G) < 12 && Math.Abs(a.B - b.B) < 12;
        }

        // Devuelve la imagen de Resources adaptada al tema actual.
        // Busca primero "<nombre>_<tema>" (ej. tutorial1_oscuro, tutorial1_degradado_rosa)
        // y, si no existe, usa la imagen normal "<nombre>".
        public Image ElegirImagen(string nombreBase)
        {
            string sufijo = nombre.ToLower().Replace(" ", "_");

            object variante = Properties.Resources.ResourceManager.GetObject(nombreBase + "_" + sufijo);
            if (variante is Image)
            {
                return (Image)variante;
            }

            return (Image)Properties.Resources.ResourceManager.GetObject(nombreBase);
        }
    }

}
