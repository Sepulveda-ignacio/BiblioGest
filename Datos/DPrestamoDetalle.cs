using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DPrestamoDetalle
    {
        public static DPrestamoDetalle _instancia = null;
        public static DPrestamoDetalle Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DPrestamoDetalle();
                return _instancia;
            }
        }

        public List<EPrestamoDetalle> ListarPorPrestamo(int idPrestamo)
        {
            List<EPrestamoDetalle> lista = new List<EPrestamoDetalle>();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    // Necesitarás un SP en tu base de datos llamado "Bus_Detalle_Por_Prestamo"
                    SqlCommand cmd = new SqlCommand("Bus_Detalle_Por_Prestamo", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdPrestamo", idPrestamo);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new EPrestamoDetalle()
                        {
                            IdDetalle = Convert.ToInt32(dr["IdDetalle"]),
                            IdPrestamo = Convert.ToInt32(dr["IdPrestamo"]),
                            IdLibro = Convert.ToInt32(dr["IdLibro"]),
                            EstadoLibro = dr["EstadoLibro"].ToString(),
                            // Objeto anidado para mostrar el título en la pantalla
                            Libro = new ELibro() { Titulo = dr["TituloLibro"].ToString() },

                            // Manejo seguro de la fecha que puede venir nula
                            FechaDevolucionReal = dr["FechaDevolucionReal"] is DBNull ? (DateTime?)null : Convert.ToDateTime(dr["FechaDevolucionReal"])
                        });
                    }
                }
                catch (Exception) { throw; }
            }
            return lista;
        }
        public DataTable ListarDetalleParaGrilla(int idPrestamo)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Detalle_Por_Prestamo", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdPrestamo", idPrestamo);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { }
            }
            return dt;
        }
        public int Insertar(int idPrestamo, int idLibro)
        {
            int resultado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Prestamo_Detalle", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Enviamos los datos
                    cmd.Parameters.AddWithValue("@IdPrestamo", idPrestamo);
                    cmd.Parameters.AddWithValue("@IdLibro", idLibro);

                    // Preparamos la variable de salida para atrapar la respuesta del guardia
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    // Atrapamos el número (1, 2, 3 o 0) que nos devuelve SQL
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception)
                {
                    resultado = 0; // Si hay error de conexión o código, asumimos falla
                }
            }
            return resultado;
        }
    }
}