using Entidad;
using Negocio;
using Presentacion.AAClases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion.Prestamos
{
    public partial class PPrestamos : FormBase
    {
        private NPrestamo capaNegocioPrestamo = new NPrestamo();
        private int idLectorSeleccionado = 0;
        public PPrestamos()
        {
            InitializeComponent();
            ConfigurarPantallaInicial();
        }

        private void PPrestamos_Load(object sender, EventArgs e)
        {

        }
        private void ConfigurarPantallaInicial()
        {
            // Bloqueamos la fecha de salida al día de hoy (Regla de negocio)
            dtpFechaSalida.Value = DateTime.Now;
            dtpFechaSalida.Enabled = false;

            // La fecha de devolución por defecto la ponemos para 7 días más
            dtpFechaDevolucion.Value = DateTime.Now.AddDays(7);

            // Configuramos las columnas del Carrito de Libros (dgvCarrito)
            dgvCarrito.Columns.Clear();
            dgvCarrito.Columns.Add("IdLibro", "ID");
            dgvCarrito.Columns.Add("ISBN", "ISBN");
            dgvCarrito.Columns.Add("Titulo", "Título del Libro");
            dgvCarrito.Columns.Add("Cantidad", "Cantidad"); // <--- COLUMNA AGREGADA

            dgvCarrito.Columns["IdLibro"].Visible = false;
            dgvCarrito.Columns["Cantidad"].Width = 80; // Ajuste estético

            // Ocultamos el ID para que se vea limpio
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.AllowUserToAddRows = false; // Quita la fila en blanco del final
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.ReadOnly = true;

            // Por ahora llamamos a un método vacío para la pestaña 1
            CargarGrillaPrestamosActivos();
        }
        private void LimpiarCamposNuevoPrestamo()
        {
            idLectorSeleccionado = 0;
            txtLector.Clear(); // El TextBox bloqueado donde se ve el nombre
            dgvCarrito.Rows.Clear(); // Vaciamos el carrito
            dtpFechaSalida.Value = DateTime.Now;
            dtpFechaDevolucion.Value = DateTime.Now.AddDays(7);
        }
        private void CargarGrillaPrestamosActivos(string filtro = "")
        {
            try
            {
                // 1. Traemos la tabla lista desde la base de datos
                DataTable dtActivos = capaNegocioPrestamo.ListarActivos();

                // 2. Aplicamos el buscador en tiempo real (busca por Lector o por Título del libro)
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    // DefaultView nos permite filtrar DataTables como si fuera SQL
                    dtActivos.DefaultView.RowFilter = $"Lector LIKE '%{filtro}%' OR Titulo LIKE '%{filtro}%'";
                    dgvPrestamos.DataSource = dtActivos.DefaultView;
                }
                else
                {
                    dgvPrestamos.DataSource = dtActivos;
                }

                // 3. Maquillaje de la Grilla
                if (dgvPrestamos.Columns["IdPrestamo"] != null) dgvPrestamos.Columns["IdPrestamo"].Visible = false;

                if (dgvPrestamos.Columns["FechaSalida"] != null) dgvPrestamos.Columns["FechaSalida"].HeaderText = "Fecha Salida";
                if (dgvPrestamos.Columns["FechaDevolucionEsperada"] != null) dgvPrestamos.Columns["FechaDevolucionEsperada"].HeaderText = "Devolución Esperada";
                if (dgvPrestamos.Columns["EstadoLibro"] != null) dgvPrestamos.Columns["EstadoLibro"].HeaderText = "Estado";

                dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los préstamos activos: " + ex.Message, "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarLector_Click(object sender, EventArgs e)
        {
            using (Clientes.PClientes formSeleccion = new Clientes.PClientes(modoSeleccion: true))
            {
                if (formSeleccion.ShowDialog() == DialogResult.OK)
                {
                    idLectorSeleccionado = formSeleccion.IdLectorSeleccionado;
                    txtLector.Text = formSeleccion.NombreLectorSeleccionado;
                }
            }
        }

        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            using (Libros.PLibros formSeleccion = new Libros.PLibros(modoSeleccion: true))
            {
                if (formSeleccion.ShowDialog() == DialogResult.OK)
                {
                    // 1. Validamos que haya stock (la validación extra se hace en PLibros, pero aquí confirmamos)
                    if (formSeleccion.StockDisponible <= 0)
                    {
                        MessageBox.Show("No hay stock disponible de este libro.", "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 2. Validamos que el libro NO esté ya en el carrito
                    foreach (DataGridViewRow fila in dgvCarrito.Rows)
                    {
                        if (Convert.ToInt32(fila.Cells["IdLibro"].Value) == formSeleccion.IdLibroSeleccionado)
                        {
                            MessageBox.Show("Este libro ya se encuentra en el carrito.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // 3. Lo agregamos al carrito CON LA CANTIDAD ELEGIDA
                    int cantidadElegida = Convert.ToInt32(nudCantidad.Value);
                    dgvCarrito.Rows.Add(formSeleccion.IdLibroSeleccionado, formSeleccion.ISBNLibroSeleccionado, formSeleccion.TituloLibroSeleccionado, cantidadElegida);

                    // Reseteamos el selector de cantidad para el próximo libro
                    nudCantidad.Value = 1;
                }
            }
        }

        private void btnQuitarLibro_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.CurrentRow != null)
            {
                dgvCarrito.Rows.Remove(dgvCarrito.CurrentRow);
            }
            else
            {
                MessageBox.Show("Seleccione un libro del carrito para quitarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cancelar el préstamo y vaciar el carrito?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpiarCamposNuevoPrestamo();
                tabControlPrestamos.SelectedTab = tabPageLista; // Regresamos a la pestaña 1 (ajusta el nombre del TabPage si es distinto)
            }
        }

        private void btnProcesarPrestamo_Click(object sender, EventArgs e)
        {
            // 1. Validaciones de la interfaz
            if (idLectorSeleccionado == 0)
            {
                MessageBox.Show("Debe seleccionar un lector.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgvCarrito.Rows.Count == 0)
            {
                MessageBox.Show("El carrito está vacío. Debe agregar al menos un libro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpFechaDevolucion.Value.Date <= dtpFechaSalida.Value.Date)
            {
                MessageBox.Show("La fecha de devolución esperada debe ser mayor a la fecha de salida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Registrar préstamo de los libros en el carrito?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            // 2. Construimos la cabecera
            EPrestamo nuevoPrestamo = new EPrestamo();
            nuevoPrestamo.IdLector = idLectorSeleccionado;
            nuevoPrestamo.IdUsuarioOpera = SesionGlobal.IdUsuario;
            nuevoPrestamo.FechaSalida = dtpFechaSalida.Value;
            nuevoPrestamo.FechaDevolucionEsperada = dtpFechaDevolucion.Value;
            nuevoPrestamo.EstadoGeneral = "Activo";
            nuevoPrestamo.CantidadRenovaciones = 0;

            // 3. PASO CLAVE: Guardamos primero la cabecera
            int idNuevoPrestamo = capaNegocioPrestamo.IngresarCabecera(nuevoPrestamo);

            if (idNuevoPrestamo == -1)
            {
                MessageBox.Show("ATENCIÓN: Este lector tiene una sanción activa en el sistema. No se le pueden prestar libros hasta que cumpla su castigo.", "Lector Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Cortamos la ejecución. ¡No se guardan libros ni cabeceras fantasma!
            }

            // 4. Si pasó la barrera y nos dio un ID válido, guardamos los detalles
            if (idNuevoPrestamo > 0)
            {
                bool detallesCorrectos = true;
                string mensajeError = "";

                // Recorremos el carrito y leemos la nueva columna Cantidad
                foreach (DataGridViewRow fila in dgvCarrito.Rows)
                {
                    int cantidadCopias = Convert.ToInt32(fila.Cells["Cantidad"].Value);

                    // Ciclo for que se repite según la cantidad solicitada
                    for (int i = 0; i < cantidadCopias; i++)
                    {
                        EPrestamoDetalle detalle = new EPrestamoDetalle();
                        detalle.IdPrestamo = idNuevoPrestamo;
                        detalle.IdLibro = Convert.ToInt32(fila.Cells["IdLibro"].Value);
                        detalle.EstadoLibro = "Prestado";
                        // FechaDevolucionReal es NULL por defecto al crear el préstamo

                        Respuesta<bool> resDetalle = NPrestamo.IngresarDetalle(detalle);

                        if (!resDetalle.estado)
                        {
                            detallesCorrectos = false;
                            mensajeError = $"Error al intentar registrar la copia {i + 1} del libro:\n{resDetalle.mensaje}";
                            break; // Si falla un libro (ej. alcanzó el límite), detenemos el ciclo 'for'
                        }
                    }

                    if (!detallesCorrectos) break; // Si el 'for' falló, detenemos el 'foreach'
                }

                // 5. Resultados finales
                if (detallesCorrectos)
                {
                    NAuditoria.Registrar(SesionGlobal.IdUsuario, "Préstamos", "Insertar",
        $"Registró préstamo ID {idNuevoPrestamo} al lector ID {idLectorSeleccionado} con {dgvCarrito.Rows.Count} libro(s). Devolución esperada: {dtpFechaDevolucion.Value:dd/MM/yyyy}.");
                    MessageBox.Show("Préstamo registrado exitosamente en la base de datos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCamposNuevoPrestamo();
                    CargarGrillaPrestamosActivos();
                    tabControlPrestamos.SelectedTab = tabPageLista;
                }
                else
                {
                    MessageBox.Show($"Se generó el préstamo, pero se detuvo en un libro:\n{mensajeError}", "Límite o Error en Detalles", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Error al registrar la cabecera del préstamo en la base de datos.", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione uno o más préstamos de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Preguntamos el estado UNA SOLA VEZ para todas las filas seleccionadas
            DialogResult respuesta = MessageBox.Show(
                $"Va a procesar {dgvPrestamos.SelectedRows.Count} libro(s).\n\n" +
                "¿Los libros fueron DEVUELTOS en buenas condiciones?\n\n" +
                "[Sí] = Devueltos (Suma stock)\n" +
                "[No] = Perdidos (No suma stock)\n" +
                "[Cancelar] = Abortar",
                "Confirmar Devolución Masiva",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Cancel) return;

            string estadoFinal = (respuesta == DialogResult.Yes) ? "Devuelto" : "Perdido";

            int exitosos = 0;
            int fallidos = 0;
            string errores = "";

            foreach (DataGridViewRow fila in dgvPrestamos.SelectedRows)
            {
                int idDetalle = Convert.ToInt32(fila.Cells["IdDetalle"].Value);
                string tituloLibro = fila.Cells["Titulo"].Value.ToString();
                string lector = fila.Cells["Lector"].Value.ToString();

                Respuesta<bool> resultado = NPrestamo.DevolverLibro(idDetalle, estadoFinal);

                if (resultado.estado)
                {
                    NAuditoria.Registrar(SesionGlobal.IdUsuario, "Préstamos", "Actualizar",
                        $"Registró devolución del libro '{tituloLibro}' del lector {lector}. Estado: {estadoFinal}.");
                    exitosos++;
                }
                else
                {
                    fallidos++;
                    errores += $"\n- {tituloLibro}: {resultado.mensaje}";
                }
            }

            // Resumen final
            string resumen = $"Proceso completado.\n✔ Exitosos: {exitosos}";
            if (fallidos > 0) resumen += $"\n✘ Fallidos: {fallidos}{errores}";

            MessageBox.Show(resumen, "Resultado", MessageBoxButtons.OK,
                fallidos > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

            CargarGrillaPrestamosActivos();
        }

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow != null)
            {
                // 1. Atrapamos TODOS los datos de la fila seleccionada
                int idPrestamo = Convert.ToInt32(dgvPrestamos.CurrentRow.Cells["IdPrestamo"].Value);
                string lector = dgvPrestamos.CurrentRow.Cells["Lector"].Value.ToString();
                string fechaSalida = dgvPrestamos.CurrentRow.Cells["FechaSalida"].Value.ToString();
                string fechaDevolucion = dgvPrestamos.CurrentRow.Cells["FechaDevolucionEsperada"].Value.ToString();
                string estado = dgvPrestamos.CurrentRow.Cells["EstadoLibro"].Value.ToString();

                // Si agregas L.RUT a tu Procedimiento Almacenado, puedes cambiar esta línea por:
                // string rut = dgvPrestamos.CurrentRow.Cells["RUT"].Value.ToString();
                string rut = "Sin registrar";

                // 2. Abrimos tu hermoso formulario pasándole la maleta con los datos
                using (PPrestamoDetalle formDetalle = new PPrestamoDetalle(idPrestamo, lector, rut, fechaSalida, fechaDevolucion, estado))
                {
                    formDetalle.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un préstamo de la lista para ver sus detalles.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvPrestamos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPrestamos.Rows.Count > 0 && e.RowIndex >= 0)
            {
                // Capturamos la celda de la fecha esperada
                var celdaFecha = dgvPrestamos.Rows[e.RowIndex].Cells["FechaDevolucionEsperada"].Value;

                if (celdaFecha != null && celdaFecha != DBNull.Value)
                {
                    DateTime fechaEsperada = Convert.ToDateTime(celdaFecha);

                    // Si la fecha esperada ya pasó (es menor a hoy)... ¡Alerta Roja!
                    if (fechaEsperada.Date < DateTime.Now.Date)
                    {
                        // Pintamos el fondo de la fila de un rojo suave y la letra negra/blanca
                        dgvPrestamos.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        dgvPrestamos.Rows[e.RowIndex].DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
