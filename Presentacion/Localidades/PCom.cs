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
    public partial class PCom : FormBase
    {
        private NLocCom capaNegocioCom = new NLocCom();
        private NLocPro capaNegocioPro = new NLocPro();
        private NLocReg capaNegocioReg = new NLocReg();
        private bool esNuevo = false;

        // Cache para búsqueda rápida
        private List<ELocCom> listaOriginalComunas = new List<ELocCom>();
        private List<ELocPro> listaProvinciasCache = new List<ELocPro>();
        private Timer timerBusqueda;
        private Label lblResultados;

        public PCom()
        {
            InitializeComponent();
        }

        private void PCom_Load(object sender, EventArgs e)
        {
            CargarComboRegiones();
            EstadoBotones(false);
            CargarGrilla();
            ConfigurarBusqueda();
        }

        private void ConfigurarBusqueda()
        {
            // Búsqueda en tiempo real
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            txtBuscar.KeyPress += txtBuscar_KeyPress;

            // Tooltips
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtBuscar, "Buscar por: Comuna, Provincia o Región\n(Puedes usar mayúsculas/minúsculas, con o sin tildes)");
            toolTip.SetToolTip(btnBus, "Ejecutar búsqueda");
            toolTip.SetToolTip(btnLimBus, "Limpiar búsqueda y mostrar todos");

            // Label de resultados
            CrearLabelResultados();
        }

        private void CrearLabelResultados()
        {
            lblResultados = new Label();
            lblResultados.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblResultados.Location = new System.Drawing.Point(668, 132);
            lblResultados.Size = new System.Drawing.Size(356, 25);
            lblResultados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblResultados.Text = "📊 Total de comunas: 0";
            lblResultados.ForeColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(lblResultados);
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

        private void TimerBusqueda_Tick(object sender, EventArgs e)
        {
            timerBusqueda.Stop();
            RealizarBusqueda();
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                RealizarBusqueda();
            }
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
                if (listaOriginalComunas == null || listaOriginalComunas.Count == 0)
                {
                    listaOriginalComunas = capaNegocioCom.Listar();
                    listaProvinciasCache = capaNegocioPro.Listar();
                }

                string filtroNormalizado = QuitarTildes(filtro);
                bool esNumero = int.TryParse(filtro, out int idBusqueda);

                var listaCruzada = listaOriginalComunas.Select(c =>
                {
                    var provCompleta = listaProvinciasCache.FirstOrDefault(p => p.IdPro == c.IdPro);
                    return new
                    {
                        IdCom = c.IdCom,
                        NombreComuna = c.Nombre,
                        NombreProvincia = provCompleta != null ? provCompleta.Nombre : "Sin Provincia",
                        IdPro = c.IdPro,
                        NombreRegion = (provCompleta != null && provCompleta.Reg != null) ? provCompleta.Reg.Nombre : "Sin Región",
                        IdReg = provCompleta != null ? provCompleta.IdReg : 0
                    };
                });

                var listaFiltrada = listaCruzada
                    .Where(x =>
                        (esNumero && x.IdCom == idBusqueda) ||
                        QuitarTildes(x.NombreComuna).Contains(filtroNormalizado) ||
                        QuitarTildes(x.NombreProvincia).Contains(filtroNormalizado) ||
                        QuitarTildes(x.NombreRegion).Contains(filtroNormalizado)
                    ).ToList();

                dgvComunas.DataSource = listaFiltrada;

                // Configurar columnas
                ConfigurarColumnasGrilla();

                if (lblResultados != null)
                {
                    if (listaFiltrada.Count == 0)
                    {
                        lblResultados.Text = "🔍 No se encontraron coincidencias";
                        lblResultados.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        lblResultados.Text = $"✅ Se encontraron {listaFiltrada.Count} resultado(s) para '{filtro}'";
                        lblResultados.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrilla()
        {
            if (dgvComunas.Columns["IdCom"] != null) dgvComunas.Columns["IdCom"].Visible = false;
            if (dgvComunas.Columns["IdPro"] != null) dgvComunas.Columns["IdPro"].Visible = false;
            if (dgvComunas.Columns["IdReg"] != null) dgvComunas.Columns["IdReg"].Visible = false;

            if (dgvComunas.Columns["NombreComuna"] != null)
                dgvComunas.Columns["NombreComuna"].HeaderText = "Comuna";
            if (dgvComunas.Columns["NombreProvincia"] != null)
                dgvComunas.Columns["NombreProvincia"].HeaderText = "Provincia";
            if (dgvComunas.Columns["NombreRegion"] != null)
                dgvComunas.Columns["NombreRegion"].HeaderText = "Región";

            if (dgvComunas.Columns["NombreComuna"] != null)
                dgvComunas.Columns["NombreComuna"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dgvComunas.Columns["NombreProvincia"] != null)
                dgvComunas.Columns["NombreProvincia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dgvComunas.Columns["NombreRegion"] != null)
                dgvComunas.Columns["NombreRegion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void ActualizarContadorResultados(int total)
        {
            if (lblResultados != null)
            {
                lblResultados.Text = $"📊 Total de comunas: {total}";
                lblResultados.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void CargarComboRegiones()
        {
            try
            {
                cboRegiones.DataSource = capaNegocioReg.Listar();
                cboRegiones.DisplayMember = "Nombre";
                cboRegiones.ValueMember = "IdReg";
                cboRegiones.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las regiones: " + ex.Message);
            }
        }

        private void CargarComboProvincias(int idReg)
        {
            try
            {
                List<ELocPro> todasLasProvincias = capaNegocioPro.Listar();
                List<ELocPro> provinciasFiltradas = todasLasProvincias.Where(p => p.IdReg == idReg).ToList();

                cboProvincias.DataSource = provinciasFiltradas;
                cboProvincias.DisplayMember = "Nombre";
                cboProvincias.ValueMember = "IdPro";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las provincias: " + ex.Message);
            }
        }

        private void EstadoBotones(bool modoEdicion)
        {
            txtNombreCom.ReadOnly = !modoEdicion;
            cboRegiones.Enabled = modoEdicion;
            cboProvincias.Enabled = modoEdicion;

            btnGuardar.Enabled = modoEdicion;
            btnCancelar.Enabled = modoEdicion;

            btnNuevo.Enabled = !modoEdicion;
            btnEditar.Enabled = !modoEdicion;
            btnEliminar.Enabled = !modoEdicion;

            dgvComunas.Enabled = !modoEdicion;
            txtBuscar.Enabled = !modoEdicion;
            btnBus.Enabled = !modoEdicion;
            btnLimBus.Enabled = !modoEdicion;
        }

        private void CargarGrilla()
        {
            try
            {
                listaOriginalComunas = capaNegocioCom.Listar();
                listaProvinciasCache = capaNegocioPro.Listar();

                var listaFormateada = listaOriginalComunas.Select(c =>
                {
                    var provCompleta = listaProvinciasCache.FirstOrDefault(p => p.IdPro == c.IdPro);
                    return new
                    {
                        IdCom = c.IdCom,
                        NombreComuna = c.Nombre,
                        NombreProvincia = provCompleta != null ? provCompleta.Nombre : "Sin Provincia",
                        IdPro = c.IdPro,
                        NombreRegion = (provCompleta != null && provCompleta.Reg != null) ? provCompleta.Reg.Nombre : "Sin Región",
                        IdReg = provCompleta != null ? provCompleta.IdReg : 0
                    };
                }).ToList();

                dgvComunas.DataSource = listaFormateada;
                ConfigurarColumnasGrilla();

                dgvComunas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                dgvComunas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
                dgvComunas.AutoResizeRows();
                dgvComunas.Refresh();

                ActualizarContadorResultados(listaOriginalComunas.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboRegiones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRegiones.SelectedValue != null && cboRegiones.SelectedValue is int)
            {
                int idRegionSeleccionada = (int)cboRegiones.SelectedValue;
                CargarComboProvincias(idRegionSeleccionada);
            }
            else
            {
                cboProvincias.DataSource = null;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            txtIdCom.Clear();
            txtNombreCom.Clear();
            cboRegiones.SelectedIndex = -1;
            cboProvincias.DataSource = null;
            EstadoBotones(true);
            txtNombreCom.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvComunas.CurrentRow != null)
            {
                esNuevo = false;

                txtIdCom.Text = dgvComunas.CurrentRow.Cells["IdCom"].Value.ToString();
                txtNombreCom.Text = dgvComunas.CurrentRow.Cells["NombreComuna"].Value.ToString();
                cboRegiones.SelectedValue = Convert.ToInt32(dgvComunas.CurrentRow.Cells["IdReg"].Value);
                cboProvincias.SelectedValue = Convert.ToInt32(dgvComunas.CurrentRow.Cells["IdPro"].Value);

                EstadoBotones(true);
                txtNombreCom.Focus();
            }
            else
            {
                MessageBox.Show("Seleccione una comuna para editar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtIdCom.Clear();
            txtNombreCom.Clear();
            EstadoBotones(false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCom.Text) || cboProvincias.SelectedValue == null)
            {
                MessageBox.Show("Debe ingresar un nombre y seleccionar una provincia válida.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ELocCom Ent = new ELocCom();
            Ent.Nombre = txtNombreCom.Text;
            Ent.IdPro = Convert.ToInt32(cboProvincias.SelectedValue);

            Respuesta<bool> resultado;

            if (esNuevo)
                resultado = NLocCom.Ingresar(Ent);
            else
            {
                Ent.IdCom = Convert.ToInt32(txtIdCom.Text);
                resultado = NLocCom.Actualizar(Ent);
            }

            if (resultado.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Comunas", esNuevo ? "Insertar" : "Actualizar",
                    $"{(esNuevo ? "Registró" : "Actualizó")} la comuna '{txtNombreCom.Text}'.");
                MessageBox.Show("Operación realizada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtIdCom.Clear();
                txtNombreCom.Clear();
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
            if (dgvComunas.CurrentRow != null)
            {
                var res = MessageBox.Show("¿Está seguro de eliminar esta comuna?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    int idParaEliminar = Convert.ToInt32(dgvComunas.CurrentRow.Cells["IdCom"].Value);
                    Respuesta<bool> resultado = NLocCom.Eliminar(idParaEliminar);

                    if (resultado.estado)
                    {
                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Comunas", "Eliminar",
                            $"Eliminó la comuna ID {idParaEliminar}.");
                        MessageBox.Show("Comuna eliminada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una comuna para eliminar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBus_Click(object sender, EventArgs e)
        {
            RealizarBusqueda();
        }

        private void btnLimBus_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarGrilla();
            txtBuscar.Focus();
        }
    }
}