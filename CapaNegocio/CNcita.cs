using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
using CapaEntidad;

namespace CapaNegocio
{
    public class CNcita
    {
        // Instancia de la capa de datos
        CDcita odatcitas = new CDcita();

        // Método para guardar cita
        public bool guardar_cita(CEcita oentcita)
        {
            return odatcitas.Guardar_cita(oentcita);
        }

        // Método para anular cita
        public bool anular_cita(CEcita oentcita)
        {
            return odatcitas.Anular_cita(oentcita);
        }

        // Método para consultar citas
        public DataSet consultar_cita(CEcita oentcita)
        {
            return odatcitas.Consultar_cita(oentcita);
        }
    }
}
