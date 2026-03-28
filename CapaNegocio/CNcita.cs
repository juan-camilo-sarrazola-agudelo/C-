using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;


namespace CapaNegocio
{
    public class CNcita
    {
        // Instancia de la capa de datos
        CDCITA odcita = new CDCITA();

        // Método para guardar cita
        public bool guardar_cita(CEcita oecita)
        {
            return odcita.Guardar_cita(oecita);
        }

        // Método para anular cita
        public bool anular_cita(CEcita oecita)
        {
            return odcita.Anular_cita(oecita);
        }

        // Método para consultar citas
        public DataSet consultar_cita(CEcita oecita)
        {
            return odcita.Consultar_cita(oecita);
        }

    }
}