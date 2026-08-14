using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DReserva
    {
        public static DReserva _instancia = null;
        public static DReserva Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DReserva();
                return _instancia;
            }
        }

        public int Insertar(EReserva obj)
        {
            int resultado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Reserva", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdLector", obj.IdLector);
                    cmd.Parameters.AddWithValue("@IdLibro", obj.IdLibro);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return resultado;
        }

        public DataTable ListarActivas()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    // Necesitarás este SP para ver las reservas en una grilla
                    SqlCommand cmd = new SqlCommand("Bus_Reservas_Activas", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { }
            }
            return dt;
        }
        public bool Anular(int idReserva, int idLibro)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_Anular_Reserva", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Enviamos los datos
                    cmd.Parameters.AddWithValue("@IdReserva", idReserva);
                    cmd.Parameters.AddWithValue("@IdLibro", idLibro);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    // Si SQL devuelve 1, fue un éxito
                    respuesta = Convert.ToInt32(cmd.Parameters["@Resultado"].Value) == 1;
                }
                catch (Exception) { respuesta = false; }
            }
            return respuesta;
        }
    }
}