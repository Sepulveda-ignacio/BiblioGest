using Datos;
// Acceso a datos
using System;
// Herramientas básicas
using System.Data;
// Tablas y filas

namespace Negocio
// Espacio de nombres
{
    public class NAuditoria
    // Clase de auditoría
    {
        public static void Registrar(int idUsuario, string modulo, string accion, string detalle)
        // Método para registrar acción
        {
            DAuditoria.Insertar(idUsuario, modulo, accion, detalle);
            // Inserta datos en auditoría
        }

        public static DataTable Buscar(DateTime desde, DateTime hasta)
        // Método para buscar registros
        {
            return DAuditoria.Buscar(desde, hasta);
            // Devuelve registros encontrados
        }
    }
}
