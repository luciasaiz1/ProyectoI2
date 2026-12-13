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
    public partial class InfoZonasRestringidasCambiar : Form
    {
        private ZonaRestringida zonaOriginal;              
        private List<ZonaRestringida> zonasExistentes;     
        private bool eliminarSolicitada = false;

        private Estilo estilo = new Estilo(); //declaracion de atributo para personalizar
        
        public InfoZonasRestringidasCambiar(ZonaRestringida zona, List<ZonaRestringida> existentes, double maxX, double maxY)
        {
            InitializeComponent();

            this.zonaOriginal = zona;
            this.zonasExistentes = existentes;
            bool esNueva = (zona == null);
            
            estilo.AplicarATodo(this);
        

            this.Text = esNueva ? "Nueva zona restringida" : "Editar zona restringida";

            ConfigurarNumerico(numX, 0, Math.Ceiling(maxX), 1);
            ConfigurarNumerico(numY, 0, Math.Ceiling(maxY), 1);
            ConfigurarNumerico(numRadio, 1, 5000, 1);
            ConfigurarNumerico(numMargen, 0, 1000, 1);
            ConfigurarNumerico(numFLMin, 0, 600, 0);
            ConfigurarNumerico(numFLMax, 0, 600, 0);

            if (esNueva)
            {
                // Valores por defecto: zona en el centro del espacio aéreo visible
                textBoxNombre.Text = NombreLibre();
                PonerValor(numX, maxX / 2.0);
                PonerValor(numY, maxY / 2.0);
                PonerValor(numRadio, Math.Max(10, Math.Round(Math.Min(maxX, maxY) / 10.0)));
                PonerValor(numMargen, 8);
                PonerValor(numFLMin, 0);
                PonerValor(numFLMax, 600);
            }
            else
            {
                textBoxNombre.Text = zona.GetNombre();
                PonerValor(numX, zona.GetCentroX());
                PonerValor(numY, zona.GetCentroY());
                PonerValor(numRadio, zona.GetRadio());
                PonerValor(numMargen, zona.GetRadioEfectivo() - zona.GetRadio());
                PonerValor(numFLMin, zona.GetFlightLevelMinimo());
                PonerValor(numFLMax, zona.GetFlightLevelMaximo());
            }

            buttonAceptar.Text = esNueva ? "Añadir" : "Guardar";

            buttonEliminar.Visible = !esNueva;              // solo se puede eliminar una zona que ya existe
            buttonEliminar.Click += buttonEliminar_Click;
        }

        // MÉTODOS
        // Devuelve una zona nueva con los valores escritos en el formulario
        private void ConfigurarNumerico(NumericUpDown num, double minimo, double maximo, int decimales)
        {
            num.DecimalPlaces = decimales;
            num.Minimum = (decimal)minimo;
            num.Maximum = (decimal)maximo;
        }
        public ZonaRestringida GetZona()
        {
            return new ZonaRestringida(
                textBoxNombre.Text.Trim(),
                (double)numX.Value,
                (double)numY.Value,
                (double)numRadio.Value,
                (double)numMargen.Value,
                (double)numFLMin.Value,
                (double)numFLMax.Value);
        }

        // Indica si el usuario ha pulsado Eliminar (y lo ha confirmado)
        public bool EliminarSolicitada()
        {
            return eliminarSolicitada;
        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text.Trim();

            if (nombre.Length == 0)
            {
                MessageBox.Show("El nombre de la zona no puede estar vacío.", "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (NombreRepetido(nombre))
            {
                MessageBox.Show("Ya existe otra zona con el nombre \"" + nombre + "\".", "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numFLMin.Value > numFLMax.Value)
            {
                MessageBox.Show("El FL mínimo no puede ser mayor que el FL máximo.", "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;   // cierra la ventana
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres eliminar la zona " + zonaOriginal.GetNombre() + "?",
                "Eliminar zona restringida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                eliminarSolicitada = true;
                this.DialogResult = DialogResult.OK;
            }
        }

        // Comprueba si el nombre ya lo usa otra zona (ignorando la que se está editando)
        private bool NombreRepetido(string nombre)
        {
            int i = 0;
            while (i < zonasExistentes.Count)
            {
                ZonaRestringida otra = zonasExistentes[i];
                if (otra != zonaOriginal && string.Equals(otra.GetNombre(), nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                i = i + 1;
            }
            return false;
        }

        // Genera un nombre del tipo ZONA-R3 que no esté ya en uso
        private string NombreLibre()
        {
            int n = zonasExistentes.Count + 1;
            string nombre = "ZONA-R" + n;
            while (NombreRepetido(nombre))
            {
                n = n + 1;
                nombre = "ZONA-R" + n;
            }
            return nombre;
        }

        // Pone un valor ampliando el rango si hiciera falta (evita excepciones por valores fuera de rango)
        private void PonerValor(NumericUpDown num, double valor)
        {
            decimal v = (decimal)valor;
            if (v > num.Maximum)
            {
                num.Maximum = v;
            }
            if (v < num.Minimum)
            {
                num.Minimum = v;
            }
            num.Value = v;
        }
        private void buttonCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
