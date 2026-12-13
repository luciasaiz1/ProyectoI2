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
        private Estilo estilo = new Estilo();
       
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
            ConfigurarNumerico(num_FL, 0, 600, 0);
            PonerValor(num_FL, plan.GetFlightLevel());
            double fl = plan.GetFlightLevel();

            ConfigurarNumerico(numericUpDown_velocidad, 0.01, 1000, 2);
            PonerValor(numericUpDown_velocidad, plan.GetVelocidad());

            this.AcceptButton = button1_aplicar;

            label_origen.Text = origen.GetX().ToString("F2") + " , " + origen.GetY().ToString("F2");
            label_destino.Text = destino.GetX().ToString("F2") + " , " + destino.GetY().ToString("F2");
            label_actual.Text = actual.GetX().ToString("F2") + " , " + actual.GetY().ToString("F2");

            if (plan.HasArrived())
            {
                label_estado.Text = "Ha llegado a su destino";
            }
            else
            {
                label_estado.Text = "En vuelo ";
            }

            this.Text = "Vuelo " + plan.GetId();
            estilo.AplicarATodo(this);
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

        private void button_aplicarFL_Click(object sender, EventArgs e)
        {
            if (double.TryParse(numericUpDown_velocidad.Text, out double nuevaVel) && nuevaVel >= 0)
            {
                plan.SetVelocidad(nuevaVel);
            }
            else
            {
                MessageBox.Show("Introduce una velocidad válida.");
                return;
            }

            // Validación y cambio del Flight Level (rango 0 a 600 según tu vista vertical)
            if (double.TryParse(num_FL.Text, out double nuevoFL) && nuevoFL >= 0 && nuevoFL <= 600)
            {
                plan.SetFlightLevel(nuevoFL);
            }
            else
            {
                MessageBox.Show("Introduce un Flight Level válido (entre 0 y 600).");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void ConfigurarNumerico(NumericUpDown num, double minimo, double maximo, int decimales)
        {
            num.DecimalPlaces = decimales;
            num.Minimum = (decimal)minimo;
            num.Maximum = (decimal)maximo;
        }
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
    }
}
