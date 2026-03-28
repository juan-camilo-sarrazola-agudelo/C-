using System;
using System.Configuration;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class CONEXION
    {
        public SqlConnection conectar(string cnx)
        {
            try
            {
                // Validar que exista la cadena de conexión
                var connectionString = ConfigurationManager.ConnectionStrings[cnx];

                if (connectionString == null)
                {
                    throw new Exception("No se encontró la cadena de conexión: " + cnx);
                }

                // Crear conexión SIN abrirla
                SqlConnection oconectar = new SqlConnection(connectionString.ConnectionString);

                return oconectar;
            }
            catch (Exception err)
            {
                throw new Exception("Error al conectar: " + err.Message);
            }
        }
    }
}