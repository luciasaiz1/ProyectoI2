using FlightLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using Windows.Properties;

namespace Windows
{
    public partial class Simulador : Form
    {
        // ATRIBUTOS
        private Estilo estilo = new Estilo();
        private FlightPlanList llistaVuelos;
        private double distanciaSeguridad;
        private double tiempoCiclo;
        private bool conflictoRevisado = false;
        private bool mensajeLlegadaMostrado = false;
        private List<PictureBox> llistaPictures = new List<PictureBox>();
        private Image imagenAvionOriginal;
        private Stack<FlightPlanList> stackVuelos = new Stack<FlightPlanList>();
        private const int TAM_AVION = 25;
        private bool mostrarIds = false;
        private bool mostrarFlightLevels = false;
        private double escala = 1;
        private double maxX = 1;
        private double maxY = 1;
        private List<string> registroCambiosVelocidad = new List<string>();
        private List<ZonaRestringida> zonasRestringidas = new List<ZonaRestringida>();
        private bool vectoringActivo = true;
        private List<string> alertasZonaMostradas = new List<string>();
        private List<string> vuelosDentroDeZona = new List<string>();
        private string usuarioActual;
        private List<string> avisosNoResolubles = new List<string>();
        private bool simulacionActiva = false;
        private bool vistaVertical = false;
        private Image imagenAvionLateral;
        private Image imagenAvionLateralIzquierda;

        private Image imagenFondoHorizontal;
        private Image imagenFondoVertical;
        private Image fondoFondoHorizontal;

        // RADIO ATC
        private RadioATC radio;                                            // ventana de radio (registro + voz + comandos)
        private List<string> conflictosAnunciados = new List<string>();   // parejas de vuelos que la radio ya ha avisado
        //CONSTRUCTOR
        public Simulador(FlightPlanList vuelos, Stack<FlightPlanList> stack, double distancia, double ciclo, string usuario)
        {
            InitializeComponent();
            imagenFondoHorizontal = pictureBox_espacioAereo.Image;
            imagenFondoVertical = Properties.Resources.fondo_vertical;
            fondoFondoHorizontal = pictureBox_espacioAereo.BackgroundImage;
            pictureBox_espacioAereo.MouseClick += pictureBox_espacioAereo_MouseClick;

            dataGridView_vuelos.Columns.Add("col_id", "Vuelo");
            dataGridView_vuelos.Columns.Add("col_FL", "Flight Level");
            dataGridView_vuelos.Columns.Add("col_velocidad", "Velocidad");
            dataGridView_vuelos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.llistaVuelos = vuelos;
            this.distanciaSeguridad = distancia;
            this.tiempoCiclo = ciclo;
            this.stackVuelos = stack;
            this.usuarioActual = usuario;
            this.stackVuelos.Clear();
            this.llistaVuelos.RestartAll();
            imagenAvionOriginal = new Bitmap(Properties.Resources.avion);
            imagenAvionLateral = new Bitmap(Properties.Resources.avion_lateral);
            Bitmap bmpIzquierda = new Bitmap(imagenAvionLateral);
            bmpIzquierda.RotateFlip(RotateFlipType.RotateNoneFlipX);
            imagenAvionLateralIzquierda = bmpIzquierda;
            button_auto.BackgroundImage = estilo.ElegirImagen("play");
            button_mover.BackgroundImage = estilo.ElegirImagen("mover");
            button_deshacer.BackgroundImage = estilo.ElegirImagen("deshacer");
            button_lento.BackgroundImage = estilo.ElegirImagen("lento");
            button_rapido.BackgroundImage = estilo.ElegirImagen("rápido");

            // Radio ATC: se crea aquí y se muestra cuando el simulador ya está en pantalla (evento Shown)
            radio = new RadioATC(llistaVuelos, RadioCambioVuelo);
          
            this.Shown += Simulador_Shown;
            this.zonasRestringidas = new List<ZonaRestringida>(vuelos.GetZonas());

            AplicarVectoringZonas();

            int r = 0;
            while (r < llistaVuelos.GetCount())
            {
                llistaVuelos.GetFlightPlan(r).ReiniciarRutaRecorrida();
                r = r + 1;
            }

            vuelosDentroDeZona.Clear();
            alertasZonaMostradas.Clear();
            CalcularLimitesMundo();
            CalcularEscala();
            MostrarAvionesIniciales();
            RegistrarVuelosDentroDeZona();
            RevisarConflictoInicial();
            ActualizarPanelIzquierdo();
            estilo.AplicarATodo(this);
        }

        // MÉTODOS
        // Comuniacaión entre forms
        // Abre la ventana de información del vuelo al hacer click en el avión 
        private void pic_Click(object sender, EventArgs e)
        {
            PictureBox picClicada = (PictureBox)sender;
            FlightPlan avioSeleccionat = (FlightPlan)picClicada.Tag;
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            InfoVuelo info = new InfoVuelo(avioSeleccionat);
            double velPrevia = avioSeleccionat.GetVelocidad();
            double flPrevio = avioSeleccionat.GetFlightLevelObjetivo();

            if (info.ShowDialog() == DialogResult.OK)
            {
                bool huboCambios = false;
                bool cambioVel = Math.Abs(avioSeleccionat.GetVelocidad() - velPrevia) > 0.005;
                bool cambioFL = avioSeleccionat.GetFlightLevelObjetivo() != flPrevio;

                if (cambioVel)
                {
                    string tel = llistaVuelos.GetTelefonoCompañia(avioSeleccionat.GetCompany());
                    string mail = llistaVuelos.GetCorreoCompañia(avioSeleccionat.GetCompany());
                    registroCambiosVelocidad.Add(
                        "Vuelo: " + avioSeleccionat.GetId() +
                        " | Compañía: " + avioSeleccionat.GetCompany() +
                        " | Teléfono: " + tel +
                        " | Correo: " + mail +
                        " | Velocidad anterior: " + velPrevia.ToString("F2") +
                        " -> Nueva velocidad: " + avioSeleccionat.GetVelocidad().ToString("F2")
                    );
                    huboCambios = true;
                }

                if (cambioFL)
                {
                    // Recolocamos el avión en pantalla (fundamental en vista vertical)
                    ColocarAvion(picClicada, avioSeleccionat);
                    huboCambios = true;
                }

                if (huboCambios)
                {
                    conflictoRevisado = true;
                    ActualizarPanelIzquierdo(); // Actualiza la tabla con el nuevo FL y velocidad
                    DistanciasLabel();          // Recalcula si el cambio de FL ha resuelto o creado conflictos
                    pictureBox_espacioAereo.Invalidate(); // Redibuja colores de círculos y etiquetas FL
                    ComprobarNuevasVelocidades();
                }
                else if (estabaEnAutomatico)
                {
                    reloj.Start();
                }
            }
            else if (estabaEnAutomatico)
            {
                reloj.Start();
            }
        }

        // Estética
        private void Simulador_Paint(object sender, PaintEventArgs e)
        {
            estilo.PintarFondo(e.Graphics, this.ClientRectangle);
        }
        // Tamaño de la simulación
        private void CalcularLimitesMundo()
        {
            maxX = 1;
            maxY = 1;
            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);
                maxX = Math.Max(maxX, Math.Max(plan.GetInitialPosition().GetX(), plan.GetFinalPosition().GetX()));
                maxY = Math.Max(maxY, Math.Max(plan.GetInitialPosition().GetY(), plan.GetFinalPosition().GetY()));
                maxX = Math.Max(maxX, plan.GetCurrentPosition().GetX());
                maxY = Math.Max(maxY, plan.GetCurrentPosition().GetY());
                if (plan.TieneWaypoint())
                {
                    maxX = Math.Max(maxX, plan.GetFinalPosition().GetX());
                    maxY = Math.Max(maxY, plan.GetFinalPosition().GetY());
                }
            }
            for (int z = 0; z < zonasRestringidas.Count; z++)
            {
                maxX = Math.Max(maxX, zonasRestringidas[z].GetCentroX());
                maxY = Math.Max(maxY, zonasRestringidas[z].GetCentroY());
            }
            double margenVisual = Math.Max(5, Math.Max(maxX, maxY) * 0.05);
            double radioSeguridad = distanciaSeguridad / 2.0;
            double margenX = Math.Max(margenVisual, radioSeguridad);
            double margenY = Math.Max(margenVisual, radioSeguridad);

            maxX += margenX;
            maxY += margenY;
        }
        // Calcula la escala de la simulación según el tamaño del espacio aéreo
        private void CalcularEscala()
        {
            double escalaX = pictureBox_espacioAereo.Width / maxX;
            double escalaY = pictureBox_espacioAereo.Height / maxY;
            escala = Math.Min(escalaX, escalaY);
        }
        // Convierte una coordenada en píxeles de pantalla
        private float pixelPantalla(double coordenada)
        {
            return (float)(coordenada * escala); // Devuelve la posición en pixeles funcionando como parámetro
        }
        // Convierte el tamaño visual del avión a las unidades físicas del escenario.

        private float pixelXVertical(double x)
        {
            return pixelPantalla(x);
        }

        // Convierte el Flight Level a una coordenada vertical de pantalla
        private float pixelFLVertical(double flightLevel)
        {
            float margen = 35;
            float alto = pictureBox_espacioAereo.ClientSize.Height - margen * 2;

            if (flightLevel < 70)
            {
                flightLevel = 70;
            }

            if (flightLevel > 600)
            {
                flightLevel = 600;
            }

            return pictureBox_espacioAereo.ClientSize.Height - margen -
                   (float)(flightLevel / 600.0) * alto;
        }
        private double TamañoAvionEnNM()
        {
            return TAM_AVION / escala;
        }
        // La distancia configurada es el espacio libre entre los bordes de dos aviones.
        private double DistanciaSeguridadFisica()
        {
            return distanciaSeguridad + TamañoAvionEnNM();
        }
        private double MargenZonaFisico()
        {
            return distanciaSeguridad + TamañoAvionEnNM() / 2.0 + 0.5;
        }
        // Recalcula la escala si cambiamos el tamaño de la ventana
        private void Simulador_Resize(object sender, EventArgs e)
        {
            CalcularEscala();
            for (int i = 0; i < llistaPictures.Count; i++)
            {
                ColocarAvion(llistaPictures[i], llistaVuelos.GetFlightPlan(i));
            }
            this.Invalidate();
            pictureBox_espacioAereo.Invalidate();
        }
        // Rota la imagen del avión según la dirección del vuelo
        private Bitmap RotarImagen(Image imagen, float angulo)
        {
            Bitmap resultado = new Bitmap(imagen.Width, imagen.Height);

            using (Graphics g = Graphics.FromImage(resultado))
            {
                g.TranslateTransform(imagen.Width / 2f, imagen.Height / 2f);
                g.RotateTransform(angulo);
                g.TranslateTransform(-imagen.Width / 2f, -imagen.Height / 2f);

                g.DrawImage(imagen, new Point(0, 0));
            }

            return resultado;
        }
        // Coloca el avión según la perspectiva seleccionada
        private void ColocarAvion(PictureBox pic, FlightPlan plan)
        {
            Position pos = plan.GetCurrentPosition();

            // Eliminamos la imagen anterior
            if (pic.Image != null)
            {
                pic.Image.Dispose();
            }

            // VISTA VERTICAL
            // VISTA VERTICAL
            if (vistaVertical)
            {
                pic.Size = new Size(TAM_AVION, TAM_AVION);

                Position destinoVertical = plan.GetFinalPosition();

                // Si la X de destino es menor que la X actual, va hacia la izquierda
                if (destinoVertical.GetX() < pos.GetX())
                {
                    pic.Image = new Bitmap(imagenAvionLateralIzquierda);
                }
                else
                {
                    pic.Image = new Bitmap(imagenAvionLateral);
                }

                int x = (int)pixelXVertical(pos.GetX()) - pic.Width / 2;
                int y = (int)pixelFLVertical(plan.GetFlightLevel()) - pic.Height / 2;

                pic.Location = new Point(x, y);

                return;
            }

            // VISTA HORIZONTAL ORIGINAL
            pic.Size = new Size(TAM_AVION, TAM_AVION);

            Position destino = plan.GetFinalPosition();

            double dx = destino.GetX() - pos.GetX();
            double dy = destino.GetY() - pos.GetY();

            float angulo = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);

            Bitmap imagenRotada = RotarImagen(imagenAvionOriginal, angulo);

            pic.Image = imagenRotada;

            int xHorizontal = (int)pixelPantalla(pos.GetX()) - pic.Width / 2;
            int yHorizontal = (int)pixelPantalla(pos.GetY()) - pic.Height / 2;

            pic.Location = new Point(xHorizontal, yHorizontal);
        }
        // Dibuja la trayectoria de un vuelo en el espacio aéreo
        private void Trajectories(FlightPlan plan, Graphics g)
        {
            using (Pen lapiz = new Pen(Color.White, 1))
            {
                Point initial = new Point((int)pixelPantalla(Convert.ToInt32(plan.GetInitialPosition().GetX())), (int)pixelPantalla(Convert.ToInt32(plan.GetInitialPosition().GetY())));
                Point final = new Point((int)pixelPantalla(Convert.ToInt32(plan.GetFinalPosition().GetX())), (int)pixelPantalla(Convert.ToInt32(plan.GetFinalPosition().GetY())));
                g.DrawLine(lapiz, initial, final);
            }
        }
        // Dibuja un círculo alrededor del avión actual para indicar la distancia de seguridad y cambia el color si hay conflicto
        private void SecurityDistance(Graphics g, float centroX, float centroY, float radio, FlightPlan avionActual)
        {
            bool problems = false;
            bool proximidadHorizontal = false;
            int i = 0;

            while (i < llistaVuelos.GetCount())
            {
                FlightPlan otro = llistaVuelos.GetFlightPlan(i);
                if (avionActual != otro && avionActual.Distance(otro) < DistanciaSeguridadFisica())
                {
                    proximidadHorizontal = true;
                    if (avionActual.Conflicto(otro, DistanciaSeguridadFisica()))
                    {
                        problems = true;
                    }
                }
                i++;
            }
            if (problems || EstaDentroDeZona(avionActual))
            {
                using (Pen lapiz = new Pen(Color.Red, 2))
                {
                    g.DrawEllipse(lapiz, centroX - radio, centroY - radio, radio * 2, radio * 2);
                }
            }
            else if (proximidadHorizontal)
            {
                using (Pen lapiz = new Pen(Color.Yellow, 2))
                {
                    g.DrawEllipse(lapiz, centroX - radio, centroY - radio, radio * 2, radio * 2);
                }
            }
            else
            {
                using (Pen lapiz = new Pen(Color.LimeGreen, 1))
                {
                    g.DrawEllipse(lapiz, centroX - radio, centroY - radio, radio * 2, radio * 2);
                }
            }
        }

        // Determina el color del estado de un avión en la vista vertical
        private Color ColorEstadoVertical(FlightPlan plan)
        {
            bool problemas = EstaDentroDeZona(plan);
            bool proximidadHorizontal = false;

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                FlightPlan otro = llistaVuelos.GetFlightPlan(i);

                if (plan != otro &&
                    plan.Distance(otro) < DistanciaSeguridadFisica())
                {
                    proximidadHorizontal = true;

                    if (plan.Conflicto(otro, DistanciaSeguridadFisica()))
                    {
                        problemas = true;
                    }
                }
            }

            if (problemas)
            {
                return Color.Red;
            }

            if (proximidadHorizontal)
            {
                return Color.Yellow;
            }

            return Color.LimeGreen;
        }

        // Dibuja el espacio aéreo desde una perspectiva lateral X-FL
        private void DibujarVistaVertical(Graphics g)
        {
            float ancho = pictureBox_espacioAereo.ClientSize.Width;
            float alto = pictureBox_espacioAereo.ClientSize.Height;

            float margen = 35;

            // 1. DIBUJAR LOS NIVELES DE VUELO
            for (int fl = 0; fl <= 600; fl += 100)
            {
                float y = pixelFLVertical(fl);

                using (Pen lapiz = new Pen(Color.FromArgb(100, 180, 210, 230), 1))
                {
                    lapiz.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawLine(lapiz, 0, y, pixelPantalla(maxX), y);
                }

                string textoFL = "FL" + fl.ToString("D3");

                g.DrawString(
                    textoFL,
                    this.Font,
                    Brushes.White,
                    3,
                    y - 9
                );
            }

            // 2. DIBUJAR REFERENCIAS DEL EJE X (alineadas con la vista horizontal)
            float xMaxPantalla = pixelPantalla(maxX);

            for (int i = 0; i <= 4; i++)
            {
                double valorX = maxX * i / 4.0;
                float x = pixelPantalla(valorX);

                using (Pen lapiz = new Pen(Color.FromArgb(60, 180, 210, 230), 1))
                {
                    lapiz.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawLine(lapiz, x, margen, x, alto - margen);
                }

                string textoX = "X " + valorX.ToString("F0");

                // Evita que la etiqueta del borde izquierdo (0) o derecho (maxX) se corte fuera de pantalla
                float posTextoX = x - 15;
                if (i == 0) posTextoX = 3;
                else if (i == 4) posTextoX = x - 35;

                g.DrawString(
                    textoX,
                    this.Font,
                    Brushes.LightGray,
                    posTextoX,
                    alto - margen + 5
                );
            }

            // 3. DIBUJAR LAS ZONAS RESTRINGIDAS
            for (int z = 0; z < zonasRestringidas.Count; z++)
            {
                ZonaRestringida zona = zonasRestringidas[z];

                float izquierda = pixelXVertical(
                    zona.GetCentroX() - zona.GetRadio()
                );

                float derecha = pixelXVertical(
                    zona.GetCentroX() + zona.GetRadio()
                );

                float arriba = pixelFLVertical(
                    zona.GetFlightLevelMaximo()
                );

                float abajo = pixelFLVertical(
                    zona.GetFlightLevelMinimo()
                );

                RectangleF rectangulo = new RectangleF(
                    izquierda,
                    arriba,
                    derecha - izquierda,
                    abajo - arriba
                );

                using (SolidBrush relleno = new SolidBrush(
                    Color.FromArgb(70, 220, 38, 38)))
                using (Pen borde = new Pen(Color.Red, 2))
                {
                    g.FillRectangle(relleno, rectangulo);
                    g.DrawRectangle(
                        borde,
                        rectangulo.X,
                        rectangulo.Y,
                        rectangulo.Width,
                        rectangulo.Height
                    );
                }

                string nombre = zona.GetNombre();

                string niveles =
                    "FL" + ((int)zona.GetFlightLevelMinimo()).ToString("D3") +
                    " - FL" + ((int)zona.GetFlightLevelMaximo()).ToString("D3");

                SizeF tamNombre = g.MeasureString(nombre, this.Font);
                SizeF tamNiveles = g.MeasureString(niveles, this.Font);

                g.DrawString(
                    nombre,
                    this.Font,
                    Brushes.OrangeRed,
                    rectangulo.X + rectangulo.Width / 2 - tamNombre.Width / 2,
                    rectangulo.Y + rectangulo.Height / 2 - tamNombre.Height
                );

                g.DrawString(
                    niveles,
                    this.Font,
                    Brushes.OrangeRed,
                    rectangulo.X + rectangulo.Width / 2 - tamNiveles.Width / 2,
                    rectangulo.Y + rectangulo.Height / 2
                );
            }

            // 4. DIBUJAR LOS VUELOS
            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);

                Position inicio = plan.GetInitialPosition();
                Position actual = plan.GetCurrentPosition();
                Position destino = plan.GetDestinoFinalOriginal();

                float xInicio = pixelXVertical(inicio.GetX());
                float yInicio = pixelFLVertical(inicio.GetFlightLevel());

                float xActual = pixelXVertical(actual.GetX());
                float yActual = pixelFLVertical(actual.GetFlightLevel());

                float xDestino = pixelXVertical(destino.GetX());
                float yDestino = pixelFLVertical(plan.GetFlightLevelObjetivo());

                // Ruta prevista hacia el destino
                using (Pen lapizDestino = new Pen(
                    Color.FromArgb(120, 200, 200, 200), 1))
                {
                    g.DrawLine(
                        lapizDestino,
                        xActual,
                        yActual,
                        xDestino,
                        yDestino
                    );
                }

                // Ruta recorrida
                List<Position> camino = plan.GetRutaRecorrida();

                for (int j = 0; j < camino.Count - 1; j++)
                {
                    Position p1 = camino[j];
                    Position p2 = camino[j + 1];

                    using (Pen lapizCamino = new Pen(Color.LightSkyBlue, 2))
                    {
                        g.DrawLine(
                            lapizCamino,
                            pixelXVertical(p1.GetX()),
                            pixelFLVertical(p1.GetFlightLevel()),
                            pixelXVertical(p2.GetX()),
                            pixelFLVertical(p2.GetFlightLevel())
                        );
                    }
                }

                // Línea entre origen y destino
                using (Pen lapizRuta = new Pen(Color.White, 1))
                {
                    g.DrawLine(
                        lapizRuta,
                        xInicio,
                        yInicio,
                        xDestino,
                        yDestino
                    );
                }

                // Waypoint de vectoring, si existe
                if (plan.TieneWaypoint())
                {
                    Position wp = plan.GetFinalPosition();

                    float wx = pixelXVertical(wp.GetX());
                    float wy = pixelFLVertical(wp.GetFlightLevel());

                    using (Pen lapizDesvio = new Pen(Color.Yellow, 2))
                    {
                        lapizDesvio.DashStyle =
                            System.Drawing.Drawing2D.DashStyle.Dash;

                        g.DrawLine(
                            lapizDesvio,
                            xActual,
                            yActual,
                            wx,
                            wy
                        );
                    }

                    g.FillEllipse(Brushes.Yellow, wx - 4, wy - 4, 8, 8);
                }

                // Indicador de estado del avión
                Color colorEstado = ColorEstadoVertical(plan);

                using (Pen lapizEstado = new Pen(colorEstado, 2))
                {
                    // Indicador de estado del avión (círculo idéntico al de la vista horizontal)
                    float radio = pixelPantalla(DistanciaSeguridadFisica() / 2);
                    SecurityDistance(g, xActual, yActual, radio, plan);
                }

                // Identificador del avión
                if (mostrarIds)
                {
                    string id = plan.GetId();
                    SizeF tamTexto = g.MeasureString(id, this.Font);

                    g.DrawString(
                        id,
                        this.Font,
                        Brushes.White,
                        xActual - tamTexto.Width / 2,
                        yActual - 28
                    );
                }

                // Flight Level del avión
                if (mostrarFlightLevels)
                {
                    string flightLevel =
                        "FL" + ((int)plan.GetFlightLevel()).ToString("D3");

                    SizeF tamTexto = g.MeasureString(flightLevel, this.Font);

                    g.DrawString(
                        flightLevel,
                        this.Font,
                        Brushes.LightSkyBlue,
                        xActual - tamTexto.Width / 2,
                        yActual + 17
                    );
                }
            }
        }
        // Dibuja en la PictureBox lo anterior 
        private void pictureBox_espacioAereo_Paint(object sender, PaintEventArgs e)
        {
            if (vistaVertical)
            {
                DibujarVistaVertical(e.Graphics);
                return;
            }
            // Dibuja las zonas restringidas
            int z = 0;
            while (z < zonasRestringidas.Count)
            {
                ZonaRestringida zona = zonasRestringidas[z];
                float cx = pixelPantalla(zona.GetCentroX());
                float cy = pixelPantalla(zona.GetCentroY());
                float r = pixelPantalla(zona.GetRadio());

                using (SolidBrush relleno = new SolidBrush(Color.FromArgb(70, 220, 38, 38)))
                using (Pen borde = new Pen(Color.Red, 2))
                {
                    e.Graphics.FillEllipse(relleno, cx - r, cy - r, r * 2, r * 2);
                    e.Graphics.DrawEllipse(borde, cx - r, cy - r, r * 2, r * 2);
                    e.Graphics.DrawString(zona.GetNombre(), this.Font, Brushes.OrangeRed, cx - r, cy - r - 16);

                    string textoFL = "FL" + ((int)zona.GetFlightLevelMinimo()).ToString("D3") + " - FL" + ((int)zona.GetFlightLevelMaximo()).ToString("D3");
                    SizeF tamTextoFL = e.Graphics.MeasureString(textoFL, this.Font);
                    e.Graphics.DrawString(textoFL, this.Font, Brushes.OrangeRed, cx - tamTextoFL.Width / 2, cy - tamTextoFL.Height / 2);
                }

                z = z + 1;
            }

            // Dibuja las trayectorias y la distancia de seguridad de cada avión
            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);
                Trajectories(plan, e.Graphics);

                Position p = plan.GetCurrentPosition();
                SecurityDistance(e.Graphics, pixelPantalla(p.GetX()), pixelPantalla(p.GetY()), pixelPantalla(DistanciaSeguridadFisica() / 2), plan);

                if (mostrarIds)
                {
                    string id = plan.GetId();
                    SizeF tamTexto = e.Graphics.MeasureString(id, this.Font);

                    float x = pixelPantalla(p.GetX()) - tamTexto.Width / 2;
                    float y = pixelPantalla(p.GetY()) - TAM_AVION / 2f - tamTexto.Height;

                    e.Graphics.DrawString(id, this.Font, Brushes.White, x, y);
                }

                if (mostrarFlightLevels)
                {
                    string flightLevel = "FL" + ((int)plan.GetFlightLevel()).ToString("D3");
                    SizeF tamTexto = e.Graphics.MeasureString(flightLevel, this.Font);

                    float x = pixelPantalla(p.GetX()) - tamTexto.Width / 2;
                    float y = pixelPantalla(p.GetY()) + TAM_AVION / 2f;

                    e.Graphics.DrawString(flightLevel, this.Font, Brushes.LightSkyBlue, x, y);
                }

                // Dibuja la ruta recorrida del vuelo
                List<Position> camino = plan.GetRutaRecorrida();
                int pIdx = 0;
                while (pIdx < camino.Count - 1)
                {
                    Position p1 = camino[pIdx];
                    Position p2 = camino[pIdx + 1];
                    using (Pen lapizCamino = new Pen(Color.LightSkyBlue, 2))
                    {
                        e.Graphics.DrawLine(
                            lapizCamino,
                            pixelPantalla(p1.GetX()),
                            pixelPantalla(p1.GetY()),
                            pixelPantalla(p2.GetX()),
                            pixelPantalla(p2.GetY())
                        );
                    }
                    pIdx = pIdx + 1;
                }

                Position pActualRuta = plan.GetCurrentPosition();
                Position pDestFinal = plan.GetDestinoFinalOriginal();
                using (Pen lapizDestino = new Pen(Color.FromArgb(120, 200, 200, 200), 1))
                {
                    e.Graphics.DrawLine(
                        lapizDestino,
                        pixelPantalla(pActualRuta.GetX()),
                        pixelPantalla(pActualRuta.GetY()),
                        pixelPantalla(pDestFinal.GetX()),
                        pixelPantalla(pDestFinal.GetY())
                    );
                }

                if (plan.TieneWaypoint())
                {
                    Position wp = plan.GetFinalPosition();
                    float ax = pixelPantalla(pActualRuta.GetX());
                    float ay = pixelPantalla(pActualRuta.GetY());
                    float wx = pixelPantalla(wp.GetX());
                    float wy = pixelPantalla(wp.GetY());

                    using (Pen lapizDesvio = new Pen(Color.Yellow, 2))
                    {
                        lapizDesvio.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                        e.Graphics.DrawLine(lapizDesvio, ax, ay, wx, wy);
                    }

                    e.Graphics.FillEllipse(Brushes.Yellow, wx - 4, wy - 4, 8, 8);
                    e.Graphics.DrawEllipse(Pens.Black, wx - 4, wy - 4, 8, 8);
                }
            }
        }
        private string TextoNivel(FlightPlan plan)
        {
            string actual = "FL" + ((int)Math.Round(plan.GetFlightLevel())).ToString("D3");

            if (plan.CambiandoNivel())
            {
                string flecha = plan.GetFlightLevelObjetivo() > plan.GetFlightLevel() ? " ↑ " : " ↓ ";
                return actual + flecha + "FL" + ((int)Math.Round(plan.GetFlightLevelObjetivo())).ToString("D3");
            }

            return actual;
        }
        private void button_IDs_Click(object sender, EventArgs e)
        {
            mostrarIds = !mostrarIds;
            if (mostrarIds)
            {
                button_IDs.Text = "Ocultar IDs";
            }
            else
            {
                button_IDs.Text = "Mostrar IDs";
            }
            pictureBox_espacioAereo.Invalidate();
        }
        private void button_FL_Click(object sender, EventArgs e)
        {
            mostrarFlightLevels = !mostrarFlightLevels;
            if (mostrarFlightLevels)
            {
                button_FL.Text = "Ocultar FL";
            }
            else
            {
                button_FL.Text = "Mostrar FL";
            }
            pictureBox_espacioAereo.Invalidate();
        }
        // Muestra los aviones en su posición inicial y los dibuja en el espacio aéreo
        private void MostrarAvionesIniciales()
        {
            llistaPictures.Clear();

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);

                PictureBox pic = new PictureBox();
                pic.Size = new Size(TAM_AVION, TAM_AVION);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.BackColor = Color.Transparent;


                ColocarAvion(pic, plan);

                pictureBox_espacioAereo.Controls.Add(pic);
                pic.BringToFront();

                pic.Cursor = Cursors.Hand;

                pic.Tag = plan; // Guardamos el plan de vuelo en la propiedad Tag del PictureBox para poder acceder a él más tarde
                pic.Click += pic_Click; // Guardamos el evento click para abrir la ventana de información del vuelo al hacer click en el PictureBox

                llistaPictures.Add(pic);
            }
            pictureBox_espacioAereo.Paint += pictureBox_espacioAereo_Paint;
        }
        // Cambia el label de conflicto según la distancia mínima entre vuelos y si hay conflicto o no
        private void DistanciasLabel()
        {
            double minDistanciaGlobal = double.MaxValue;
            List<string> listaConflictos = new List<string>();

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                for (int j = i + 1; j < llistaVuelos.GetCount(); j++)
                {
                    FlightPlan p1 = llistaVuelos.GetFlightPlan(i);
                    FlightPlan p2 = llistaVuelos.GetFlightPlan(j);

                    double dist = p1.Distance(p2);
                    if (dist < minDistanciaGlobal)
                        minDistanciaGlobal = dist;

                    // Usamos Conflicto() en lugar de la matriz con tiempoCiclo
                    if (p1.Conflicto(p2, DistanciaSeguridadFisica()))
                    {
                        listaConflictos.Add(p1.GetId() + " -> " + p2.GetId());
                    }
                }
            }

            if (listaConflictos.Count > 0)
            {
                label_conflictos.Text = "Conflictos: " + string.Join(", ", listaConflictos);
            }
            else
            {
                label_conflictos.Text = "No hay conflictos";
            }
        }

        // Actualiza la tabla con los datos actuales de todos los vuelos
        private void ActualizarTablaVuelos()
        {
            dataGridView_vuelos.Rows.Clear();

            int i = 0;

            while (i < llistaVuelos.GetCount())
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);

                string id = plan.GetId();
                string flightLevel = TextoNivel(plan);
                string velocidad = plan.GetVelocidadReal().ToString("F0") + " kt";
                if (plan.CambiandoVelocidad())
                {
                    string flecha = plan.GetVelocidad() > plan.GetVelocidadReal() ? " ↑ " : " ↓ ";
                    velocidad = velocidad + flecha + plan.GetVelocidad().ToString("F0") + " kt";
                }

                dataGridView_vuelos.Rows.Add(id, flightLevel, velocidad);

                i = i + 1;
            }
        }

        // Actualiza las alertas de conflictos y zonas restringidas
        private void ActualizarAlertas()
        {
            // MIS DATOS
            label_datos.Text =
                "Usuario: " + usuarioActual + "\r\n" +
                "Tiempo de ciclo: " + Math.Round(tiempoCiclo, 2) + " min\r\n" +
                "Distancia de seguridad: " + distanciaSeguridad + " NM";


            // CONFLICTOS ACTUALES
            string textoConflictos = "";

            List<string> conflictosActuales = new List<string>();   // para la radio ATC

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                for (int j = i + 1; j < llistaVuelos.GetCount(); j++)
                {
                    FlightPlan vuelo1 = llistaVuelos.GetFlightPlan(i);
                    FlightPlan vuelo2 = llistaVuelos.GetFlightPlan(j);

                    if (vuelo1.Conflicto(vuelo2, DistanciaSeguridadFisica()))
                    {
                        textoConflictos += vuelo1.GetId() + " y " + vuelo2.GetId() + "\r\n";
                        conflictosActuales.Add(vuelo1.GetId() + " and " + vuelo2.GetId());
                    }
                }
            }

            AnunciarConflictosPorRadio(conflictosActuales);

            // ZONAS RESTRINGIDAS
            string textoZonas = "";
            bool hayVuelosEnZona = false;

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);
                Position posicion = plan.GetCurrentPosition();

                for (int j = 0; j < zonasRestringidas.Count; j++)
                {
                    ZonaRestringida zona = zonasRestringidas[j];

                    if (zona.AfectaFlightLevel(plan.GetFlightLevel()) &&
                        zona.ContienePunto(posicion.GetX(), posicion.GetY(), false))
                    {
                        textoZonas += plan.GetId() + " -> " + zona.GetNombre() + "\r\n";
                        hayVuelosEnZona = true;
                    }
                }
            }

            if (!hayVuelosEnZona)
            {
                textoZonas = "Ningún vuelo dentro de zonas restringidas.";
            }

            label_zonas.Text = textoZonas;
        }

        // Actualiza toda la información del panel izquierdo
        private void ActualizarPanelIzquierdo()
        {
            ActualizarTablaVuelos();
            ActualizarAlertas();
        }

        // Funciones relevantes antes de los movimientos
        // Devuelve un string con los vuelos que entrarán en conflicto según la matriz de conflictos
        private string ObtenerTextoConflictos(bool[,] matriz)
        {
            string vuelosEnConflicto = "";

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                for (int j = i + 1; j < llistaVuelos.GetCount(); j++)
                {
                    if (matriz[i, j])
                    {
                        vuelosEnConflicto += llistaVuelos.GetFlightPlan(i).GetId() + " y " + llistaVuelos.GetFlightPlan(j).GetId() + "\n";
                    }
                }
            }
            return vuelosEnConflicto;
        }
        // Revisar si hay conflicto 
        private bool RevisarConflictoInicial()
        {
            if (conflictoRevisado)
            {
                return false; // Solo se pregunta la primera vez
            }
            conflictoRevisado = true;

            bool[,] matriz = llistaVuelos.ObtenerMatrizConflictos(DistanciaSeguridadFisica(), double.PositiveInfinity);
            string vuelosEnConflicto = ObtenerTextoConflictos(matriz);
            string vuelosEnZonas = ObtenerTextoConflictosZonas();

            if (vuelosEnConflicto == "" && vuelosEnZonas == "")
            {
                return false; // No hay conflictos, no se muestra ningún mensaje
            }

            if (vuelosEnConflicto == "")
            {
                // Solo hay entradas en zonas: no se pueden resolver cambiando velocidades
                MessageBox.Show("Los siguientes vuelos entrarán en una zona restringida:\n\n" + vuelosEnZonas, "Zonas restringidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string mensaje = "Los siguientes vuelos entrarán en conflicto:\n\n" + vuelosEnConflicto;
            if (vuelosEnZonas != "")
            {
                mensaje += "\nAdemás, los siguientes vuelos entrarán en una zona restringida:\n\n" + vuelosEnZonas;
            }
            mensaje += "\n¿Quieres resolver los conflictos entre vuelos?";

            DialogResult respuesta = MessageBox.Show(mensaje, "Conflictos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta == DialogResult.Yes)
            {
                resolverAutomaticamente = true;

                // Guardamos las velocidades antes de resolver los conflictos
                double[] velocidadesAntes = new double[llistaVuelos.GetCount()];
                int k = 0;
                while (k < llistaVuelos.GetCount())
                {
                    velocidadesAntes[k] = llistaVuelos.GetFlightPlan(k).GetVelocidad();
                    k = k + 1;
                }

                bool conflictosResueltos = llistaVuelos.ResolverConflictos(DistanciaSeguridadFisica(), tiempoCiclo);

                // Guardamos los cambios de velocidad en el registro
                int j = 0;
                while (j < llistaVuelos.GetCount())
                {
                    FlightPlan v = llistaVuelos.GetFlightPlan(j);
                    if (v.GetVelocidad() != velocidadesAntes[j])
                    {
                        string tel = llistaVuelos.GetTelefonoCompañia(v.GetCompany());
                        string mail = llistaVuelos.GetCorreoCompañia(v.GetCompany());
                        registroCambiosVelocidad.Add("Vuelo: " + v.GetId() + " | Compañía: " + v.GetCompany() + " | Teléfono: " + tel + " | Correo: " + mail + " | Velocidad anterior: " + velocidadesAntes[j].ToString("F2") + " -> Nueva velocidad: " + v.GetVelocidad().ToString("F2"));
                    }
                    j = j + 1;
                }

                bool[,] matrizDespues = llistaVuelos.ObtenerMatrizConflictos(DistanciaSeguridadFisica(), double.PositiveInfinity);
                string conflictosRestantes = ObtenerTextoConflictos(matrizDespues);
                string zonasRestantes = ObtenerTextoConflictosZonas();

                bool vuelosResueltos = conflictosResueltos && conflictosRestantes == "";

                if (vuelosResueltos && zonasRestantes == "")
                {
                    MessageBox.Show("Todos los conflictos se han resuelto.", "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string aviso;

                    if (vuelosResueltos)
                    {
                        aviso = "Los conflictos entre vuelos se han resuelto.";
                    }
                    else
                    {
                        aviso = "No se han podido resolver todos los conflictos entre vuelos.";
                    }

                    if (zonasRestantes != "")
                    {
                        aviso += "\n\nLos siguientes vuelos seguirán entrando en una zona restringida (esto no se resuelve cambiando velocidades):\n\n" + zonasRestantes;
                    }

                    aviso += "\nLa simulación continuará igual.";

                    MessageBox.Show(aviso, "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return true;
            }

            return false;
        }

        //Comprobamos si el cambio de velocidad elimina el conflicto
        private void ComprobarNuevasVelocidades()
        {
            double dminGlobal = double.MaxValue;
            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                for (int j = i + 1; j < llistaVuelos.GetCount(); j++)
                {
                    FlightPlan vueloA = llistaVuelos.GetFlightPlan(i);

                    FlightPlan vueloB = llistaVuelos.GetFlightPlan(j);

                    double distanciaA = vueloA.DistanciaMinimaTotal(vueloB);

                    double distanciaB = vueloB.DistanciaMinimaTotal(vueloA);

                    double dmin = Math.Min(distanciaA, distanciaB);

                    if (dmin < dminGlobal)
                        dminGlobal = dmin;
                }
            }

            if (llistaVuelos.GetCount() > 1 && dminGlobal < DistanciaSeguridadFisica())
            {
                MessageBox.Show("Con las nuevas velocidades TODAVÍA habrá conflicto. Distancia mínima prevista: " + dminGlobal.ToString("F2") + " NM (seguridad efectiva: " + DistanciaSeguridadFisica().ToString("F2") + " NM)", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string zonasRestantes = ObtenerTextoConflictosZonas();
                string mensaje = "Con las nuevas velocidades ya no habrá conflicto entre vuelos. Distancia mínima prevista: " + dminGlobal.ToString("F2") + " NM (seguridad efectiva: " + DistanciaSeguridadFisica().ToString("F2") + " NM)";

                if (zonasRestantes != "")
                {
                    mensaje += "\n\nPero estos vuelos entrarán en una zona restringida:\n\n" + zonasRestantes;
                    MessageBox.Show(mensaje, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(mensaje, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        // Resuelve los conflictos de velocidad entre vuelos que se anticipa que entrarán en conflicto
        private void ResolverConflictoVelocidad()
        {
            int i = 0;
            while (i < llistaVuelos.GetCount())
            {
                FlightPlan v1 = llistaVuelos.GetFlightPlan(i);

                int j = i + 1;
                while (j < llistaVuelos.GetCount())
                {
                    FlightPlan v2 = llistaVuelos.GetFlightPlan(j);

                    if (v1.AnticiparConflictoConWaypoint(v2, DistanciaSeguridadFisica()))
                    {
                        //Probamos primero de reducir la velocidad del vuelo más rápido; si no se puede, probamos con el otro vuelo
                        if (v1.GetVelocidad() >= v2.GetVelocidad())
                        {
                            bool resuelto = v1.ResolverConflictoConWaypoint(v2, DistanciaSeguridadFisica());
                            if (!resuelto)
                            {
                                v2.ResolverConflictoConWaypoint(v1, DistanciaSeguridadFisica());
                            }
                        }
                        else
                        {
                            bool resuelto = v2.ResolverConflictoConWaypoint(v1, DistanciaSeguridadFisica());
                            if (!resuelto)
                            {
                                v1.ResolverConflictoConWaypoint(v2, DistanciaSeguridadFisica());
                            }
                        }
                    }

                    j = j + 1;
                }

                i = i + 1;
            }
        }
        // Movimiento de los aviones
        // Mueve los aviones según el tiempo de ciclo y actualiza la posición de los PictureBox
        private void button_mover_Click(object sender, EventArgs e)
        {
            bool resolverConflictos = RevisarConflictoInicial();

            if (resolverConflictos)
            {
                ResolverConflictoVelocidad();
            }

            stackVuelos.Push(llistaVuelos.Clone());
            llistaVuelos.Move(tiempoCiclo);

            // Comprobamos si algún vuelo ha entrado en una zona restringida y mostramos un mensaje de alerta si es así
            int m = 0;
            while (m < llistaVuelos.GetCount())
            {
                llistaVuelos.GetFlightPlan(m).ComprobarYActualizarVectoring();
                llistaVuelos.GetFlightPlan(m).RegistrarPosicionActual();
                m = m + 1;
            }
            AplicarVectoringZonas();
            RevisarIncursionesZonas();
            ResolverConflictosSobreLaMarcha(); 

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                ColocarAvion(llistaPictures[i], llistaVuelos.GetFlightPlan(i));
            }
            DistanciasLabel();
            ActualizarPanelIzquierdo();

            // Comprobamos si todos los vuelos han llegado a su destino y desactivamos los botones si es así
            bool todosHanLlegado = true;
            for (int i = 0; i < llistaVuelos.GetCount() && todosHanLlegado; i++)
            {
                if (!llistaVuelos.GetFlightPlan(i).HasArrived())
                {
                    todosHanLlegado = false;
                }
            }
            if (todosHanLlegado && llistaVuelos.GetCount() > 0)
            {
                button_auto.Enabled = false;
                button_mover.Enabled = false;
                reloj.Stop();
                if (!mensajeLlegadaMostrado)
                {
                    mensajeLlegadaMostrado = true;
                    button_auto.BackgroundImage = estilo.ElegirImagen("play");
                    MessageBox.Show("¡Todos los vuelos han llegado a su destino!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            pictureBox_espacioAereo.Invalidate();
        }

        // Mueve los aviones cada tick
        private void reloj_Tick(object sender, EventArgs e)
        {
            reloj.Stop();
            button_mover_Click(sender, e);

            if (simulacionActiva && button_auto.Enabled)
            {
                reloj.Start();
            }
        }

        // Mueve los aviones automáticamente cada tiempo de ciclo
        private void button_auto_Click(object sender, EventArgs e)
        {
            if (!simulacionActiva)
            {
                simulacionActiva = true;
                button_auto.BackgroundImage = estilo.ElegirImagen("pausa");
                button_mover.Enabled = false;

                RevisarConflictoInicial(); 

                if (simulacionActiva)
                {
                    reloj.Interval = 100;
                    reloj.Start();
                }
            }
            else
            {
                simulacionActiva = false;
                button_auto.BackgroundImage = estilo.ElegirImagen("play");
                button_mover.Enabled = true;
                reloj.Stop();
            }
        }
        // Deshacer el último movimiento de los aviones
        private void button_deshacer_Click(object sender, EventArgs e)
        {
            if (stackVuelos.Count == 0 || reloj.Enabled)
            {
                return;
            }

            FlightPlanList estadoAnterior = stackVuelos.Pop();
            llistaVuelos.RestoreFrom(estadoAnterior);

            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                ColocarAvion(llistaPictures[i], llistaVuelos.GetFlightPlan(i));
            }

            button_auto.Enabled = true;
            button_auto.BackgroundImage = estilo.ElegirImagen("play");
            button_mover.Enabled = true;

            DistanciasLabel();
            ActualizarPanelIzquierdo();
            pictureBox_espacioAereo.Invalidate();
        }

        // Otros botones
        // Pregunta si hay conflicto y ofrece solucionarlo 
        private void button_conflicto_Click(object sender, EventArgs e)
        {
            //Si la simulacion automática esta en marcha, la pausamos mientras preguntamos
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            bool[,] matriz = llistaVuelos.ObtenerMatrizConflictos(DistanciaSeguridadFisica(), double.PositiveInfinity);
            bool hayConflictoFuturo = ObtenerTextoConflictos(matriz) != "" || ObtenerTextoConflictosZonas() != "";

            if (hayConflictoFuturo)
            {
                MessageBox.Show("¡ATENCIÓN! Si mantienen su velocidad, algunos vuelos entrarán en conflicto o en una zona restringida.", "Anticipar conflicto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                conflictoRevisado = false;
                RevisarConflictoInicial();   // muestra el detalle
            }
            else
            {
                MessageBox.Show("Ningún vuelo entrará en conflicto ni en una zona restringida con las velocidades actuales.", "Anticipar conflicto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            //Si estaba en automático, seguimos
            if (estabaEnAutomatico)
            {
                reloj.Start();
            }
        }
        // Muestra los datos de los vuelos en un DataGridView
        private void button_datos_Click(object sender, EventArgs e)
        {
            // Pausamos la simulacion automatica mientras miramos los datos
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            DatosVuelos form = new DatosVuelos(llistaVuelos);
            form.ShowDialog();

            // Si estaba en automático, seguimos
            if (estabaEnAutomatico)
            {
                reloj.Start();
            }
        }
        private void button_compañias_Click(object sender, EventArgs e)
        {
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            DatosCompañias form = new DatosCompañias(llistaVuelos);
            form.ShowDialog();

            // Si estaba en automático, seguimos
            if (estabaEnAutomatico)
            {
                reloj.Start();
            }
        }
        // Resetea la simulación a su estado inicial
        private void button_reset_Click(object sender, EventArgs e)
        {
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            DialogResult result = MessageBox.Show("Estás seguro de que quieres reiniciar la simulación? (Perderás todos los cambios aplicados)", "Reiniciar simulación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                if (estabaEnAutomatico)
                {
                    reloj.Start();
                }
                return;
            }

            ReiniciarSimulacion();
        }

        // Guardar estado actual de la simulación en un fichero en cualquier momento de la simulación (última posición de los vuelos)
        private void button_estadoActual_Click(object sender, EventArgs e)
        {
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Text Files (*.txt)|*.txt";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Guardar el estado actual de la simulación
                    FlightPlanList llistaTemporal = new FlightPlanList();

                    for (int i = 0; i < llistaVuelos.GetCount(); i++)
                    {
                        // Cogemos los datos del plan original para crear un nuevo FlightPlan con la posición actual como punto de inicio
                        FlightPlan planOriginal = llistaVuelos.GetFlightPlan(i);
                        string id = planOriginal.GetId();
                        double xActual = planOriginal.GetCurrentPosition().GetX();
                        double yActual = planOriginal.GetCurrentPosition().GetY();
                        // Guardamos el destino REAL (no el waypoint de desvío): al cargar, el vectoring se recalcula con las zonas
                        double xFinal = planOriginal.GetDestinoFinalOriginal().GetX();
                        double yFinal = planOriginal.GetDestinoFinalOriginal().GetY();
                        double flightLevel = planOriginal.GetFlightLevel();
                        double velocitat = planOriginal.GetVelocidad();
                        string companyia = planOriginal.GetCompany();

                        FlightPlan planActualitzat = new FlightPlan(id, xActual, yActual, xFinal, yFinal, flightLevel, velocitat, companyia);

                        llistaTemporal.AddFlightPlan(planActualitzat);
                    }

                    llistaTemporal.GuardarEnFichero(saveFile.FileName, zonasRestringidas);

                    MessageBox.Show("¡Estado de la simulación guardado correctamente en la última posición!");
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al guardar el fichero");
                }
            }

            if (estabaEnAutomatico)
                reloj.Start();
        }

        // Cierra el simulador
        private void button_volver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button_exportarCambios_Click(object sender, EventArgs e)
        {
            if (registroCambiosVelocidad.Count == 0)
            {
                MessageBox.Show("No hay cambios de velocidad registrados para exportar.", "Exportar cambios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Preguntamos si el usuario quiere exportar los cambios de velocidad a un archivo de texto, PDF o ambos
            // Sí = Solo .txt | No = Solo .pdf | Cancelar = Ambas cosas
            DialogResult opcion = MessageBox.Show(
                "¿En qué formato quieres exportar los cambios de velocidad?\n\n" +
                "• SÍ: Solo fichero de texto (.txt)\n" +
                "• NO: Solo documento PDF (.pdf)\n" +
                "• CANCELAR: Ambas cosas (.txt y .pdf)",
                "Formato de exportación",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            bool exportarTxt = false;
            bool exportarPdf = false;

            if (opcion == DialogResult.Yes)
            {
                exportarTxt = true;
            }
            else if (opcion == DialogResult.No)
            {
                exportarPdf = true;
            }
            else if (opcion == DialogResult.Cancel)
            {
                exportarTxt = true;
                exportarPdf = true;
            }
            else
            {
                return;
            }

            string mensajesExito = "";

            if (exportarTxt)
            {
                SaveFileDialog saveTxt = new SaveFileDialog();
                saveTxt.Title = "Guardar informe en formato TXT";
                saveTxt.Filter = "Text Files (*.txt)|*.txt";
                saveTxt.FileName = "cambios_velocidad.txt";

                if (saveTxt.ShowDialog() == DialogResult.OK)
                {
                    ExportarInformeTxt(saveTxt.FileName);
                    mensajesExito = mensajesExito + "- TXT guardado en: " + saveTxt.FileName + "\n";
                }
            }

            if (exportarPdf)
            {
                SaveFileDialog savePdf = new SaveFileDialog();
                savePdf.Title = "Guardar informe en formato PDF";
                savePdf.Filter = "PDF Files (*.pdf)|*.pdf";
                savePdf.FileName = "cambios_velocidad.pdf";

                if (savePdf.ShowDialog() == DialogResult.OK)
                {
                    ExportarInformePdf(savePdf.FileName);
                    mensajesExito = mensajesExito + "- PDF guardado en: " + savePdf.FileName + "\n";
                }
            }

            if (mensajesExito != "")
            {
                MessageBox.Show("Exportación completada:\n\n" + mensajesExito, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Exporta el informe de cambios de velocidad a un archivo de texto
        private void ExportarInformeTxt(string rutaArchivo)
        {
            StreamWriter sw = new StreamWriter(rutaArchivo);
            sw.WriteLine("INFORME DE CAMBIOS DE VELOCIDAD POR CONFLICTO");
            sw.WriteLine("==============================================");

            int i = 0;
            while (i < registroCambiosVelocidad.Count)
            {
                sw.WriteLine(registroCambiosVelocidad[i]);
                i = i + 1;
            }

            sw.Close();
        }

        // Exporta el informe de cambios de velocidad a un archivo PDF
        private void ExportarInformePdf(string rutaArchivo)
        {
            List<string> lineas = new List<string>();
            lineas.Add("INFORME DE CAMBIOS DE VELOCIDAD POR CONFLICTO");
            lineas.Add("==============================================");

            int i = 0;
            while (i < registroCambiosVelocidad.Count)
            {
                string registro = registroCambiosVelocidad[i];
                int marcadorVel = registro.IndexOf(" | Velocidad anterior:");

                if (marcadorVel > 0)
                {
                    string parteContacto = registro.Substring(0, marcadorVel);
                    string parteVelocidad = "   " + registro.Substring(marcadorVel + 3);
                    lineas.Add(EscaparTextoPdf(parteContacto));
                    lineas.Add(EscaparTextoPdf(parteVelocidad));
                }
                else
                {
                    lineas.Add(EscaparTextoPdf(registro));
                }

                lineas.Add("");
                i = i + 1;
            }

            System.Text.StringBuilder streamContenido = new System.Text.StringBuilder();
            streamContenido.AppendLine("BT");
            streamContenido.AppendLine("/F1 9 Tf");
            streamContenido.AppendLine("30 755 Td");
            streamContenido.AppendLine("12 TL");

            int j = 0;
            while (j < lineas.Count)
            {
                if (j == 0)
                {
                    streamContenido.AppendLine("(" + lineas[j] + ") Tj");
                }
                else
                {
                    streamContenido.AppendLine("T* (" + lineas[j] + ") Tj");
                }
                j = j + 1;
            }

            streamContenido.AppendLine("ET");

            string contenidoStream = streamContenido.ToString();
            int longitudStream = System.Text.Encoding.ASCII.GetByteCount(contenidoStream);

            System.Text.StringBuilder pdf = new System.Text.StringBuilder();
            List<int> offsets = new List<int>();

            pdf.Append("%PDF-1.4\n");

            offsets.Add(pdf.Length);
            pdf.Append("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

            offsets.Add(pdf.Length);
            pdf.Append("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

            offsets.Add(pdf.Length);
            pdf.Append("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>\nendobj\n");

            offsets.Add(pdf.Length);
            pdf.Append("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>\nendobj\n");

            offsets.Add(pdf.Length);
            pdf.Append("5 0 obj\n<< /Length " + longitudStream + " >>\nstream\n");
            pdf.Append(contenidoStream);
            pdf.Append("endstream\nendobj\n");

            int offsetXref = pdf.Length;
            pdf.Append("xref\n");
            pdf.Append("0 " + (offsets.Count + 1) + "\n");
            pdf.Append("0000000000 65535 f \n");

            int k = 0;
            while (k < offsets.Count)
            {
                pdf.Append(offsets[k].ToString("D10") + " 00000 n \n");
                k = k + 1;
            }

            pdf.Append("trailer\n");
            pdf.Append("<< /Size " + (offsets.Count + 1) + " /Root 1 0 R >>\n");
            pdf.Append("startxref\n");
            pdf.Append(offsetXref + "\n");
            pdf.Append("%%EOF");

            File.WriteAllText(rutaArchivo, pdf.ToString(), System.Text.Encoding.ASCII);
        }

        private string EscaparTextoPdf(string texto)
        {
            if (texto == null)
            {
                return "";
            }

            // Escapamos los caracteres especiales para que el texto sea válido en un PDF
            string limpio = texto
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)")
                .Replace("á", "a").Replace("à", "a").Replace("ä", "a").Replace("â", "a")
                .Replace("é", "e").Replace("è", "e").Replace("ë", "e").Replace("ê", "e")
                .Replace("í", "i").Replace("ì", "i").Replace("ï", "i").Replace("î", "i")
                .Replace("ó", "o").Replace("ò", "o").Replace("ö", "o").Replace("ô", "o")
                .Replace("ú", "u").Replace("ù", "u").Replace("ü", "u").Replace("û", "u")
                .Replace("ñ", "n").Replace("ç", "c")
                .Replace("Á", "A").Replace("À", "A").Replace("Ä", "A").Replace("Â", "A")
                .Replace("É", "E").Replace("È", "E").Replace("Ë", "E").Replace("Ê", "E")
                .Replace("Í", "I").Replace("Ì", "I").Replace("Ï", "I").Replace("Î", "I")
                .Replace("Ó", "O").Replace("Ò", "O").Replace("Ö", "O").Replace("Ô", "O")
                .Replace("Ú", "U").Replace("Ù", "U").Replace("Ü", "U").Replace("Û", "U")
                .Replace("Ñ", "N").Replace("Ç", "C");

            return limpio;
        }

        // Aplica el vectoring a los vuelos que interceptan una zona restringida
        private void AplicarVectoringZonas()
        {
            AplicarVectoringZonas(llistaVuelos);
        }

        private void AplicarVectoringZonas(FlightPlanList lista)
        {
            if (!vectoringActivo)
            {
                return;
            }

            int i = 0;
            while (i < lista.GetCount())
            {
                FlightPlan plan = lista.GetFlightPlan(i);

                // Si el vuelo ya está siguiendo un waypoint de desvío, no lo recalculamos en cada ciclo
                if (plan.TieneWaypoint())
                {
                    i = i + 1;
                    continue;
                }

                Position actual = plan.GetCurrentPosition();
                Position objetivoActual = plan.GetFinalPosition();
                Position destinoFinal = plan.GetDestinoFinalOriginal();

                // Lista solo con las zonas que afectan al FL de este vuelo
                List<ZonaRestringida> zonasAfectan = new List<ZonaRestringida>();
                int k = 0;
                while (k < zonasRestringidas.Count)
                {
                    if (zonasRestringidas[k].AfectaFlightLevel(plan.GetFlightLevel()))
                    {
                        zonasAfectan.Add(zonasRestringidas[k]);
                    }
                    k = k + 1;
                }

                ZonaRestringida zonaMasCercana = null;
                double menorDistanciaZona = double.MaxValue;

                int z = 0;
                while (z < zonasAfectan.Count)
                {
                    ZonaRestringida zona = zonasAfectan[z];

                    double margenZona = MargenZonaFisico();
                    bool cruzaTramoActual = zona.InterceptaSegmento(actual.GetX(), actual.GetY(), objetivoActual.GetX(), objetivoActual.GetY(), margenZona);
                    bool cruzaDestinoFinal = zona.InterceptaSegmento(actual.GetX(), actual.GetY(), destinoFinal.GetX(), destinoFinal.GetY(), margenZona);

                    if (cruzaTramoActual || cruzaDestinoFinal)
                    {
                        double dxZona = zona.GetCentroX() - actual.GetX();
                        double dyZona = zona.GetCentroY() - actual.GetY();
                        double distZona = Math.Sqrt(dxZona * dxZona + dyZona * dyZona);

                        if (distZona < menorDistanciaZona)
                        {
                            menorDistanciaZona = distZona;
                            zonaMasCercana = zona;
                        }
                    }

                    z = z + 1;
                }

                if (zonaMasCercana != null)
                {
                    double margenFL = 20;
                    double flSuperior = zonaMasCercana.GetFlightLevelMaximo() + margenFL;
                    double flInferior = zonaMasCercana.GetFlightLevelMinimo() - margenFL;

                    Position puntoEscape;

                    // 1. Si puede esquivarla por arriba o por abajo (dentro de FL000 - FL600)
                    if (flSuperior <= 600 || flInferior >= 70)
                    {
                        double flEvasion = (flSuperior <= 600) ? flSuperior : flInferior;

                        double dx = destinoFinal.GetX() - actual.GetX();
                        double dy = destinoFinal.GetY() - actual.GetY();
                        double distTotal = Math.Sqrt(dx * dx + dy * dy);

                        // Calculamos el punto de salida justo después de cruzar la zona en X, Y
                        double distCentro = Math.Sqrt(
                            Math.Pow(zonaMasCercana.GetCentroX() - actual.GetX(), 2) +
                            Math.Pow(zonaMasCercana.GetCentroY() - actual.GetY(), 2)
                        );
                        double distSalida = Math.Min(distTotal, distCentro + zonaMasCercana.GetRadio() + MargenZonaFisico());

                        double wpX = distTotal > 0.0001 ? actual.GetX() + (dx / distTotal) * distSalida : actual.GetX();
                        double wpY = distTotal > 0.0001 ? actual.GetY() + (dy / distTotal) * distSalida : actual.GetY();

                        puntoEscape = new Position(wpX, wpY, flEvasion * 100.0);
                        plan.SetFL(flEvasion);
                    }
                    else
                    {
                        // 2. Si ocupa todo el espacio vertical (FL000 - FL600), rodea horizontalmente manteniendo su FL actual
                        puntoEscape = zonaMasCercana.CalcularPuntoVectoring(
                            actual.GetX(),
                            actual.GetY(),
                            destinoFinal.GetX(),
                            destinoFinal.GetY(),
                            zonasAfectan,
                            MargenZonaFisico()
                        );
                        puntoEscape.SetFL(plan.GetFlightLevel());
                    }

                    plan.AsignarVectoring(puntoEscape);
                }

                i = i + 1;
            }
        }

        private string ObtenerTextoConflictosZonas()
        {
            string texto = "";
            List<string> yaIncluidos = new List<string>();

            FlightPlanList copia = llistaVuelos.Clone();   // la simulación real no se toca

            int ciclos = 0;
            bool terminado = false;

            while (!terminado && ciclos < 5000)
            {
                // Mismo criterio que RevisarIncursionesZonas: posición dentro del radio de una zona que afecta a su FL
                int i = 0;
                while (i < copia.GetCount())
                {
                    FlightPlan plan = copia.GetFlightPlan(i);
                    Position pos = plan.GetCurrentPosition();

                    int z = 0;
                    while (z < zonasRestringidas.Count)
                    {
                        ZonaRestringida zona = zonasRestringidas[z];

                        if (zona.AfectaFlightLevel(plan.GetFlightLevel()) && zona.ContienePunto(pos.GetX(), pos.GetY(), false))
                        {
                            string clave = plan.GetId() + "_" + zona.GetNombre();
                            if (!yaIncluidos.Contains(clave))
                            {
                                yaIncluidos.Add(clave);
                                texto += plan.GetId() + " y " + zona.GetNombre() + "\n";
                            }
                        }
                        z = z + 1;
                    }
                    i = i + 1;
                }

                // Un ciclo, igual que en button_mover_Click
                copia.Move(tiempoCiclo);

                int k = 0;
                while (k < copia.GetCount())
                {
                    copia.GetFlightPlan(k).ComprobarYActualizarVectoring();
                    k = k + 1;
                }

                AplicarVectoringZonas(copia);

                terminado = true;
                int m = 0;
                while (m < copia.GetCount())
                {
                    if (!copia.GetFlightPlan(m).HasArrived())
                    {
                        terminado = false;
                    }
                    m = m + 1;
                }

                ciclos = ciclos + 1;
            }

            return texto;
        }

        // Revisa si algún vuelo ha entrado en una zona restringida y muestra un mensaje de alerta si es así

        private void RevisarIncursionesZonas()
        {
            if (zonasRestringidas == null || zonasRestringidas.Count == 0)
            {
                vuelosDentroDeZona.Clear();
                alertasZonaMostradas.Clear();
                return;
            }

            int i = 0;
            while (i < llistaVuelos.GetCount())
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);
                Position actual = plan.GetCurrentPosition();

                int z = 0;
                while (z < zonasRestringidas.Count)
                {
                    ZonaRestringida zona = zonasRestringidas[z];
                    string clave = plan.GetId() + "_" + zona.GetNombre();

                    bool afectaNivel = zona.AfectaFlightLevel(plan.GetFlightLevel());
                    bool dentro = afectaNivel && zona.ContienePunto(actual.GetX(), actual.GetY(), false);
                    bool estabaDentro = vuelosDentroDeZona.Contains(clave);

                    // ¿Ha atravesado la zona entre el ciclo anterior y este sin quedar dentro al final?
                    bool atraveso = false;
                    List<Position> camino = plan.GetRutaRecorrida();
                    if (!dentro && !estabaDentro && zona.AfectaFlightLevel(plan.GetFlightLevel()) && camino.Count >= 2)
                    {
                        Position anterior = camino[camino.Count - 2];
                        double soloRadio = -(zona.GetRadioEfectivo() - zona.GetRadio());   // margen negativo: solo cuenta el radio de la zona
                        atraveso = zona.InterceptaSegmento(anterior.GetX(), anterior.GetY(), actual.GetX(), actual.GetY(), soloRadio);
                    }

                    if (dentro)
                    {
                        if (!estabaDentro)
                        {
                            vuelosDentroDeZona.Add(clave);
                        }

                        if (!alertasZonaMostradas.Contains(clave))
                        {
                            alertasZonaMostradas.Add(clave);

                            if (radio != null)
                            {
                                radio.Transmitir("ATC", plan.GetId() + ", you are inside restricted area " + zona.GetNombre() + ". Leave the area immediately.");
                            } 

                            MessageBox.Show("¡ALERTA DE ZONA RESTRINGIDA!\n\n" + "El vuelo " + plan.GetId() + " (" + plan.GetCompany() + ") ha entrado en la zona " + zona.GetNombre() + ".", "Incursión en zona restringida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else if (estabaDentro)
                    {

                        vuelosDentroDeZona.Remove(clave);
                        MessageBox.Show("El vuelo " + plan.GetId() + " (" + plan.GetCompany() + ") ha salido de la zona " + zona.GetNombre() + ".", "Salida de zona restringida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (atraveso && !alertasZonaMostradas.Contains(clave))
                    {
                        alertasZonaMostradas.Add(clave);
                        MessageBox.Show("¡ALERTA DE ZONA RESTRINGIDA!\n\nEl vuelo " + plan.GetId() + " (" + plan.GetCompany() + ") ha atravesado la zona " + zona.GetNombre() + " entre dos ciclos.", "Incursión en zona restringida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    z = z + 1;
                }

                i = i + 1;
            }
        }

        // Resuelve los conflictos de velocidad entre vuelos que se anticipa que entrarán en conflicto
        private void ResolverConflictosSobreLaMarcha()
        {
            if (!resolverAutomaticamente)
            {
                return;
            }

            bool[,] matriz = llistaVuelos.ObtenerMatrizConflictos(DistanciaSeguridadFisica(), double.PositiveInfinity);
            if (ObtenerTextoConflictos(matriz) == "")
            {
                return;
            }

            double[] velocidadesAntes = new double[llistaVuelos.GetCount()];
            for (int k = 0; k < llistaVuelos.GetCount(); k++)
            {
                velocidadesAntes[k] = llistaVuelos.GetFlightPlan(k).GetVelocidad();
            }

            llistaVuelos.ResolverConflictos(DistanciaSeguridadFisica(), tiempoCiclo);

            for (int j = 0; j < llistaVuelos.GetCount(); j++)
            {
                FlightPlan v = llistaVuelos.GetFlightPlan(j);
                if (v.GetVelocidad() != velocidadesAntes[j])
                {
                    string tel = llistaVuelos.GetTelefonoCompañia(v.GetCompany());
                    string mail = llistaVuelos.GetCorreoCompañia(v.GetCompany());
                    registroCambiosVelocidad.Add("Vuelo: " + v.GetId() + " | Compañía: " + v.GetCompany() + " | Teléfono: " + tel + " | Correo: " + mail + " | Velocidad anterior: " + velocidadesAntes[j].ToString("F2") + " -> Nueva velocidad: " + v.GetVelocidad().ToString("F2"));
                }
            }

            // Si aún quedan conflictos, se avisa una sola vez por pareja
            bool[,] matrizDespues = llistaVuelos.ObtenerMatrizConflictos(DistanciaSeguridadFisica(), double.PositiveInfinity);
            string restantes = ObtenerTextoConflictos(matrizDespues);

            if (restantes != "")
            {
                string nuevos = "";
                string[] lineas = restantes.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int l = 0; l < lineas.Length; l++)
                {
                    string linea = lineas[l].Trim();
                    if (linea != "" && !avisosNoResolubles.Contains(linea))
                    {
                        avisosNoResolubles.Add(linea);
                        nuevos += linea + "\n";
                    }
                }

                if (nuevos != "")
                {
                    MessageBox.Show("No se ha podido evitar el conflicto entre estos vuelos cambiando solo la velocidad:\n\n" + nuevos, "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private bool resolverAutomaticamente = false;
        // Las rutas pueden cambiar durante la simulación (waypoints nuevos o desplazados),
        // así que se vuelve a comprobar y resolver tras cada movimiento
        private void button_zonas_Click(object sender, EventArgs e)
        {
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            InfoZonasRestringidas form = new InfoZonasRestringidas(zonasRestringidas, maxX, maxY);
            form.ShowDialog();

            if (form.HayCambios())
            {
                ReiniciarSimulacion();
            }
            else if (estabaEnAutomatico)
            {
                reloj.Start();
            }
        }
        private void pictureBox_espacioAereo_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            // Si estamos en vista vertical, seleccionamos la zona
            // utilizando su posición X y su intervalo de Flight Level
            if (vistaVertical)
            {
                float margen = 35;

                double anchoUtil =
                    pictureBox_espacioAereo.ClientSize.Width - margen * 2;

                double altoUtil =
                    pictureBox_espacioAereo.ClientSize.Height - margen * 2;

                double x1 = (e.X - margen) / anchoUtil * maxX;

                double flightLevel =
                    (pictureBox_espacioAereo.ClientSize.Height - margen - e.Y)
                    / altoUtil * 600.0;

                ZonaRestringida zonaClicada1 = null;

                double mejorDistancia1 = double.MaxValue;

                for (int z1 = 0; z1 < zonasRestringidas.Count; z1++)
                {
                    ZonaRestringida zona = zonasRestringidas[z1];

                    bool dentroX =
                        x1 >= zona.GetCentroX() - zona.GetRadio() &&
                        x1 <= zona.GetCentroX() + zona.GetRadio();

                    bool dentroFL =
                        flightLevel >= zona.GetFlightLevelMinimo() &&
                        flightLevel <= zona.GetFlightLevelMaximo();

                    if (dentroX && dentroFL)
                    {
                        double distancia =
                            Math.Abs(x1 - zona.GetCentroX());

                        if (distancia < mejorDistancia1)
                        {
                            mejorDistancia1 = distancia;
                            zonaClicada1 = zona;
                        }
                    }
                }

                if (zonaClicada1 != null)
                {
                    AbrirEditorZona(zonaClicada1);
                }

                return;
            }

            // De píxeles de pantalla a coordenadas del espacio aéreo
            double x = e.X / escala;
            double y = e.Y / escala;

            // Si hay zonas solapadas, se elige la de centro más cercano al clic
            ZonaRestringida zonaClicada = null;
            double mejorDistancia = double.MaxValue;

            int z = 0;
            while (z < zonasRestringidas.Count)
            {
                ZonaRestringida zona = zonasRestringidas[z];
                if (zona.ContienePunto(x, y, false))
                {
                    double dx = x - zona.GetCentroX();
                    double dy = y - zona.GetCentroY();
                    double distancia = Math.Sqrt(dx * dx + dy * dy);
                    if (distancia < mejorDistancia)
                    {
                        mejorDistancia = distancia;
                        zonaClicada = zona;
                    }
                }
                z = z + 1;
            }

            if (zonaClicada != null)
            {
                AbrirEditorZona(zonaClicada);
            }
        }

        // Abre el editor. zonaOriginal == null -> crear zona nueva
        private void AbrirEditorZona(ZonaRestringida zonaOriginal)
        {
            bool estabaEnAutomatico = reloj.Enabled;
            reloj.Stop();

            bool huboCambios = false;
            InfoZonasRestringidasCambiar editor = new InfoZonasRestringidasCambiar(zonaOriginal, zonasRestringidas, maxX, maxY);   // o el nombre de tu form

            if (editor.ShowDialog() == DialogResult.OK)
            {
                if (zonaOriginal == null)
                {
                    zonasRestringidas.Add(editor.GetZona());
                }
                else
                {
                    int indice = zonasRestringidas.IndexOf(zonaOriginal);

                    if (editor.EliminarSolicitada())
                    {
                        zonasRestringidas.RemoveAt(indice);
                    }
                    else
                    {
                        zonasRestringidas[indice] = editor.GetZona();
                    }
                }
                huboCambios = true;
            }

            if (huboCambios)
            {
                ReiniciarSimulacion();   // el reloj se queda parado, como al pulsar Reiniciar
            }
            else if (estabaEnAutomatico)
            {
                reloj.Start();
            }
        }

        // RADIO ATC

        // Cuando el simulador aparece en pantalla, abrimos la radio a su lado
        private void Simulador_Shown(object sender, EventArgs e)
        {
            AbrirRadio();
            ActualizarAlertas();   // por si ya hay conflictos en la posición inicial
        }

        // Muestra la ventana de radio en la esquina inferior derecha del simulador
        private void AbrirRadio()
        {
            if (!radio.Visible)
            {
                radio.Location = new Point(this.Right - radio.Width - 20, this.Bottom - radio.Height - 20);
                radio.Show(this);   // "this" = la radio pertenece al simulador y se cierra con él
            }
            radio.BringToFront();
        }

        // Menú "Radio ATC": vuelve a abrir la radio si el usuario la había cerrado
        private void radioATCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirRadio();
        }

        // La radio llama a este método cuando un comando cambia la velocidad o el nivel de un vuelo
        private void RadioCambioVuelo()
        {
            DistanciasLabel();
            ActualizarPanelIzquierdo();
            pictureBox_espacioAereo.Invalidate();
        }

        // Compara los conflictos de ahora con los que la radio ya había avisado:
        // - conflicto nuevo          -> "Traffic alert"
        // - conflicto que ya no está -> "Clear of conflict"
        // Así cada conflicto se anuncia una sola vez, no en cada ciclo.
        private void AnunciarConflictosPorRadio(List<string> conflictosActuales)
        {
            if (radio == null)
            {
                return;
            }

            foreach (string pareja in conflictosActuales)
            {
                if (!conflictosAnunciados.Contains(pareja))
                {
                    conflictosAnunciados.Add(pareja);
                    radio.Transmitir("ATC", "Traffic alert! " + pareja + ", loss of separation.");
                }
            }

            // Recorremos hacia atrás porque vamos borrando elementos de la lista
            for (int i = conflictosAnunciados.Count - 1; i >= 0; i--)
            {
                if (!conflictosActuales.Contains(conflictosAnunciados[i]))
                {
                    radio.Transmitir("ATC", conflictosAnunciados[i] + ", clear of conflict.");
                    conflictosAnunciados.RemoveAt(i);
                }
            }
        }
        // Reinicia la simulación al estado inicial (sin pedir confirmación)
        private void ReiniciarSimulacion()
        {
            reloj.Stop();
            resolverAutomaticamente = false;
            conflictosAnunciados.Clear();

            alertasZonaMostradas.Clear();
            mensajeLlegadaMostrado = false;
            stackVuelos.Clear();

            RegistrarVuelosDentroDeZona();
            llistaVuelos.RestartAll();
            AplicarVectoringZonas();   // los desvíos se calculan desde cero con las zonas actuales

            int r = 0;
            while (r < llistaVuelos.GetCount())
            {
                llistaVuelos.GetFlightPlan(r).ReiniciarRutaRecorrida();
                r = r + 1;
            }

            int i = 0;
            while (i < llistaVuelos.GetCount())
            {
                if (i < llistaPictures.Count)
                {
                    ColocarAvion(llistaPictures[i], llistaVuelos.GetFlightPlan(i));
                }
                i = i + 1;
            }

            button_auto.BackgroundImage = estilo.ElegirImagen("play");
            button_auto.Enabled = true;
            button_mover.Enabled = true;

            conflictoRevisado = false;
            pictureBox_espacioAereo.Invalidate();
            RevisarConflictoInicial();
            ActualizarPanelIzquierdo();
            avisosNoResolubles.Clear();
            vuelosDentroDeZona.Clear();
            alertasZonaMostradas.Clear();
        }

        private void compañíaBDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GestiónCompañías form = new GestiónCompañías();
            form.ShowDialog();
        }

        private void cambiarParámetrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Si solo se cambia tiempo de ciclo que no se haga reset, mirarlo!!!
            DistanciaSeguridad form = new DistanciaSeguridad(distanciaSeguridad, tiempoCiclo);

            if (form.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Se ha aplicado la distancia de seguridad y el tiempo de ciclo con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.distanciaSeguridad = form.GetDistanciaSeguridad();
                this.tiempoCiclo = form.GetTiempoCiclo();
            }
            ReiniciarSimulacion();
        }
        // Indica si el vuelo está ahora mismo dentro de una zona restringida que afecta a su FL
        private bool EstaDentroDeZona(FlightPlan plan)
        {
            Position pos = plan.GetCurrentPosition();

            int z = 0;
            while (z < zonasRestringidas.Count)
            {
                ZonaRestringida zona = zonasRestringidas[z];
                if (zona.AfectaFlightLevel(plan.GetFlightLevel()) && zona.ContienePunto(pos.GetX(), pos.GetY(), false))
                {
                    return true;
                }
                z = z + 1;
            }
            return false;
        }
        private void RegistrarVuelosDentroDeZona()
        {
            vuelosDentroDeZona.Clear();

            int i = 0;
            while (i < llistaVuelos.GetCount())
            {
                FlightPlan plan = llistaVuelos.GetFlightPlan(i);
                Position pos = plan.GetCurrentPosition();

                int z = 0;
                while (z < zonasRestringidas.Count)
                {
                    ZonaRestringida zona = zonasRestringidas[z];
                    if (zona.AfectaFlightLevel(plan.GetFlightLevel()) && zona.ContienePunto(pos.GetX(), pos.GetY(), false))
                    {
                        vuelosDentroDeZona.Add(plan.GetId() + "_" + zona.GetNombre());
                    }
                    z = z + 1;
                }
                i = i + 1;
            }
        }

        private void button_rapido_Click(object sender, EventArgs e)
        {
            if (tiempoCiclo < 60 && tiempoCiclo*1.5 < 60)
            {
                tiempoCiclo = tiempoCiclo * 1.5;
            }
        }

        private void button_lento_Click(object sender, EventArgs e)
        {
            if (tiempoCiclo > 0.5 && tiempoCiclo / 1.5 > 0.5)
            {
                tiempoCiclo = tiempoCiclo / 1.5;
            }
        }

        // Alterna entre la vista horizontal y la vista vertical
        private void button_cambiarVista_Click(object sender, EventArgs e)
        {
            vistaVertical = !vistaVertical;

            // Cambiamos el fondo según la perspectiva
            if (vistaVertical)
            {
                pictureBox_espacioAereo.Image = imagenFondoVertical;
                pictureBox_espacioAereo.BackgroundImage = null;

                // Mostramos los FL desde el principio en esta perspectiva
                mostrarFlightLevels = true;
                button_FL.Text = "Ocultar FL";

                button_cambiarVista.Text = "Vista horizontal";
            }
            else
            {
                // Recuperamos el fondo original
                pictureBox_espacioAereo.Image = imagenFondoHorizontal;
                pictureBox_espacioAereo.BackgroundImage = fondoFondoHorizontal;

                button_cambiarVista.Text = "Vista vertical";
            }

            // Recolocamos todos los aviones
            for (int i = 0; i < llistaVuelos.GetCount(); i++)
            {
                ColocarAvion(
                    llistaPictures[i],
                    llistaVuelos.GetFlightPlan(i)
                );
            }

            // Redibujamos las trayectorias y las zonas
            pictureBox_espacioAereo.Invalidate();
        }

        private void radioATCToolStripMenuItem_DropDownOpened(object sender, EventArgs e)
        {

        }
    }
}
 