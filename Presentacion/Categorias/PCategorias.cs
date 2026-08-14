using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Categorias
{
    public partial class PCategorias : FormBase
    {
        private NCategoria capaNegocioCategoria = new NCategoria();
        private List<ECategoria> listaOriginalCategorias = new List<ECategoria>();
        private Timer timerBusqueda;

        public PCategorias()
        {
            InitializeComponent();
            ConfigurarContador();
            CargarGrilla();
        }

        private void PCategorias_Load(object sender, EventArgs e)
        {

        }

        private void ConfigurarContador()
        {
            // Configurar estilo inicial del label
            if (lblContador != null)
            {
                lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                lblContador.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);

                // Agregar Tooltip
                ToolTip toolTip = new ToolTip();
                toolTip.SetToolTip(lblContador, "Total de categorías registradas en el sistema");
            }
        }

        private void ActualizarContadorCategorias(int total, string filtro = "")
        {
            if (lblContador != null)
            {
                if (string.IsNullOrWhiteSpace(filtro))
                {
                    // Vista normal - muestra total
                    lblContador.Text = $"📁 Total de categorías: {total}";
                    lblContador.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
                    lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                }
                else
                {
                    // Resultado de búsqueda
                    if (total == 0)
                    {
                        lblContador.Text = "🔍 No se encontraron categorías";
                        lblContador.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        lblContador.Text = $"✅ Se encontraron {total} categoría(s) para '{filtro}'";
                        lblContador.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }

        private void CargarGrilla(string filtro = "")
        {
            try
            {
                listaOriginalCategorias = capaNegocioCategoria.Listar();
                List<ECategoria> listaFiltrada = listaOriginalCategorias;

                string filtroOriginal = "";

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    filtroOriginal = filtro;
                    filtro = filtro.ToUpper();
                    listaFiltrada = listaOriginalCategorias
                        .Where(x => x.Nombre.ToUpper().Contains(filtro))
                        .ToList();
                }

                dgvCategorias.DataSource = listaFiltrada;

                // Actualizar contador bonito
                ActualizarContadorCategorias(listaFiltrada.Count, filtroOriginal);

                if (dgvCategorias.Columns["IdCategoria"] != null)
                    dgvCategorias.Columns["IdCategoria"].Visible = false;

                if (dgvCategorias.Columns["Nombre"] != null)
                    dgvCategorias.Columns["Nombre"].HeaderText = "Nombre de la Categoría";

                dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        // Búsqueda con delay (mejorada)
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (timerBusqueda == null)
            {
                timerBusqueda = new Timer();
                timerBusqueda.Interval = 500;
                timerBusqueda.Tick += TimerBusqueda_Tick;
            }
            timerBusqueda.Stop();
            timerBusqueda.Start();
        }

        private void TimerBusqueda_Tick(object sender, EventArgs e)
        {
            timerBusqueda.Stop();
            CargarGrilla(txtBuscar.Text.Trim());
        }

        // Si prefieres búsqueda instantánea (sin delay), usa este método en lugar del anterior:
        /*
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla(txtBuscar.Text.Trim());
        }
        */

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (P_ModalCategoria modal = new P_ModalCategoria())
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    CargarGrilla();
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value);
                string nombre = dgvCategorias.CurrentRow.Cells["Nombre"].Value.ToString();

                using (P_ModalCategoria modal = new P_ModalCategoria(id, nombre))
                {
                    if (modal.ShowDialog() == DialogResult.OK)
                    {
                        CargarGrilla();
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una categoría para editar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar esta categoría?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int idParaEliminar = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value);
                    Respuesta<bool> resultado = NCategoria.Eliminar(idParaEliminar);

                    if (resultado.estado)
                    {
                        string nombreEliminado = dgvCategorias.CurrentRow.Cells["Nombre"].Value.ToString();

                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Categorías", "Eliminar",
                            $"Eliminó la categoría '{nombreEliminado}' ID {idParaEliminar}.");

                        MessageBox.Show("Categoría eliminada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrilla();
                    }
                    else
                    {
                        string msj = string.IsNullOrEmpty(resultado.mensaje) ? "Error al eliminar." : resultado.mensaje;
                        MessageBox.Show(msj, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}