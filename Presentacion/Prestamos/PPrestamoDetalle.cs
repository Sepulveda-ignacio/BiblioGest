using Entidad;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class PPrestamoDetalle : Form
    {
        private int idPrestamoActual;
        public PPrestamoDetalle()
        {
            InitializeComponent();
        }

        private void PPrestamoDetalle_Load(object sender, EventArgs e)
        {
            CargarGrillaLibros();
        }
        public PPrestamoDetalle(int idPrestamo, string lector, string rut, string fechaSalida, string fechaDevolucion, string estado)
        {
            InitializeComponent();

            idPrestamoActual = idPrestamo;
            lblLector.Text = lector;
            lblRUT.Text = rut;
            lblFechaPrestamo.Text = fechaSalida;
            lblFechaDevolucion.Text = fechaDevolucion;
            lblEstado.Text = estado;
        }
        private void CargarGrillaLibros()
        {
            try
            {

                DataTable dtLibros = NPrestamoDetalle.Instancia.ListarDetalleParaGrilla(idPrestamoActual);
                dgvDetalles.DataSource = dtLibros;
                if (dgvDetalles.Columns["IdLibro"] != null) dgvDetalles.Columns["IdLibro"].Visible = false;
                dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDetalles.ReadOnly = true;
                dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los libros del préstamo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
