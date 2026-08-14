 using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DLibro
    {
        // Aplicando tu patrón Singleton
        public static DLibro _instancia = null;
        public static DLibro Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DLibro();
                return _instancia;
            }
        }

        // Método para Listar Libros (incluyendo el nombre de la categoría)
        public List<ELibro> Listar()
        {
            List<ELibro> lista = new List<ELibro>();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Libros", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new ELibro()
                        {
                            IdLibro = Convert.ToInt32(dr["IdLibro"]),
                            ISBN = dr["ISBN"].ToString(),
                            Titulo = dr["Titulo"].ToString(),
                            Autor = dr["Autor"].ToString(),
                            Editorial = dr["Editorial"].ToString(),
                            IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                            Stock = Convert.ToInt32(dr["Stock"]),
                            EstadoFisico = dr["EstadoFisico"].ToString()
                        });
                    }
                }
                catch (Exception) { throw; }
            }
            return lista;
        }

        // Método para Insertar un nuevo libro
        public bool Ingresar(ELibro obj)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Libro", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ISBN", obj.ISBN);
                    cmd.Parameters.AddWithValue("@Titulo", obj.Titulo);
                    cmd.Parameters.AddWithValue("@Autor", obj.Autor);
                    cmd.Parameters.AddWithValue("@Editorial", obj.Editorial);
                    cmd.Parameters.AddWithValue("@IdCategoria", obj.IdCategoria);
                    cmd.Parameters.AddWithValue("@Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("@EstadoFisico", obj.EstadoFisico);

                    // Parámetro de salida que definimos en el SP
                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }

        // Método para Actualizar datos del libro
        public bool Actualizar(ELibro obj)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_Libro", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdLibro", obj.IdLibro);
                    cmd.Parameters.AddWithValue("@ISBN", obj.ISBN);
                    cmd.Parameters.AddWithValue("@Titulo", obj.Titulo);
                    cmd.Parameters.AddWithValue("@Autor", obj.Autor);
                    cmd.Parameters.AddWithValue("@Editorial", obj.Editorial);
                    cmd.Parameters.AddWithValue("@IdCategoria", obj.IdCategoria);
                    cmd.Parameters.AddWithValue("@Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("@EstadoFisico", obj.EstadoFisico);

                    cmd.Parameters.Add("@Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { throw; }
            }
            return respuesta;
        }
        // Método para Eliminar un libro
        public bool Eliminar(int IdLibro)
        {
            bool respuesta = false;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    // Usamos el SP que definimos en SQL
                    SqlCommand cmd = new SqlCommand("Eli_Libro", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pasamos el ID del libro a eliminar
                    cmd.Parameters.AddWithValue("@IdLibro", IdLibro);

                    // Capturamos el resultado (Bit) para saber si se pudo borrar 
                    // (Recordemos que si tiene préstamos asociados, el SP devolverá 0)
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