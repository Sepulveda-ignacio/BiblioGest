using Entidad;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DUsuario
    {
        public static DUsuario _instancia = null;
        public static DUsuario Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new DUsuario();
                return _instancia;
            }
        }

        public int Insertar(EUsuario obj)
        {
            int resultado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Usuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Pass", obj.Pass); // Tu BD se encargará del HASH SHA2_256
                    cmd.Parameters.AddWithValue("@IdPer", obj.IdPer);
                    cmd.Parameters.AddWithValue("@Usuario", obj.Usuario);
                    cmd.Parameters.AddWithValue("@Estado", obj.Estado);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception ex)
                {
                    // Hack temporal para ver qué le duele a SQL Server
                    System.Windows.Forms.MessageBox.Show("Detalle del error SQL:\n" + ex.Message, "Modo Debug", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                    resultado = 0;
                }
            }
            return resultado;
        }

        public int Actualizar(EUsuario obj)
        {
            int resultado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_Usuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", obj.IdUsuario);
                    cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("@Pass", obj.Pass); // Tu BD se encargará del HASH SHA2_256
                    cmd.Parameters.AddWithValue("@IdPer", obj.IdPer);
                    cmd.Parameters.AddWithValue("@Usuario", obj.Usuario);
                    cmd.Parameters.AddWithValue("@Estado", obj.Estado);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { resultado = 0; }
            }
            return resultado;
        }

        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Usuarios", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { }
            }
            return dt;
        }
        public EUsuario VerificarLogin(string nombre, string pass)
        {
            EUsuario usuario = null;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Verificar_Usuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Usuario", nombre); // ✅ debe ser @Usuario
                    cmd.Parameters.AddWithValue("@Pass", pass);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        usuario = new EUsuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            Nombre = dr["Nombre"].ToString(),
                            Usuario = dr["Usuario"].ToString(),
                            Estado = dr["Estado"].ToString(),  // ✅ string, no bool
                            IdPer = Convert.ToInt32(dr["IdPer"])
                        };
                    }
                }
                catch (Exception) { throw; }
            }
            return usuario;
        }
        public int CambiarClave(int idUsuario, string claveActual, string nuevaClave)
        {
            int resultado = 0;
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Act_ClaveUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@ClaveActual", claveActual);
                    cmd.Parameters.AddWithValue("@NuevaClave", nuevaClave);
                    cmd.Parameters.Add("@Resultado", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    resultado = Convert.ToInt32(cmd.Parameters["@Resultado"].Value);
                }
                catch (Exception) { resultado = -1; }
            }
            return resultado;
        }

    }
}