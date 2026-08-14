using System;
// Herramientas básicas

namespace Entidad
// Espacio de nombres
{
    public class EPrestamo
    // Clase de préstamo
    {
        public int IdPrestamo { get; set; }
        // Propiedad para ID del préstamo

        public int IdLector { get; set; }
        // Propiedad para ID del lector

        public int IdUsuarioOpera { get; set; }
        // Propiedad para ID del usuario que opera

        public DateTime FechaSalida { get; set; }
        // Propiedad para fecha de salida del préstamo

        public DateTime FechaDevolucionEsperada { get; set; }
        // Propiedad para fecha esperada de devolución

        public string EstadoGeneral { get; set; }
        // Propiedad para estado general del préstamo

        public int CantidadRenovaciones { get; set; }
        // Propiedad para cantidad de renovaciones realizadas
    }
}
