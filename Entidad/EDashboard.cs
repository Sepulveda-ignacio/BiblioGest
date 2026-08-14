namespace Entidad
// Espacio de nombres
{
    public class EDashboard
    // Clase del panel de estadísticas
    {
        public int TotalLibros { get; set; }
        // Propiedad para total de libros

        public int TotalLectores { get; set; }
        // Propiedad para total de lectores

        public int UsuariosActivos { get; set; }
        // Propiedad para cantidad de usuarios activos

        public int PrestamosActivos { get; set; }
        // Propiedad para cantidad de préstamos activos

        public int DevolucionesPendientes { get; set; }
        // Propiedad para cantidad de devoluciones pendientes
    }
}
