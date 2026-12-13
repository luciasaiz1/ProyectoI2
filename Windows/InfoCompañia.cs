using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;
using System.IO;

namespace Windows
{
    public partial class InfoCompañia : Form
    {
        private Estilo estilo = new Estilo();
        private FlightPlan plan;
        string rutaLogo = "";
        string compañia;
        string telefono;
        string correo;
        public bool CambioGuardado;

        public InfoCompañia(FlightPlan plan) : this()
        {
            this.plan = plan;
        }

        public void SetInfo(string nombre, string tel, string mail)
        {
            this.compañia = nombre;
            this.telefono = tel;
            this.correo = mail;

            label_compañia.Text = this.compañia;
            label_telefono.Text = this.telefono;
            label_correo.Text = this.correo;

            CargarLogoGuardado(this.compañia);
        }
        public string GetCompañia()
        {
            return compañia;
        }
        public InfoCompañia()
        {
            InitializeComponent();
            button_logo.Text = "Cambiar logo";
            estilo.AplicarATodo(this);
        }

        private void MostrarImagenSinBloquear(string ruta)
        {
            if (pictureBox_logo.Image != null)
            {
                Image anterior = pictureBox_logo.Image;
                pictureBox_logo.Image = null;
                anterior.Dispose();
            }

            pictureBox_logo.ImageLocation = null;
            pictureBox_logo.SizeMode = PictureBoxSizeMode.Zoom;

            if (string.IsNullOrWhiteSpace(ruta))
                return;

            string rutaNormalizada = ruta.Replace('/', '\\');

            // Si venia d'una ruta antiga tipus "..\..\logos\..." o "logos\...", l'adaptem a "Resources\logos\..."
            if (rutaNormalizada.StartsWith(@"..\..\logos\", StringComparison.OrdinalIgnoreCase))
            {
                rutaNormalizada = Path.Combine("Resources", "logos", rutaNormalizada.Substring(@"..\..\logos\".Length));
            }
            else if (rutaNormalizada.StartsWith(@"logos\", StringComparison.OrdinalIgnoreCase))
            {
                rutaNormalizada = Path.Combine("Resources", rutaNormalizada);
            }

            string rutaResuelta = Path.IsPathRooted(rutaNormalizada)
                ? rutaNormalizada
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaNormalizada);

            if (!File.Exists(rutaResuelta))
                return;

            byte[] bytesImagen = File.ReadAllBytes(rutaResuelta);
            using (MemoryStream ms = new MemoryStream(bytesImagen))
            using (Image imgTemp = Image.FromStream(ms))
            {
                pictureBox_logo.Image = new Bitmap(imgTemp);
            }
        }
        private void CargarLogoGuardado(string nombreCompañia)
        {
            GestionCompañias gestion = new GestionCompañias();

            if (!gestion.Iniciar())
                return;

            try
            {
                DataTable datos = gestion.GetCompañias();

                foreach (DataRow fila in datos.Rows)
                {
                    if (fila["nombre"].ToString() != nombreCompañia)
                        continue;

                    string rutaGuardada =fila["logo"].ToString();

                    if (!string.IsNullOrWhiteSpace(rutaGuardada))
                    {
                        rutaLogo = rutaGuardada;
                        MostrarImagenSinBloquear(rutaLogo);
                    }

                    break;
                }
            }
            finally
            {
                gestion.Cerrar();
            }
        }

        private void button_logo_Click(object sender, EventArgs e)
        {
            OpenFileDialog buscador = new OpenFileDialog();

            buscador.Title = "Selecciona el logo de la compañía";
            buscador.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            string carpetaInicial = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logos");
            if (Directory.Exists(carpetaInicial))
            {
                buscador.InitialDirectory = carpetaInicial;
            }

            if (buscador.ShowDialog() != DialogResult.OK)
                return;

            string origenSeleccionado = buscador.FileName;

            if (pictureBox_logo.Image != null)
            {
                Image anterior = pictureBox_logo.Image;
                pictureBox_logo.Image = null;
                anterior.Dispose();
            }

            string carpetaLogos = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logos");
            Directory.CreateDirectory(carpetaLogos);

            string extension = Path.GetExtension(origenSeleccionado);
            string nombreSeguro = string.Join("_", compañia.Split(Path.GetInvalidFileNameChars())).ToLower();
            string destinoLogo = Path.Combine(carpetaLogos, nombreSeguro + extension);

            try
            {
                byte[] bytesNuevaImagen = File.ReadAllBytes(origenSeleccionado);
                File.WriteAllBytes(destinoLogo, bytesNuevaImagen);

                rutaLogo = Path.Combine("Resources", "logos", nombreSeguro + extension);
                MostrarImagenSinBloquear(rutaLogo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al copiar el logo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            GestionCompañias gestion = new GestionCompañias();

            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se ha podido abrir la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bool guardado = gestion.CambiarInfo(compañia, compañia, telefono, correo, rutaLogo);

                if (!guardado)
                {
                    MessageBox.Show("No se ha podido guardar el logo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                gestion.Cerrar();
            }
        }


        private void button_cambiar_Click(object sender, EventArgs e)
        {
            CambioGuardado = false;
            string nombreAnterior = compañia;

            InfoCompañiaCambiar c = new InfoCompañiaCambiar();
            c.SetInfo(compañia, telefono, correo);

            if (c.ShowDialog() != DialogResult.OK)
                return;

            (compañia, telefono, correo) = c.GetInfo();

            GestionCompañias gestion = new GestionCompañias();

            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se ha podido abrir la base de datos de compañías.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            try
            {
                bool actualizado = gestion.CambiarInfo(nombreAnterior,compañia,telefono,correo,rutaLogo);

                if (!actualizado)
                {
                    MessageBox.Show("No se ha podido actualizar la información de la compañía.","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                    return;
                }

                // Actualiza también el FlightPlan asociado
                if (plan != null)
                    plan.SetCompany(compañia);

                label_compañia.Text = compañia;
                label_telefono.Text = telefono;
                label_correo.Text = correo;

                CambioGuardado = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la información de la compañía: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gestion.Cerrar();
            }
        }
    }
}
