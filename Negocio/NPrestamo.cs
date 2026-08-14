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
    public class NPrestamo
    // Clase de préstamos
    {
        public int IngresarCabecera(EPrestamo obj)
        // Método para ingresar cabecera
        {
            try
            // Intenta guardar cabecera
            {
                return DPrestamo.Instancia.IngresarCabecera(obj);
                // Devuelve resultado de guardar
            }
            catch (Exception ex)
            // Captura error
            {
                System.Windows.Forms.MessageBox.Show("Error oculto de SQL: " + ex.Message, "Modo Debug", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                // Muestra error en ventana
                return 0;
                // Devuelve cero si falla
            }
        }

        public static Respuesta<bool> IngresarDetalle(EPrestamoDetalle obj)
        // Método para ingresar detalle
        {
            try
            // Intenta guardar detalle
            {
                int resultado = DPrestamo.Instancia.IngresarDetalle(obj);
                // Guarda detalle en base de datos
                Respuesta<bool> respuesta = new Respuesta<bool>();
                // Crea objeto respuesta

                if (resultado == 1)
                // Si resultado es 1
                {
                    respuesta.estado = true;
                    // Estado verdadero
                    respuesta.mensaje = "Libro agregado al préstamo exitosamente.";
                    // Mensaje de éxito
                }
                else if (resultado == 0)
                // Si resultado es 0
                {
                    respuesta.estado = false;
                    // Estado falso
                    respuesta.mensaje = "Operación denegada: No queda stock disponible de este libro.";
                    // Mensaje sin stock
                }
                else if (resultado == 2)
                // Si resultado es 2
                {
                    respuesta.estado = false;
                    // Estado falso
                    respuesta.mensaje = "Bloqueo por Límite: El lector ya alcanzó el máximo de libros permitidos.";
                    // Mensaje límite alcanzado
                }
                else
                // Otro resultado
                {
                    respuesta.estado = false;
                    // Estado falso
                    respuesta.mensaje = "Error de sistema al intentar registrar el libro.";
                    // Mensaje de error
                }
                return respuesta;
                // Devuelve respuesta
            }
            catch (Exception ex)
            // Captura error
            {
                return new Respuesta<bool>() { estado = false, mensaje = "Excepción crítica en base de datos: " + ex.Message };
                // Devuelve error con mensaje
            }
        }

        public List<EPrestamoDetalle> ListarPorPrestamo(int idPrestamo)
        // Método para listar detalles
        {
            try { return DPrestamoDetalle.Instancia.ListarPorPrestamo(idPrestamo); }
            // Devuelve lista de detalles
            catch (Exception) { return new List<EPrestamoDetalle>(); }
            // Devuelve lista vacía si falla
        }

        public static Respuesta<bool> DevolverLibro(int idDetalle, string estadoFinal)
        // Método para devolver libro
        {
            try
            // Intenta devolver libro
            {
                bool exito = DPrestamo.Instancia.DevolverLibro(idDetalle, estadoFinal);
                // Devuelve resultado de devolución
                return new Respuesta<bool>()
                // Devuelve respuesta
                {
                    estado = exito,
                    // Estado de la operación
                    mensaje = exito ? "Libro devuelto correctamente al sistema." : "Error al intentar registrar la devolución."
                    // Mensaje según resultado
                };
            }
            catch (Exception ex)
            // Captura error
            {
                return new Respuesta<bool>() { estado = false, mensaje = "Error del sistema: " + ex.Message };
                // Devuelve error con mensaje
            }
        }

        public DataTable ListarActivos()
        // Método para listar activos
        {
            return DPrestamo.Instancia.ListarActivos();
            // Devuelve préstamos activos
        }
    }
}
