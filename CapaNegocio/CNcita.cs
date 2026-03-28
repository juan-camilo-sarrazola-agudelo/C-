using System.Data;
using System.Data.SqlClient;
using CapaEntidad;
using CapaDatos;

namespace CapaNegocio
{
    public class CNcita
    {
        private CONEXION conexion = new CONEXION();

        public bool guardar_cita(CEcita cita)
        {
            using (SqlConnection cn = conexion.conectar("hospital"))
            {
                cn.Open(); // 🔥 FALTABA ESTO

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO dbocitas (cod_cita, fecha, hora, idpaciente, idmedico, valor, diagnostico, nomacompanante, activo) " +
                    "VALUES (@cod_cita, @fecha, @hora, @idpaciente, @idmedico, @valor, @diagnostico, @nomacompanante, @activo)", cn))
                {
                    cmd.Parameters.AddWithValue("@cod_cita", cita.Cod_citas);
                    cmd.Parameters.AddWithValue("@fecha", cita.Fecha);
                    cmd.Parameters.AddWithValue("@hora", cita.Hora);
                    cmd.Parameters.AddWithValue("@idpaciente", cita.Idpaciente);
                    cmd.Parameters.AddWithValue("@idmedico", cita.Idmedico);
                    cmd.Parameters.AddWithValue("@valor", cita.Valor);
                    cmd.Parameters.AddWithValue("@diagnostico", cita.Diagnostico);
                    cmd.Parameters.AddWithValue("@nomacompanante", cita.Nomacompanante);
                    cmd.Parameters.AddWithValue("@activo", cita.Activo);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataSet consultar_cita(CEcita cita)
        {
            using (SqlConnection cn = conexion.conectar("hospital"))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT cod_cita, fecha, hora, idpaciente, idmedico, valor, diagnostico, nomacompanante, activo " +
                    "FROM dbocitas WHERE cod_cita = @cod_cita", cn))
                {
                    cmd.Parameters.AddWithValue("@cod_cita", cita.Cod_citas);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public bool anular_cita(CEcita cita)
        {
            using (SqlConnection cn = conexion.conectar("hospital"))
            {
                cn.Open(); // ✔ correcto

                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM dbocitas WHERE cod_cita = @cod_cita", cn))
                {
                    cmd.Parameters.AddWithValue("@cod_cita", cita.Cod_citas);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}