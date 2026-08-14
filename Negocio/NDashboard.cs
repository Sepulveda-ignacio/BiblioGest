using Datos;
// Acceso a datos
using Entidad;
// Entidades del sistema
using System.Data;
// Tablas y filas

namespace Negocio
// Espacio de nombres
{
    public class NDashboard
    // Clase del panel principal
    {
        public static EDashboard VerEstadisticas()
        // Método para ver estadísticas
        {
            return DDashboard.VerEstadisticas();
            // Devuelve estadísticas del sistema
        }

        public static DataTable ObtenerActividadReciente()
        // Método para actividad reciente
        {
            return DDashboard.ObtenerActividadReciente();
            // Devuelve lista de actividad
        }

        public static DataTable ObtenerLectoresRecientes()
        // Método para lectores recientes
        {
            return DDashboard.ObtenerLectoresRecientes();
            // Devuelve lista de lectores
        }

        public static DataTable ObtenerDatosGrafico()
        // Método para datos de gráfico
        {
            return DDashboard.ObtenerDatosGrafico();
            // Devuelve datos para gráfico
        }
    }
}
