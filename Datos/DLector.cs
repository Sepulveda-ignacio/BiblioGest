using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DLector
    {
        public List<ELector> Listar()
        {
            List<ELector> lista = new List<ELector>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Lectores", oConexion); // ← Cambiado
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ELector()
                            {
                                IdLector = Convert.ToInt32(dr["IdLector"]),
                                Nombre = dr["Nombre"].ToString(),
                                Rut = dr["Rut"].ToString(),
                                TipoLector = dr["TipoLector"] != DBNull.Value ? dr["TipoLector"].ToString() : "",
                                Curso = dr["Curso"] != DBNull.Value ? dr["Curso"].ToString() : "",
                                IdCom = Convert.ToInt32(dr["IdCom"]),
                                Direccion = dr["Direccion"] != DBNull.Value ? dr["Direccion"].ToString() : "",
                                Tel = dr["Tel"] != DBNull.Value ? dr["Tel"].ToString() : "",
                                Email = dr["Email"] != DBNull.Value ? dr["Email"].ToString() : "",
                                SuspendidoHasta = dr["SuspendidoHasta"] != DBNull.Value ? Convert.ToDateTime(dr["SuspendidoHasta"]) : (DateTime?)null,
                                Com = new ELocCom() { Nombre = dr["NombreComuna"].ToString() }

                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    
                    lista = new List<ELector>();
                }
            }
            return lista;
        }

        public bool Ingresar(ELector obj, out string mensaje)
        {
            mensaje = string.Empty;
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    // Usamos el nombre real de tu procedimiento de ingreso
                    SqlCommand cmd = new SqlCommand("Ing_Lector", oConexion);
                    cmd.Parameters.AddWithValue("Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("Rut", obj.Rut);
                    cmd.Parameters.AddWithValue("TipoLector", obj.TipoLector ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Curso", obj.Curso ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("IdCom", obj.IdCom);
                    cmd.Parameters.AddWithValue("Direccion", obj.Direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Tel", obj.Tel ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Email", obj.Email ?? (object)DBNull.Value);

                    // Solo pasamos el Resultado, YA NO pasamos el Mensaje
                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);

                    // Generamos el mensaje localmente en C#
                    if (respuesta)
                        mensaje = "Registro guardado exitosamente.";
                    else
                        mensaje = "El RUT ingresado ya existe en el sistema.";
                }
                catch (Exception ex)
                {
                    respuesta = false;
                    mensaje = ex.Message;
                }
            }
            return respuesta;
        }

        public bool Actualizar(ELector obj, out string mensaje)
        {
            mensaje = string.Empty;
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    // Aquí usamos el SP exacto que me mostraste
                    SqlCommand cmd = new SqlCommand("Act_Lector", oConexion);
                    cmd.Parameters.AddWithValue("IdLector", obj.IdLector);
                    cmd.Parameters.AddWithValue("Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("Rut", obj.Rut);
                    cmd.Parameters.AddWithValue("TipoLector", obj.TipoLector ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Curso", obj.Curso ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("IdCom", obj.IdCom);
                    cmd.Parameters.AddWithValue("Direccion", obj.Direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Tel", obj.Tel ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Email", obj.Email ?? (object)DBNull.Value);

                    // Solo el Resultado
                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);

                    if (respuesta)
                        mensaje = "Registro actualizado exitosamente.";
                    else
                        mensaje = "El RUT ingresado ya le pertenece a otro lector.";
                }
                catch (Exception ex)
                {
                    respuesta = false;
                    mensaje = ex.Message;
                }
            }
            return respuesta;
        }

        public bool Eliminar(int id, out string mensaje)
        {
            mensaje = string.Empty;
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    // Asumiendo que se llama Eli_Lector
                    SqlCommand cmd = new SqlCommand("Eli_Lector", oConexion);
                    cmd.Parameters.AddWithValue("IdLector", id);
                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);

                    if (respuesta)
                        mensaje = "Registro eliminado exitosamente.";
                    else
                        mensaje = "No se pudo eliminar el registro.";
                }
                catch (Exception ex)
                {
                    respuesta = false;
                    mensaje = ex.Message;
                }
            }
            return respuesta;
        }
    }
}