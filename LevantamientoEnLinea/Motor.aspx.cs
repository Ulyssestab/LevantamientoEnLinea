using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class Motor : System.Web.UI.Page
    {
        string UrlMotorDepagos = ConfigurationManager.AppSettings["Nuevo_MotorPagos"];
        string UrlRetorno = ConfigurationManager.AppSettings["UrlRetorno"];

        public static readonly ILog log = LogManager.GetLogger(typeof(Motor));
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                string paseACaja = Request.QueryString["paseacaja"];
                string importe = Request.QueryString["importe"];
                string NombreContribuyente = Request.QueryString["contribuyente"];
                string Correo = Request.QueryString["correo"];
                string FormadePago = Request.QueryString["formadepago"];
                //List<dynamic> data = JsonConvert.DeserializeObject<List<dynamic>>(paseACaja);

                //string paseCaja = data[0].PaseCaja;
                string CuentaCatastral = Session["ClaveCatastral"].ToString();

                if (!string.IsNullOrEmpty(paseACaja))
                {

                    //var url = "https://epagos.aguascalientes.gob.mx/WServicioPagosWeb/SeleccionaFormaPago.aspx";

                    Response.Clear();
                    var sb = new System.Text.StringBuilder();
                    sb.Append("<html>");
                    sb.AppendFormat("<body onload='document.forms[0].submit()'>");
                    sb.AppendFormat("<form action='{0}' method='post'>", UrlMotorDepagos);
                    sb.AppendFormat("<input type='hidden' name='importe' value='{0}'>", importe);
                    sb.AppendFormat("<input type='hidden' name='nombreContribuyente' value='{0}'>", NombreContribuyente);
                    sb.AppendFormat("<input type='hidden' name='impuesto' value='{0}'>", "Levantamiento topografico");
                    sb.AppendFormat("<input type='hidden' name='referencia' value='{0}'>", paseACaja);
                    sb.AppendFormat("<input type='hidden' name='correo' value='{0}'>", Correo);
                    sb.AppendFormat("<input type='hidden' name='dispositivo' value='{0}'>", "3");    // "1" IOS "2" ANDROID "3" WEB O PONER LA URL DEL SITIO DE DONDE SE HACE LA PETICION
                    sb.AppendFormat("<input type='hidden' name='banco' value='{0}'>", "11");
                    sb.AppendFormat("<input type='hidden' name='formaPago' value='{0}'>", "TDX");    //"CIE" PARA TRANSFERENCIA,   "TDX" PARA TARJETA 
                    sb.AppendFormat("<input type='hidden' name='urlRetorno' value='{0}'>", UrlRetorno + CuentaCatastral);
                    sb.Append("</form>");
                    sb.Append("</body>");
                    sb.Append("</html>");
                    Response.Write(sb.ToString());
                    Response.End();

                }
                else
                {
                    // Manejar el caso en el que paseacaja esté vacío o no se haya pasado en la URL.
                }
            }
            catch(Exception ex)
            {
                log.Error("Error en el Page Load de Motor.aspx", ex);

            }
        }
    }
}