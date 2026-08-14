using System;
// Herramientas básicas

namespace Entidad
// Espacio de nombres
{
    public class EReserva
    // Clase de reserva
    {
        public int IdReserva { get; set; }
        // Propiedad para ID de la reserva

        public int IdLector { get; set; }
        // Propiedad para ID del lector

        public int IdLibro { get; set; }
        // Propiedad para ID del libro

        public DateTime FechaReserva { get; set; }
        // Propiedad para fecha en que se realizó la reserva

        public DateTime FechaExpiracion { get; set; }
        // Propiedad para fecha de expiración de la reserva

        public string EstadoReserva { get; set; }
        // Propiedad para estado actual de la reserva

        public string NombreLector { get; set; }
        // Propiedad para nombre del lector asociado

        public string TituloLibro { get; set; }
        // Propiedad para título del libro asociado
    }
}
