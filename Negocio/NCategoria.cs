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
    public class NCategoria
    // Clase de categorías
    {
        public List<ECategoria> Listar()
        // Método para listar categorías
        {
            try { return DCategoria.Instancia.Listar(); }
            // Devuelve lista de categorías
            catch (Exception) { return new List<ECategoria>(); }
            // Devuelve lista vacía si falla
        }

        public static Respuesta<bool> Ingresar(ECategoria obj)
        // Método para ingresar categoría
        {
            try
            // Intenta guardar categoría
            {
                bool respuesta = DCategoria.Instancia.Ingresar(obj);
                // Guarda categoría en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Categoría guardada correctamente." : "No se pudo guardar la categoría." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Actualizar(ECategoria obj)
        // Método para actualizar categoría
        {
            try
            // Intenta actualizar categoría
            {
                bool respuesta = DCategoria.Instancia.Actualizar(obj);
                // Actualiza categoría en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Categoría actualizada correctamente." : "No se pudo actualizar la categoría." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Eliminar(int idCategoria)
        // Método para eliminar categoría
        {
            try
            // Intenta eliminar categoría
            {
                bool respuesta = DCategoria.Instancia.Eliminar(idCategoria);
                // Elimina categoría en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Categoría eliminada." : "No se pudo eliminar. Verifique que no haya libros usando esta categoría." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema: " + ex.Message }; }
            // Devuelve error si falla
        }
    }
}
