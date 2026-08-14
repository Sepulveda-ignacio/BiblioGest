using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DLocPro
    {
        public static DLocPro _instancia = null;
        public static DLocPro Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DLocPro();
                return _instancia;
            }
        }

        public List<ELocPro> Listar()
        {
            List<ELocPro> lista = new List<ELocPro>();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_LPro", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new ELocPro()
                        {
                            IdPro = Convert.ToInt32(dr["IdPro"]),
                            Nombre = dr["Nombre"].ToString(),
                            IdReg = Convert.ToInt32(dr["IdReg"]),
                            // Objeto anidado para recuperar el nombre de la región fácilmente
                            Reg = new ELocReg() { Nombre = dr["NombreRegion"].ToString() }
                        });
                    }
                }
                catch (Exception) { throw; }
            }
            return lista;
        }

        public bool Ingresar(ELocPro obj)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_LPro", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@IdReg", obj.IdReg);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }

        public bool Actualizar(ELocPro obj)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_LPro", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdPro", obj.IdPro);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@IdReg", obj.IdReg);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }

        public bool Eliminar(int idPro)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Eli_LPro", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdPro", idPro);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }
    }
}