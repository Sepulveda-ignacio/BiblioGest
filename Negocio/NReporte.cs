using Datos;
// Acceso a datos
using System;
// Herramientas básicas
using System.Data;
// Tablas y filas

namespace Negocio
// Espacio de nombres
{
    public class NReporte
    // Clase de reportes
    {
        public static DataTable Generar(int tipoReporte, DateTime desde, DateTime hasta)
        // Método para generar reporte
        {
            return DReporte.GenerarReporteMaster(tipoReporte, desde, hasta);
            // Devuelve reporte generado
        }
    }
}
