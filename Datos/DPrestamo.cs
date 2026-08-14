using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DPrestamo
    {
        public static DPrestamo _instancia = null;
        public static DPrestamo Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DPrestamo();
                return _instancia;
            }
        }

        // Crea la cabecera y retorna el ID del nuevo préstamo
        public int IngresarCabecera(EPrestamo obj)
        {
            int idGenerado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Prestamo", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ¡AQUÍ ESTABA EL TRUCO! Ahora enviamos todos los parámetros
                    cmd.Parameters.AddWithValue("@IdLector", obj.IdLector);
                    cmd.Parameters.AddWithValue("@IdUsuarioOpera", obj.IdUsuarioOpera);
                    cmd.Parameters.AddWithValue("@FechaSalida", obj.FechaSalida);
                    cmd.Parameters.AddWithValue("@FechaDevolucionEsperada", obj.FechaDevolucionEsperada);
                    cmd.Parameters.AddWithValue("@EstadoGeneral", obj.EstadoGeneral);
                    cmd.Parameters.AddWithValue("@CantidadRenovaciones", obj.CantidadRenovaciones);

                    con.Open();
                    // ExecuteScalar atrapa el SCOPE_IDENTITY() de SQL Server
                    idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception) { throw; }
            }
            return idGenerado;
        }

        public int IngresarDetalle(EPrestamoDetalle obj)
        {
            int resultado = -1;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Prestamo_Detalle", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdPrestamo", obj.IdPrestamo);
                    cmd.Parameters.AddWithValue("@IdLibro", obj.IdLibro);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; } // <-- CORREGIDO AQUÍ
            }
            return resultado;
        }

        public bool DevolverLibro(int idDetalle, string estadoFinal)
        {
            bool respuesta = false;
            // Usa tu conexión habitual
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_Devolucion_Libro", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdDetalle", idDetalle);
                    cmd.Parameters.AddWithValue("@EstadoFinal", estadoFinal);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { respuesta = false; }
            }
            return respuesta;
        }
        public DataTable ListarActivos()
        {
            DataTable dt = new DataTable();
            // Asumo que tu conexión se llama Conexion.Conex o similar
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Prestamos_Activos", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt); // Llenamos la tabla mágicamente
                }
                catch (Exception) { }
            }
            return dt;
        }
    }
}