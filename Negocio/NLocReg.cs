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
    public class NLocReg
    // Clase de regiones
    {
        public List<ELocReg> Listar()
        // Método para listar regiones
        {
            try { return DLocReg.Instancia.Listar(); }
            // Devuelve lista de regiones
            catch (Exception) { return new List<ELocReg>(); }
            // Devuelve lista vacía si falla
        }

        public static Respuesta<bool> Ingresar(ELocReg obj)
        // Método para ingresar región
        {
            try
            // Intenta guardar región
            {
                bool respuesta = DLocReg.Instancia.Ingresar(obj);
                // Guarda región en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Region guardada." : "No se pudo guardar." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Actualizar(ELocReg obj)
        // Método para actualizar región
        {
            try
            // Intenta actualizar región
            {
                bool respuesta = DLocReg.Instancia.Actualizar(obj);
                // Actualiza región en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Region actualizada." : "No se pudo actualizar." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Eliminar(int idReg)
        // Método para eliminar región
        {
            try
            // Intenta eliminar región
            {
                bool respuesta = DLocReg.Instancia.Eliminar(idReg);
                // Elimina región en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Region eliminada." : "No se pudo eliminar. Puede estar en uso por lectores o provincias." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }
    }
}
