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
    public partial class GestiónCompañías : Form
    {
        private Estilo estilo = new Estilo();
        public GestiónCompañías()
        {
            InitializeComponent();
            MostrarTodasLasCompañias();
            estilo.AplicarATodo(this);
        }

        private void MostrarTodasLasCompañias()
        {
            GestionCompañias gestion = new GestionCompañias();
            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se ha podido abrir la base de datos de compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Obtener todas las compañías y mostrarlas en el DataGridView
            dataGridView_compañías.DataSource = gestion.GetCompañias();

            if (dataGridView_compañías.Columns.Contains("logo"))
            {
                dataGridView_compañías.Columns["logo"].Visible = false;
            }
            if (dataGridView_compañías.Columns.Contains("logo_imagen"))
            {
                dataGridView_compañías.Columns.Remove("logo_imagen");
            }

            dataGridView_compañías.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            int i = 0;
            while (i < dataGridView_compañías.Columns.Count)
            {
                dataGridView_compañías.Columns[i].MinimumWidth = 100;
                i = i + 1;
            }

            gestion.Cerrar();
        }

        private void button1_insertar_Click(object sender, EventArgs e)
        {
            string nombre = textBox_nombre.Text.Trim();
            string telefono = textBox_telefono.Text.Trim();
            string correo = textBox_correo.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre de la compañía.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string telefonoSinEspacios = telefono.Replace(" ", "");
            bool formatoValido = (telefono.Length == 9 && telefono.All(char.IsDigit)) ||
                                 (telefono.Length == 11 && telefono[3] == ' ' && telefono[7] == ' ' && telefonoSinEspacios.Length == 9 && telefonoSinEspacios.All(char.IsDigit));

            if (!formatoValido)
            {
                MessageBox.Show("El teléfono debe tener 9 números seguidos (123456789) o en bloques de 3 (123 456 789).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!correo.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El correo debe terminar en @gmail.com.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            GestionCompañias gestion = new GestionCompañias();
            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se ha podido abrir la base de datos de compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Comprobar si ya existe una compañía con ese mismo correo
            DataTable compañiasExistentes = gestion.GetCompañias();
            foreach (DataRow fila in compañiasExistentes.Rows)
            {
                if (fila["correo"].ToString().Trim().Equals(correo, StringComparison.OrdinalIgnoreCase))
                {
                    gestion.Cerrar();
                    MessageBox.Show("Ya existe una compañía registrada con ese correo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int res = gestion.RegistrarCompañia(nombre, telefono, correo, "");
            gestion.Cerrar();

            if (res == 0)
            {
                MessageBox.Show("Compañía insertada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox_nombre.Text = "";
                textBox_telefono.Text = "";
                textBox_correo.Text = "";
                MostrarTodasLasCompañias();
            }
            else if (res == -1)
            {
                MessageBox.Show("Ya existe una compañía con ese nombre.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("No se ha podido insertar la compañía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_borrar_Click(object sender, EventArgs e)
        {
            string nombre = textBox_nombre2.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Debes escribir el nombre de la compañía a eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            GestionCompañias gestion = new GestionCompañias();
            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se ha podido abrir la base de datos de compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool eliminado = gestion.EliminarCompañia(nombre);
            gestion.Cerrar();

            if (eliminado)
            {
                MessageBox.Show("Compañía eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox_nombre.Text = "";
                textBox_nombre2.Text = "";
                MostrarTodasLasCompañias();
            }
            else
            {
                MessageBox.Show("No se ha encontrado la compañía para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}