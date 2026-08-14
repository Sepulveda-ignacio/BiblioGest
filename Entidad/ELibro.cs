namespace Entidad
// Espacio de nombres
{
    public class ELibro
    // Clase de libro
    {
        public int IdLibro { get; set; }
        // Propiedad para ID del libro

        public string ISBN { get; set; }
        // Propiedad para código ISBN

        public string Titulo { get; set; }
        // Propiedad para título del libro

        public string Autor { get; set; }
        // Propiedad para autor del libro

        public string Editorial { get; set; }
        // Propiedad para editorial del libro

        public int IdCategoria { get; set; }
        // Propiedad para ID de la categoría

        public int Stock { get; set; }
        // Propiedad para cantidad en stock

        public string EstadoFisico { get; set; }
        // Propiedad para estado físico del libro
    }
}
