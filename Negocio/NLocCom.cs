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
    public class NLocCom
    // Clase de comunas
    {
        public List<ELocCom> Listar()
        // Método para listar comunas
        {
            try { return DLocCom.Instancia.Listar(); }
            // Devuelve lista de comunas
            catch (Exception) { return new List<ELocCom>(); }
            // Devuelve lista vacía si falla
        }

        public static Respuesta<bool> Ingresar(ELocCom obj)
        // Método para ingresar comuna
        {
            try
            // Intenta guardar comuna
            {
                bool respuesta = DLocCom.Instancia.Ingresar(obj);
                // Guarda comuna en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Comuna guardada." : "No se pudo guardar." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Actualizar(ELocCom obj)
        // Método para actualizar comuna
        {
            try
            // Intenta actualizar comuna
            {
                bool respuesta = DLocCom.Instancia.Actualizar(obj);
                // Actualiza comuna en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Comuna actualizada." : "No se pudo actualizar." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Eliminar(int idCom)
        // Método para eliminar comuna
        {
            try
            // Intenta eliminar comuna
            {
                bool respuesta = DLocCom.Instancia.Eliminar(idCom);
                // Elimina comuna en base de datos
                return new Respuesta<bool>() { estado = respuesta, mensaje = respuesta ? "Comuna eliminada." : "No se pudo eliminar. Puede estar en uso por lectores o provincias." };
                // Devuelve respuesta con mensaje
            }
            catch (Exception ex) { return new Respuesta<bool>() { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }
    }
}
