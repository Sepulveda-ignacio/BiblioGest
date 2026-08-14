using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Libros
{
    public partial class PLibros : FormBase
    {
        private NLibro capaNegocioLibro = new NLibro();
        private NCategoria capaNegocioCategoria = new NCategoria(); 
        private bool esNuevo = false;
        public bool ModoSeleccion { get; set; } = false;
        public int IdLibroSeleccionado { get; set; }
        public string TituloLibroSeleccionado { get; set; }
        public string ISBNLibroSeleccionado { get; set; }
        public int StockDisponible { get; set; }
        public int IdSeleccionado { get; set; } = 0;
        public string NombreSeleccionado { get; set; } = "";
        public bool ModoBusqueda { get; set; } = false; // <--- ¡Esta es la bandera mágica!
        public PLibros()
        {
            InitializeComponent();
            tabControlLibros.Appearance = TabAppearance.FlatButtons;
            tabControlLibros.ItemSize = new System.Drawing.Size(0, 1);
            tabControlLibros.SizeMode = TabSizeMode.Fixed;

            CargarComboCategorias();
            CargarGrilla();
        }
        private void ActualizarContadorLibros(int total, string filtro = "")
        {
            if (lblContador != null)
            {
                if (string.IsNullOrWhiteSpace(filtro))
                {
                    // Vista normal - muestra total
                    lblContador.Text = $"📚 Total de libros: {total}";
                    lblContador.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246); // Azul bonito
                    lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                }
                else
                {
                    // Resultado de búsqueda
                    if (total == 0)
                    {
                        lblContador.Text = "🔍 No se encontraron libros";
                        lblContador.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        lblContador.Text = $"✅ Se encontraron {total} libro(s) para '{filtro}'";
                        lblContador.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }

        private void PLibros_Load(object sender, EventArgs e)
        {
            if (ModoBusqueda == true)
            {
                btnCance.Visible = true; // Lo hacemos visible solo aquí
                btnNuevo.Visible = false;
                btnGuardar.Visible = false;
                btnEditar.Visible = false;
                btnEliminar.Visible = false;

                this.Text = "Seleccionar Libro";
            }
            else
            {
                btnCance.Visible = false;
            }
        }
        private void CambiarPestaña(TabPage pestaña)
        {
            tabControlLibros.SelectedTab = pestaña;
        }
        private void CargarComboCategorias()
        {
            try
            {
                cboCategoria.DataSource = capaNegocioCategoria.Listar();
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "IdCategoria";
                cboCategoria.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar categorías: " + ex.Message); }
        }
        private void LimpiarCampos()
        {
            txtIdLibro.Clear();
            txtISBN.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            txtEditorial.Clear();
            txtStock.Clear();
            cboCategoria.SelectedIndex = -1;
            cboEstadoFisico.SelectedIndex = -1; 
        }
        private void CargarGrilla(string filtro = "")
        {
            try
            {
                List<ELibro> listaLibros = capaNegocioLibro.Listar();
                List<ECategoria> listaCategorias = capaNegocioCategoria.Listar();

                // Formateamos para cruzar el nombre de la categoría en memoria
                var listaFormateada = listaLibros.Select(l => new
                {
                    IdLibro = l.IdLibro,
                    IdCategoria = l.IdCategoria,
                    ISBN = l.ISBN,
                    Titulo = l.Titulo,
                    Autor = l.Autor,
                    Editorial = l.Editorial,
                    Categoria = listaCategorias.FirstOrDefault(c => c.IdCategoria == l.IdCategoria)?.Nombre ?? "Sin Categoría",
                    Stock = l.Stock,
                    EstadoFisico = l.EstadoFisico
                }).ToList();

                string filtroOriginal = "";

                // Buscador
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    filtroOriginal = filtro;
                    filtro = filtro.ToUpper();
                    listaFormateada = listaFormateada.Where(x =>
                        x.Titulo.ToUpper().Contains(filtro) ||
                        x.ISBN.ToUpper().Contains(filtro) ||
                        x.Autor.ToUpper().Contains(filtro) ||
                        x.Categoria.ToUpper().Contains(filtro)
                    ).ToList();
                }

                dgvLibros.DataSource = listaFormateada;

                // ✅ Actualizar contador bonito
                ActualizarContadorLibros(listaFormateada.Count, filtroOriginal);

                if (dgvLibros.Columns["IdLibro"] != null) dgvLibros.Columns["IdLibro"].Visible = false;
                if (dgvLibros.Columns["IdCategoria"] != null) dgvLibros.Columns["IdCategoria"].Visible = false;

                if (dgvLibros.Columns["EstadoFisico"] != null) dgvLibros.Columns["EstadoFisico"].HeaderText = "Estado Físico";

                dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar libros: " + ex.Message); }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarGrilla(txtBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            LimpiarCampos();
            label3.Text = "Nuevo Libro";
            CambiarPestaña(tabPageEditar);
            txtISBN.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                esNuevo = false;
                LimpiarCampos();
                label3.Text = "Editar Libro";

                txtIdLibro.Text = dgvLibros.CurrentRow.Cells["IdLibro"].Value.ToString();
                txtISBN.Text = dgvLibros.CurrentRow.Cells["ISBN"].Value.ToString();
                txtTitulo.Text = dgvLibros.CurrentRow.Cells["Titulo"].Value.ToString();
                txtAutor.Text = dgvLibros.CurrentRow.Cells["Autor"].Value.ToString();
                txtEditorial.Text = dgvLibros.CurrentRow.Cells["Editorial"].Value.ToString();
                txtStock.Text = dgvLibros.CurrentRow.Cells["Stock"].Value.ToString();

                cboCategoria.SelectedValue = Convert.ToInt32(dgvLibros.CurrentRow.Cells["IdCategoria"].Value);
                cboEstadoFisico.Text = dgvLibros.CurrentRow.Cells["EstadoFisico"].Value?.ToString();

                CambiarPestaña(tabPageEditar);
            }
            else
            {
                MessageBox.Show("Seleccione un libro de la lista.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            CambiarPestaña(tabPageLista);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || cboCategoria.SelectedValue == null)
            {
                MessageBox.Show("El Título y la Categoría son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stockParse;
            if (!int.TryParse(txtStock.Text, out stockParse))
            {
                MessageBox.Show("El Stock debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ELibro Ent = new ELibro();
            Ent.ISBN = txtISBN.Text;
            Ent.Titulo = txtTitulo.Text;
            Ent.Autor = txtAutor.Text;
            Ent.Editorial = txtEditorial.Text;
            Ent.Stock = stockParse;
            Ent.EstadoFisico = cboEstadoFisico.Text;
            Ent.IdCategoria = Convert.ToInt32(cboCategoria.SelectedValue);

            Respuesta<bool> resultado;

            if (esNuevo)
                resultado = NLibro.Ingresar(Ent);
            else
            {
                Ent.IdLibro = Convert.ToInt32(txtIdLibro.Text);
                resultado = NLibro.Actualizar(Ent);
            }

            if (resultado.estado)
            {
                if (resultado.estado)
                {
                    NAuditoria.Registrar(SesionGlobal.IdUsuario, "Libros", esNuevo ? "Insertar" : "Actualizar",
        $"{(esNuevo ? "Registró" : "Actualizó")} el libro '{txtTitulo.Text}'.");

                    MessageBox.Show("Libro guardado correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarGrilla();
                    CambiarPestaña(tabPageLista);
                }
            }
            else
            {
                string msj = string.IsNullOrEmpty(resultado.mensaje) ? "Error al guardar." : resultado.mensaje;
                MessageBox.Show(msj, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este libro?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int idParaEliminar = Convert.ToInt32(dgvLibros.CurrentRow.Cells["IdLibro"].Value);
                    Respuesta<bool> resultado = NLibro.Eliminar(idParaEliminar);

                    if (resultado.estado)
                    {

                        string tituloEliminado = dgvLibros.CurrentRow.Cells["Titulo"].Value.ToString();

                        NAuditoria.Registrar(SesionGlobal.IdUsuario, "Libros", "Eliminar",
                            $"Eliminó el libro '{tituloEliminado}' ID {idParaEliminar}.");

                        MessageBox.Show("Libro eliminado correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        public PLibros(bool modoSeleccion = false)
        {
            InitializeComponent();
            this.ModoSeleccion = modoSeleccion;

            if (this.ModoSeleccion)
            {
                btnNuevo.Visible = false;
                btnEditar.Visible = false;
                btnEliminar.Visible = false;
                this.Text = "Seleccione Libro para Préstamo";
            }
            CargarComboCategorias();
            CargarGrilla();
        }

        private void dgvLibros_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ModoBusqueda == true)
            {
                // 1. MODO BÚSQUEDA: 
                // Atrapamos el ID y el Título de la fila seleccionada
                IdSeleccionado = Convert.ToInt32(dgvLibros.CurrentRow.Cells["IdLibro"].Value);

                // Ojo aquí: Si en tu grilla la columna se llama "Título" (con tilde), ponlo con tilde.
                NombreSeleccionado = dgvLibros.CurrentRow.Cells["Titulo"].Value.ToString();

                this.DialogResult = DialogResult.OK; // Avisamos que encontramos el libro
                this.Close(); // Cerramos la ventana de búsqueda
            }
            else
            {
                IdLibroSeleccionado = Convert.ToInt32(dgvLibros.Rows[e.RowIndex].Cells["IdLibro"].Value);
                TituloLibroSeleccionado = dgvLibros.Rows[e.RowIndex].Cells["Titulo"].Value.ToString();
                ISBNLibroSeleccionado = dgvLibros.Rows[e.RowIndex].Cells["ISBN"].Value.ToString();
                StockDisponible = Convert.ToInt32(dgvLibros.Rows[e.RowIndex].Cells["Stock"].Value);

                if (StockDisponible <= 0)
                {
                    MessageBox.Show("No hay stock disponible de este libro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCance_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
