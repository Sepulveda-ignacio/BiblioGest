using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DAuditoria
    {
        public static void Insertar(int idUsuario, string modulo, string accion, string detalle)
        {
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Ing_Auditoria", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@Modulo", modulo);
                    cmd.Parameters.AddWithValue("@Accion", accion);
                    cmd.Parameters.AddWithValue("@Detalle", detalle);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception) { /* El espía no debe hacer crashear el sistema si falla */ }
            }
        }
        public static DataTable Buscar(DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Bus_Auditoria", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Solo tomamos la fecha pura para el inicio
                    cmd.Parameters.AddWithValue("@Desde", desde.Date);
                    // Magia: Extendemos el límite hasta el final del día seleccionado (23:59:59)
                    cmd.Parameters.AddWithValue("@Hasta", hasta.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { /* Manejo de errores */ }
            }
            return dt;
        }
    }
}