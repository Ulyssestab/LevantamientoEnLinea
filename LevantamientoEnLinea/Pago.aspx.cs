using LevantamientoEnLinea.Clases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class Pago : System.Web.UI.Page
    {
        EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(Request.QueryString.ToString()))
            //{
            //    /*Desencriptar Referencia*/
            //    var decryptedtextBytes = Convert.FromBase64String(Request.QueryString["referencia"].ToString());
            //    var output = MachineKey.un (decryptedtextBytes, "referencia");
            //    var decryptedText = Encoding.UTF8.GetString(output);

            //    referencia.Value = decryptedText;

            //    /*Desencriptar Nombre*/
            //    var decryptedtextNameBytes = Convert.FromBase64String(Request.QueryString["contribuyente"].ToString());
            //    var Nameoutput = MachineKey.Unprotect(decryptedtextNameBytes, "contribuyente");
            //    var NamedecryptedText = Encoding.UTF8.GetString(Nameoutput);
            //    NombrePersona.Value = NamedecryptedText;

            //    /*Desencriptar CuentaCatastral*/
            //    var decryptedCuentaBytes = Convert.FromBase64String(Request.QueryString["cuentacatastral"].ToString());
            //    var CuentaOutput = MachineKey.Unprotect(decryptedCuentaBytes, "cuentacatastral");
            //    var cuentadecrptedText = Encoding.UTF8.GetString(CuentaOutput);
            //    CuentaCatastralPago.Value = cuentadecrptedText;

            //}

            string urlActual = HttpContext.Current.Request.Url.ToString();
            // Validar la estructura de la URL y los parámetros
            if (urlActual.Contains("?"))
            {
                NameValueCollection parametros = HttpUtility.ParseQueryString(new Uri(urlActual).Query);

                // Acceder a los valores de los parámetros
                string parametro1 = parametros["Clave"];
                CuentaCatastralPago.Value = parametro1;
                string parametro2 = parametros["Referencia"];
                referencia.Value = parametro2;
                string parametro3 = parametros["Nombre"];
                NombrePersona.Value = parametro3;
                string parametro4 = parametros["Propietario"];
                propietariolevantamiento.Value = parametro4;
                string parametro5 = parametros["CIE"];
                ClavePagoSefi.Value = parametro5;
            }

            string script = "llamarServicio();";

            ScriptManager.RegisterStartupScript(this, typeof(Page), "carga", script, true);
        }
    }
}