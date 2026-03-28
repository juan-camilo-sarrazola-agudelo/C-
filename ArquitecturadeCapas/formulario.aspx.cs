using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidad;
using CapaNegocio;

namespace ArquitecturadeCapas
{
    public partial class formulario : System.Web.UI.Page
    {

        CEcita oecita = new CEcita();
        CNcita oncita = new CNcita();

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. PASAR DATOS DE LA INTERFAZ A LA ENTIDAD
            oecita.Cod_citas = txtcod_citas.Text;
            oecita.Fecha = Convert.ToDateTime(txtfecha.Text);
            oecita.Hora = Convert.ToDateTime(txthora.Text);
            oecita.Idpaciente = txtidpaciente.Text;
            oecita.Idmedico = txtidmedico.Text;
            oecita.Valor = Convert.ToInt32(txtvalor.Text);
            oecita.Diagnostico = txtdignostico.Text;
            oecita.Nomacompanante = txtNacompañante.Text;
            oecita.Activo = 1; // corregido: CEcita.Activo es byte, asignar 1 en lugar de true


            if (oncita.guardar_cita(oecita))
            {
                lblrespuesta.Text = "✅ Cita guardada con éxito.";
            }
            else
            {
                lblrespuesta.Text = "❌ Error al guardar.";
            }
        }

        protected void btnconsultarcita_Click(object sender, EventArgs e)
        {
            CNcita negocioCita = new CNcita();
            CEcita cita = new CEcita
            {
                Cod_citas = txtcod_citas.Text
            };

            DataSet ds = negocioCita.consultar_cita(cita);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                lblrespuesta.Text = "No hay cita";
            }
            else
            {
                DataRow row = ds.Tables[0].Rows[0];

                // Ajusta los nombres de las columnas según tu base de datos
                lblrespuesta.Text = row["cod_cita"].ToString();
                txtcod_citas.Text = row["cod_cita"].ToString();
                txtfecha.Text = row["fecha"].ToString();
                txthora.Text = row["hora"].ToString();
                txtidpaciente.Text = row["idpaciente"].ToString();
                txtidmedico.Text = row["idmedico"].ToString();
                txtvalor.Text = row["valor"].ToString();
                txtdignostico.Text = row["diagnostico"].ToString();
                txtNacompañante.Text = row["nomacompanante"].ToString();
                
            }

        }

        protected void btnanularcita_Click(object sender, EventArgs e)
        {
            CNcita negocioCita = new CNcita();
            CEcita cita = new CEcita
            {
                Cod_citas = txtcod_citas.Text
            };

            if (negocioCita.anular_cita(cita))
                lblrespuesta.Text = "La cita se ha eliminado correctamente";
            else
                lblrespuesta.Text = "No se pudo eliminar la cita";

        }
    }
}