namespace Entidad
// Espacio de nombres
{
    public class ELocPro
    // Clase de provincia
    {
        public int IdPro { get; set; }
        // Propiedad para ID de la provincia

        public string Nombre { get; set; }
        // Propiedad para nombre de la provincia

        public int IdReg { get; set; }
        // Propiedad para ID de la región

        public ELocReg Reg { get; set; }
        // Propiedad para objeto región asociado
    }
}
