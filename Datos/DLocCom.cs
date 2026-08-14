using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DLocCom
    {
        public static DLocCom _instancia = null;
        public static DLocCom Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DLocCom();
                return _instancia;
            }
        }

        // Listar comunas con el nombre de su provincia y región (ideal para Grillas o ComboBox)
        public List<ELocCom> Listar()
        {
            List<ELocCom> lista = new List<ELocCom>();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_LCom", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new ELocCom()
                        {
                            IdCom = Convert.ToInt32(dr["IdCom"]),
                            Nombre = dr["Nombre"].ToString(),
                            IdPro = Convert.ToInt32(dr["IdPro"]),
                            Pro = new ELocPro() { Nombre = dr["NombreProvincia"].ToString() }, // Objeto anidado
                            // Si en tu SP traes la región, la agregamos aquí:
                            // Reg = new ELocReg() { Nombre = dr["NombreRegion"].ToString() } 
                        });
                    }
                }
                catch (Exception) { throw; }
            }
            return lista;
        }

        public bool Ingresar(ELocCom obj)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_LCom", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@IdPro", obj.IdPro);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }

        public bool Actualizar(ELocCom obj)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_LCom", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCom", obj.IdCom);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@IdPro", obj.IdPro);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }

        public bool Eliminar(int idCom)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Eli_LCom", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCom", idCom);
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