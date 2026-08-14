namespace Entidad
// Espacio de nombres
{
    public class ELocCom
    // Clase de comuna
    {
        public int IdCom { get; set; }
        // Propiedad para ID de la comuna

        public string Nombre { get; set; }
        // Propiedad para nombre de la comuna

        public int IdPro { get; set; }
        // Propiedad para ID de la provincia

        public ELocPro Pro { get; set; }
        // Propiedad para objeto provincia asociado
    }
}
