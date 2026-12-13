using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Windows
{
    public partial class DistanciaSeguridad : Form
    {
        // ATRIBUTOS
        private double distanciaSeguridad;
        private double tiempoCiclo;
        private Estilo estilo = new Estilo();

       // CONSTRUCTOR
        public DistanciaSeguridad(double distancia, double ciclo)
        {
            InitializeComponent();
            label1.Text = "Distancia de seguridad (NM)";
            label2.Text = "Tiempo de ciclo (min)";
            label5.Text = "(3 ≤ valor ≤ 50)";
            label6.Text = "(1 ≤ valor ≤ 50)";
            this.textBox_distancia.Text = distancia.ToString(CultureInfo.InvariantCulture);
            this.textBox_tiempoCiclo.Text = ciclo.ToString(CultureInfo.InvariantCulture);

            estilo.AplicarATodo(this);
        }

        // MÉTODOS
        // Comunicación entre forms
        public double GetDistanciaSeguridad()
        {
            return this.distanciaSeguridad;
        }
        public double GetTiempoCiclo()
        {
            return this.tiempoCiclo;
        }

        // Cambia el formato del número para que sea válido en la conversión a double
        private double LeerNumero(string texto)
        {
            return Convert.ToDouble(texto.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
        }
      
        // Introduce los valores de distancia y ciclo
        private void button_aceptar_Click(object sender, EventArgs e)
        {
            try
            {
                double distancia = LeerNumero(textBox_distancia.Text);
                double ciclo = LeerNumero(textBox_tiempoCiclo.Text);

                if ((distancia >= 3 && distancia <= 50) && (ciclo >= 1 && ciclo <= 50))
                {
                    this.distanciaSeguridad = distancia;
                    this.tiempoCiclo = ciclo;
                    this.DialogResult = DialogResult.OK;
                    this.Close();   // Cerrar el formulario y volver al menú principal
                }
                else
                {
                    MessageBox.Show("La distancia de seguridad ha de ser un número entre 3 y 50 NM, y el tiempo de ciclo ha de ser un número entre 1 y 50 minutos.", "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Error en los datos: escribe únicamente números enteros o decimales (ej. 5 o 2.5).", "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
        // Añade valores predeterminados a distancia y ciclo
        private void button_predeterminado_Click(object sender, EventArgs e)
        {
            distanciaSeguridad = 5;
            tiempoCiclo = 10;
            this.DialogResult = DialogResult.OK;
            this.Close();   // Cerrar el formulario y volver al menú principal
        }
    }
}
