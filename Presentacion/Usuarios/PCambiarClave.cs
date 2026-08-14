using Entidad;
using Negocio;
using Presentacion.AAClases; // Asegúrate de que esta sea la ruta correcta a tu SesionGlobal
using System;
using System.Windows.Forms;

namespace Presentacion.Usuarios
{
    public partial class PCambiarClave : Form
    {
        public PCambiarClave()
        {
            InitializeComponent();
        }

        private void PCambiarClave_Load(object sender, EventArgs e)
        {
            txtClaveActual.PasswordChar = '*';
            txtNuevaClave.PasswordChar = '*';
            txtConfirmarClave.PasswordChar = '*';
        }

        private void chkMostrarClaves_CheckedChanged(object sender, EventArgs e)
        {
            char caracter = chkMostrarClaves.Checked ? '\0' : '*';
            txtClaveActual.PasswordChar = caracter;
            txtNuevaClave.PasswordChar = caracter;
            txtConfirmarClave.PasswordChar = caracter;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClaveActual.Text) ||
                string.IsNullOrWhiteSpace(txtNuevaClave.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmarClave.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validar que la nueva clave coincida con su confirmación
            if (txtNuevaClave.Text != txtConfirmarClave.Text)
            {
                MessageBox.Show("La nueva contraseña y la confirmación no coinciden.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Opcional de Seguridad: Evitar que ponga la misma clave que ya tenía
            if (txtClaveActual.Text == txtNuevaClave.Text)
            {
                MessageBox.Show("La nueva contraseña no puede ser igual a la actual.", "Sugerencia de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 4. Llamar a la Base de Datos usando el ID del usuario que inició sesión
            // OJO: Cambia "SesionGlobal.IdUsuarioGlobal" por la variable exacta que tú usas en tu sistema.
            int idUsuarioActual = SesionGlobal.IdUsuario;

            Respuesta<bool> respuesta = NUsuario.CambiarClave(idUsuarioActual, txtClaveActual.Text, txtNuevaClave.Text);

            if (respuesta.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Seguridad", "Actualizar", "Cambió su contraseña de acceso.");
                MessageBox.Show(respuesta.mensaje, "Contraseña Cambiada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Cerramos la ventana si tuvo éxito
            }
            else
            {
                // Mostramos el error (probablemente clave antigua incorrecta)
                MessageBox.Show(respuesta.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClaveActual.Focus();
                txtClaveActual.SelectAll();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
