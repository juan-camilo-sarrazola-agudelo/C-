using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CONEXION
    {
        public SqlConnection conectar(String cnx)
        {
            try
            {
                SqlConnection oconectar = new SqlConnection(ConfigurationSettings.AppSettings[cnx].ToString());
                oconectar.Open(); //Abrir la base de datos
                return oconectar;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }


        }

    }
}