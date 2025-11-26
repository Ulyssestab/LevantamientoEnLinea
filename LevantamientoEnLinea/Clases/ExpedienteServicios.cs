using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;

namespace LevantamientoEnLinea.Clases
{
    public class ExpedienteServicios
    {
        /*Cambiar el estatus a -1 por que no ingresaron clave catastral o no le dieron en enviar. */
        public void ActualizarEstatusExpedienteNoCompletado(string tipo, string identidad, string tramite, Page page)
        {
            // Crear un cliente HTTP
            string UrlExpVal = ConfigurationManager.AppSettings["UrlWebServiceRespuesta"];
            var request = (HttpWebRequest)WebRequest.Create(UrlExpVal);
            string TokenExp = ConfigurationManager.AppSettings["TokenManager"];

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            //Configurar los datos de la peticion
            var postData = new StringBuilder();
            postData.Append("Tipopersona=" + tipo);
            postData.Append("&Identidad=" + identidad);
            postData.Append("&token=" + TokenExp);
            postData.Append("&Tramite=" + tramite);
            postData.Append("&Respuesta=" + "No se completo el ingreso del trámite.");
            postData.Append("&Estatus=" + "-1");

            var requestData = Encoding.UTF8.GetBytes(postData.ToString());
            request.ContentLength = requestData.Length;

            // Enviar la petición y obtener la respuesta
            using (var stream = request.GetRequestStream())
            {
                stream.Write(requestData, 0, requestData.Length);
                stream.Close();
            }

            try
            {
                var response = (HttpWebResponse)request.GetResponse();

                // Leer el contenido de la respuesta como una cadena de texto
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                if (responseString.Contains("\"error\""))
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Error en el Expediente Digital, contacte con soporte.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Ingrese su Clave Catastral para continuar con el trámite.');", true);
                }
            }
            catch (Exception Exv)
            {

            }
        }
    }
}