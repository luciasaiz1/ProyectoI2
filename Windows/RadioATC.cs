using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows;

namespace Windows
{
    // Ventana de radio ATC (Air Traffic Control).
    // - Muestra un registro de todas las comunicaciones, como la frecuencia de radio real.
    //   Cada tipo de mensaje tiene un color: alertas en rojo, controlador en azul, pilotos en verde...
    // - Lee los mensajes en voz alta (System.Speech, funciona sin internet en Windows).
    // - Permite dar órdenes a los vuelos de dos formas:
    //     1) ORDEN RÁPIDA: eligiendo vuelo, tipo de orden y valor con desplegables (para principiantes)
    //     2) ESCRIBIENDO: "IB101 SPEED 150" o "IB101 FL 300" (como un controlador real)
    // El formulario se crea todo por código (no tiene Designer).
    public class RadioATC : Form
    {
        // ATRIBUTOS
        private FlightPlanList vuelos;                  // Lista de vuelos del simulador (la misma, no una copia)
        private Action alCambiarVuelo;                  // Método del Simulador que se llama cuando un comando cambia un vuelo
        private SpeechSynthesizer voz = new SpeechSynthesizer();

        // Límites para validar las órdenes (robustez)
        private const double VELOCIDAD_MIN = 10;
        private const double VELOCIDAD_MAX = 1000;
        private const double FL_MIN = 0;
        private const double FL_MAX = 600;

        // Texto guía que aparece en gris dentro de la caja de texto cuando está vacía
        private const string TEXTO_GUIA = "O ESCRIBE AQUÍ, EJ: IB101 SPEED 150";
        private bool mostrandoGuia = false;

        // Controles de la ventana
        private Label label_ayuda = new Label();
        private Button button_ayuda = new Button();
        private ListBox listBox_registro = new ListBox();
        private ComboBox comboBox_vuelo = new ComboBox();
        private ComboBox comboBox_accion = new ComboBox();
        private NumericUpDown numericUpDown_valor = new NumericUpDown();
        private Button button_ordenRapida = new Button();
        private TextBox textBox_comando = new TextBox();
        private Button button_enviar = new Button();
        private CheckBox checkBox_voz = new CheckBox();

        // CONSTRUCTOR
        public RadioATC(FlightPlanList vuelos, Action alCambiarVuelo)
        {
            this.vuelos = vuelos;
            this.alCambiarVuelo = alCambiarVuelo;

            CrearControles();
            RellenarVuelos();
            MostrarBienvenida();
            ElegirVozInglesa();

            Transmitir("ATC", "Radio check. Frequency is active.");
        }

        // MÉTODOS

        // ---------- CREAR LA VENTANA ----------

        private void CrearControles()
        {
            this.Text = "Radio ATC - Frecuencia de control";
            this.Size = new Size(640, 500);
            this.MinimumSize = new Size(560, 380);
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.StartPosition = FormStartPosition.Manual;

            // ===== ARRIBA: explicación corta + botón de ayuda =====
            Panel panel_superior = new Panel();
            panel_superior.Dock = DockStyle.Top;
            panel_superior.Height = 46;
            panel_superior.Padding = new Padding(6, 4, 6, 4);

            label_ayuda.Dock = DockStyle.Fill;
            label_ayuda.ForeColor = Color.White;
            label_ayuda.Font = new Font("Segoe UI", 9F);
            label_ayuda.Text = "Tú eres el controlador aéreo. La radio te avisa de los conflictos\r\ny tú das órdenes a los aviones para separarlos.";

            button_ayuda.Dock = DockStyle.Right;
            button_ayuda.Width = 90;
            button_ayuda.Text = "? Cómo se usa";
            button_ayuda.BackColor = Color.SteelBlue;
            button_ayuda.ForeColor = Color.White;
            button_ayuda.FlatStyle = FlatStyle.Flat;
            button_ayuda.Click += button_ayuda_Click;

            panel_superior.Controls.Add(label_ayuda);
            panel_superior.Controls.Add(button_ayuda);

            // ===== CENTRO: registro de mensajes con colores =====
            listBox_registro.Dock = DockStyle.Fill;
            listBox_registro.BackColor = Color.Black;
            listBox_registro.Font = new Font("Consolas", 10F);
            listBox_registro.BorderStyle = BorderStyle.None;
            listBox_registro.HorizontalScrollbar = true;
            listBox_registro.SelectionMode = SelectionMode.None;       // es solo para leer
            listBox_registro.DrawMode = DrawMode.OwnerDrawFixed;       // nosotros pintamos cada línea (para los colores)
            listBox_registro.ItemHeight = 18;
            listBox_registro.DrawItem += listBox_registro_DrawItem;

            // ===== ABAJO: dos filas para dar órdenes =====
            TableLayoutPanel tabla_inferior = new TableLayoutPanel();
            tabla_inferior.Dock = DockStyle.Bottom;
            tabla_inferior.Height = 86;
            tabla_inferior.ColumnCount = 1;
            tabla_inferior.RowCount = 2;
            tabla_inferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            tabla_inferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tabla_inferior.BackColor = Color.FromArgb(40, 40, 48);

            // Fila 1: ORDEN RÁPIDA con desplegables (no hace falta saber escribir comandos)
            FlowLayoutPanel fila_rapida = new FlowLayoutPanel();
            fila_rapida.Dock = DockStyle.Fill;
            fila_rapida.Padding = new Padding(4, 6, 4, 0);
            fila_rapida.WrapContents = false;

            Label label_orden = new Label();
            label_orden.Text = "Orden rápida:";
            label_orden.ForeColor = Color.White;
            label_orden.AutoSize = true;
            label_orden.Margin = new Padding(3, 7, 3, 0);

            comboBox_vuelo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_vuelo.Width = 95;
            comboBox_vuelo.SelectedIndexChanged += comboBox_vuelo_SelectedIndexChanged;
            comboBox_vuelo.DropDown += comboBox_vuelo_DropDown;

            comboBox_accion.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_accion.Width = 150;
            comboBox_accion.Items.Add("Cambiar velocidad (kt)");
            comboBox_accion.Items.Add("Cambiar nivel (FL)");
            comboBox_accion.SelectedIndex = 0;
            comboBox_accion.SelectedIndexChanged += comboBox_accion_SelectedIndexChanged;

            numericUpDown_valor.Width = 75;
            numericUpDown_valor.Minimum = (decimal)VELOCIDAD_MIN;
            numericUpDown_valor.Maximum = (decimal)VELOCIDAD_MAX;
            numericUpDown_valor.Increment = 10;

            button_ordenRapida.Text = "Enviar orden";
            button_ordenRapida.Width = 100;
            button_ordenRapida.Height = 27;
            button_ordenRapida.BackColor = Color.SeaGreen;
            button_ordenRapida.ForeColor = Color.White;
            button_ordenRapida.FlatStyle = FlatStyle.Flat;
            button_ordenRapida.Click += button_ordenRapida_Click;

            fila_rapida.Controls.Add(label_orden);
            fila_rapida.Controls.Add(comboBox_vuelo);
            fila_rapida.Controls.Add(comboBox_accion);
            fila_rapida.Controls.Add(numericUpDown_valor);
            fila_rapida.Controls.Add(button_ordenRapida);

            // Fila 2: ESCRIBIR la orden como un controlador real + activar/desactivar voz
            Panel fila_texto = new Panel();
            fila_texto.Dock = DockStyle.Fill;
            fila_texto.Padding = new Padding(6, 4, 6, 6);

            textBox_comando.Dock = DockStyle.Fill;
            textBox_comando.Font = new Font("Consolas", 11F);
            textBox_comando.CharacterCasing = CharacterCasing.Upper;   // así ib101 e IB101 son lo mismo
            textBox_comando.KeyDown += textBox_comando_KeyDown;
            textBox_comando.Enter += textBox_comando_Enter;
            textBox_comando.Leave += textBox_comando_Leave;

            button_enviar.Dock = DockStyle.Right;
            button_enviar.Width = 90;
            button_enviar.Text = "Transmitir";
            button_enviar.BackColor = Color.IndianRed;
            button_enviar.ForeColor = Color.White;
            button_enviar.FlatStyle = FlatStyle.Flat;
            button_enviar.Click += button_enviar_Click;

            checkBox_voz.Dock = DockStyle.Right;
            checkBox_voz.Width = 60;
            checkBox_voz.Text = "Voz";
            checkBox_voz.ForeColor = Color.White;
            checkBox_voz.Checked = true;
            checkBox_voz.CheckedChanged += checkBox_voz_CheckedChanged;

            fila_texto.Controls.Add(textBox_comando);
            fila_texto.Controls.Add(checkBox_voz);
            fila_texto.Controls.Add(button_enviar);

            tabla_inferior.Controls.Add(fila_rapida, 0, 0);
            tabla_inferior.Controls.Add(fila_texto, 0, 1);

            // El orden importa con Dock: primero el que ocupa el resto (Fill)
            this.Controls.Add(listBox_registro);
            this.Controls.Add(tabla_inferior);
            this.Controls.Add(panel_superior);

            PonerTextoGuia();
            this.FormClosing += RadioATC_FormClosing;
        }

        // Mensajes iniciales para alguien que nunca ha usado la radio
        private void MostrarBienvenida()
        {
            AgregarLinea("=== BIENVENIDO A LA RADIO ATC ===");
            AgregarLinea("Aquí verás (y oirás) lo que se dicen el controlador y los pilotos.");
            AgregarLinea("");
            AgregarLinea("1. Pulsa PLAY en el simulador.");
            AgregarLinea("2. Si dos aviones se acercan demasiado, saldrá en ROJO: TRAFFIC ALERT.");
            AgregarLinea("3. Para separarlos, da una orden a uno de los dos:");
            AgregarLinea("     - Fácil: elige vuelo, orden y valor abajo y pulsa 'Enviar orden'.");
            AgregarLinea("     - Como un controlador real: escribe IB101 SPEED 150 y pulsa Enter.");
            AgregarLinea("4. El piloto repetirá tu orden para confirmarla (readback).");
            AgregarLinea("");
            AgregarLinea("Colores:  AZUL = controlador   VERDE = piloto   ROJO = alerta");
            AgregarLinea("          AMARILLO = consejo   BLANCO = lo que escribes tú");
            AgregarLinea("");
        }

        // Elige una voz (mejor en inglés) y escribe en el registro qué voz se usa o qué falla
        private void ElegirVozInglesa()
        {
            try
            {
                int numVoces = 0;
                bool inglesEncontrada = false;
                foreach (InstalledVoice v in voz.GetInstalledVoices())
                {
                    if (v.Enabled)
                    {
                        numVoces++;
                        if (!inglesEncontrada && v.VoiceInfo.Culture.TwoLetterISOLanguageName == "en")
                        {
                            voz.SelectVoice(v.VoiceInfo.Name);
                            inglesEncontrada = true;
                        }
                    }
                }
                voz.SetOutputToDefaultAudioDevice();
                voz.Volume = 100;
                voz.Rate = 1;   // un poco más rápido, como en la radio real

                if (numVoces == 0)
                {
                    AgregarLinea("[SISTEMA] No hay voces instaladas en este Windows. La radio funciona solo en texto.");
                }
                else
                {
                    AgregarLinea("[SISTEMA] Voz activa: " + voz.Voice.Name);
                }
            }
            catch (Exception ex)
            {
                AgregarLinea("[SISTEMA] Error de voz: " + ex.Message);
            }
        }

        // Rellena el desplegable con los vuelos actuales (manteniendo el que estaba elegido)
        private void RellenarVuelos()
        {
            string elegido = comboBox_vuelo.SelectedItem as string;
            comboBox_vuelo.Items.Clear();
            for (int i = 0; i < vuelos.GetCount(); i++)
            {
                comboBox_vuelo.Items.Add(vuelos.GetFlightPlan(i).GetId());
            }

            if (elegido != null && comboBox_vuelo.Items.Contains(elegido))
            {
                comboBox_vuelo.SelectedItem = elegido;
            }
            else if (comboBox_vuelo.Items.Count > 0)
            {
                comboBox_vuelo.SelectedIndex = 0;
            }
        }

        // Pone en la casilla numérica el valor actual del vuelo elegido, para que el usuario solo lo ajuste
        private void ActualizarValorSugerido()
        {
            FlightPlan vuelo = BuscarVuelo(comboBox_vuelo.SelectedItem as string);
            if (vuelo == null)
            {
                return;
            }

            double min, max, actual;
            if (comboBox_accion.SelectedIndex == 0)
            {
                min = VELOCIDAD_MIN; max = VELOCIDAD_MAX; actual = vuelo.GetVelocidad();
                numericUpDown_valor.Increment = 10;
            }
            else
            {
                min = FL_MIN; max = FL_MAX; actual = vuelo.GetFlightLevel();
                numericUpDown_valor.Increment = 10;   // de 10 en 10: FL300, FL310...
            }

            numericUpDown_valor.Minimum = (decimal)min;
            numericUpDown_valor.Maximum = (decimal)max;
            numericUpDown_valor.Value = (decimal)Math.Round(Math.Max(min, Math.Min(max, actual)));
        }

        // ---------- MENSAJES ----------

        // Añade una línea al registro y baja hasta ella
        private void AgregarLinea(string texto)
        {
            listBox_registro.Items.Add(texto);
            listBox_registro.TopIndex = listBox_registro.Items.Count - 1;

            // Para que la barra horizontal permita leer las líneas largas
            int ancho = TextRenderer.MeasureText(texto, listBox_registro.Font).Width + 10;
            if (ancho > listBox_registro.HorizontalExtent)
            {
                listBox_registro.HorizontalExtent = ancho;
            }
        }

        // Añade un mensaje de radio al registro y, si la voz está activada, lo lee en voz alta.
        // emisor: "ATC" (el controlador) o el ID del vuelo (el piloto contestando)
        public void Transmitir(string emisor, string mensaje)
        {
            string hora = DateTime.Now.ToString("HH:mm:ss");
            AgregarLinea("[" + hora + "] " + emisor + ": " + mensaje);

            // Si es una alerta de conflicto, ayudamos al usuario: consejo + preseleccionamos el vuelo
            if (mensaje.StartsWith("Traffic alert"))
            {
                AgregarLinea("[CONSEJO] Cambia la velocidad o el nivel (FL) de uno de esos dos vuelos.");
                SeleccionarPrimerVueloDeAlerta(mensaje);
            }

            if (checkBox_voz.Checked)
            {
                try
                {
                    voz.SpeakAsync(mensaje);   // Async: no congela la simulación mientras habla
                }
                catch (Exception ex)
                {
                    AgregarLinea("[SISTEMA] Error de voz: " + ex.Message);
                }
            }
        }

        // "Traffic alert! IB101 and VY202, loss..." -> selecciona IB101 en el desplegable
        private void SeleccionarPrimerVueloDeAlerta(string mensaje)
        {
            int inicio = mensaje.IndexOf("! ");
            int fin = mensaje.IndexOf(" and ");
            if (inicio >= 0 && fin > inicio)
            {
                string id = mensaje.Substring(inicio + 2, fin - inicio - 2);
                RellenarVuelos();
                if (comboBox_vuelo.Items.Contains(id))
                {
                    comboBox_vuelo.SelectedItem = id;
                }
            }
        }

        // Pinta cada línea del registro con su color
        private void listBox_registro_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            string texto = listBox_registro.Items[e.Index].ToString();
            Color color = Color.LightGray;                                       // texto de ayuda

            if (texto.Contains("Traffic alert") || texto.Contains("restricted area"))
                color = Color.OrangeRed;                                         // alertas
            else if (texto.StartsWith("[CONSEJO]"))
                color = Color.Gold;                                              // consejos
            else if (texto.StartsWith("[SISTEMA]"))
                color = Color.Gray;                                              // información técnica
            else if (texto.StartsWith(">"))
                color = Color.White;                                             // lo que escribe el usuario
            else if (texto.Contains("] ATC:"))
                color = Color.DeepSkyBlue;                                       // controlador
            else if (texto.StartsWith("["))
                color = Color.LimeGreen;                                         // pilotos
            else if (texto.StartsWith("==="))
                color = Color.White;                                             // títulos

            e.Graphics.FillRectangle(Brushes.Black, e.Bounds);
            using (SolidBrush pincel = new SolidBrush(color))
            {
                e.Graphics.DrawString(texto, listBox_registro.Font, pincel, e.Bounds.X + 2, e.Bounds.Y + 1);
            }
        }

        // ---------- ÓRDENES ----------

        // Lee el texto escrito, lo interpreta y lo aplica al vuelo correspondiente
        private void ProcesarComando(string texto)
        {
            // Separamos por espacios: "IB101 SPEED 150" -> ["IB101", "SPEED", "150"]
            string[] partes = texto.Trim().ToUpper().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length != 3)
            {
                Transmitir("ATC", "Say again.");
                AgregarLinea("[CONSEJO] Formato: VUELO SPEED VALOR  o  VUELO FL VALOR.  Ej: IB101 SPEED 150");
                return;
            }

            string callsign = partes[0];
            string accion = partes[1];
            string textoValor = partes[2];

            // 1) ¿Existe el vuelo?
            FlightPlan vuelo = BuscarVuelo(callsign);
            if (vuelo == null)
            {
                Transmitir("ATC", "Station calling, " + callsign + " is not on frequency. Say again.");
                AgregarLinea("[CONSEJO] Ese vuelo no existe. Mira los vuelos disponibles en el desplegable de abajo.");
                return;
            }

            // 2) ¿El valor es un número? (acepta 150, 150.5 y 150,5)
            double valor;
            if (!double.TryParse(textoValor.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out valor))
            {
                Transmitir(callsign, "Say again, value not understood.");
                AgregarLinea("[CONSEJO] El último dato debe ser un número. Ej: " + callsign + " SPEED 150");
                return;
            }

            // 3) ¿Qué orden es?
            if (accion == "SPEED" || accion == "SPD" || accion == "VELOCIDAD")
            {
                CambiarVelocidad(vuelo, valor);
            }
            else if (accion == "FL" || accion == "NIVEL")
            {
                CambiarNivel(vuelo, valor);
            }
            else
            {
                Transmitir(callsign, "Say again, instruction not understood.");
                AgregarLinea("[CONSEJO] Las órdenes válidas son SPEED (velocidad) y FL (nivel de vuelo).");
            }
        }

        // Devuelve el vuelo con ese ID, o null si no existe
        private FlightPlan BuscarVuelo(string callsign)
        {
            if (callsign == null)
            {
                return null;
            }

            for (int i = 0; i < vuelos.GetCount(); i++)
            {
                FlightPlan plan = vuelos.GetFlightPlan(i);
                if (plan.GetId().ToUpper() == callsign.ToUpper())
                {
                    return plan;
                }
            }
            return null;
        }

        private void CambiarVelocidad(FlightPlan vuelo, double velocidad)
        {
            if (velocidad < VELOCIDAD_MIN || velocidad > VELOCIDAD_MAX)
            {
                Transmitir(vuelo.GetId(), "Unable, speed must be between " + VELOCIDAD_MIN + " and " + VELOCIDAD_MAX + " knots.");
                return;
            }

            string instruccion = velocidad < vuelo.GetVelocidad() ? "reduce speed" : "increase speed";
            Transmitir("ATC", vuelo.GetId() + ", " + instruccion + " " + velocidad + " knots.");

            vuelo.SetVelocidad(velocidad);
            Transmitir(vuelo.GetId(), "Speed " + velocidad + " knots, " + vuelo.GetId() + ".");   // readback del piloto

            alCambiarVuelo();   // el Simulador actualiza la tabla, el dibujo, etc.
        }

        private void CambiarNivel(FlightPlan vuelo, double nivel)
        {
            if (nivel < FL_MIN || nivel > FL_MAX)
            {
                Transmitir(vuelo.GetId(), "Unable, flight level must be between " + FL_MIN + " and " + FL_MAX + ".");
                return;
            }

            string instruccion = nivel > vuelo.GetFlightLevel() ? "climb" : "descend";
            Transmitir("ATC", vuelo.GetId() + ", " + instruccion + " flight level " + nivel + ".");

            vuelo.SetFlightLevel(nivel);
            Transmitir(vuelo.GetId(), instruccion + " flight level " + nivel + ", " + vuelo.GetId() + ".");

            alCambiarVuelo();
        }

        // ---------- TEXTO GUÍA EN GRIS ----------

        private void PonerTextoGuia()
        {
            if (textBox_comando.Text.Trim() == "")
            {
                mostrandoGuia = true;
                textBox_comando.ForeColor = Color.Gray;
                textBox_comando.Text = TEXTO_GUIA;
            }
        }

        private void textBox_comando_Enter(object sender, EventArgs e)
        {
            if (mostrandoGuia)
            {
                mostrandoGuia = false;
                textBox_comando.Text = "";
                textBox_comando.ForeColor = Color.Black;
            }
        }

        private void textBox_comando_Leave(object sender, EventArgs e)
        {
            PonerTextoGuia();
        }

        // ---------- EVENTOS ----------

        // Orden rápida: construimos el mismo texto que escribiría un controlador y lo procesamos igual
        private void button_ordenRapida_Click(object sender, EventArgs e)
        {
            string id = comboBox_vuelo.SelectedItem as string;
            if (id == null)
            {
                AgregarLinea("[CONSEJO] Primero elige un vuelo en el desplegable.");
                return;
            }

            string accion = comboBox_accion.SelectedIndex == 0 ? "SPEED" : "FL";
            string comando = id + " " + accion + " " + numericUpDown_valor.Value.ToString(CultureInfo.InvariantCulture);

            AgregarLinea("> " + comando);
            ProcesarComando(comando);
        }

        private void button_enviar_Click(object sender, EventArgs e)
        {
            string texto = textBox_comando.Text;
            if (mostrandoGuia || texto.Trim() == "")
            {
                AgregarLinea("[CONSEJO] Escribe una orden, por ejemplo: IB101 SPEED 150");
                return;
            }

            AgregarLinea("> " + texto);
            ProcesarComando(texto);
            textBox_comando.Clear();
            textBox_comando.Focus();
        }

        // Pulsar Enter es lo mismo que pulsar "Transmitir"
        private void textBox_comando_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // evita el "ding" de Windows
                button_enviar_Click(sender, e);
            }
        }

        private void comboBox_vuelo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarValorSugerido();
        }

        private void comboBox_accion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarValorSugerido();
        }

        // Al abrir el desplegable, recargamos los vuelos por si han cambiado
        private void comboBox_vuelo_DropDown(object sender, EventArgs e)
        {
            RellenarVuelos();
        }

        private void button_ayuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "RADIO ATC - CÓMO SE USA\n\n" +
                "Tú eres el controlador aéreo. Tu trabajo es que los aviones no se acerquen demasiado.\n\n" +
                "1. Pulsa PLAY en el simulador.\n" +
                "2. Si dos aviones van a chocar, la radio dirá TRAFFIC ALERT (en rojo).\n" +
                "3. Da una orden a uno de los dos aviones:\n" +
                "     - Cambiar su VELOCIDAD: llegará antes o después al cruce.\n" +
                "     - Cambiar su NIVEL (FL): volará más alto o más bajo que el otro.\n\n" +
                "FORMA FÁCIL: elige vuelo, orden y valor abajo y pulsa 'Enviar orden'.\n" +
                "FORMA PROFESIONAL: escribe la orden y pulsa Enter:\n" +
                "     IB101 SPEED 150   ->  velocidad 150 nudos\n" +
                "     IB101 FL 300      ->  nivel de vuelo 300 (30.000 pies)\n\n" +
                "El piloto repetirá la orden para confirmarla (readback).\n" +
                "Si escribes algo mal, la radio contestará 'Say again' (repita).",
                "Ayuda - Radio ATC", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Si se desactiva la voz, se calla lo que estaba diciendo
        private void checkBox_voz_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox_voz.Checked)
            {
                voz.SpeakAsyncCancelAll();
            }
        }

        // Al cerrar la radio solo la escondemos, para no perder el registro.
        // Se puede volver a abrir desde el menú "Radio ATC" del simulador.
        private void RadioATC_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            else
            {
                voz.SpeakAsyncCancelAll();
                voz.Dispose();
            }
        }
    }
}