using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;
using System.Configuration; // Asegúrate de tener esta referencia para usar ConfigurationManager
using System.Collections.Generic;


namespace CapaDatos
{
    public class CDCITA
    {
        CONEXION oconexion = new CONEXION();

        public bool Guardar_cita(CEcita ocitas)
        {
            try
            {
                SqlCommand ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("hospital");
                ocmd.CommandText = "Actualizar_cita";

                // Todos estos nombres ahora coinciden exactamente con tu SQL
                ocmd.Parameters.AddWithValue("@cod_cita", ocitas.Cod_citas);
                ocmd.Parameters.AddWithValue("@fecha", ocitas.Fecha);
                ocmd.Parameters.AddWithValue("@hora", ocitas.Hora);
                ocmd.Parameters.AddWithValue("@idpaciente", ocitas.Idpaciente);
                ocmd.Parameters.AddWithValue("@idmedico", ocitas.Idmedico);
                ocmd.Parameters.AddWithValue("@valor", ocitas.Valor);
                ocmd.Parameters.AddWithValue("@diagnostico", ocitas.Diagnostico);
                ocmd.Parameters.AddWithValue("@nomacompanante", ocitas.Nomacompanante);
                ocmd.Parameters.AddWithValue("@activo", ocitas.Activo);



                ocmd.ExecuteNonQuery();
                ocmd.Connection.Close();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        // NUEVO: Método para Anular
        public bool Anular_cita(CEcita ocitas)
        {
            try
            {
                SqlCommand ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("hospital");
                ocmd.CommandText = "anular_cita";
                ocmd.Parameters.AddWithValue("@activo", ocitas.Activo);

                // Cambié @Cod_cita por @pdcod_cita porque así está en tu script de SQL
                ocmd.Parameters.AddWithValue("@pdcod_cita", ocitas.Cod_citas);

                ocmd.ExecuteNonQuery();
                ocmd.Connection.Close();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public DataSet Consultar_cita(CEcita oecita)
        {
            DataSet ds = new DataSet();
            using (SqlConnection con = oconexion.conectar("hospital"))
            {
                if (con.State != ConnectionState.Open) con.Open();
                using (SqlCommand cmd = new SqlCommand("Consultar_cita", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@cod_cita", oecita.Cod_citas);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(ds);
                    }
                }
            }
            return ds;
        }


    }
}