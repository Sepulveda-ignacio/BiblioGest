using Datos;
// Acceso a datos
using Entidad;
// Entidades del sistema
using System.Collections.Generic;
// Listas y colecciones

namespace Negocio
// Espacio de nombres
{
    public class NLector
    // Clase de lectores
    {
        private DLector objCapaDato = new DLector();
        // Objeto para acceder a datos

        public List<ELector> Listar()
        // Método para listar lectores
        {
            return objCapaDato.Listar();
            // Devuelve lista de lectores
        }

        public static Respuesta<bool> Ingresar(ELector obj)
        // Método para ingresar lector
        {
            string msj = string.Empty;
            // Mensaje vacío inicial
            bool estado = new DLector().Ingresar(obj, out msj);
            // Intenta guardar lector
            return new Respuesta<bool>() { estado = estado, mensaje = msj };
            // Devuelve respuesta con mensaje
        }

        public static Respuesta<bool> Actualizar(ELector obj)
        // Método para actualizar lector
        {
            string msj = string.Empty;
            // Mensaje vacío inicial
            bool estado = new DLector().Actualizar(obj, out msj);
            // Intenta actualizar lector
            return new Respuesta<bool>() { estado = estado, mensaje = msj };
            // Devuelve respuesta con mensaje
        }

        public static Respuesta<bool> Eliminar(int id)
        // Método para eliminar lector
        {
            string msj = string.Empty;
            // Mensaje vacío inicial
            bool estado = new DLector().Eliminar(id, out msj);
            // Intenta eliminar lector
            return new Respuesta<bool>() { estado = estado, mensaje = msj };
            // Devuelve respuesta con mensaje
        }
    }
}
