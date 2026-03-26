using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class CEcita
    {
        private string cod_citas;
        private DateTime fecha;
        private DateTime hora;
        private string idpaciente;
        private string idmedico;
        private int valor;
        private string diagnostico;
        private string nomacompanante;
        private byte activo;

        public string Cod_citas { get => cod_citas; set => cod_citas = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public DateTime Hora { get => hora; set => hora = value; }
        public string Idpaciente { get => idpaciente; set => idpaciente = value; }
        public string Idmedico { get => idmedico; set => idmedico = value; }
        public int Valor { get => valor; set => valor = value; }
        public string Diagnostico { get => diagnostico; set => diagnostico = value; }
        public string Nomacompanante { get => nomacompanante; set => nomacompanante = value; }
        public byte Activo { get => activo; set => activo = value; }
    }
}
