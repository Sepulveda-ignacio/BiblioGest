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
    public partial class PProv : FormBase
    {
        private NLocPro capaNegocioPro = new NLocPro();
        private NLocReg capaNegocioReg = new NLocReg();
        private bool esNuevo = false;
        private List<ELocPro> listaOriginalProvincias = new List<ELocPro>(); // Cache para búsqueda rápida
        private Timer timerBusqueda;
        private Label lblResultados;
        private ComboBox cboFiltroRegion; // Opcional: filtro por región

        public PProv()
        {
            InitializeComponent();
        }

        private void PProv_Load(object sender, EventArgs e)
        {
            CargarComboBox();
            EstadoBotones(false);
            CargarGrilla();
            ConfigurarBusqueda();
        }

        private void ConfigurarBusqueda()
        {
            // Búsqueda en tiempo real mientras escribe
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            // Búsqueda con tecla Enter
            txtBuscar.KeyPress += txtBuscar_KeyPress;

            // Tooltip para el campo de búsqueda
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtBuscar, "Buscar por: Nombre de provincia o región\n(Puedes usar mayúsculas/minúsculas, con o sin tildes)");
            toolTip.SetToolTip(btnBus, "Ejecutar búsqueda");
            toolTip.SetToolTip(btnLimBus, "Limpiar búsqueda y mostrar todos");

            // Crear etiqueta para mostrar resultados
            CrearLabelResultados();

            // Opcional: Agregar filtro por región (descomentar si se desea usar)
            // AgregarFiltroPorRegion();
        }

        private void CrearLabelResultados()
        {
            lblResultados = new Label();
            lblResultados.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblResultados.Location = new System.Drawing.Point(712, 90);
            lblResultados.Size = new System.Drawing.Size(356, 25);
            lblResultados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblResultados.Text = "📊 Total de provincias: 0";
            lblResultados.ForeColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(lblResultados);
        }

        private void AgregarFiltroPorRegion()
        {
            // Crear ComboBox de filtro por región
            cboFiltroRegion = new ComboBox();
            cboFiltroRegion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFiltroRegion.Location = new System.Drawing.Point(712, 65);
            cboFiltroRegion.Size = new System.Drawing.Size(356, 28);
            cboFiltroRegion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            cboFiltroRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroRegion.Items.Add("Todas las regiones");

            // Cargar regiones
            try
            {
                var regiones = capaNegocioReg.Listar();
                foreach (var reg in regiones)
                {
                    cboFiltroRegion.Items.Add(reg.Nombre);
                }
                cboFiltroRegion.SelectedIndex = 0;
                cboFiltroRegion.SelectedIndexChanged += cboFiltroRegion_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar regiones para filtro: " + ex.Message);
            }

            this.panel2.Controls.Add(cboFiltroRegion);

            // Ajustar posición del label de resultados
            if (lblResultados != null)
            {
                lblResultados.Location = new System.Drawing.Point(712, 100);
            }
        }

        private void cboFiltroRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            RealizarBusqueda(); // Refrescar búsqueda con filtro de región
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Búsqueda automática después de 500ms de inactividad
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

        // Método para eliminar tildes y comparar sin distinción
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

            // Obtener filtro de región si existe
            string regionFiltro = null;
            if (cboFiltroRegion != null && cboFiltroRegion.SelectedIndex > 0)
            {
                regionFiltro = cboFiltroRegion.SelectedItem.ToString();
            }

            if (string.IsNullOrWhiteSpace(filtro) && string.IsNullOrEmpty(regionFiltro))
            {
                CargarGrilla();
                return;
            }

            try
            {
                // Usar la lista cacheada para búsqueda más rápida
                if (listaOriginalProvincias == null || listaOriginalProvincias.Count == 0)
                {
                    listaOriginalProvincias = capaNegocioPro.Listar();
                }

                string filtroNormalizado = QuitarTildes(filtro);
                bool esNumero = int.TryParse(filtro, out int idBusqueda);

                var listaFiltrada = listaOriginalProvincias
                    .Where(p =>
                        // Filtro por región (si está seleccionado)
                        (string.IsNullOrEmpty(regionFiltro) || (p.Reg != null && p.Reg.Nombre == regionFiltro)) &&
                        (
                            // Si no hay texto de búsqueda, mostrar todo (solo filtro por región)
                            string.IsNullOrWhiteSpace(filtro) ||
                            // Búsqueda por ID (si el filtro es número)
                            (esNumero && p.IdPro == idBusqueda) ||
                            // Búsqueda por nombre de provincia (sin tildes)
                            QuitarTildes(p.Nombre).Contains(filtroNormalizado) ||
                            // Búsqueda por nombre de región (sin tildes)
                            (p.Reg != null && QuitarTildes(p.Reg.Nombre).Contains(filtroNormalizado))
                        )
                    )
                    .Select(p => new
                    {
                        IdPro = p.IdPro,
                        NombreProvincia = p.Nombre,
                        NombreRegion = p.Reg != null ? p.Reg.Nombre : "Sin Región",
                        IdReg = p.IdReg
                    }).ToList();

                // Actualizar el DataGridView con los resultados
                dgvProvincias.DataSource = listaFiltrada;

                // Ocultar columnas de ID
                if (dgvProvincias.Columns["IdPro"] != null) dgvProvincias.Columns["IdPro"].Visible = false;
                if (dgvProvincias.Columns["IdReg"] != null) dgvProvincias.Columns["IdReg"].Visible = false;

                // Configurar encabezados
                if (dgvProvincias.Columns["NombreProvincia"] != null)
                {
                    dgvProvincias.Columns["NombreProvincia"].HeaderText = "Provincia";
                    dgvProvincias.Columns["NombreProvincia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvProvincias.Columns["NombreRegion"] != null)
                {
                    dgvProvincias.Columns["NombreRegion"].HeaderText = "Región";
                    dgvProvincias.Columns["NombreRegion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                // Mostrar resultados encontrados
                if (lblResultados != null)
                {
                    if (listaFiltrada.Count == 0)
                    {
                        lblResultados.Text = "🔍 No se encontraron coincidencias";
                        lblResultados.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        string filtroInfo = "";
                        if (!string.IsNullOrWhiteSpace(filtro))
                            filtroInfo = $" para '{filtro}'";
                        if (!string.IsNullOrEmpty(regionFiltro))
                            filtroInfo += $" en región '{regionFiltro}'";

                        lblResultados.Text = $"✅ Se encontraron {listaFiltrada.Count} resultado(s){filtroInfo}";
                        lblResultados.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarContadorResultados(int total)
        {
            if (lblResultados != null)
            {
                lblResultados.Text = $"📊 Total de provincias: {total}";
                lblResultados.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void CargarComboBox()
        {
            try
            {
                cboRegiones.DataSource = capaNegocioReg.Listar();
                cboRegiones.DisplayMember = "Nombre";
                cboRegiones.ValueMember = "IdReg";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las regiones: " + ex.Message);
            }
        }

        private void EstadoBotones(bool modoEdicion)
        {
            txtNombrePro.ReadOnly = !modoEdicion;
            cboRegiones.Enabled = modoEdicion;

            btnGuardar.Enabled = modoEdicion;
            btnCancelar.Enabled = modoEdicion;

            btnNuevo.Enabled = !modoEdicion;
            btnEditar.Enabled = !modoEdicion;
            btnEliminar.Enabled = !modoEdicion;

            dgvProvincias.Enabled = !modoEdicion;
            txtBuscar.Enabled = !modoEdicion;
            btnBus.Enabled = !modoEdicion;
            btnLimBus.Enabled = !modoEdicion;
        }

        private void CargarGrilla()
        {
            try
            {
                listaOriginalProvincias = capaNegocioPro.Listar();

                var listaFormateada = listaOriginalProvincias.Select(p => new
                {
                    IdPro = p.IdPro,
                    NombreProvincia = p.Nombre,
                    NombreRegion = p.Reg != null ? p.Reg.Nombre : "Sin Región",
                    IdReg = p.IdReg
                }).ToList();

                dgvProvincias.DataSource = listaFormateada;

                if (dgvProvincias.Columns["IdPro"] != null) dgvProvincias.Columns["IdPro"].Visible = false;
                if (dgvProvincias.Columns["IdReg"] != null) dgvProvincias.Columns["IdReg"].Visible = false;

                if (dgvProvincias.Columns["NombreProvincia"] != null)
                {
                    dgvProvincias.Columns["NombreProvincia"].HeaderText = "Provincia";
                    dgvProvincias.Columns["NombreProvincia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvProvincias.Columns["NombreRegion"] != null)
                {
                    dgvProvincias.Columns["NombreRegion"].HeaderText = "Región";
                    dgvProvincias.Columns["NombreRegion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                dgvProvincias.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                dgvProvincias.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
                dgvProvincias.AutoResizeRows();
                dgvProvincias.Refresh();

                ActualizarContadorResultados(listaOriginalProvincias.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            txtIdPro.Clear();
            txtNombrePro.Clear();
            cboRegiones.SelectedIndex = 0;
            EstadoBotones(true);
            txtNombrePro.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProvincias.CurrentRow != null)
            {
                esNuevo = false;

                txtIdPro.Text = dgvProvincias.CurrentRow.Cells["IdPro"].Value.ToString();
                txtNombrePro.Text = dgvProvincias.CurrentRow.Cells["NombreProvincia"].Value.ToString();
                cboRegiones.SelectedValue = Convert.ToInt32(dgvProvincias.CurrentRow.Cells["IdReg"].Value);

                EstadoBotones(true);
                txtNombrePro.Focus();
            }
            else
            {
                MessageBox.Show("Seleccione una provincia para editar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtIdPro.Clear();
            txtNombrePro.Clear();
            EstadoBotones(false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePro.Text) || cboRegiones.SelectedValue == null)
            {
                MessageBox.Show("Debe ingresar un nombre y seleccionar una región.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ELocPro Ent = new ELocPro();
            Ent.Nombre = txtNombrePro.Text;
            Ent.IdReg = Convert.ToInt32(cboRegiones.SelectedValue);

            Respuesta<bool> resultado;

            if (esNuevo)
            {
                resultado = NLocPro.Ingresar(Ent);
            }
            else
            {
                Ent.IdPro = Convert.ToInt32(txtIdPro.Text);
                resultado = NLocPro.Actualizar(Ent);
            }

            if (resultado.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Provincias", esNuevo ? "Insertar" : "Actualizar",
                    $"{(esNuevo ? "Registró" : "Actualizó")} la provincia '{txtNombrePro.Text}'.");
                MessageBox.Show("Operación realizada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtIdPro.Clear();
                txtNombrePro.Clear();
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
            if (dgvProvincias.CurrentRow != null)
            {
                var res = MessageBox.Show("¿Está seguro de eliminar esta provincia?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    int idParaEliminar = Convert.ToInt32(dgvProvincias.CurrentRow.Cells["IdPro"].Value);
                    Respuesta<bool> resultado = NLocPro.Eliminar(idParaEliminar);

                    if (resultado.estado)
                    {
                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Provincias", "Eliminar",
                            $"Eliminó la provincia ID {idParaEliminar}.");
                        MessageBox.Show("Provincia eliminada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Seleccione una provincia para eliminar.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBus_Click(object sender, EventArgs e)
        {
            RealizarBusqueda();
        }

        private void btnLimBus_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();

            // Si existe filtro de región, resetearlo
            if (cboFiltroRegion != null)
            {
                cboFiltroRegion.SelectedIndex = 0;
            }

            CargarGrilla();
            txtBuscar.Focus();
        }
    }
}