using Entidad;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DDashboard
    {
        public static EDashboard VerEstadisticas()
        {
            EDashboard obj = new EDashboard();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_Dashboard_Estadisticas", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            obj.TotalLibros = Convert.ToInt32(dr["TotalLibros"]);
                            obj.TotalLectores = Convert.ToInt32(dr["TotalLectores"]);
                            obj.UsuariosActivos = Convert.ToInt32(dr["UsuariosActivos"]);
                            obj.PrestamosActivos = Convert.ToInt32(dr["PrestamosActivos"]);
                            obj.DevolucionesPendientes = Convert.ToInt32(dr["DevolucionesPendientes"]);
                        }
                    }
                }
                catch (Exception) { /* Manejo silencioso para el dashboard */ }
            }
            return obj;
        }
        public static DataTable ObtenerActividadReciente()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_Dashboard_ActividadReciente", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { /* Ignorar errores para no botar el menú al iniciar */ }
            }
            return dt;
        }

        public static DataTable ObtenerLectoresRecientes()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_Dashboard_LectoresRecientes", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { }
            }
            return dt;
        }
        public DataTable ObtenerTotales()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                SqlCommand cmd = new SqlCommand("SP_Dashboard_Totales", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Método para traer los datos del gráfico
        public static DataTable ObtenerDatosGrafico()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                SqlCommand cmd = new SqlCommand("SP_Dashboard_Grafico", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }
}