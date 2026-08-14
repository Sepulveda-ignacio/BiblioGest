using Datos;
// Acceso a datos
using Entidad;
// Entidades del sistema
using System;
// Herramientas básicas
using System.Collections.Generic;
// Listas y colecciones

namespace Negocio
// Espacio de nombres
{
    public class NLibro
    // Clase de libros
    {
        public List<ELibro> Listar()
        // Método para listar libros
        {
            try { return DLibro.Instancia.Listar(); }
            // Devuelve lista de libros
            catch (Exception) { return new List<ELibro>(); }
            // Devuelve lista vacía si falla
        }

        public static Respuesta<bool> Ingresar(ELibro obj)
        // Método para ingresar libro
        {
            try
            // Intenta guardar libro
            {
                bool respuesta = DLibro.Instancia.Ingresar(obj);
                // Guarda libro en base de datos
                return new Respuesta<bool>()
                // Devuelve respuesta
                {
                    estado = respuesta,
                    // Estado de la operación
                    mensaje = respuesta ? "Libro guardado correctamente." : "No se pudo guardar el libro en la base de datos."
                    // Mensaje según resultado
                };
            }
            catch (Exception ex)
            // Captura error
            {
                return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema al guardar: " + ex.Message };
                // Devuelve error con mensaje
            }
        }

        public static Respuesta<bool> Actualizar(ELibro obj)
        // Método para actualizar libro
        {
            try
            // Intenta actualizar libro
            {
                bool respuesta = DLibro.Instancia.Actualizar(obj);
                // Actualiza libro en base de datos
                return new Respuesta<bool>()
                // Devuelve respuesta
                {
                    estado = respuesta,
                    // Estado de la operación
                    mensaje = respuesta ? "Libro actualizado correctamente." : "No se pudo actualizar el libro."
                    // Mensaje según resultado
                };
            }
            catch (Exception ex)
            // Captura error
            {
                return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema al actualizar: " + ex.Message };
                // Devuelve error con mensaje
            }
        }

        public static Respuesta<bool> Eliminar(int idLibro)
        // Método para eliminar libro
        {
            try
            // Intenta eliminar libro
            {
                bool respuesta = DLibro.Instancia.Eliminar(idLibro);
                // Elimina libro en base de datos
                return new Respuesta<bool>()
                // Devuelve respuesta
                {
                    estado = respuesta,
                    // Estado de la operación
                    mensaje = respuesta ? "Libro eliminado correctamente." : "No se pudo eliminar. Es posible que tenga préstamos asociados en el historial."
                    // Mensaje según resultado
                };
            }
            catch (Exception ex)
            // Captura error
            {
                return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema al eliminar: " + ex.Message };
                // Devuelve error con mensaje
            }
        }
    }
}
