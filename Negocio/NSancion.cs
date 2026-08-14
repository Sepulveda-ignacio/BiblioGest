using Datos;
// Acceso a datos
using Entidad;
// Entidades del sistema
using System.Data;
// Tablas y filas

namespace Negocio
// Espacio de nombres
{
    public class NSancion
    // Clase de sanciones
    {
        public static Respuesta<bool> Insertar(ESancion obj)
        // Método para insertar sanción
        {
            try
            // Intenta insertar sanción
            {
                int res = DSancion.Instancia.Insertar(obj);
                // Inserta sanción en base de datos
                if (res == 1) return new Respuesta<bool> { estado = true, mensaje = "Sanción aplicada. El lector no podrá pedir libros hasta la fecha indicada." };
                // Devuelve éxito si resultado es 1
                return new Respuesta<bool> { estado = false, mensaje = "Error al intentar aplicar la sanción." };
                // Devuelve error si falla
            }
            catch (System.Exception ex)
            // Captura error
            {
                return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message };
                // Devuelve error con mensaje
            }
        }

        public static Respuesta<bool> Eliminar(int idSancion)
        // Método para eliminar sanción
        {
            try
            // Intenta eliminar sanción
            {
                bool exito = DSancion.Instancia.Eliminar(idSancion);
                // Elimina sanción en base de datos
                if (exito) return new Respuesta<bool> { estado = true, mensaje = "Sanción eliminada. El lector vuelve a estar habilitado." };
                // Devuelve éxito si se eliminó
                return new Respuesta<bool> { estado = false, mensaje = "No se pudo eliminar la sanción." };
                // Devuelve error si falla
            }
            catch (System.Exception ex)
            // Captura error
            {
                return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message };
                // Devuelve error con mensaje
            }
        }

        public DataTable Listar()
        // Método para listar sanciones
        {
            return DSancion.Instancia.Listar();
            // Devuelve lista de sanciones
        }
    }
}
