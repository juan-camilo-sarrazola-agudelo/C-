using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidad;
using CapaNegocio;
using System.Data;

namespace ArquitecturadeCapas
{
    public partial class formulario : System.Web.UI.Page
    {
        CEcita oecitas= new CEcita();
        CNcita oncitas = new CNcita();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnguardar_Click(object sender, EventArgs e)
        {
            oecitas.Cod_citas = Convert.ToString(txtcodcitas.Text);
            oecitas.Fecha = Convert.ToDateTime(txtfecha.Text);
            oecitas.Hora = Convert.ToDateTime(Txthora.Text);
            oecitas.Idpaciente = Convert.ToString(Txtidpaciente.Text);
            oecitas.Idmedico = Convert.ToString(Txtidmedico.Text);
            oecitas.Valor = Convert.ToInt32(Txtvalor.Text);
            oecitas.Diagnostico = Convert.ToString(Txtdiagnostico.Text);
            oecitas.Nomacompanante = Convert.ToString(Txtnomacompanante.Text);


            if(oncitas.guardar_cita(oecitas))
            {
                lblrespuesta.Text = "Cita guardada";
                            
            }
            else
            {
                lblrespuesta.Text = "No fue posible guargar cita";
            }
        }
    }
}