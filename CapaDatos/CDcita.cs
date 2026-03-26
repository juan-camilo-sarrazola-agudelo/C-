using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;



namespace CapaDatos
{
    public class CDcita
    {
        Conexion oconexion = new Conexion();
        SqlCommand ocmd = new SqlCommand();

        public bool Guardar_cita(CEcita ocitas) // de CECitas recibe la información para guardar citas
        {
            // Se realiza un CRUD dependiendo de los procedimientos almacenados
            try // desactiva la recolección automática de errores
            {
                ocmd.CommandType = CommandType.StoredProcedure; // comando de sql para abrir la conexión
                ocmd.Connection = oconexion.conectar("BDHospital"); // se emplea para conectar
                ocmd.CommandText = "Actualizar_cita";

                ocmd.Parameters.Add("@cod_cita", ocitas.Cod_citas);
                ocmd.Parameters.Add("@fecha", ocitas.Fecha);
                ocmd.Parameters.Add("@id_paciente", ocitas.Idpaciente);
                ocmd.Parameters.Add("@id_medico", ocitas.Idmedico);
                ocmd.Parameters.Add("@valor", ocitas.Valor);
                ocmd.Parameters.Add("@diagnostico", ocitas.Diagnostico);
                ocmd.Parameters.Add("@nom_acompanante", ocitas.Nomacompanante);
                ocmd.Parameters.Add("@activo", ocitas.Activo);

                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message); // solo se ejecuta si hay error
            }


        }

        public bool Anular_cita(CEcita ocitas)
        {
            try
            {
                SqlCommand ocmd = new SqlCommand();

                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("BDHospital");

                // ✅ Nombre correcto del procedimiento
                ocmd.CommandText = "dbo.anular_cita";

                // ✅ Parámetro correcto (sin espacios)
                ocmd.Parameters.AddWithValue("@pdcod_cita", ocitas.Cod_citas);
                ocmd.ExecuteNonQuery();
                ocmd.Connection.Close(); // ✅ cerrar conexión

                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public DataSet Consultar_cita(CEcita ocitas)
        {
            try
            {
                SqlCommand ocmd = new SqlCommand();

                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("BDHospital");

                // ✅ Nombre correcto del procedimiento
                ocmd.CommandText = "dbo.consultar_citas";

                // ✅ Parámetro correcto (sin espacios y mismo nombre que en SQL)
                ocmd.Parameters.AddWithValue("@pdcod_cita", ocitas.Cod_citas);

                SqlDataAdapter da = new SqlDataAdapter(ocmd);
                DataSet ds = new DataSet();

                da.Fill(ds);

                ocmd.Connection.Close(); // ✅ cerrar conexión

                return ds;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }



    }

}
