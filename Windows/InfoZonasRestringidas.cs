using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Windows
{
    public partial class InfoZonasRestringidas : Form
    {
        private Estilo estilo = new Estilo();
     
        private List<ZonaRestringida> zonas;
        private double maxX;
        private double maxY;
        private bool hayCambios = false;

        // CONSTRUCTOR
        public InfoZonasRestringidas(List<ZonaRestringida> zonas, double maxX, double maxY)
        {
            InitializeComponent();

            this.zonas = zonas;
            this.maxX = maxX;
            this.maxY = maxY;

            dataGridViewZonas.RowHeadersVisible = false;
            dataGridViewZonas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewZonas.MultiSelect = false;
            dataGridViewZonas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewZonas.Columns.Add("col_nombre", "Nombre");
            dataGridViewZonas.Columns.Add("col_x", "Centro X (NM)");
            dataGridViewZonas.Columns.Add("col_y", "Centro Y (NM)");
            dataGridViewZonas.Columns.Add("col_radio", "Radio (NM)");
            dataGridViewZonas.Columns.Add("col_margen", "Margen de seguridad (NM)");
            dataGridViewZonas.Columns.Add("col_radioEfectivo", "Radio efectivo (NM)");
            dataGridViewZonas.Columns.Add("col_flMin", "FL mínimo");
            dataGridViewZonas.Columns.Add("col_flMax", "FL máximo");

  
            buttonAnadir.Click += buttonAnadir_Click;
            estilo.AplicarATodo(this);

        CargarTabla();
        }

        // MÉTODOS
        // Indica si se ha añadido alguna zona mientras la ventana estaba abierta
        public bool HayCambios()
        {
            return hayCambios;
        }

        // Rellena la tabla con todas las zonas de la lista
        private void CargarTabla()
        {
            dataGridViewZonas.Rows.Clear();

            int i = 0;
            while (i < zonas.Count)
            {
                ZonaRestringida z = zonas[i];
                dataGridViewZonas.Rows.Add(
                    z.GetNombre(),
                    z.GetCentroX().ToString("0.##"),
                    z.GetCentroY().ToString("0.##"),
                    z.GetRadio().ToString("0.##"),
                    (z.GetRadioEfectivo() - z.GetRadio()).ToString("0.##"),
                    z.GetRadioEfectivo().ToString("0.##"),
                    z.GetFlightLevelMinimo().ToString("0"),
                    z.GetFlightLevelMaximo().ToString("0"));
                i = i + 1;
            }
        }

        private void buttonAnadir_Click(object sender, EventArgs e)
        {
            InfoZonasRestringidasCambiar editor = new InfoZonasRestringidasCambiar(null, zonas, maxX, maxY);  

            if (editor.ShowDialog(this) == DialogResult.OK)
            {
                zonas.Add(editor.GetZona());
                hayCambios = true;
                CargarTabla();
            }
        }

        private void buttonCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
