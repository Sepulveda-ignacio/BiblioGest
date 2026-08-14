using Entidad;
using Negocio;
using Datos;
using Presentacion.AAClases;
using Presentacion.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace Presentacion
{
    public partial class Nuevo_Menu : Form

    {
        private Form formularioActivo = null;
        private Timer timerReloj = new Timer();
        public Nuevo_Menu()
        {
            InitializeComponent();

        }
        // Método para esconder todos los submenús
        private void OcultarSubMenus()
        {
            if (pnlSubCatalogos.Visible) pnlSubCatalogos.Visible = false;
            if (panel2.Visible) panel2.Visible = false; // Transacciones
            if (panel4.Visible) panel4.Visible = false; // Reportes
            if (panel5.Visible) panel5.Visible = false; // Ayuda
            if (panel6.Visible) panel6.Visible = false; // Sistema

            // NUEVO: Apagamos también el sub-nivel de localidades
            if (pnlSubLocalidades != null && pnlSubLocalidades.Visible)
                pnlSubLocalidades.Visible = false;
        }
        private void ConfigurarReloj()
        {
            // Configuramos la fecha fija de hoy (Ej: martes, 19 de mayo de 2026)
            lblFecha.Text = DateTime.Now.ToLongDateString();

            // Configuramos el timer para que "haga tick" cada 1 segundo (1000 milisegundos)
            timerReloj.Interval = 1000;
            timerReloj.Tick += TimerReloj_Tick;
            timerReloj.Start();
        }
        private void TimerReloj_Tick(object sender, EventArgs e)
        {
            // Formato de hora, minutos y segundos (Ej: 19:04:44)
            lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        // Método para mostrar el submenú seleccionado
        private void MostrarSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                OcultarSubMenus();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }
        private void Nuevo_Menu_Load(object sender, EventArgs e)
        {
            OcultarSubMenus();

            // 2. Personalizamos los textos con el usuario logueado
            label3.Text = $"¡Bienvenido, {SesionGlobal.Nombre}!";
            btnAdmin.Text = SesionGlobal.Nombre; // El texto de arriba a la derecha
                                                 // Si el usuario NO es Administrador (IdRol != 1)
            if (SesionGlobal.IdRol != 1)
            {
                // Ocultamos el GroupBox que contiene la lista de actividad
                grpActividadReciente.Visible = false;

                // Si quieres, puedes mover la lista de Usuarios Recientes para que ocupe el lugar vacío
                grpUsuariosRecientes.Location = grpActividadReciente.Location;
                grpUsuariosRecientes.Width = 800; // O el ancho que prefieras para que se vea mejor
            }
            // 3. El Guardia de Seguridad (Roles)
            if (SesionGlobal.IdRol == 2) // Si es Bibliotecario
            {
                btnUsuarios.Visible = false;     // Ocultar botón Usuarios
                btnAuditoria.Visible = false;    // Ocultar botón Auditoría
            }
            label11.Text = "0"; // O le pasas la variable cuando la tengas

            // 4. Cargar las estadísticas en las tarjetas
            CargarEstadisticas();
            ConfigurarReloj();
            CargarActividadReciente();
            CargarUsuariosRecientes();
            CargarGrafico();
        }

        private void btnCatalogos_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(pnlSubCatalogos);

            // Sincronizamos localidades con el estado de catálogos
            pnlSubLocalidades.Visible = pnlSubCatalogos.Visible;
        }

        private void btnTransacciones_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel2);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel4);
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel5);
        }

        private void btnSistema_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panel6);
        }
        private void CargarEstadisticas()
        {
            try
            {
                // Usamos la capa de negocio que creamos antes
                EDashboard stats = NDashboard.VerEstadisticas();

                // Asignamos a tus Labels del diseño (Los números grandes)
                label6.Text = stats.TotalLibros.ToString();
                label7.Text = stats.PrestamosActivos.ToString();
                label9.Text = stats.UsuariosActivos.ToString();

                label11.Text = stats.DevolucionesPendientes.ToString();
            }
            catch (Exception) { /* Ignorar si no hay conexión al inicio */ }
        }
        private void AbrirFormularioHijo(Form formHijo)
        {
            if (formularioActivo != null)
                formularioActivo.Close(); // Cierra el anterior

            OcultarDashboard(); // <--- ¡AQUÍ ESTÁ LA MAGIA! Escondemos las tarjetas

            formularioActivo = formHijo;
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;

            panel3.Controls.Add(formHijo);
            panel3.Tag = formHijo;
            formHijo.BringToFront();
            formHijo.Show();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Clientes.PClientes());
            OcultarSubMenus();
        }
        // Método para esconder el Dashboard
        private void OcultarDashboard()
        {
            pnlBienvenida.Visible = false;
            panel9.Visible = false; // El panel gris que contiene las tarjetas
            grpPrestamosMes.Visible = false;
            grpActividadReciente.Visible = false;
            grpUsuariosRecientes.Visible = false;
        }

        // Método para volver a mostrar el Dashboard
        public void MostrarDashboard()
        {
            // Si hay un formulario abierto, lo cerramos
            if (formularioActivo != null)
                formularioActivo.Close();

            pnlBienvenida.Visible = true;
            panel9.Visible = true;
            grpPrestamosMes.Visible = true;
            grpActividadReciente.Visible = true;
            grpUsuariosRecientes.Visible = true;

            CargarEstadisticas(); // Recargamos los números
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            MostrarDashboard();
            OcultarSubMenus();
        }


        private void btnCategorias_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Categorias.PCategorias());
            OcultarSubMenus();
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Libros.PLibros());
            OcultarSubMenus();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Usuarios.PUsuarios());
            OcultarSubMenus();
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Prestamos.PPrestamos());
            OcultarSubMenus();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Prestamos.PReservas());
            OcultarSubMenus();
        }

        private void btnMultas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Prestamos.PSanciones());
            OcultarSubMenus();
        }

        private void btnCentroReportes_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Reportes.PReportes());
            OcultarSubMenus();
        }

        private void btnAuditoria_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Reportes.PAuditoria());
            OcultarSubMenus();
        }

        private void btnManual_Click(object sender, EventArgs e)
        {
            try
            {
                // Buscamos el manual en la misma carpeta donde se instala el programa (la carpeta Debug/Release)
                string rutaManual = System.IO.Path.Combine(Application.StartupPath, "Manual_Biblioteca.pdf");

                if (System.IO.File.Exists(rutaManual))
                {
                    // Abrimos el PDF mágicamente
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(rutaManual) { UseShellExecute = true });
                }
                else
                {
                    MessageBox.Show("El manual de usuario no se encuentra instalado.\nPor favor, agregue el archivo 'Manual_Biblioteca.pdf' en la carpeta del sistema.", "Archivo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar abrir el manual: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAcerca_Click(object sender, EventArgs e)
        {
            string mensaje = "📚 Sistema de Gestión de Biblioteca\n" +
                             "Versión 1.0 (Build 2026)\n\n" +
                             "Desarrollado y diseñado por:\n" +
                             "Ignacio Sepúlveda Villalobos\n\n" +
                             "© " + DateTime.Now.Year.ToString() + " - Todos los derechos reservados.\n" +
                             "Contacto de soporte técnico interno.";

            MessageBox.Show(mensaje, "Acerca del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCambiarPassword_Click(object sender, EventArgs e)
        {
            OcultarSubMenus();

            // Abrimos la ventana como un Pop-Up modal
            PCambiarClave frm = new PCambiarClave();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cerrar sesión?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1. Limpiamos al usuario de la memoria
                SesionGlobal.CerrarSesion();

                // 2. Ocultamos la casa (Menú)
                this.Hide();

                // 3. Volvemos a abrir la puerta (Login)
                Nuevo_Login formLogin = new Nuevo_Login();
                formLogin.Show();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Está seguro que desea salir del sistema?",
               "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLocalidades_Click(object sender, EventArgs e)
        {
            if (pnlSubLocalidades.Visible == false)
            {
                pnlSubLocalidades.Visible = true;
            }
            else
            {
                pnlSubLocalidades.Visible = false;
            }
        }

        private void btnRegiones_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Localidades.PReg());
            OcultarSubMenus();
        }

        private void btnProvincias_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Localidades.PProv());
            OcultarSubMenus();
        }

        private void btncomuna_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Presentacion.Localidades.PCom());
            OcultarSubMenus();
        }
        private void CargarActividadReciente()
        {
            lstActividad.Items.Clear();

            // Llamamos a la BD usando la Capa de Negocio
            DataTable dtActividad = NDashboard.ObtenerActividadReciente();

            // Recorremos los datos reales y los agregamos a la lista
            foreach (DataRow fila in dtActividad.Rows)
            {
                lstActividad.Items.Add("▶ " + fila["DescripcionCompleta"].ToString());
            }

            // Mensaje por si la tabla está vacía
            if (lstActividad.Items.Count == 0)
                lstActividad.Items.Add("No hay actividad reciente registrada.");
        }

        private void CargarUsuariosRecientes()
        {
            // Configuración visual
            lvwUsuarios.View = View.Details;
            lvwUsuarios.GridLines = true;
            lvwUsuarios.FullRowSelect = true;

            lvwUsuarios.Columns.Clear();
            lvwUsuarios.Columns.Add("Nombre Lector", 150);
            lvwUsuarios.Columns.Add("Tipo", 100);

            lvwUsuarios.Items.Clear();

            // Llamamos a la BD
            DataTable dtLectores = NDashboard.ObtenerLectoresRecientes();

            // Llenamos el ListView con los lectores reales
            foreach (DataRow fila in dtLectores.Rows)
            {
                ListViewItem item = new ListViewItem(fila["Nombre"].ToString());
                item.SubItems.Add(fila["TipoLector"].ToString());

                lvwUsuarios.Items.Add(item);
            }
        }
        private void CargarGrafico()
        {
            try
            {
                DataTable dtDatos = NDashboard.ObtenerDatosGrafico();
                chartPrestamos.Series.Clear();
                chartPrestamos.ChartAreas[0].AxisX.Interval = 1;

                var serie = chartPrestamos.Series.Add("Préstamos");
                serie.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                // Estilo Visual
                serie.Color = Color.FromArgb(59, 130, 246);
                serie["PixelPointWidth"] = "40";
                chartPrestamos.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                chartPrestamos.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

                // Lógica de llenado por NÚMERO
                for (int i = 5; i >= 0; i--)
                {
                    DateTime fechaMes = DateTime.Now.AddMonths(-i);
                    int numeroMes = fechaMes.Month; // Extraemos el número (Ej: 5)

                    // Nombre solo para mostrarlo bonito abajo en el gráfico
                    string nombreMesVisible = fechaMes.ToString("MMM", new System.Globalization.CultureInfo("es-ES")).Replace(".", "");

                    // Buscamos matemáticamente el mes en los datos de SQL
                    DataRow[] filaEncontrada = dtDatos.Select($"NumeroMes = {numeroMes}");

                    if (filaEncontrada.Length > 0)
                    {
                        // Si hay datos, levantamos la barra
                        serie.Points.AddXY(nombreMesVisible, filaEncontrada[0]["Cantidad"]);
                    }
                    else
                    {
                        // Si no hay datos, barra en 0
                        serie.Points.AddXY(nombreMesVisible, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                // Silencioso
            }
        }

    }
}
