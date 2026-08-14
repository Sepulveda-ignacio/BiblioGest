using Entidad;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DSancion
    {
        public static DSancion _instancia = null;
        public static DSancion Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DSancion();
                return _instancia;
            }
        }

        public int Insertar(ESancion obj)
        {
            int resultado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Sancion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdLector", obj.IdLector);
                    cmd.Parameters.AddWithValue("@FechaFin", obj.FechaFin);
                    cmd.Parameters.AddWithValue("@Motivo", obj.Motivo);
                    cmd.Parameters.AddWithValue("@IdUsuarioAplica", obj.IdUsuarioAplica);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return resultado;
        }

        public bool Eliminar(int idSancion)
        {
            bool exito = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Eli_Sancion", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdSancion", idSancion);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    exito = Convert.ToInt32(cmd.Parameters["@Resultado"].Value) == 1;
                }
                catch (Exception) { exito = false; }
            }
            return exito;
        }

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Sanciones", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { }
            }
            return dt;
        }
    }
}