using FlightLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Windows
{
    public partial class DatosCompañias : Form
    {
        private FlightPlanList listaVuelos;
        public bool CambioGuardado;
        private Estilo estilo = new Estilo();

        public DatosCompañias(FlightPlanList vuelos)
        {
            InitializeComponent();

            this.listaVuelos = vuelos;

            dataGridView_compañias.ReadOnly = true;
            dataGridView_compañias.AllowUserToAddRows = false;
            dataGridView_compañias.AutoGenerateColumns = true;
            dataGridView_compañias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_compañias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_compañias.MultiSelect = false;
            dataGridView_compañias.RowTemplate.Height = 45; // Altura suficiente para que se vea bien el logo

            dataGridView_compañias.CellContentClick -= dataGridView_compañias_CellClick;
            dataGridView_compañias.CellClick += dataGridView_compañias_CellClick;

            CargarCompañias();
            estilo.AplicarATodo(this);
        }

        private void CargarCompañias()
        {
            GestionCompañias gestion = new GestionCompañias();

            if (!gestion.Iniciar())
            {
                MessageBox.Show(
                    "No se ha podido abrir la base de datos de compañías.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            try
            {
                DataTable datos = gestion.GetCompañias();
                gestion.Cerrar();

                // 1. Añadimos una columna de tipo Image directamente al DataTable
                if (!datos.Columns.Contains("logo_imagen"))
                {
                    datos.Columns.Add("logo_imagen", typeof(Image));
                }

                // 2. Cargamos la imagen de cada fila antes de enlazar la tabla
                foreach (DataRow fila in datos.Rows)
                {
                    string rutaLogo = datos.Columns.Contains("logo")
                        ? Convert.ToString(fila["logo"])
                        : "";

                    string nombreCompañia = datos.Columns.Contains("nombre")
                        ? Convert.ToString(fila["nombre"])
                        : "";

                    Image img = CargarImagenSinBloquear(rutaLogo, nombreCompañia);
                    fila["logo_imagen"] = (object)img ?? DBNull.Value;
                }

                // 3. Asignamos el DataTable completo al DataGridView
                dataGridView_compañias.DataSource = null;
                dataGridView_compañias.DataSource = datos;

                // 4. Configuramos encabezados, visibilidad y orden
                if (dataGridView_compañias.Columns.Contains("logo_imagen"))
                {
                    DataGridViewImageColumn colImg = (DataGridViewImageColumn)dataGridView_compañias.Columns["logo_imagen"];
                    colImg.HeaderText = "Logo";
                    colImg.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    colImg.DefaultCellStyle.NullValue = null;
                    colImg.DisplayIndex = 0; // La muestra en primera posición
                }

                if (dataGridView_compañias.Columns.Contains("nombre"))
                    dataGridView_compañias.Columns["nombre"].HeaderText = "Compañía";

                if (dataGridView_compañias.Columns.Contains("telefono"))
                    dataGridView_compañias.Columns["telefono"].HeaderText = "Teléfono";

                if (dataGridView_compañias.Columns.Contains("correo"))
                    dataGridView_compañias.Columns["correo"].HeaderText = "Correo";

                if (dataGridView_compañias.Columns.Contains("logo"))
                    dataGridView_compañias.Columns["logo"].Visible = false;
            }
            catch
            {
                MessageBox.Show("Error al cargar las compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private Image CargarImagenSinBloquear(string rutaBD, string nombreCompañia)
        {
            string rutaResuelta = BuscarLogo(rutaBD, nombreCompañia);

            if (rutaResuelta == "")
                return null;

            byte[] bytesImagen = File.ReadAllBytes(rutaResuelta);
            using (MemoryStream ms = new MemoryStream(bytesImagen))
            using (Image imgTemp = Image.FromStream(ms))
            {
                return new Bitmap(imgTemp);
            }
        }

        private void dataGridView_compañias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dataGridView_compañias.Rows[e.RowIndex];

            string nombreCompañia = Convert.ToString(fila.Cells["nombre"].Value);
            string telefono = Convert.ToString(fila.Cells["telefono"].Value);
            string correo = Convert.ToString(fila.Cells["correo"].Value);

            // Valores predeterminados usados también en InfoVuelo
            if (string.IsNullOrWhiteSpace(telefono))
                telefono = "123 456 789";

            if (string.IsNullOrWhiteSpace(correo))
                correo = nombreCompañia + "@gmail.com";

            InfoCompañia formulario = new InfoCompañia();

            formulario.SetInfo(nombreCompañia, telefono, correo);

            formulario.ShowDialog();

            if (formulario.CambioGuardado)
            {
                string nombreNuevo = formulario.GetCompañia();

                for (int i = 0; i < listaVuelos.GetCount(); i++)
                {
                    FlightPlan vuelo = listaVuelos.GetFlightPlan(i);

                    if (vuelo.GetCompany() == nombreCompañia)
                        vuelo.SetCompany(nombreNuevo);
                }
            }

            CargarCompañias();
        }
    }
}