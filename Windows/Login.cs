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
    public partial class Login : Form
    {
        // ATRIBUTOS
        GestionUsuarios gestion = new GestionUsuarios();
        private Estilo estilo = new Estilo();
        private string usuarioConectado = "";

        // CONSTRUCTOR
        public Login()
        {
            InitializeComponent();

            // Botón para personalizar el estilo (colores) de toda la aplicación
            Button button_personalizar = new Button();
            button_personalizar.Text = "Personalizar estilo";
            button_personalizar.Size = new Size(150, 36);
            button_personalizar.Location = new Point(this.ClientSize.Width - 165, 12);
            button_personalizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_personalizar.BackColor = Color.White;
            button_personalizar.Click += button_personalizar_Click;
            this.Controls.Add(button_personalizar);

            estilo.AplicarATodo(this);
        }

        // Abre el selector de estilos. Si se elige uno nuevo, reiniciamos para que
        // todas las ventanas empiecen desde cero con el estilo nuevo.
        private void button_personalizar_Click(object sender, EventArgs e)
        {
            SelectorEstilo selector = new SelectorEstilo();
            if (selector.ShowDialog() == DialogResult.OK)
            {
                Application.Restart();
            }
        }
        private void Login_Load(object sender, EventArgs e)
        {
            if (!gestion.Iniciar())
            {
                MessageBox.Show("No se encuentra la base de datos de usuarios. La aplicación se cerrará.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // MÉTODOS
        // Comunicación entre forms
        public string GetUsuario()
        {
            return usuarioConectado;
        }
        // Registrar nuevo usuario en RegistrarNuevoUsuario
        private void button_registrar_Click(object sender, EventArgs e)
        {
            RegistrarNuevoUsuario rnu = new RegistrarNuevoUsuario(gestion);
            if (rnu.ShowDialog() == DialogResult.OK) // El usuario se ha registrado correctamente
            {
                textBox_usuario.Text = rnu.GetUsuarioRegistrado();
                textBox_password.Text = "";
                textBox_password.Focus();
            }
        }
        // Cambiar contraseña
        private void linkCambiarContrasena_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CambiarPassword cc = new CambiarPassword(gestion);
            cc.ShowDialog();
        }

        // Estética
        private void Login_Paint(object sender, PaintEventArgs e)
        {
            estilo.PintarFondo(e.Graphics, this.ClientRectangle);
        }

        // Comprobar si el nombre y contraseña son correctos
        private string ValidarCampos(string nombre, string password)
        {
            if (nombre == "" || password == "")
                return "Escribe el usuario y la contraseña.";
            if (nombre.Contains("'") || password.Contains("'"))
                return "El usuario y la contraseña no pueden contener el caracter '";
            return "";
        }
        // Introducir usuario y contraseña
        private void button_entrar_Click(object sender, EventArgs e)
        {
            string nombre = textBox_usuario.Text.Trim();
            string password = textBox_password.Text;
            string error = ValidarCampos(nombre, password);
            if (error != "")
            {
                MessageBox.Show(error, "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (gestion.ComprobarLogin(nombre, password))
                {
                    usuarioConectado = nombre;
                    this.DialogResult = DialogResult.OK;    //Cierra el login y avisa al programa de que puede abrir el menú
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox_password.Text = "";
                    textBox_password.Focus();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al consultar la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Cerrar formulario
        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            gestion.Cerrar();
        }
    }
}
