using LevantamientoEnLinea.DataModel;
using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Web;

namespace LevantamientoEnLinea.Clases
{
    public class D_EnvioCorreo
    {
        MailMessage correo = new MailMessage();
        SmtpClient servidorCorreo = new SmtpClient();
        Clase cs = new Clase();
        string Servidor = System.Configuration.ConfigurationManager.AppSettings["IPServidor"];
        private static readonly ILog log = LogManager.GetLogger(typeof(D_EnvioCorreo));
        public D_EnvioCorreo()
        {
            //string contrasena;
            //contrasena = ObtenerContrasena();
            servidorCorreo.Host = "10.1.111.127";
            servidorCorreo.Port = 25;
            //servidorCorreo.Credentials = new NetworkCredential("catastro@aguascalientes.gob.mx", contrasena);
            servidorCorreo.Credentials = new NetworkCredential("notificacion@aguascalientes.gob.mx", "N0+iF1c@2023");
            servidorCorreo.EnableSsl = false;

        }

        public string EnvioCorreoLevantamiento(string correoElectronico, string cuentacatastral)
        {
            //string curFile = @"\\192.168.1.85\\compartida\\Archivos\\LevantamientoEnLinea\\" + cuentacatastral + "\\BoletaParaDescargar.pdf";
            //Attachment data = new Attachment(curFile, MediaTypeNames.Application.Octet);

            string vRes = "1";

            string body = "<!DOCTYPE HTML>"
                        + "<HTML><HEAD> "
                        + "<META content='text/html; charset=utf-8 http-equiv=Content-Type>'" 
                        + "<META content=MSHTML 5.00.2920.0 name=GENERATOR>"
                        + "<STYLE></STYLE>"
                        + "</HEAD>"
                        + "<BODY bgColor=#ffffff>"
                        + "<img src='Imagenes/GobAgs_Vertical_Oficial' alt='Logo Gobierno Del Estado'>"
                        + "<DIV><FONT face=Verdana, Arial, Helvetica, sans-serif size=2>"
                        + "<br>Su trámite fue ingresado para su revisión,<br><br>"
                        + "Le pedimos estar atento a cualquier notificación enviada por este mismo medio"
                        + "<br> <p><b>Para cualquier duda o aclaración, favor de marcar a (449) 910 25 20, Instituto Registral y Catastral.</p></ b><br>"
                        + "<p>Esta es una notificación automatica favor de no responder a este mensaje.</p>"
                        + "</font>"
                        + "</BODY></HTML>";

            try
            {
                correo.To.Clear();
                correo.CC.Clear();
                correo.Bcc.Clear();
                //correo.From = new System.Net.Mail.MailAddress("catastro@aguascalientes.gob.mx");
                correo.From = new System.Net.Mail.MailAddress("notificacion@aguascalientes.gob.mx");
                correo.To.Add(correoElectronico);
                correo.Subject = "Solicitud de Levantamiento Topografico Catastral - Direccion General de Catastro del Estado de Aguascalientes ";
                correo.Body = body;
                correo.IsBodyHtml = true;
                correo.Priority = System.Net.Mail.MailPriority.Normal;
                //correo.Attachments.Add(data);
                servidorCorreo.Send(correo);
            }
            catch (Exception ex)
            {
                vRes = ex.Message;
            }
            return vRes;
        }

        public string ObtenerContrasena()
        {
            string contra = string.Empty;
            string nombreBD = "WFTRAMITES";
            string conexionGDBTL = System.Configuration.ConfigurationManager.ConnectionStrings[nombreBD + "ConnectionString"].ConnectionString;
            SqlConnection cnnPassEmail;
            cnnPassEmail = new SqlConnection(conexionGDBTL);
            cnnPassEmail.Open();
            String sqlCon = @"SELECT top 1 * FROM [" + nombreBD + "].[dbo].[PassEmail] order by Id desc";
            SqlCommand cmdCon = new SqlCommand(sqlCon, cnnPassEmail);
            SqlDataReader readerCon = cmdCon.ExecuteReader();
            while (readerCon.Read())
            {
                contra = readerCon.GetString(2);

            }
            cnnPassEmail.Close();
            return contra;

        }

        public string EnvioCorreoLevantamientoDocs(string correoElectronico, string cuentacatastral)
        {
            
            try
            {
                string curFile = @"\\192.168.1.104\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastral + "\\FICHA.pdf";
                Attachment data = new Attachment(curFile, MediaTypeNames.Application.Octet);

                string body = "<!DOCTYPE HTML>"
                            + "<HTML><HEAD> "
                            + "<META content='text/html; charset=utf-8 http-equiv=Content-Type>'"
                            + "<META content=MSHTML 5.00.2920.0 name=GENERATOR>"
                            + "<STYLE></STYLE>"
                            + "</HEAD>"
                            + "<BODY bgColor=#ffffff>"
                            + "<DIV><FONT face=Verdana, Arial, Helvetica, sans-serif size=2>"
                            + "<br> Estimado contribuyente,se recibio el pago de su Tramite: Levantamiento Topografico Catastral de la clave"+ cuentacatastral + ", ahora deberá Esperar al Topografo le llame para acordar la Cita de la inspección. <br><br>"
                            + "<br><br><br><br>Gobierno del Estado<br>"
                            + "Direcci&on General de Catastro<br>"
                            + "Av. de la Convenci&oacute;n Ote 102, Col. del Trabajo.<br>"
                            + "C.P. 20180, Aguascalientes, Ags.<br>"
                            + "Tel. 449 910 25 20<br>"
                            + "</font>"
                            + "</BODY></HTML>";

               
                    correo.To.Clear();
                    correo.CC.Clear();
                    correo.Bcc.Clear();
                    correo.From = new System.Net.Mail.MailAddress("notificacion@aguascalientes.gob.mx");
                    correo.To.Add(correoElectronico);
                    correo.Subject = "Dirección General del Instituto Catastral del Estado de Aguascalientes ";
                    correo.Body = body;
                    correo.IsBodyHtml = true;
                    correo.Priority = System.Net.Mail.MailPriority.Normal;
                    correo.Attachments.Add(data);
                    servidorCorreo.Send(correo);

                return "0";
            }
            catch (Exception ex)
            {
                return ex.ToString();

            }
        }

        //public void EnvioCorreoExpedienteDigital(string Nombre, string CorreoDestino, string CuentaCatastral)
        //{
        //    string UrlExpedienteCorreo = ConfigurationManager.AppSettings.Get("UrlWebServiceExpedienteCorreo");
        //    string TokenExp = ConfigurationManager.AppSettings["TokenManager"];
        //    //Crear un cliente HTTP
        //    var request = (HttpWebRequest)WebRequest.Create(UrlExpedienteCorreo);
        //    request.Method = "POST";
        //    request.ContentType = "application/json";


        //    var postData = new
        //    {
        //        Titulo = "Instituto Registral y Catastral - Dirección General del Instituto Catastral: Solicitud de Levantamiento Topográfico Catastral Ingresado",
        //        Contenido = $"Ciudadano(a):" + Nombre + "<br><p>Su trámite de la clave catastral " + CuentaCatastral + "  se encuentra en revisión de documentos, deberá esperar la validación por parte del personal del Instituto Registral y Catastral - Dirección General del Instituto Catastral, si son correctos se le enviará un correo electrónico con la liga para proceder al pago del Levantamiento.</p><br>Puede seguir el estatus de su tramite desde el <a href='https://expedientedigital.aguascalientes.gob.mx/Expediente/UI/Ciudadano/MisTramites.aspx'>Expediente Digital</a><br><b>Para cualquier duda o aclaración puede llamar al 070 o enviar un mensaje vía WhatsApp al 449-469-9898.</b>",
        //        para = CorreoDestino,
        //        copia = "",
        //        token = TokenExp
        //    };

        //    var jsonData = JsonConvert.SerializeObject(postData);
        //    var requestData = Encoding.UTF8.GetBytes(jsonData);


        //    request.ContentLength = requestData.Length;

        //    // Enviar la petición y obtener la respuesta
        //    using (var stream = request.GetRequestStream())
        //    {
        //        stream.Write(requestData, 0, requestData.Length);
        //        stream.Close();
        //    }


        //    try
        //    {
        //        var response = (HttpWebResponse)request.GetResponse();

        //        // Leer el contenido de la respuesta como una cadena de texto
        //        var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
        //        if (responseString.Contains("\"Correo enviado\""))
        //        {

        //        }
        //        else
        //        {

        //        }
        //    }
        //    catch (Exception Ex)
        //    {

        //    } 
        //}

        public void EnvioCorreoExpedienteDigital(string Nombre, string CorreoDestino, string CuentaCatastral)
        {
            try
            {
                string Titulo = "Instituto Registral y Catastral - Dirección General del Instituto Catastral: Solicitud de Levantamiento Topográfico Catastral Ingresado";
                string Contenido = "Ciudadano(a):" + Nombre + "<br><p>Su trámite de la clave catastral " + CuentaCatastral + "  se encuentra en revisión de documentos, deberá esperar la validación por parte del personal del Instituto Registral y Catastral - Dirección General del Instituto Catastral en 2 a 3 dias habiles, si son correctos se le enviará un correo electrónico con la liga para proceder al pago del Levantamiento Topográfico, el pago es necesario para dar inicio al Trámite.</p><br>Puede seguir el estatus de su tramite desde el <a href='https://expedientedigital.aguascalientes.gob.mx/Expediente/UI/Ciudadano/MisTramites.aspx'>Expediente Digital</a><br><b>Para cualquier duda o aclaración puede llamar al 070 o enviar un mensaje vía WhatsApp al 449-469-9898.</b>";
                string copia = "";
                string TokenExp = ConfigurationManager.AppSettings["TokenManager"];
                
                ServiciosExpediente.WSExpedienteSoapClient ObjetoExpediente = new ServiciosExpediente.WSExpedienteSoapClient(); /*PRODUCCION*/
               

                ObjetoExpediente.WS_ExpedienteCorreoEnviar(Titulo, Contenido, CorreoDestino, copia, TokenExp);
            }
            catch (Exception ex)
            {
                log.Error("Error en el Metodo EnvioCorreoExpedienteDigital", ex);
            }
            
        }

        public void EnvioCorreoTramiteAdjunto(string Nombre, string CorreoDestino, string CuentaCatastral, string UrlDescarga)
        {
            try
            {
                ServiciosExpediente.WSExpedienteSoapClient cf = new ServiciosExpediente.WSExpedienteSoapClient(); /*PRODUCCION*/
                //ServicioExpedientePrueba.WSExpedienteSoapClient cf = new ServicioExpedientePrueba.WSExpedienteSoapClient(); /*PRUEBAS*/
                string TokenExp = ConfigurationManager.AppSettings["TokenManager"];
                // Ruta del archivo PDF
                string filePath = @"\\" + Servidor + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + CuentaCatastral + "\\FICHA.pdf";
            
                byte[] pdfBytes = FileToByteArray(filePath);
                //Convierte el archivo PDF a una cadena Base64

                string Titulo = "Instituto Registral y Catastral - Dirección General del Instituto Catastral:Solicitud de Levantamiento Topográfico Catastral - Aceptada";
                string Contenido = "Ciudadano(a):" + Nombre + "<br><p>Su trámite de la clave catastral " + CuentaCatastral + "  fue aceptado, se le contactará vía Telefónica para concretar la cita del Levantamiento.</p> <br><p><b>Puede seguir el estatus de su trámite desde el <a href='https://expedientedigital.aguascalientes.gob.mx/Expediente/UI/Ciudadano/MisTramites.aspx'>Expediente Digital </a>, <a href='https://eservicios2.aguascalientes.gob.mx/seguot/seguimientomovil/Catastro.aspx'>Seguimiento Movil</a> o desde la Aplicación Móvil Android/IOS Aguascalientes Digital</b></p><br><p> <a href='" + UrlDescarga + "'>Consultar tu Recibo CFDI</a> </p><br><b>Para cualquier duda o aclaración puede llamar al 070 o enviar un mensaje vía WhatsApp al 449-469-9898.</b>";
                string para = CorreoDestino;
                string copia = "";
                byte[] Adjunto = pdfBytes;
                string token = TokenExp;

                cf.WS_ExpedienteCorreoEnviarAdjunto(Titulo, Contenido, para, copia, Adjunto, "pdf", token);

            }
            catch (Exception ex)
            {
                log.Error("Error en el Metodo EnvioCorreoTramiteAdjunto", ex);
            }
        }

        static byte[] FileToByteArray(string filePath)
        {
            // Verifica si el archivo existe
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("El archivo no existe.", filePath);
            }

            // Lee el archivo como un array de bytes
            byte[] fileBytes = File.ReadAllBytes(filePath);

            return fileBytes;
        }

        public void EnvioCorreoExpedienteCLG(string Nombre, string CorreoDestino, string CuentaCatastral, string tipo, string identidad, string tramite)
        {
            try
            {
                string urlreactivar = "https://geaappsweb.aguascalientes.gob.mx/irc/LevantamientoEnLinea/index.aspx?tipo=" + tipo + "&identidad=" + identidad + "&tramite=" + tramite;
                string Titulo = "Instituto Registral y Catastral - Dirección General del Instituto Catastral: Solicitud de Levantamiento Topográfico Catastral Aviso";
                string Contenido = "Ciudadano(a):" + Nombre + "<br><p><b>El Certificado de Libertad de Gravamen</b> ingresado se encuentra <b>VENCIDO</b>, para el trámite de Levantamiento Topográfico Catastral debe ser menor a 3 meses, puede ingresar al siguiente enlace para solicitarlo nuevamente <a href='https://expedientedigital.aguascalientes.gob.mx/Expediente/ui/ciudadano/Solicitud.aspx?CVE=EDO-IRC-18'> Expediente Digital</a><br><p>Despues de obtener el Documento del Certificado de Libertad de Gravamen ingrese al sistema de Levantamiento Topográfico Catastral <a href='" + urlreactivar + "'> Levantamiento Topográfico Catastral</a></p><br><b>Para cualquier duda o aclaración puede llamar al 070 o enviar un mensaje vía WhatsApp al 449-469-9898.</b>";
                string copia = "";
                string TokenExp = ConfigurationManager.AppSettings["TokenManager"];
                /*ServicioExpedientePrueba.WSExpedienteSoapClient ObjetoExpediente = new ServicioExpedientePrueba.WSExpedienteSoapClient();*/ /*PRUEBAS*/
                ServiciosExpediente.WSExpedienteSoapClient ObjetoExpediente = new ServiciosExpediente.WSExpedienteSoapClient(); /*PRODUCCION*/
                ObjetoExpediente.WS_ExpedienteCorreoEnviar(Titulo, Contenido, CorreoDestino, copia, TokenExp);
            }
            catch (Exception ex)
            {
                log.Error("Error en el Metodo EnvioCorreoExpedienteCLG", ex);
            }

        }

        public void EnvioCorreoFicha(string Nombre, string CorreoDestino, string CuentaCatastral)
        {
            List<TRAMITADORES> DatosTramitadores = new List<TRAMITADORES>();
            string CopiaTramitador = string.Empty;
            try
            {

                DatosTramitadores = cs.ObtenerDatosTramitadores("LEVANTAMIENTO");
                CopiaTramitador = DatosTramitadores[0].CORREOELECTRONICO + ";" + DatosTramitadores[1].CORREOELECTRONICO;

                string ruta = @"\\" + Servidor + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + CuentaCatastral + "\\FICHA.pdf";
                if (File.Exists(ruta))
                {
                    byte[] pdfBytes = File.ReadAllBytes(ruta);

                    string Titulo = "Instituto Registral y Catastral - Dirección General del Instituto Catastral: Solicitud de Levantamiento Topográfico Catastral Pagado";
                    string Contenido = "Ciudadano(a):" + Nombre + "<br><p>Su trámite de la clave catastral " + CuentaCatastral + " Fue aprobado el pago, el siguiente paso es esperar se agende su cita el topógrafo se contactará a los teléfonos proporcionados.  </p><br><p>Puede seguir el estatus de su trámite desde el <a href='https://expedientedigital.aguascalientes.gob.mx/Expediente/UI/Ciudadano/MisTramites.aspx'>Expediente Digital</a></p><br><b>Para cualquier duda o aclaración puede llamar al 070 o enviar un mensaje vía WhatsApp al 449-469-9898.</b>";
                    string copia = CopiaTramitador;
                    string TokenExp = ConfigurationManager.AppSettings["TokenManager"];

                    ServiciosExpediente.WSExpedienteSoapClient ObjetoExpediente = new ServiciosExpediente.WSExpedienteSoapClient(); 
                    ObjetoExpediente.WS_ExpedienteCorreoEnviarAdjunto(Titulo, Contenido, CorreoDestino, copia, pdfBytes, "pdf", TokenExp);

                }
                else
                {

                }
            }
            catch (Exception Ex)
            {

            }
        }
    }
}