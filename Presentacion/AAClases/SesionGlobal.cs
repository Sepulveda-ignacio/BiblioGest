namespace Presentacion.AAClases
{
    public static class SesionGlobal
    {
        public static int IdUsuario { get; set; }
        public static string Nombre { get; set; }
        public static int IdRol { get; set; } // Tu columna IdPer de la tabla Usuarios

        public static void CerrarSesion()
        {
            IdUsuario = 0;
            Nombre = string.Empty;
            IdRol = 0;
        }
    }
}