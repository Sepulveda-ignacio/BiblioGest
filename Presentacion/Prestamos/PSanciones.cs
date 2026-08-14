using Entidad;
using Negocio;
using Presentacion.AAClases;
using Presentacion.Clientes;
using System;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class PSanciones : Form
    {
        private int idLectorSeleccionado = 0;
        public PSanciones()
        {
            InitializeComponent();
        }

        private void PSanciones_Load(object sender, EventArgs e)
        {
            dtpFechaFin.MinDate = DateTime.Now.AddDays(1);

            CargarGrilla();
        }
        private void CargarGrilla()
        {
            try
            {
                NSancion negocio = new NSancion();
                dgvSanciones.DataSource = negocio.Listar();

                // Ocultamos los IDs técnicos para no ensuciar la vista
                if (dgvSanciones.Columns["IdSancion"] != null) dgvSanciones.Columns["IdSancion"].Visible = false;
                if (dgvSanciones.Columns["IdLector"] != null) dgvSanciones.Columns["IdLector"].Visible = false;

                // Formateamos la grilla para que se vea nivel ERP
                dgvSanciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSanciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSanciones.ReadOnly = true;
                dgvSanciones.RowTemplate.Height = 35;
                dgvSanciones.ColumnHeadersHeight = 35;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial de sanciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarLector_Click(object sender, EventArgs e)
        {
            using (PClientes form = new PClientes())
            {
                form.ModoBusqueda = true;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    idLectorSeleccionado = form.IdSeleccionado;
                    txtLector.Text = form.NombreSeleccionado;
                }
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (idLectorSeleccionado == 0)
            {
                MessageBox.Show("Por favor, busque y seleccione un Lector al cual sancionar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Debe ingresar un motivo para dejar registro de la sanción.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Empaquetar los datos
            ESancion nuevaSancion = new ESancion();
            nuevaSancion.IdLector = idLectorSeleccionado;
            nuevaSancion.FechaFin = dtpFechaFin.Value;
            nuevaSancion.Motivo = txtMotivo.Text;

            // ¡Magia Pura! Sacamos el ID del bibliotecario directamente de la sesión actual
            // Asegúrate de que la ruta hacia tu SesionGlobal sea la correcta
            nuevaSancion.IdUsuarioAplica = Presentacion.AAClases.SesionGlobal.IdUsuario;

            // 3. Mandar a guardar
            Respuesta<bool> respuesta = NSancion.Insertar(nuevaSancion);

            if (respuesta.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Sanciones", "Insertar", $"Aplicó sanción al lector ID {idLectorSeleccionado} hasta el {dtpFechaFin.Value:dd/MM/yyyy}. Motivo: {txtMotivo.Text}");
                MessageBox.Show(respuesta.mensaje, "Sanción Aplicada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Limpiar pantalla
                idLectorSeleccionado = 0;
                txtLector.Clear();
                txtMotivo.Clear();
                dtpFechaFin.Value = DateTime.Now.AddDays(1);

                CargarGrilla(); // Refrescamos
            }
            else
            {
                MessageBox.Show(respuesta.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLevantarSancion_Click(object sender, EventArgs e)
        {
            if (dgvSanciones.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro que desea levantar esta sanción? El lector quedará habilitado inmediatamente para pedir libros.", "Confirmar Perdón", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int idSancion = Convert.ToInt32(dgvSanciones.CurrentRow.Cells["IdSancion"].Value);

                    Respuesta<bool> respuesta = NSancion.Eliminar(idSancion);

                    if (respuesta.estado)
                    {
                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Sanciones", "Eliminar",$"Levantó la sanción ID {idSancion}.");
                        MessageBox.Show(respuesta.mensaje, "Sanción Levantada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrilla(); // Refrescamos
                    }
                    else
                    {
                        MessageBox.Show(respuesta.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una sanción del historial para levantarla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
