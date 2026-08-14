using ClosedXML.Excel;
using Datos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Negocio;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using static Presentacion.Reportes.PReportes;

namespace Presentacion.Reportes
{
    public partial class PAuditoria : Form
    {
        private Timer timerBusqueda;

        public PAuditoria()
        {
            InitializeComponent();
        }

        private void PAuditoria_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddDays(-7);
            dtpHasta.Value = DateTime.Now;
            ConfigurarContador();
            ConfigurarBusqueda();
            CargarGrilla();
        }

        private void ConfigurarContador()
        {
            if (lblTotal != null)
            {
                lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                lblTotal.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
                lblTotal.Text = "📋 Total registros: 0";

                ToolTip toolTip = new ToolTip();
                toolTip.SetToolTip(lblTotal, "Cantidad total de registros de auditoría");
            }
        }

        private void ConfigurarBusqueda()
        {
            // Búsqueda con delay mientras escribe
            txtFiltroUsuario.TextChanged += txtFiltroUsuario_TextChanged;
            txtFiltroUsuario.KeyPress += txtFiltroUsuario_KeyPress;
        }

        private void ActualizarContadorAuditoria(int total, string filtro = "")
        {
            if (lblTotal != null)
            {
                if (total == 0)
                {
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        lblTotal.Text = $"🔍 No se encontraron registros para '{filtro}'";
                    }
                    else
                    {
                        lblTotal.Text = "📭 No se encontraron registros en el período seleccionado";
                    }
                    lblTotal.ForeColor = System.Drawing.Color.OrangeRed;
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        lblTotal.Text = $"✅ {total} registro(s) encontrado(s) para '{filtro}'";
                        lblTotal.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblTotal.Text = $"📋 Total registros: {total}";
                        lblTotal.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
                    }
                }
                lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            }
        }

        private void txtFiltroUsuario_TextChanged(object sender, EventArgs e)
        {
            // Búsqueda con delay de 500ms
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
            CargarGrillaConFiltro();
        }

        private void txtFiltroUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                CargarGrillaConFiltro();
            }
        }

        private void CargarGrillaConFiltro()
        {
            // Validar fechas
            if (dtpHasta.Value.Date < dtpDesde.Value.Date)
            {
                MessageBox.Show("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Traemos todo de esas fechas desde SQL
            DataTable dt = NAuditoria.Buscar(dtpDesde.Value, dtpHasta.Value);
            string filtroUsuario = txtFiltroUsuario.Text.Trim();
            string filtroAplicado = "";

            // Si el administrador escribió algo en la caja de texto, filtramos los datos
            if (!string.IsNullOrWhiteSpace(filtroUsuario))
            {
                filtroAplicado = filtroUsuario;
                DataView dv = dt.DefaultView;
                string filtro = filtroUsuario.Replace("'", "''");
                dv.RowFilter = $"Usuario LIKE '%{filtro}%' OR Módulo LIKE '%{filtro}%' OR Acción LIKE '%{filtro}%'";
                dgvAuditoria.DataSource = dv.ToTable();
            }
            else
            {
                dgvAuditoria.DataSource = dt;
            }

            // Estética de la grilla
            dgvAuditoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuditoria.ReadOnly = true;
            dgvAuditoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Formatear columnas
            FormatearColumnasGrilla();

            // Actualizar contador bonito
            ActualizarContadorAuditoria(dgvAuditoria.Rows.Count, filtroAplicado);
        }

        private void FormatearColumnasGrilla()
        {
            if (dgvAuditoria.Columns["Fecha"] != null)
            {
                dgvAuditoria.Columns["Fecha"].HeaderText = "📅 Fecha";
                dgvAuditoria.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvAuditoria.Columns["Usuario"] != null)
                dgvAuditoria.Columns["Usuario"].HeaderText = "👤 Usuario";
            if (dgvAuditoria.Columns["Módulo"] != null)
                dgvAuditoria.Columns["Módulo"].HeaderText = "📚 Módulo";
            if (dgvAuditoria.Columns["Acción"] != null)
                dgvAuditoria.Columns["Acción"].HeaderText = "⚡ Acción";
            if (dgvAuditoria.Columns["Detalle"] != null)
                dgvAuditoria.Columns["Detalle"].HeaderText = "📝 Detalle";
        }

        private void CargarGrilla()
        {
            CargarGrillaConFiltro();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (dtpHasta.Value.Date < dtpDesde.Value.Date)
            {
                MessageBox.Show("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CargarGrilla();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFiltroUsuario.Clear();
            dtpDesde.Value = DateTime.Now.AddDays(-7);
            dtpHasta.Value = DateTime.Now;
            CargarGrilla();
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (dgvAuditoria.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la grilla para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF Document|*.pdf";
            sfd.FileName = "Auditoria_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Document pdfDoc = new Document(PageSize.A4.Rotate(), 25f, 25f, 30f, 30f);
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, new FileStream(sfd.FileName, FileMode.Create));

                    writer.PageEvent = new PdfHeaderFooter("AUDITORÍA DEL SISTEMA");

                    pdfDoc.Open();

                    BaseColor azulOscuro = new BaseColor(26, 35, 126);
                    BaseColor azulMedio = new BaseColor(40, 53, 147);
                    BaseColor azulClaro = new BaseColor(197, 202, 233);
                    BaseColor grisClaro = new BaseColor(232, 234, 246);
                    BaseColor blanco = BaseColor.WHITE;
                    BaseColor negro = BaseColor.BLACK;

                    iTextSharp.text.Font fontTitulo = FontFactory.GetFont("Arial", 17, iTextSharp.text.Font.BOLD, blanco);
                    iTextSharp.text.Font fontFecha = FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.ITALIC, blanco);

                    PdfPTable tablaHeader = new PdfPTable(1);
                    tablaHeader.WidthPercentage = 100;
                    tablaHeader.SpacingAfter = 14f;

                    PdfPCell celdaTitulo = new PdfPCell(new Phrase("AUDITORÍA DEL SISTEMA", fontTitulo));
                    celdaTitulo.BackgroundColor = azulMedio;
                    celdaTitulo.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaTitulo.Padding = 10f;
                    celdaTitulo.Border = Rectangle.NO_BORDER;
                    tablaHeader.AddCell(celdaTitulo);

                    PdfPCell celdaFecha = new PdfPCell(new Phrase(
                        "Generado el " + DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy - HH:mm") + " hs", fontFecha));
                    celdaFecha.BackgroundColor = new BaseColor(57, 73, 171);
                    celdaFecha.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaFecha.Padding = 5f;
                    celdaFecha.Border = Rectangle.NO_BORDER;
                    tablaHeader.AddCell(celdaFecha);

                    pdfDoc.Add(tablaHeader);

                    PdfPTable pdfTable = new PdfPTable(dgvAuditoria.Columns.Count);
                    pdfTable.WidthPercentage = 100;

                    iTextSharp.text.Font fontCabecera = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, blanco);
                    iTextSharp.text.Font fontFila = FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.NORMAL, negro);

                    foreach (DataGridViewColumn column in dgvAuditoria.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText.ToUpper(), fontCabecera));
                        cell.BackgroundColor = azulOscuro;
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        cell.Padding = 7f;
                        cell.Border = Rectangle.BOX;
                        cell.BorderColor = azulMedio;
                        pdfTable.AddCell(cell);
                    }

                    int filaIndex = 0;
                    foreach (DataGridViewRow row in dgvAuditoria.Rows)
                    {
                        bool esFilaPar = (filaIndex % 2 == 0);
                        BaseColor colorFondo = esFilaPar ? blanco : grisClaro;

                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            PdfPCell pdfCell = new PdfPCell(new Phrase(cell.Value?.ToString() ?? "", fontFila));
                            pdfCell.BackgroundColor = colorFondo;
                            pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            pdfCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            pdfCell.Padding = 5f;
                            pdfCell.Border = Rectangle.BOX;
                            pdfCell.BorderColor = azulClaro;
                            pdfTable.AddCell(pdfCell);
                        }
                        filaIndex++;
                    }

                    pdfDoc.Add(pdfTable);

                    iTextSharp.text.Font fontPie = FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, azulOscuro);
                    PdfPTable tablaPie = new PdfPTable(1);
                    tablaPie.WidthPercentage = 100;
                    tablaPie.SpacingBefore = 0f;

                    string textoPie = $"📋 Total de registros: {dgvAuditoria.Rows.Count}";
                    if (!string.IsNullOrWhiteSpace(txtFiltroUsuario.Text))
                    {
                        textoPie += $" | Filtro: '{txtFiltroUsuario.Text}'";
                    }
                    textoPie += $" | Período: {dtpDesde.Value:dd/MM/yyyy} - {dtpHasta.Value:dd/MM/yyyy}";

                    PdfPCell celdaPie = new PdfPCell(new Phrase(textoPie, fontPie));
                    celdaPie.BackgroundColor = grisClaro;
                    celdaPie.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celdaPie.Padding = 5f;
                    celdaPie.Border = Rectangle.BOX;
                    celdaPie.BorderColor = azulMedio;
                    tablaPie.AddCell(celdaPie);
                    pdfDoc.Add(tablaPie);

                    pdfDoc.Close();

                    MessageBox.Show("Documento PDF generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a PDF.\nDetalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvAuditoria.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la grilla para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "Auditoria_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Auditoria");
                        int totalColumnas = dgvAuditoria.Columns.Count;

                        // Fila 1: Título del reporte
                        var rangoTitulo = ws.Range(1, 1, 1, totalColumnas);
                        rangoTitulo.Merge();
                        rangoTitulo.Value = "AUDITORÍA DEL SISTEMA";
                        rangoTitulo.Style.Font.Bold = true;
                        rangoTitulo.Style.Font.FontSize = 16;
                        rangoTitulo.Style.Font.FontColor = XLColor.White;
                        rangoTitulo.Style.Fill.BackgroundColor = XLColor.FromHtml("#283593");
                        rangoTitulo.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        rangoTitulo.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        ws.Row(1).Height = 36;

                        // Fila 2: Fecha de generación
                        var rangoFecha = ws.Range(2, 1, 2, totalColumnas);
                        rangoFecha.Merge();
                        rangoFecha.Value = "Generado el: " + DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy - HH:mm") + " hs";
                        rangoFecha.Style.Font.Italic = true;
                        rangoFecha.Style.Font.FontSize = 9;
                        rangoFecha.Style.Font.FontColor = XLColor.White;
                        rangoFecha.Style.Fill.BackgroundColor = XLColor.FromHtml("#3949AB");
                        rangoFecha.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        rangoFecha.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        ws.Row(2).Height = 20;

                        // Fila 3: Separador visual
                        var rangoSeparador = ws.Range(3, 1, 3, totalColumnas);
                        rangoSeparador.Merge();
                        rangoSeparador.Style.Fill.BackgroundColor = XLColor.FromHtml("#E8EAF6");
                        ws.Row(3).Height = 8;

                        int filaCabecera = 4;

                        for (int i = 0; i < totalColumnas; i++)
                        {
                            var celda = ws.Cell(filaCabecera, i + 1);
                            celda.Value = dgvAuditoria.Columns[i].HeaderText.ToUpper();
                            celda.Style.Font.Bold = true;
                            celda.Style.Font.FontSize = 10;
                            celda.Style.Font.FontColor = XLColor.White;
                            celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#5C6BC0");
                            celda.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            celda.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            celda.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            celda.Style.Border.OutsideBorderColor = XLColor.FromHtml("#3949AB");
                            ws.Row(filaCabecera).Height = 22;
                        }

                        for (int i = 0; i < dgvAuditoria.Rows.Count; i++)
                        {
                            bool esFilaPar = (i % 2 == 0);
                            string colorFila = esFilaPar ? "#FFFFFF" : "#E8EAF6";

                            for (int j = 0; j < totalColumnas; j++)
                            {
                                var celda = ws.Cell(i + filaCabecera + 1, j + 1);
                                string valor = dgvAuditoria.Rows[i].Cells[j].Value?.ToString() ?? "";

                                if (int.TryParse(valor, out int numeroEntero))
                                    celda.Value = numeroEntero;
                                else if (DateTime.TryParse(valor, out DateTime fecha))
                                {
                                    celda.Value = fecha;
                                    celda.Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                                }
                                else
                                    celda.Value = valor;

                                celda.Style.Fill.BackgroundColor = XLColor.FromHtml(colorFila);
                                celda.Style.Font.FontSize = 9;
                                celda.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                celda.Style.Border.OutsideBorderColor = XLColor.FromHtml("#C5CAE9");
                                celda.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                ws.Row(i + filaCabecera + 1).Height = 18;
                            }
                        }

                        int filaTotal = dgvAuditoria.Rows.Count + filaCabecera + 1;
                        var rangoPie = ws.Range(filaTotal, 1, filaTotal, totalColumnas);
                        rangoPie.Merge();

                        string textoPie = $"📋 Total de registros: {dgvAuditoria.Rows.Count}";
                        if (!string.IsNullOrWhiteSpace(txtFiltroUsuario.Text))
                        {
                            textoPie += $" | Filtro: '{txtFiltroUsuario.Text}'";
                        }
                        textoPie += $" | Período: {dtpDesde.Value:dd/MM/yyyy} - {dtpHasta.Value:dd/MM/yyyy}";

                        rangoPie.Value = textoPie;
                        rangoPie.Style.Font.Bold = true;
                        rangoPie.Style.Font.FontSize = 9;
                        rangoPie.Style.Font.FontColor = XLColor.FromHtml("#1A237E");
                        rangoPie.Style.Fill.BackgroundColor = XLColor.FromHtml("#E8EAF6");
                        rangoPie.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        rangoPie.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        rangoPie.Style.Border.OutsideBorderColor = XLColor.FromHtml("#3949AB");
                        ws.Row(filaTotal).Height = 18;

                        ws.Columns().AdjustToContents();

                        for (int i = 1; i <= totalColumnas; i++)
                        {
                            if (ws.Column(i).Width < 12) ws.Column(i).Width = 12;
                            if (ws.Column(i).Width > 40) ws.Column(i).Width = 40;
                        }

                        ws.SheetView.FreezeRows(filaCabecera);
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Documento Excel generado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a Excel.\nDetalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}