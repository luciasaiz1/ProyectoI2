using FlightLib;
using System;
using System.Data;
using System.Drawing;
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
            dataGridView_compañias.AutoSizeColumnsMode =DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_compañias.SelectionMode =DataGridViewSelectionMode.FullRowSelect;
            dataGridView_compañias.MultiSelect = false;
            dataGridView_compañias.CellContentClick -= dataGridView_compañias_CellClick;
            dataGridView_compañias.CellClick +=dataGridView_compañias_CellClick;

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

                dataGridView_compañias.DataSource = datos;

                if (dataGridView_compañias.Columns.Contains("nombre"))
                    dataGridView_compañias.Columns["nombre"].HeaderText ="Compañía";

                if (dataGridView_compañias.Columns.Contains("telefono"))
                    dataGridView_compañias.Columns["telefono"].HeaderText ="Teléfono";

                if (dataGridView_compañias.Columns.Contains("correo"))
                    dataGridView_compañias.Columns["correo"].HeaderText ="Correo";

                // La ruta del logo no es necesario mostrarla en la tabla.
                if (dataGridView_compañias.Columns.Contains("logo"))
                    dataGridView_compañias.Columns["logo"].Visible = false;
                gestion.Cerrar();
            }
            catch
            {
                MessageBox.Show("Error al cargar las compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView_compañias_CellClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila =dataGridView_compañias.Rows[e.RowIndex];

            string nombreCompañia =Convert.ToString(fila.Cells["nombre"].Value);
            string telefono =Convert.ToString(fila.Cells["telefono"].Value);
            string correo =Convert.ToString(fila.Cells["correo"].Value);

            // Valores predeterminados usados también en InfoVuelo
            if (string.IsNullOrWhiteSpace(telefono))
                telefono = "123 456 789";

            if (string.IsNullOrWhiteSpace(correo))
                correo = nombreCompañia + "@gmail.com";

            InfoCompañia formulario =new InfoCompañia();

            formulario.SetInfo(nombreCompañia,telefono,correo);

            formulario.ShowDialog();

            if (formulario.CambioGuardado)
            {
                string nombreNuevo =
                    formulario.GetCompañia();

                for (int i = 0; i < listaVuelos.GetCount(); i++)
                {
                    FlightPlan vuelo =
                        listaVuelos.GetFlightPlan(i);

                    if (vuelo.GetCompany() == nombreCompañia)
                        vuelo.SetCompany(nombreNuevo);
                }
            }

            CargarCompañias();
        }
    }
}