using Datos;
// Acceso a datos
using Entidad;
// Entidades del sistema
using System;
// Herramientas básicas
using System.Data;
// Tablas y filas

namespace Negocio
// Espacio de nombres
{
    public class NUsuario
    // Clase de usuarios
    {
        public static Respuesta<bool> Insertar(EUsuario obj)
        // Método para insertar usuario
        {
            try
            // Intenta insertar usuario
            {
                int res = DUsuario.Instancia.Insertar(obj);
                // Inserta usuario en base de datos
                if (res == 1) return new Respuesta<bool> { estado = true, mensaje = "Usuario registrado exitosamente." };
                // Devuelve éxito si resultado es 1
                if (res == 2) return new Respuesta<bool> { estado = false, mensaje = "El nombre de usuario/RUT ya existe en el sistema." };
                // Devuelve error si usuario ya existe
                return new Respuesta<bool> { estado = false, mensaje = "Error al intentar registrar el usuario." };
                // Devuelve error genérico
            }
            catch (System.Exception ex) { return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public static Respuesta<bool> Actualizar(EUsuario obj)
        // Método para actualizar usuario
        {
            try
            // Intenta actualizar usuario
            {
                int res = DUsuario.Instancia.Actualizar(obj);
                // Actualiza usuario en base de datos
                if (res == 1) return new Respuesta<bool> { estado = true, mensaje = "Usuario actualizado exitosamente." };
                // Devuelve éxito si resultado es 1
                if (res == 2) return new Respuesta<bool> { estado = false, mensaje = "El nombre de usuario/RUT ya pertenece a otra persona." };
                // Devuelve error si RUT ya existe
                return new Respuesta<bool> { estado = false, mensaje = "Error al intentar actualizar el usuario." };
                // Devuelve error genérico
            }
            catch (System.Exception ex) { return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public DataTable Listar()
        // Método para listar usuarios
        {
            return DUsuario.Instancia.Listar();
            // Devuelve lista de usuarios
        }

        public EUsuario VerificarLogin(string nombre, string pass)
        // Método para verificar login
        {
            try { return DUsuario.Instancia.VerificarLogin(nombre, pass); }
            // Devuelve usuario si coincide
            catch (Exception) { return null; }
            // Devuelve null si falla
        }

        public static Respuesta<bool> CambiarClave(int idUsuario, string claveActual, string nuevaClave)
        // Método para cambiar clave
        {
            try
            // Intenta cambiar clave
            {
                int res = DUsuario.Instancia.CambiarClave(idUsuario, claveActual, nuevaClave);
                // Cambia clave en base de datos

                if (res == 1) return new Respuesta<bool> { estado = true, mensaje = "Su contraseña ha sido actualizada exitosamente." };
                // Devuelve éxito si resultado es 1
                if (res == 0) return new Respuesta<bool> { estado = false, mensaje = "La contraseña actual que ingresó es incorrecta." };
                // Devuelve error si clave actual es incorrecta

                return new Respuesta<bool> { estado = false, mensaje = "Error interno al intentar cambiar la contraseña." };
                // Devuelve error genérico
            }
            catch (System.Exception ex) { return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }
    }
}
