using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Nuevo_Login : Form
    {
        private bool mostrandoPassword = false;

        public Nuevo_Login()
        {
            InitializeComponent();

            txtUsuario.Text = "Ingresa tu usuario";
            txtUsuario.ForeColor = Color.Gray;

            txtPass.Text = "Ingresa tu contraseña";
            txtPass.ForeColor = Color.Gray;
            txtPass.UseSystemPasswordChar = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "Ingresa tu usuario" || txtPass.Text == "Ingresa tu contraseña" ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Por favor, ingrese su usuario y contraseña.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NUsuario capaNegocio = new NUsuario();
            EUsuario usuarioValido = capaNegocio.VerificarLogin(txtUsuario.Text, txtPass.Text);

            if (usuarioValido != null)
            {
                SesionGlobal.IdUsuario = usuarioValido.IdUsuario;
                SesionGlobal.Nombre = usuarioValido.Nombre;
                SesionGlobal.IdRol = usuarioValido.IdPer;
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Seguridad", "Acceso", "Inició sesión en el sistema.");
                Nuevo_Menu menuPrincipal = new Nuevo_Menu();
                menuPrincipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Text = "";
                txtPass_Leave(null, null); // Restaurar placeholder
                txtUsuario.Focus();
            }
        }

        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "Ingresa tu usuario")
            {
                txtUsuario.Text = "";
                txtUsuario.ForeColor = Color.Black;
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                txtUsuario.Text = "Ingresa tu usuario";
                txtUsuario.ForeColor = Color.Gray;
            }
        }

        private void txtPass_Enter(object sender, EventArgs e)
        {
            if (txtPass.Text == "Ingresa tu contraseña")
            {
                txtPass.Text = "";
                txtPass.ForeColor = Color.Black;
            }
            txtPass.UseSystemPasswordChar = !mostrandoPassword;
        }

        private void txtPass_Leave(object sender, EventArgs e)
        {
            if (e != null && pbVerPass.Focused) return;

            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                mostrandoPassword = false;
                txtPass.UseSystemPasswordChar = false;
                txtPass.Text = "Ingresa tu contraseña";
                txtPass.ForeColor = Color.Gray;
            }
        }

        private void pbVerPass_Click(object sender, EventArgs e)
        {
            if (txtPass.Text == "Ingresa tu contraseña") return;

            mostrandoPassword = !mostrandoPassword;
            txtPass.UseSystemPasswordChar = !mostrandoPassword;
            txtPass.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string mensaje = "Para recuperar o restablecer su contraseña, por favor contacte al Administrador del Sistema.\n\n" +
                     "Correo: soporte@biblioteca.com\n" +
                     "Anexo: 405"; // Cambia estos datos por los que prefieras

            MessageBox.Show(mensaje, "Recuperación de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}