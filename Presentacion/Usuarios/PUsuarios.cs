using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Windows.Forms;
namespace Presentacion.Usuarios
{
    public partial class PUsuarios : Form
    {
        private int idUsuarioSeleccionado = 0;
        public PUsuarios()
        {
            InitializeComponent();
        }

        private void PUsuarios_Load(object sender, EventArgs e)
        {
            cboRol.Items.Add("Administrador");
            cboRol.Items.Add("Bibliotecario");
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;

            cboEstado.Items.Add("Activo");
            cboEstado.Items.Add("Inactivo");
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;

            txtClave.PasswordChar = '*';
            txtConfirmarClave.PasswordChar = '*';

            EstadoInicial();
            CargarGrilla();
        }
        private void CargarGrilla()
        {
            NUsuario negocio = new NUsuario();
            dgvUsuarios.DataSource = negocio.Listar();

            if (dgvUsuarios.Columns["IdUsuario"] != null) dgvUsuarios.Columns["IdUsuario"].Visible = false;
            if (dgvUsuarios.Columns["IdPer"] != null) dgvUsuarios.Columns["IdPer"].Visible = false;
            if (dgvUsuarios.Columns["Pass"] != null) dgvUsuarios.Columns["Pass"].Visible = false;

            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.ReadOnly = true;
        }
        private void EstadoInicial()
        {
            idUsuarioSeleccionado = 0;
            txtNombre.Clear();
            txtUsuario.Clear();
            txtClave.Clear();
            txtConfirmarClave.Clear();
            cboRol.SelectedIndex = -1;
            cboEstado.SelectedIndex = 0; // Activo por defecto
            chkMostrarContrasena.Checked = false;

            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
        }
        private int ObtenerIdPer() => cboRol.SelectedItem.ToString() == "Administrador" ? 1 : 2;

        // Convierte el combo de estado al bool que espera la BD
        private string ObtenerEstado() => cboEstado.SelectedItem.ToString(); // "Activo" o "Inactivo"

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrarContrasena.Checked)
            {
                txtClave.PasswordChar = '\0';
                txtConfirmarClave.PasswordChar = '\0';
            }
            else
            {
                txtClave.PasswordChar = '*';
                txtConfirmarClave.PasswordChar = '*';
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtClave.Text != txtConfirmarClave.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboRol.SelectedIndex == -1 || cboEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un Rol y un Estado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EUsuario obj = new EUsuario
            {
                Nombre = txtNombre.Text,
                Usuario = txtUsuario.Text,
                Pass = txtClave.Text,     
                IdPer = ObtenerIdPer(),     
                Estado = ObtenerEstado()     
            };

            Respuesta<bool> respuesta = NUsuario.Insertar(obj);
            if (respuesta.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Usuarios", "Insertar",
    $"Registró al nuevo usuario '{txtNombre.Text}' con rol {cboRol.Text}.");
                MessageBox.Show(respuesta.mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EstadoInicial();
                CargarGrilla();
            }
            else
            {
                MessageBox.Show(respuesta.mensaje, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idUsuarioSeleccionado == 0) return;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("El Nombre y el Usuario son obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtClave.Text) && txtClave.Text != txtConfirmarClave.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EUsuario obj = new EUsuario
            {
                IdUsuario = idUsuarioSeleccionado,
                Nombre = txtNombre.Text,
                Usuario = txtUsuario.Text,
                Pass = txtClave.Text,   // Vacío = la BD mantiene la anterior
                IdPer = ObtenerIdPer(),  // ✅ int
                Estado = ObtenerEstado()  // ✅ bool
            };

            Respuesta<bool> respuesta = NUsuario.Actualizar(obj);
            if (respuesta.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Usuarios", "Actualizar",
    $"Actualizó los datos del usuario '{txtNombre.Text}'.");
                MessageBox.Show(respuesta.mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EstadoInicial();
                CargarGrilla();
            }
            else
            {
                MessageBox.Show(respuesta.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
            idUsuarioSeleccionado = Convert.ToInt32(fila.Cells["IdUsuario"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtUsuario.Text = fila.Cells["Usuario"].Value.ToString();
            txtClave.Clear();
            txtConfirmarClave.Clear();

            // IdPer → seleccionar el combo de rol
            int idPer = Convert.ToInt32(fila.Cells["IdPer"].Value);
            cboRol.SelectedIndex = (idPer == 1) ? 0 : 1;

            // Estado bool → seleccionar el combo de estado
            string estadoTexto = fila.Cells["Estado"].Value.ToString();

            // Si el texto dice "Activo", seleccionamos el índice 0. Si no, el índice 1.
            cboEstado.SelectedIndex = (estadoTexto == "Activo") ? 0 : 1;

            btnGuardar.Enabled = false;
            btnActualizar.Enabled = true;
        }
    }
}
