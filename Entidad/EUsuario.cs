namespace Entidad
// Espacio de nombres
{
    public class EUsuario
    // Clase de usuario
    {
        public int IdUsuario { get; set; }
        // Propiedad para ID del usuario

        public string Nombre { get; set; }
        // Propiedad para nombre completo del usuario

        public string Usuario { get; set; }
        // Propiedad para nombre de usuario (login)

        public string Pass { get; set; }
        // Propiedad para contraseña del usuario

        public string Estado { get; set; }
        // Propiedad para estado del usuario (activo/inactivo)

        public int IdPer { get; set; }
        // Propiedad para ID del perfil asociado
    }
}
