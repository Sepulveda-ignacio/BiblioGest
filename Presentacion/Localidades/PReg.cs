using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Presentacion.Localidades
{
    public partial class PReg : FormBase
    {
        private NLocReg capaNegocio = new NLocReg();
        private bool esNuevo = false;
        private List<ELocReg> listaOriginalRegiones = new List<ELocReg>();
        private Timer timerBusqueda;
        private Label lblResultados;

        public PReg()
        {
            InitializeComponent();
        }

        private void PReg_Load(object sender, EventArgs e)
        {
            EstadoBotones(false);
            CargarGrilla();
            ConfigurarBusqueda();
        }

        private void ConfigurarBusqueda()
        {
            // Remover evento viejo si existe
            txtBuscar.TextChanged -= txtBuscar_TextChanged;

            // Agregar eventos mejorados
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            txtBuscar.KeyPress += txtBuscar_KeyPress;

            // Tooltips
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtBuscar, "Buscar por nombre de región\n(Puedes usar mayúsculas/minúsculas, con o sin tildes)");

            // Crear label de resultados
            CrearLabelResultados();
        }

        private void CrearLabelResultados()
        {
            lblResultados = new Label();
            lblResultados.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblResultados.Location = new System.Drawing.Point(733, 95);
            lblResultados.Size = new System.Drawing.Size(356, 25);
            lblResultados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblResultados.Text = "📊 Total de regiones: 0";
            lblResultados.ForeColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(lblResultados);
        }

        private void ActualizarContadorResultados(int total)
        {
            if (lblResultados != null)
            {
                lblResultados.Text = $"📊 Total de regiones: {total}";
                lblResultados.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void ActualizarResultadoBusqueda(int total, string filtro)
        {
            if (lblResultados != null)
            {
                if (total == 0)
                {
                    lblResultados.Text = "🔍 No se encontraron coincidencias";
                    lblResultados.ForeColor = System.Drawing.Color.OrangeRed;
                }
                else
                {
                    lblResultados.Text = $"✅ Se encontraron {total} resultado(s) para '{filtro}'";
                    lblResultados.ForeColor = System.Drawing.Color.Green;
                }
            }
        }


        private void TimerBusqueda_Tick(object sender, EventArgs e)
        {
            timerBusqueda.Stop();
            RealizarBusqueda();
        }

        private string QuitarTildes(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return texto;

            string normalized = texto.Normalize(NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();

            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC).ToUpper();
        }

        private void RealizarBusqueda()
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(filtro))
            {
                CargarGrilla();
                return;
            }

            try
            {
                if (listaOriginalRegiones == null || listaOriginalRegiones.Count == 0)
                {
                    listaOriginalRegiones = capaNegocio.Listar();
                }

                string filtroNormalizado = QuitarTildes(filtro);
                bool esNumero = int.TryParse(filtro, out int idBusqueda);

                var listaFiltrada = listaOriginalRegiones
                    .Where(r =>
                        (esNumero && r.IdReg == idBusqueda) ||
                        QuitarTildes(r.Nombre).Contains(filtroNormalizado)
                    )
                    .ToList();

                dgvRegiones.DataSource = null;
                dgvRegiones.DataSource = listaFiltrada;

                ConfigurarColumnasGrilla();

                // ✅ Actualizar label con los resultados de búsqueda
                ActualizarResultadoBusqueda(listaFiltrada.Count, filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrilla()
        {
            if (dgvRegiones.Columns["IdReg"] != null)
                dgvRegiones.Columns["IdReg"].Visible = false;

            if (dgvRegiones.Columns["Nombre"] != null)
            {
                dgvRegiones.Columns["Nombre"].HeaderText = "Región";
                dgvRegiones.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            dgvRegiones?.Invalidate();
            dgvRegiones?.Refresh();
        }

        private void EstadoBotones(bool modoEdicion)
        {
            txtNombreReg.ReadOnly = !modoEdicion;
            btnGuardar.Enabled = modoEdicion;
            btnCancelar.Enabled = modoEdicion;

            btnNuevo.Enabled = !modoEdicion;
            btnEditar.Enabled = !modoEdicion;
            btnEliminar.Enabled = !modoEdicion;

            dgvRegiones.Enabled = !modoEdicion;
            txtBuscar.Enabled = !modoEdicion;
            btnBus.Enabled = !modoEdicion;
            btnLimBus.Enabled = !modoEdicion;
        }

        private void CargarGrilla()
        {
            try
            {
                listaOriginalRegiones = capaNegocio.Listar();
                dgvRegiones.DataSource = null;
                dgvRegiones.DataSource = listaOriginalRegiones;

                ConfigurarColumnasGrilla();

                dgvRegiones.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                dgvRegiones.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
                dgvRegiones.AutoResizeRows();
                dgvRegiones.Refresh();

                // ✅ Actualizar contador total
                ActualizarContadorResultados(listaOriginalRegiones.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBus_Click(object sender, EventArgs e)
        {
            RealizarBusqueda();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            txtIdReg.Clear();
            txtNombreReg.Clear();
            EstadoBotones(true);
            txtNombreReg.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvRegiones.CurrentRow != null)
            {
                esNuevo = false;
                txtIdReg.Text = dgvRegiones.CurrentRow.Cells["IdReg"].Value.ToString();
                txtNombreReg.Text = dgvRegiones.CurrentRow.Cells["Nombre"].Value.ToString();
                EstadoBotones(true);
                txtNombreReg.Focus();
            }
            else
            {
                MessageBox.Show("Seleccione una región de la lista para editar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtIdReg.Clear();
            txtNombreReg.Clear();
            EstadoBotones(false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreReg.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ELocReg Ent = new ELocReg();
            Ent.Nombre = txtNombreReg.Text;

            Respuesta<bool> resultado;

            if (esNuevo)
            {
                resultado = NLocReg.Ingresar(Ent);
            }
            else
            {
                Ent.IdReg = Convert.ToInt32(txtIdReg.Text);
                resultado = NLocReg.Actualizar(Ent);
            }

            if (resultado.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Regiones", esNuevo ? "Insertar" : "Actualizar",
                    $"{(esNuevo ? "Registró" : "Actualizó")} la región '{txtNombreReg.Text}'.");
                MessageBox.Show("Operación realizada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtIdReg.Clear();
                txtNombreReg.Clear();
                EstadoBotones(false);
                CargarGrilla();
            }
            else
            {
                string msjError = string.IsNullOrEmpty(resultado.mensaje) ? "Ocurrió un problema al guardar el registro." : resultado.mensaje;
                MessageBox.Show(msjError, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRegiones.CurrentRow != null)
            {
                var res = MessageBox.Show("¿Está seguro de eliminar esta región?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    int idParaEliminar = Convert.ToInt32(dgvRegiones.CurrentRow.Cells["IdReg"].Value);
                    Respuesta<bool> resultado = NLocReg.Eliminar(idParaEliminar);

                    if (resultado.estado)
                    {
                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Regiones", "Eliminar",
                            $"Eliminó la región ID {idParaEliminar}.");
                        MessageBox.Show("Región eliminada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrilla();
                    }
                    else
                    {
                        string msjError = string.IsNullOrEmpty(resultado.mensaje) ? "No se pudo eliminar el registro." : resultado.mensaje;
                        MessageBox.Show(msjError, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una región de la lista para eliminar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimBus_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarGrilla();
            txtBuscar.Focus();
        }

        private void dgvRegiones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Selección de fila en la grilla
        }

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

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                RealizarBusqueda();
            }
        }
    }
}