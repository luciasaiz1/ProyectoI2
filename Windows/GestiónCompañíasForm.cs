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
    public partial class GestiónCompañíasForm : Form
    {
        public GestiónCompañíasForm()
        {
            InitializeComponent();
            MostrarTodasLasCompañias();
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

            dataGridView_compañías.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            int i = 0;
            while (i < dataGridView_compañías.Columns.Count)
            {
                dataGridView_compañías.Columns[i].MinimumWidth = 100;
                i = i + 1;
            }

            MostrarLogosEnGrid(dataGridView_compañías);

            gestion.Cerrar();
        }

        private void button1_insertar_Click(object sender, EventArgs e)
        {
            string nombre = textBox_nombre.Text;
            string telefono = textBox_telefono.Text;
            string correo = textBox_correo.Text;

            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre de la compañía.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GestionCompañias gestion = new GestionCompañias();
            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se ha podido abrir la base de datos de compañías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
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
            string nombre = textBox_nombre2.Text;
            if (nombre == "" && dataGridView_compañías.CurrentRow != null)
            {
                nombre = dataGridView_compañías.CurrentRow.Cells["nombre"].Value.ToString();
            }

            if (nombre == "")
            {
                MessageBox.Show("Selecciona o escribe el nombre de la compañía a eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void MostrarLogosEnGrid(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
            {
                return;
            }

            int colTextoIndex = -1;
            int colImagenIndex = -1;
            int c = 0;
            while (c < grid.Columns.Count)
            {
                if (grid.Columns[c].Name == "logo_imagen")
                {
                    colImagenIndex = c;
                }
                else if (grid.Columns[c].Name == "logo" || grid.Columns[c].HeaderText == "logo")
                {
                    if (colTextoIndex == -1)
                    {
                        colTextoIndex = c;
                    }
                }
                c = c + 1;
            }

            if (colTextoIndex == -1)
            {
                return;
            }

            grid.Columns[colTextoIndex].Visible = false;

            if (colImagenIndex == -1)
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "logo_imagen";
                imgCol.HeaderText = "logo";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 80;
                grid.Columns.Insert(colTextoIndex, imgCol);
                colImagenIndex = colTextoIndex;
            }
            else
            {
                DataGridViewImageColumn existente = (DataGridViewImageColumn)grid.Columns[colImagenIndex];
                existente.ImageLayout = DataGridViewImageCellLayout.Zoom;
                existente.Width = 80;
            }

            grid.RowTemplate.Height = 40;

            int r = 0;
            while (r < grid.Rows.Count)
            {
                DataGridViewRow fila = grid.Rows[r];
                if (!fila.IsNewRow)
                {
                    object valorRuta = fila.Cells[colTextoIndex].Value;
                    string rutaTexto = "";
                    if (valorRuta != null)
                    {
                        rutaTexto = valorRuta.ToString().Trim();
                    }

                    Image logoImg = CargarImagenSegura(rutaTexto);
                    if (logoImg != null)
                    {
                        fila.Cells[colImagenIndex].Value = logoImg;
                    }
                    else
                    {
                        fila.Cells[colImagenIndex].Value = new Bitmap(1, 1);
                    }
                }
                r = r + 1;
            }
        }

        private Image CargarImagenSegura(string ruta)
        {
            if (string.IsNullOrEmpty(ruta))
            {
                return null;
            }

            string rutaNormalizada = ruta.Replace('/', '\\');
            string nombreArchivo = System.IO.Path.GetFileName(rutaNormalizada);

            if (!string.IsNullOrEmpty(nombreArchivo))
            {
                string rutaEnDebug = System.IO.Path.Combine(Application.StartupPath, "logos", nombreArchivo);
                if (System.IO.File.Exists(rutaEnDebug))
                {
                    using (Image temp = Image.FromFile(rutaEnDebug))
                    {
                        return new Bitmap(temp);
                    }
                }
            }

            return null;
        }
    }
}