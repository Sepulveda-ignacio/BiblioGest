using Entidad;
using Negocio;
using Presentacion.AAClases;
using Presentacion.Clientes;
using Presentacion.Libros;
using System;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class PReservas : Form
    {
        private int idLectorSeleccionado = 0;
        private int idLibroSeleccionado = 0;
        public PReservas()
        {
            InitializeComponent();
        }

        private void PReservas_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }
        private void CargarGrilla()
        {
            try
            {
                NReserva negocio = new NReserva();
                dgvReservas.DataSource = negocio.ListarActivas();

                // Ocultamos los IDs técnicos
                if (dgvReservas.Columns["IdReserva"] != null) dgvReservas.Columns["IdReserva"].Visible = false;
                if (dgvReservas.Columns["IdLibro"] != null) dgvReservas.Columns["IdLibro"].Visible = false; // <--- ¡AGREGA ESTA LÍNEA!

                dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvReservas.ReadOnly = true;
                dgvReservas.RowTemplate.Height = 35;
                dgvReservas.ColumnHeadersHeight = 35;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las reservas pendientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarLector_Click(object sender, EventArgs e)
        {
            using (PClientes form = new PClientes())
            {
                form.ModoBusqueda = true; // ¡Le avisamos que viene como buscador!

                if (form.ShowDialog() == DialogResult.OK)
                {
                    idLectorSeleccionado = form.IdSeleccionado;
                    txtLector.Text = form.NombreSeleccionado;
                }
            }
        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            using (PLibros form = new PLibros())
            {
                form.ModoBusqueda = true; // ¡Le avisamos que viene como buscador!

                if (form.ShowDialog() == DialogResult.OK)
                {
                    idLibroSeleccionado = form.IdSeleccionado;
                    txtLibro.Text = form.NombreSeleccionado;
                }
            }

        }

        private void btnGenerarReserva_Click(object sender, EventArgs e)
        {
            if (idLectorSeleccionado == 0 || idLibroSeleccionado == 0)
            {
                MessageBox.Show("Por favor, busque y seleccione un Lector y un Libro primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Empaquetar los datos
            EReserva nuevaReserva = new EReserva();
            nuevaReserva.IdLector = idLectorSeleccionado;
            nuevaReserva.IdLibro = idLibroSeleccionado;

            // 3. Enviar a guardar
            Respuesta<bool> respuesta = NReserva.Insertar(nuevaReserva);

            if (respuesta.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Reservas", "Insertar", $"Registró reserva del lector ID {idLectorSeleccionado} para el libro ID {idLibroSeleccionado}.");
                MessageBox.Show(respuesta.mensaje, "Reserva Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Limpiar pantalla
                idLectorSeleccionado = 0;
                idLibroSeleccionado = 0;
                txtLector.Clear();
                txtLibro.Clear();

                // 5. Refrescar la tabla
                CargarGrilla();
            }
            else
            {
                MessageBox.Show(respuesta.mensaje, "Error al Reservar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnularReserva_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro que desea anular esta reserva y devolver el stock al libro?", "Confirmar Anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int idReserva = Convert.ToInt32(dgvReservas.CurrentRow.Cells["IdReserva"].Value);

                    // El procedimiento que armamos necesita el IdLibro para devolverle el +1 de stock
                    // Si tu grilla no tiene la columna IdLibro, la agregamos en el SP Bus_Reservas_Activas
                    int idLibro = Convert.ToInt32(dgvReservas.CurrentRow.Cells["IdLibro"].Value);

                    Respuesta<bool> respuesta = NReserva.Anular(idReserva, idLibro);

                    if (respuesta.estado)
                    {
                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Reservas", "Eliminar",$"Anuló la reserva ID {idReserva} del libro ID {idLibro}.");
                        MessageBox.Show(respuesta.mensaje, "Anulada", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Por favor, seleccione una reserva de la lista para anularla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is Nuevo_Menu menu)
            {
                menu.MostrarDashboard();
            }
            else
            {
                this.Close();
            }
        }
    }
}
