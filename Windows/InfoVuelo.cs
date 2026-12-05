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
    public partial class InfoVuelo : Form
    {
        // ATRIBUTOS
        private FlightPlan plan;

        // CONSTRUCTOR
        public InfoVuelo(FlightPlan plan)
        {
            InitializeComponent();
            this.plan = plan;

            Position origen = plan.GetInitialPosition();
            Position destino = plan.GetFinalPosition();
            Position actual = plan.GetCurrentPosition();
            label_id.Text = plan.GetId();
            label_compania.Text = plan.GetCompany();
            double fl = plan.GetFlightLevel();

            numericUpDown_velocidad.DecimalPlaces = 2;
            numericUpDown_velocidad.Minimum = 0.01m;
            numericUpDown_velocidad.Maximum = 1000;

            decimal velDecimal = (decimal)plan.GetVelocidad();

            if (velDecimal < numericUpDown_velocidad.Minimum)
            {
                velDecimal = numericUpDown_velocidad.Minimum;
            }
            else if (velDecimal > numericUpDown_velocidad.Maximum)
            {
                velDecimal = numericUpDown_velocidad.Maximum;
            }

            numericUpDown_velocidad.Value = velDecimal; this.AcceptButton = button1_aplicar;

            label_origen.Text = origen.GetX().ToString("F2") + " , " + origen.GetY().ToString("F2");
            label_destino.Text = destino.GetX().ToString("F2") + " , " + destino.GetY().ToString("F2");
            label_actual.Text = actual.GetX().ToString("F2") + " , " + actual.GetY().ToString("F2");
            label_FL.Text = "FL" + ((int)fl).ToString("D3");

            if (plan.HasArrived())
            {
                label_estado.Text = "Ha llegado a su destino";
            }
            else
            {
                label_estado.Text = "En vuelo ";
            }

            this.Text = "Vuelo " + plan.GetId();
        }
        // MÉTODOS
        // Comunicación entre forms
        // Cambiar velocidad del vuelo
        private void button1_aplicar_Click(object sender, EventArgs e)
        {
            double nueva = (double)numericUpDown_velocidad.Value;
            if (Math.Abs(nueva - plan.GetVelocidad()) < 0.005)
            {
                Close();
                return;
            }

            plan.SetVelocidad(nueva);
            this.DialogResult = DialogResult.OK; 
        }
        // Cerrar ventana
        private void button_cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_info_compañias_Click(object sender, EventArgs e)
        {
            string telefono = "123 456 789";
            string correo = plan.GetCompany() + "@gmail.com";

            GestionCompañias gestion = new GestionCompañias();

            if (gestion.Iniciar())
            {
                try
                {
                    DataTable datos = gestion.GetCompañias();

                    foreach (DataRow fila in datos.Rows)
                    {
                        if (fila["nombre"].ToString() == plan.GetCompany())
                        {
                            string telefonoGuardado =
                                fila["telefono"].ToString();

                            string correoGuardado =
                                fila["correo"].ToString();

                            if (!string.IsNullOrWhiteSpace(telefonoGuardado))
                                telefono = telefonoGuardado;

                            if (!string.IsNullOrWhiteSpace(correoGuardado))
                                correo = correoGuardado;

                            break;
                        }
                    }
                }
                finally
                {
                    gestion.Cerrar();
                }
            }

            InfoCompañia c = new InfoCompañia(plan);

            c.SetInfo(plan.GetCompany(),telefono,correo);
            c.ShowDialog();

            label_compania.Text = plan.GetCompany();
        }
    }
}
