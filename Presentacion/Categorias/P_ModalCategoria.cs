using Entidad;
using Negocio;
using System;
using Presentacion.AAClases;
using System.Windows.Forms;

namespace Presentacion.Categorias
{
    public partial class P_ModalCategoria : Form
    {
        private int idCategoriaActual = 0;
        public P_ModalCategoria()
        {
            InitializeComponent();
            this.Text = "Nueva Categoría";
        }

        private void P_ModalCategoria_Load(object sender, EventArgs e)
        {

        }
        public P_ModalCategoria(int id, string nombre)
        {
            InitializeComponent();
            this.Text = "Editar Categoría";

            // Llenamos las variables y la caja de texto
            idCategoriaActual = id;
            txtNombre.Text = nombre;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre de la categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ECategoria Ent = new ECategoria()
            {
                IdCategoria = idCategoriaActual, // Mandamos el ID (0 si es nuevo, el real si estamos editando)
                Nombre = txtNombre.Text.Trim()
            };

            Respuesta<bool> resultado;

            // Decidimos si Ingresar o Actualizar dependiendo del ID
            if (idCategoriaActual == 0)
                resultado = NCategoria.Ingresar(Ent);
            else
                resultado = NCategoria.Actualizar(Ent);

            if (resultado.estado)
            {
                NAuditoria.Registrar(SesionGlobal.IdUsuario, "Categorías", idCategoriaActual == 0 ? "Insertar" : "Actualizar",
        $"{(idCategoriaActual == 0 ? "Registró" : "Actualizó")} la categoría '{txtNombre.Text.Trim()}'.");

    this.DialogResult = DialogResult.OK;
    this.Close();
            }
            else
            {
                string msj = string.IsNullOrEmpty(resultado.mensaje) ? "Error al guardar." : resultado.mensaje;
                MessageBox.Show(msj, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
