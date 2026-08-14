using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DReporte
    {
        public static DataTable GenerarReporteMaster(int tipoReporte, DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Conexion.Conex))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Generar_Reporte", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);
                    cmd.Parameters.AddWithValue("@Desde", desde.Date);
                    cmd.Parameters.AddWithValue("@Hasta", hasta.Date);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception) { /* Manejo de errores opcional */ }
            }
            return dt;
        }
    }
}