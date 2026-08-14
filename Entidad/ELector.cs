using System;
// Herramientas básicas

namespace Entidad
// Espacio de nombres
{
    public class ELector
    // Clase de lector
    {
        public int IdLector { get; set; }
        // Propiedad para ID del lector

        public string Nombre { get; set; }
        // Propiedad para nombre del lector

        public string Rut { get; set; }
        // Propiedad para RUT del lector

        public string TipoLector { get; set; }
        // Propiedad para tipo de lector 

        public string Curso { get; set; }
        // Propiedad para curso del lector

        public int IdCom { get; set; }
        // Propiedad para ID de la comuna

        public string Direccion { get; set; }
        // Propiedad para dirección del lector

        public string Tel { get; set; }
        // Propiedad para teléfono del lector

        public string Email { get; set; }
        // Propiedad para correo electrónico del lector

        public DateTime? SuspendidoHasta { get; set; }
        // Propiedad para fecha de suspensión

        public ELocCom Com { get; set; }
        // Propiedad para objeto comuna asociado
    }
}
