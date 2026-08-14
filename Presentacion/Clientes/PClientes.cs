using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Clientes
{
    public partial class PClientes : Form
    {
        private NLector capaNegocioLector = new NLector();
        private NLocReg capaNegocioReg = new NLocReg();
        private NLocPro capaNegocioPro = new NLocPro();
        private NLocCom capaNegocioCom = new NLocCom();
        private ValidaRut validadorRut = new ValidaRut();
        private bool esNuevo = false;

        // Cache para búsqueda rápida
        private List<ELector> listaOriginalLectores = new List<ELector>();
        private Timer timerBusqueda;

        public bool ModoSeleccion { get; set; } = false;
        public int IdLectorSeleccionado { get; set; }
        public string NombreLectorSeleccionado { get; set; }
        public int IdSeleccionado { get; set; } = 0;
        public string NombreSeleccionado { get; set; } = "";
        public bool ModoBusqueda { get; set; } = false;

        public PClientes()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tabControlClientes.Appearance = TabAppearance.FlatButtons;
            tabControlClientes.ItemSize = new System.Drawing.Size(0, 1);
            tabControlClientes.SizeMode = TabSizeMode.Fixed;

            cboTipoLector.Items.Clear();
            cboTipoLector.Items.Add("Alumno");
            cboTipoLector.Items.Add("Profesor");
            cboTipoLector.Items.Add("Apoderado");
            cboTipoLector.Items.Add("Funcionario");
            cboTipoLector.DropDownStyle = ComboBoxStyle.DropDownList;

            ConfigurarContador();
            CargarComboRegiones();
            CargarGrilla();
            ConfigurarBusqueda();

            if (ModoBusqueda == true)
            {
                btnCance.Visible = true;
                btnNuevo.Visible = false;
                btnGuardar.Visible = false;
                btnEditar.Visible = false;
                btnEliminar.Visible = false;
                this.Text = "Seleccionar Lector";
            }
            else
            {
                btnCance.Visible = false;
            }
        }

        private void ConfigurarContador()
        {
            if (lblContador != null)
            {
                lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                lblContador.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);

                ToolTip toolTip = new ToolTip();
                toolTip.SetToolTip(lblContador, "Total de clientes/lectores registrados en el sistema");
            }
        }

        private void ConfigurarBusqueda()
        {
            // Mejorar búsqueda con delay
            txtBuscar.TextChanged -= txtBuscar_TextChanged;
            txtBuscar.TextChanged += txtBuscar_TextChanged_Mejorado;
            txtBuscar.KeyPress += txtBuscar_KeyPress;
        }

        private void ActualizarContadorClientes(int total, string filtro = "")
        {
            if (lblContador != null)
            {
                if (string.IsNullOrWhiteSpace(filtro))
                {
                    // Vista normal
                    lblContador.Text = $"👥 Total de clientes: {total}";
                    lblContador.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
                    lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                }
                else
                {
                    // Resultado de búsqueda
                    if (total == 0)
                    {
                        lblContador.Text = "🔍 No se encontraron clientes";
                        lblContador.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        lblContador.Text = $"✅ Se encontraron {total} cliente(s) para '{filtro}'";
                        lblContador.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }

        private void txtBuscar_TextChanged_Mejorado(object sender, EventArgs e)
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

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                CargarGrilla(txtBuscar.Text.Trim());
            }
        }

        private string QuitarTildes(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return texto;

            string normalized = texto.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();

            foreach (char c in normalized)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC).ToUpper();
        }

        private void CambiarPestaña(TabPage pestaña)
        {
            tabControlClientes.SelectedTab = pestaña;
        }

        private void LimpiarCampos()
        {
            txtIdLector.Clear();
            txtNombre.Clear();
            txtRut.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtEmail.Clear();
            cboRegion.SelectedIndex = -1;
            cboProvincia.DataSource = null;
            cboComuna.DataSource = null;
            cboTipoLector.SelectedIndex = -1;
            txtCurso.Clear();
        }

        private void CargarComboRegiones()
        {
            try
            {
                cboRegion.DataSource = capaNegocioReg.Listar();
                cboRegion.DisplayMember = "Nombre";
                cboRegion.ValueMember = "IdReg";
                cboRegion.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar regiones: " + ex.Message); }
        }

        private void CargarGrilla(string filtro = "")
        {
            try
            {
                listaOriginalLectores = capaNegocioLector.Listar();
                var listaLectores = listaOriginalLectores;

                string filtroOriginal = "";

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    filtroOriginal = filtro;
                    string filtroUpper = filtro.ToUpper();
                    listaLectores = listaOriginalLectores.Where(l =>
                        l.Nombre.ToUpper().Contains(filtroUpper) ||
                        l.Rut.ToUpper().Contains(filtroUpper) ||
                        (l.Com != null && l.Com.Nombre.ToUpper().Contains(filtroUpper)) ||
                        l.TipoLector.ToUpper().Contains(filtroUpper)
                    ).ToList();
                }

                var listaFormateada = listaLectores.Select(l => new
                {
                    IdLector = l.IdLector,
                    IdCom = l.IdCom,
                    Nombre = l.Nombre,
                    Rut = l.Rut,
                    TipoLector = l.TipoLector,
                    Curso = l.Curso,
                    Comuna = l.Com != null ? l.Com.Nombre : "Sin Comuna",
                    Direccion = l.Direccion,
                    Tel = l.Tel,
                    Email = l.Email,
                    SuspendidoHasta = l.SuspendidoHasta
                }).ToList();

                dgvClientes.DataSource = listaFormateada;

                // Actualizar contador bonito
                ActualizarContadorClientes(listaFormateada.Count, filtroOriginal);

                // Ocultamos y renombramos columnas
                if (dgvClientes.Columns["IdLector"] != null) dgvClientes.Columns["IdLector"].Visible = false;
                if (dgvClientes.Columns["IdCom"] != null) dgvClientes.Columns["IdCom"].Visible = false;

                if (dgvClientes.Columns["TipoLector"] != null) dgvClientes.Columns["TipoLector"].HeaderText = "Tipo de Lector";
                if (dgvClientes.Columns["SuspendidoHasta"] != null) dgvClientes.Columns["SuspendidoHasta"].HeaderText = "Suspendido Hasta";
                if (dgvClientes.Columns["Direccion"] != null) dgvClientes.Columns["Direccion"].HeaderText = "Dirección";
                if (dgvClientes.Columns["Tel"] != null) dgvClientes.Columns["Tel"].HeaderText = "Teléfono";

                dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        private void cboRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRegion.SelectedValue != null && cboRegion.SelectedValue is int idReg)
            {
                var provincias = capaNegocioPro.Listar().Where(p => p.IdReg == idReg).ToList();
                cboProvincia.DataSource = provincias;
                cboProvincia.DisplayMember = "Nombre";
                cboProvincia.ValueMember = "IdPro";
            }
        }

        private void cboProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProvincia.SelectedValue != null && cboProvincia.SelectedValue is int idPro)
            {
                var comunas = capaNegocioCom.Listar().Where(c => c.IdPro == idPro).ToList();
                cboComuna.DataSource = comunas;
                cboComuna.DisplayMember = "Nombre";
                cboComuna.ValueMember = "IdCom";
            }
        }

        private void CargarComboProvincia(int idReg)
        {
            var provincias = capaNegocioPro.Listar().Where(p => p.IdReg == idReg).ToList();
            cboProvincia.DataSource = provincias;
            cboProvincia.DisplayMember = "Nombre";
            cboProvincia.ValueMember = "IdPro";
            cboProvincia.SelectedIndex = -1;
        }

        private void CargarComboComunas(int idPro)
        {
            var comunas = capaNegocioCom.Listar().Where(c => c.IdPro == idPro).ToList();
            cboComuna.DataSource = comunas;
            cboComuna.DisplayMember = "Nombre";
            cboComuna.ValueMember = "IdCom";
            cboComuna.SelectedIndex = -1;
        }

        private void txtRut_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtRut.Text))
            {
                if (!validadorRut.validarRut(txtRut.Text))
                {
                    MessageBox.Show("El RUT ingresado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRut.Focus();
                    txtRut.SelectAll();
                }
                else
                {
                    txtRut.Text = validadorRut.formatoRut(txtRut.Text);
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            LimpiarCampos();
            CambiarPestaña(tabPageEditar);
            txtNombre.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                esNuevo = false;
                LimpiarCampos();

                txtIdLector.Text = dgvClientes.CurrentRow.Cells["IdLector"].Value.ToString();
                txtNombre.Text = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();
                txtRut.Text = dgvClientes.CurrentRow.Cells["Rut"].Value.ToString();
                txtTelefono.Text = dgvClientes.CurrentRow.Cells["Tel"].Value?.ToString();
                txtDireccion.Text = dgvClientes.CurrentRow.Cells["Direccion"].Value?.ToString();
                txtEmail.Text = dgvClientes.CurrentRow.Cells["Email"].Value?.ToString();
                cboTipoLector.Text = dgvClientes.CurrentRow.Cells["TipoLector"].Value?.ToString();
                txtCurso.Text = dgvClientes.CurrentRow.Cells["Curso"].Value?.ToString();

                if (dgvClientes.CurrentRow.Cells["IdCom"].Value != null)
                {
                    int idComunaSeleccionada = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdCom"].Value);
                    var infoComuna = capaNegocioCom.Listar().FirstOrDefault(c => c.IdCom == idComunaSeleccionada);

                    if (infoComuna != null)
                    {
                        var infoProvincia = capaNegocioPro.Listar().FirstOrDefault(p => p.IdPro == infoComuna.IdPro);

                        if (infoProvincia != null)
                        {
                            cboRegion.SelectedValue = infoProvincia.IdReg;
                            CargarComboProvincia(infoProvincia.IdReg);
                            cboProvincia.SelectedValue = infoComuna.IdPro;
                            CargarComboComunas(infoComuna.IdPro);
                            cboComuna.SelectedValue = idComunaSeleccionada;
                        }
                    }
                }

                CambiarPestaña(tabPageEditar);
            }
            else
            {
                MessageBox.Show("Seleccione un cliente de la lista.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            CambiarPestaña(tabPageLista);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el Nombre del lector.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!validadorRut.validarRut(txtRut.Text))
            {
                MessageBox.Show("El RUT ingresado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboComuna.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione la Región, Provincia y Comuna.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ELector Ent = new ELector();
            Ent.Nombre = txtNombre.Text;
            Ent.Rut = txtRut.Text;
            Ent.Tel = txtTelefono.Text;
            Ent.Direccion = txtDireccion.Text;
            Ent.Email = txtEmail.Text;
            Ent.IdCom = Convert.ToInt32(cboComuna.SelectedValue);
            Ent.TipoLector = cboTipoLector.Text;
            Ent.Curso = txtCurso.Text;

            Respuesta<bool> resultado;

            if (esNuevo)
                resultado = NLector.Ingresar(Ent);
            else
            {
                Ent.IdLector = Convert.ToInt32(txtIdLector.Text);
                resultado = NLector.Actualizar(Ent);
            }

            if (resultado.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Clientes", esNuevo ? "Insertar" : "Actualizar",
                    $"{(esNuevo ? "Registró" : "Actualizó")} al cliente '{txtNombre.Text}'.");

                MessageBox.Show("Cliente guardado correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarGrilla();
                CambiarPestaña(tabPageLista);
            }
            else
            {
                string msj = string.IsNullOrEmpty(resultado.mensaje) ? "Error al guardar." : resultado.mensaje;
                MessageBox.Show(msj, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este cliente?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int idParaEliminar = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdLector"].Value);
                    Respuesta<bool> resultado = NLector.Eliminar(idParaEliminar);

                    if (resultado.estado)
                    {
                        string nombreEliminado = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();

                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Clientes", "Eliminar",
                            $"Eliminó al cliente '{nombreEliminado}' ID {idParaEliminar}.");

                        MessageBox.Show("Cliente eliminado.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Este método se mantiene pero la búsqueda mejorada usa el otro
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Este método ya no se usa directamente, se usa txtBuscar_TextChanged_Mejorado
        }

        public PClientes(bool modoSeleccion = false)
        {
            InitializeComponent();
            this.ModoSeleccion = modoSeleccion;

            if (this.ModoSeleccion)
            {
                btnNuevo.Visible = false;
                btnEditar.Visible = false;
                btnEliminar.Visible = false;
                this.Text = "Seleccione un Lector";
            }
            CargarGrilla();
        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ModoBusqueda == true)
            {
                IdSeleccionado = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdLector"].Value);
                NombreSeleccionado = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                IdLectorSeleccionado = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["IdLector"].Value);
                NombreLectorSeleccionado = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCance_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cboTipoLector_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboComuna_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}