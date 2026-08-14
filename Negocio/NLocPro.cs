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
    public class NLocPro
    // Clase de provincias
    {
        public List<ELocPro> Listar()
        // Método para listar provincias
        {
            try { return DLocPro.Instancia.Listar(); }
            // Devuelve lista de provincias
            catch (Exception) { return new List<ELocPro>(); }
            // Devuelve lista vacía si falla
        }

        public static Respuesta<bool> Ingresar(ELocPro obj)
        // Método para ingresar provincia
        {
            try
            // Intenta guardar provincia
            {
                bool respuesta = DLocPro.Instancia.Ingresar(obj);
                // Guarda provincia en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Provincia guardada." : "No se pudo guardar." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Actualizar(ELocPro obj)
        // Método para actualizar provincia
        {
            try
            // Intenta actualizar provincia
            {
                bool respuesta = DLocPro.Instancia.Actualizar(obj);
                // Actualiza provincia en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Provincia actualizada." : "No se pudo actualizar." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Eliminar(int idPro)
        // Método para eliminar provincia
        {
            try
            // Intenta eliminar provincia
            {
                bool respuesta = DLocPro.Instancia.Eliminar(idPro);
                // Elimina provincia en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Provincia eliminada." : "No se pudo eliminar. Puede estar en uso por lectores." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }
    }
}
