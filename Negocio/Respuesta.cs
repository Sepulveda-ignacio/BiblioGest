namespace Negocio
// Espacio de nombres
{
    public class Respuesta<T>
    // Clase genérica de respuesta
    {
        public T estado { get; set; }
        // Propiedad para estado
        public string mensaje { get; set; }
        // Propiedad para mensaje
    }
}
