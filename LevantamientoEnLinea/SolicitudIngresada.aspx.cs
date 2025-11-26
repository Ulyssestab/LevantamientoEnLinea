using LevantamientoEnLinea.Clases;
using LevantamientoEnLinea.DataModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class SolicitudIngresada : System.Web.UI.Page
    {
        EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        Clase ws = new Clase();
        protected void Page_Load(object sender, EventArgs e)
        {
            //string ClaveCatastral = Session["RespuestaClaveCatastral"] as string;
            string TipoPersona = Session["tipoGlb"] as string;
            string Identidad = Session["identidadGlb"] as string;
            string tramite = Session["tramiteGlb"] as string;
            if (!Page.IsPostBack)
            {
                string CorreoElectronico = LevantamientoEnLinea.Requisitos.CorreoElectronicoReq;
                string Texto = "Su trámite se ha registrado y se ha enviado un correo a la cuenta <span style=\"font-weight:bold\">" + CorreoElectronico + "</span>, en breve será revisado y validado por personal de la Dirección General del Instituto Catastral si son correctos se le enviará un correo electrónico con la liga para proceder al pago del Levantamiento Topográfico Catastral.";
                MensajeIngreso.Text = Texto;

                try
                {
                    int IDTramite = Convert.ToInt32(tramite);
                    string token = ConfigurationManager.AppSettings["TokenManager"];
                    ServiciosExpediente.WSExpedienteSoapClient ServicioExpediente = new ServiciosExpediente.WSExpedienteSoapClient();
                    int tipoPersona = Convert.ToInt32(TipoPersona);
                    ServicioExpediente.WS_ExpedienteTramiteRespuesta(tipoPersona, Identidad, token, IDTramite, "Su trámite se encuentra en revisión por Personal de la Dirección General del Instituto Catastral", 4);

                    Session.Clear();
                }
                catch (Exception Ex)
                {

                }
            }
            
        }

        protected void returnPaglevin_Click(object sender, EventArgs e)
        {
            Response.Redirect("https://desarrolloweb.aguascalientes.gob.mx/Expediente/ui/ciudadano/Login.aspx");
        }
    }
}