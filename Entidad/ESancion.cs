using System;
// Herramientas básicas

namespace Entidad
// Espacio de nombres
{
    public class ESancion
    // Clase de sanción
    {
        public int IdSancion { get; set; }
        // Propiedad para ID de la sanción

        public int IdLector { get; set; }
        // Propiedad para ID del lector sancionado

        public DateTime FechaInicio { get; set; }
        // Propiedad para fecha de inicio de la sanción

        public DateTime FechaFin { get; set; }
        // Propiedad para fecha de término de la sanción

        public string Motivo { get; set; }
        // Propiedad para motivo de la sanción

        public int IdUsuarioAplica { get; set; }
        // Propiedad para ID del usuario que aplica la sanción
    }
}
