using System;
using System.Data;
using System.Web.UI;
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
            oecita.Cod_citas = txtcod_citas.Text;
            oecita.Fecha = Convert.ToDateTime(txtfecha.Text);
            oecita.Hora = Convert.ToDateTime(txthora.Text);
            oecita.Idpaciente = txtidpaciente.Text;
            oecita.Idmedico = txtidmedico.Text;
            oecita.Valor = Convert.ToInt32(txtvalor.Text);
            oecita.Diagnostico = txtdignostico.Text;
            oecita.Nomacompanante = txtNacompañante.Text;
            oecita.Activo = 1;

            if (oncita.guardar_cita(oecita))
                lblrespuesta.Text = "✅ Cita guardada con éxito.";
            else
                lblrespuesta.Text = "❌ Error al guardar.";
        }

        protected void btnconsultarcita_Click(object sender, EventArgs e)
        {
            CEcita cita = new CEcita { Cod_citas = txtcod_citas.Text };
            DataSet ds = oncita.consultar_cita(cita);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                lblrespuesta.Text = "No hay cita";
            }
            else
            {
                DataRow row = ds.Tables[0].Rows[0];

                txtcod_citas.Text = row["cod_cita"].ToString();
                txtfecha.Text = Convert.ToDateTime(row["fecha"]).ToString("yyyy-MM-dd");
                TimeSpan hora = (TimeSpan)row["hora"];
                txthora.Text = hora.ToString(@"hh\:mm");
                txtidpaciente.Text = row["idpaciente"].ToString();
                txtidmedico.Text = row["idmedico"].ToString();
                txtvalor.Text = row["valor"].ToString();
                txtdignostico.Text = row["diagnostico"].ToString();
                txtNacompañante.Text = row["nomacompanante"].ToString();

                lblrespuesta.Text = "✅ Consulta exitosa: los datos de la cita han sido cargados.";
            }
        }

        protected void btnanularcita_Click(object sender, EventArgs e)
        {
            CEcita cita = new CEcita { Cod_citas = txtcod_citas.Text };

            if (oncita.anular_cita(cita))
                lblrespuesta.Text = "La cita se ha eliminado correctamente";
            else
                lblrespuesta.Text = "No se pudo eliminar la cita";
        }
    }
}