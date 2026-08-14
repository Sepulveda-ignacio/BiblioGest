using System;
// Herramientas básicas

namespace Entidad
// Espacio de nombres
{
    public class EPrestamoDetalle
    // Clase de detalle de préstamo
    {
        public int IdDetalle { get; set; }
        // Propiedad para ID del detalle

        public int IdPrestamo { get; set; }
        // Propiedad para ID del préstamo asociado

        public int IdLibro { get; set; }
        // Propiedad para ID del libro prestado

        public ELibro Libro { get; set; }
        // Propiedad para objeto libro asociado

        public DateTime? FechaDevolucionReal { get; set; }
        // Propiedad para fecha real de devolución (nullable)

        public string EstadoLibro { get; set; }
        // Propiedad para estado físico del libro al devolverlo
    }
}
