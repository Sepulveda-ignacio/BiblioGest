using Datos;
// Acceso a datos
using Entidad;
// Entidades del sistema
using System;
// Herramientas básicas
using System.Collections.Generic;
// Listas y colecciones
using System.Data;
// Tablas y filas

namespace Negocio
// Espacio de nombres
{
    public class NPrestamoDetalle
    // Clase de detalles de préstamo
    {
        public static NPrestamoDetalle _instancia = null;
        // Variable para instancia única
        public static NPrestamoDetalle Instancia
        // Propiedad para obtener instancia
        {
            get
            // Obtiene instancia
            {
                if (_instancia == null) _instancia = new NPrestamoDetalle();
                // Crea instancia si no existe
                return _instancia;
                // Devuelve instancia
            }
        }

        public List<EPrestamoDetalle> ListarPorPrestamo(int idPrestamo)
        // Método para listar detalles por préstamo
        {
            return DPrestamoDetalle.Instancia.ListarPorPrestamo(idPrestamo);
            // Devuelve lista de detalles
        }

        public DataTable ListarDetalleParaGrilla(int idPrestamo)
        // Método para listar detalles en grilla
        {
            return DPrestamoDetalle.Instancia.ListarDetalleParaGrilla(idPrestamo);
            // Devuelve detalles para grilla
        }

        public static Respuesta<bool> Insertar(int idPrestamo, int idLibro)
        // Método para insertar detalle
        {
            try
            // Intenta insertar detalle
            {
                int res = DPrestamoDetalle.Instancia.Insertar(idPrestamo, idLibro);
                // Inserta detalle en base de datos
                Respuesta<bool> r = new Respuesta<bool>();
                // Crea objeto respuesta

                if (res == 1)
                // Si resultado es 1
                {
                    r.estado = true;
                    // Estado verdadero
                    r.mensaje = "Libro agregado al préstamo.";
                    // Mensaje de éxito
                }
                else if (res == 2)
                // Si resultado es 2
                {
                    r.estado = false;
                    // Estado falso
                    r.mensaje = "No se puede prestar: El lector alcanzó su límite máximo de libros pendientes de devolver.";
                    // Mensaje límite alcanzado
                }
                else if (res == 3)
                // Si resultado es 3
                {
                    r.estado = false;
                    // Estado falso
                    r.mensaje = "ATENCIÓN: Este lector tiene una sanción activa. No se le pueden prestar libros.";
                    // Mensaje sanción activa
                }
                else
                // Otro resultado
                {
                    r.estado = false;
                    // Estado falso
                    r.mensaje = "No se pudo prestar: No hay stock disponible.";
                    // Mensaje sin stock
                }
                return r;
                // Devuelve respuesta
            }
            catch (Exception ex) { return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }
    }
}
