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
    public class NReserva
    // Clase de reservas
    {
        public static Respuesta<bool> Insertar(EReserva obj)
        // Método para insertar reserva
        {
            try
            // Intenta insertar reserva
            {
                int res = DReserva.Instancia.Insertar(obj);
                // Inserta reserva en base de datos
                Respuesta<bool> r = new Respuesta<bool>();
                // Crea objeto respuesta

                if (res == 1)
                // Si resultado es 1
                {
                    r.estado = true;
                    // Estado verdadero
                    r.mensaje = "Reserva generada con éxito.";
                    // Mensaje de éxito
                }
                else if (res == 3)
                // Si resultado es 3
                {
                    r.estado = false;
                    // Estado falso
                    r.mensaje = "⛔ ATENCIÓN: Este lector está sancionado. No se permiten reservas.";
                    // Mensaje sanción activa
                }
                else
                // Otro resultado
                {
                    r.estado = false;
                    // Estado falso
                    r.mensaje = "No se pudo reservar: El libro no tiene stock disponible.";
                    // Mensaje sin stock
                }
                return r;
                // Devuelve respuesta
            }
            catch (Exception ex) { return new Respuesta<bool> { estado = false, mensaje = "Error: " + ex.Message }; }
            // Devuelve error si falla
        }

        public DataTable ListarActivas()
        // Método para listar reservas activas
        {
            return DReserva.Instancia.ListarActivas();
            // Devuelve reservas activas
        }

        public static Respuesta<bool> Anular(int idReserva, int idLibro)
        // Método para anular reserva
        {
            try
            // Intenta anular reserva
            {
                bool exito = DReserva.Instancia.Anular(idReserva, idLibro);
                // Anula reserva en base de datos
                return new Respuesta<bool>()
                // Devuelve respuesta
                {
                    estado = exito,
                    // Estado de la operación
                    mensaje = exito ? "Reserva anulada correctamente. El libro vuelve a estar disponible en el inventario." : "No se pudo anular la reserva."
                    // Mensaje según resultado
                };
            }
            catch (System.Exception ex)
            // Captura error
            {
                return new Respuesta<bool> { estado = false, mensaje = "Error del sistema: " + ex.Message };
                // Devuelve error con mensaje
            }
        }
    }
}
