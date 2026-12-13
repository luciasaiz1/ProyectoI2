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

        // Devuelve la ruta real del logo de una compañía, o "" si no se encuentra.
        // Busca primero por el nombre del fichero guardado en la BD (da igual la carpeta que ponga la BD)
        // y, si no está, por el nombre de la compañía (ej. "Air Europa" -> aireuropa.png)
        private string BuscarLogo(string rutaBD, string nombreCompañia)
        {
            string baseExe = AppDomain.CurrentDomain.BaseDirectory;

            // Carpetas donde puede estar el logo: junto al .exe y en la carpeta del proyecto
            string[] carpetas =
            {
                Path.Combine(baseExe, "Resources", "logo"),
                Path.GetFullPath(Path.Combine(baseExe, "..", "..", "Resources", "logo")),
                Path.Combine(baseExe, "Resources", "logos"),            // por si quedan logos de la versión anterior
                Path.GetFullPath(Path.Combine(baseExe, "..", "..", "logos"))
            };

            List<string> nombres = new List<string>();

            if (!string.IsNullOrWhiteSpace(rutaBD))
            {
                nombres.Add(Path.GetFileName(rutaBD.Replace('/', '\\')));
            }

            if (!string.IsNullOrWhiteSpace(nombreCompañia))
            {
                string basico = nombreCompañia.ToLower().Replace(" ", "");
                string[] extensiones = { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };
                foreach (string extension in extensiones)
                {
                    nombres.Add(basico + extension);
                }
            }

            foreach (string nombre in nombres)
            {
                foreach (string carpeta in carpetas)
                {
                    string ruta = Path.Combine(carpeta, nombre);
                    if (File.Exists(ruta))
                    {
                        return ruta;
                    }
                }
            }

            return "";
        }

        // Guarda también el logo en la carpeta Resources\logo del proyecto (dos carpetas por encima de bin\Debug)
        // para que no se pierda al limpiar o recompilar
        private void GuardarCopiaEnProyecto(string nombreArchivo, byte[] bytes)
        {
            try
            {
                string carpetaProyecto = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Resources", "logo"));

                if (Directory.Exists(Path.GetDirectoryName(carpetaProyecto)))   // solo si existe la carpeta Resources del proyecto
                {
                    Directory.CreateDirectory(carpetaProyecto);
                    File.WriteAllBytes(Path.Combine(carpetaProyecto, nombreArchivo), bytes);
                }
            }
            catch (Exception)
            {
                // Si no se puede, el logo queda guardado igualmente junto al .exe
            }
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

            string rutaResuelta = BuscarLogo(ruta, compañia);

            if (rutaResuelta == "")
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

            if (gestion.Iniciar())
            {
                try
                {
                    DataTable datos = gestion.GetCompañias();

                    foreach (DataRow fila in datos.Rows)
                    {
                        if (fila["nombre"].ToString() != nombreCompañia)
                            continue;

                        rutaLogo = fila["logo"].ToString();
                        break;
                    }
                }
                finally
                {
                    gestion.Cerrar();
                }
            }

            // Se muestra aunque la BD no tenga ruta de logo: en ese caso se busca por el nombre de la compañía
            MostrarImagenSinBloquear(rutaLogo);
        }

        private void button_logo_Click(object sender, EventArgs e)
        {
            OpenFileDialog buscador = new OpenFileDialog();

            buscador.Title = "Selecciona el logo de la compañía";
            buscador.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            string carpetaLogos = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo");
            if (Directory.Exists(carpetaLogos))
            {
                buscador.InitialDirectory = carpetaLogos;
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

            Directory.CreateDirectory(carpetaLogos);

            string extension = Path.GetExtension(origenSeleccionado);
            string nombreSeguro = string.Join("_", compañia.Split(Path.GetInvalidFileNameChars())).ToLower();
            string destinoLogo = Path.Combine(carpetaLogos, nombreSeguro + extension);

            try
            {
                byte[] bytesNuevaImagen = File.ReadAllBytes(origenSeleccionado);
                File.WriteAllBytes(destinoLogo, bytesNuevaImagen);
                GuardarCopiaEnProyecto(nombreSeguro + extension, bytesNuevaImagen);

                rutaLogo = Path.Combine("Resources", "logo", nombreSeguro + extension);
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
                MessageBox.Show("No se ha podido abrir la base de datos de compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                bool actualizado = gestion.CambiarInfo(nombreAnterior, compañia, telefono, correo, rutaLogo);

                if (!actualizado)
                {
                    MessageBox.Show("No se ha podido actualizar la información de la compañía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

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