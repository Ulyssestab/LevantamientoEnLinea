using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using LevantamientoEnLinea.DataModel;
using LevantamientoEnLinea.Clases;
using System.Configuration;
using System.Net;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Collections.Specialized;
using System.Text;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using log4net;
using log4net.Config;

namespace LevantamientoEnLinea
{
    public partial class index : System.Web.UI.Page
    {
        Clase ws = new Clase(); /*Metodos varios */
        D_EnvioCorreo ec = new D_EnvioCorreo(); /*Clase para enviar correos*/
        private EncriptadorSHA1 Encrypt = new EncriptadorSHA1(); /*Clase para encriptar y desencriptar*/
        ExpedienteServicios expser = new ExpedienteServicios(); /*Clase de los metodos del expediente digital*/

        string ServidorIP = ConfigurationManager.AppSettings["IPServidor"];

        public static readonly ILog log = LogManager.GetLogger(typeof(index));

        protected void Page_Load(object sender, EventArgs e)
        {
            XmlConfigurator.Configure();
            TxtMunicipioCve.Attributes.Add("readonly", "readonly");
            string tipo = string.Empty;
            string identidad = string.Empty;
            string idtramite = string.Empty; 
            Session["IdTramite"] = Request["tramite"];
            Session["Identidad"] = Request["identidad"];
            Session["Tipo"] = Request["tipo"];

            if (string.IsNullOrWhiteSpace(Request["tramite"]) || string.IsNullOrWhiteSpace(Request["identidad"]) || string.IsNullOrWhiteSpace(Request["tipo"]))
            {
                Response.Redirect(ConfigurationManager.AppSettings["ExpedienteLogin"]);
            }
            else
            {
                tipo = Session["Tipo"].ToString();
                identidad = Session["Identidad"].ToString();
                idtramite = Session["IdTramite"].ToString();
                
            }
            if (!Page.IsPostBack)
            {
                
                string urlActual = HttpContext.Current.Request.Url.ToString();
                // Validar la estructura de la URL y los parámetros
                if (!urlActual.Contains("?"))
                {
                    Div_Captcha.Style["display"] = "block";
                }
                else
                {
                    Div_Captcha.Style["display"] = "none";
                }

                /*Actualizar el expediente digital a -1*/
                expser.ActualizarEstatusExpedienteNoCompletado(tipo, identidad, idtramite, this);

                /*Insertar en Bitacora de Solicitudes Expediente*/
                var dto = new SolicitudExpediente
                {
                    StatusRegistroTabla = "ACTIVO",

                    AltaRegistroTabla = DateTime.Now,
                    CveCatOri = "",
                    Tramite = "LEVANTAMIENTO TOPOGRÁFICO CATASTRAL",
                    Tipo = Convert.ToInt32(tipo),
                    Identidad = identidad,
                    IdTramite = Convert.ToInt32(idtramite),
                    Estatus = -1,
                    FechaCambio = null
                };

                /*Buscar en la tabla SOLICITUDES EXPEDIENTE si existe el id de tramite*/
                SOLICITUDES_EXPEDIENTE ObjSe = ws.BuscarSolicitudExpediente(Convert.ToInt32(idtramite));
                if (ObjSe == null)
                {
                    int nuevoId = ws.InsertarBitacoraSolicitudExpediente(dto);
                    /*Actualizar el estatus del expediente a -1 con el WS del expediente  quiere decir que no completo el ingreso*/
                    expser.ActualizarEstatusExpedienteNoCompletado(tipo, identidad, idtramite, this);
                }
            }
            else
            {

            }
        }
        private bool CheckIfFirstVisit()
        {
            HttpCookie visitCookie = Request.Cookies["FirstVisit"];

            if (visitCookie == null)
            {
                // Es la primera visita, crea la cookie y devuelve true
                HttpCookie newCookie = new HttpCookie("FirstVisit", "true");
                newCookie.Expires = DateTime.Now.AddMonths(1); // La cookie expirará en 1 mes
                Response.Cookies.Add(newCookie);
                return true;
            }
            else
            {
                // Ya ha visitado la página antes, devuelve false
                return false;
            }
        }

        protected void EnviarArchivosLev_Click(object sender, EventArgs e)
        {
            try
            {

                string urlActual = HttpContext.Current.Request.Url.ToString(); /*Obtener la Url de la pagina*/
                string Municipio = TxtMunicipioCve.Text;
                string Localidad = TxtLocalidadCve.Text;
                string Sector = TxtSectorCve.Text;
                string Manzana = TxtManzanaCve.Text;
                string Predio = TxtPredioCve.Text;
                string Condominio = TxtCondominioCve.Text;
                string ClaveCompleta = Municipio + Localidad + Sector + Manzana + Predio + Condominio;
                string VAR_CoordenadaX = string.Empty;
                string VAR_CoordenadaY = string.Empty;
                HttpCookie cookieLevantamientoSolInfo = new HttpCookie("DatosPredioLevantamiento");

                /*Completar Claves*/
                if (ClaveCompleta.Length < 17)
                {
                    int VAR_TamanoLocalidad = Localidad.Length; //3
                    int VAR_TamanoSector = Sector.Length;//2
                    int VAR_TamanoManzana = Sector.Length;//4
                    int VAR_TamanoPredio = Predio.Length;//3
                    int VAR_TamanoCondominio = Condominio.Length;//3
                    string LocalidadCompleta = string.Empty;
                    string SectorCompleto = string.Empty;
                    string ManzanaCompleta = string.Empty;
                    string PredioCompleto = string.Empty;
                    string CondominioCompleto = string.Empty;

                    if (VAR_TamanoLocalidad == 1)
                    {
                        LocalidadCompleta = "00" + Localidad;
                    }
                    else
                    {
                        if (VAR_TamanoLocalidad == 2)
                        {
                            LocalidadCompleta = "0" + Localidad;
                        }
                        else
                        {
                            LocalidadCompleta = Localidad;
                        }
                    }

                    if (VAR_TamanoSector == 1)
                    {
                        SectorCompleto = "0" + Sector;
                    }
                    else
                    {
                        SectorCompleto = Sector;

                    }

                    if (VAR_TamanoManzana == 1)
                    {
                        ManzanaCompleta = "000" + Manzana;
                    }
                    else
                    {
                        if (VAR_TamanoManzana == 2)
                        {
                            ManzanaCompleta = "00" + Manzana;
                        }
                        else
                        {
                            if (VAR_TamanoManzana == 3)
                            {
                                ManzanaCompleta = "0" + Manzana;
                            }
                            else
                            {
                                ManzanaCompleta = Manzana;
                            }
                        }
                    }

                    if (VAR_TamanoPredio == 1)
                    {
                        PredioCompleto = "00" + Predio;
                    }
                    else
                    {
                        if (VAR_TamanoPredio == 2)
                        {
                            PredioCompleto = "0" + Predio;
                        }
                        else
                        {
                            PredioCompleto = Predio;
                        }
                    }

                    if (VAR_TamanoCondominio == 1)
                    {
                        CondominioCompleto = "00" + Condominio;
                    }
                    else
                    {
                        if (VAR_TamanoCondominio == 2)
                        {
                            CondominioCompleto = "0" + Condominio;
                        }
                        else
                        {
                            CondominioCompleto = Condominio;
                        }
                    }



                    ClaveCompleta = Municipio + LocalidadCompleta + SectorCompleto + ManzanaCompleta + PredioCompleto + CondominioCompleto;
                }


                //Si la Url tiene Parametros viene la solicitud del expediente Digital, si no Viene de otro lado.
                if (!urlActual.Contains("?"))
                {

                    bool captcha = IsReCaptchValid();

                    if (captcha)
                    {
                        if (ClaveCompleta.Length == 17)
                        {
                            /*Validar si la clave Ingresada Existe*/
                            LevantamientoEnLinea.DataModel.SIS_PC_CLAVE_CATASTRAL dblib = new SIS_PC_CLAVE_CATASTRAL();
                            dblib = ws.Predio_Clave_Catastral(ClaveCompleta);
                            /*Si Existe*/
                            if (dblib != null)
                            {
                                Session["ClaveCatastralEstandar"] = dblib.CVE_CAT_EST;
                                /*Valida si hay un levantamiento en proceso*/
                                LevantamientoEnLinea.DataModel.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO dblibLev = new SIS_TRACAT_SOLICITUD_LEVANTAMIENTO();
                                dblibLev = ws.ValidarSolicitud(ClaveCompleta);

                                /*Valida si hay un traslado en proceso*/
                                LevantamientoEnLinea.DataModel.Tramite dblibSegTra = new Tramite();
                                dblibSegTra = ws.ValidarTramitesTD(ClaveCompleta);

                                if (dblibSegTra == null)
                                {
                                    /*Primer Ingreso*/
                                    if (dblibLev == null)
                                    {
                                        /*Obtener la Ubicación del Predio*/
                                        LevantamientoEnLinea.DataModel.SIS_PC_UBICACION dblibUbi = new SIS_PC_UBICACION();
                                        dblibUbi = ws.UbicacionPredio(ClaveCompleta);
                                        string calle = dblibUbi.NOMBRE_COMPLETO_VIALIDAD;
                                        string numeroexterior = dblibUbi.NUMERO_EXTERIOR;
                                        string numerointerior = dblibUbi.NUMERO_INTERIOR;
                                        string asentamiento = dblibUbi.NOMBRE_COMPLETO_ASENTAMIENTO;
                                        string localidad = dblibUbi.NOM_LOCALIDAD;
                                        string municipio = dblibUbi.NOM_MUNICIPIO;
                                        string CodigoPostal = dblibUbi.CP;

                                        if (calle == null)
                                        {
                                            calle = "";
                                        }
                                        if (numeroexterior == null)
                                        {
                                            numeroexterior = "";
                                        }
                                        if (numerointerior == null)
                                        {
                                            numerointerior = "";
                                        }
                                        if (asentamiento == null)
                                        {
                                            asentamiento = "";
                                        }
                                        if (localidad == null)
                                        {
                                            localidad = "";
                                        }
                                        if (municipio == null)
                                        {
                                            municipio = "";
                                        }
                                        if (CodigoPostal == null)
                                        {
                                            CodigoPostal = "";
                                        }


                                        /*Obtener la superficie del predio*/
                                        LevantamientoEnLinea.DataModel.SIS_PC_SUPERFICIES2 dbSuperficie = new SIS_PC_SUPERFICIES2();
                                        dbSuperficie = ws.BuscarSuperficiePredio(ClaveCompleta);
                                        string VAR_SuperficieFormat = dbSuperficie.SUP_TERR_PRIV.ToString();
                                        string VAR_Superficie = VAR_SuperficieFormat.Replace(',', '.');
                                        /*Obtener la coordenada del predio*/
                                        LevantamientoEnLinea.DataModel.SIS_PC_CENTROIDES dbCoordenada = new SIS_PC_CENTROIDES();
                                        string VAR_ClaveCatastralEstandar = dblib.CVE_CAT_EST;
                                        if (VAR_ClaveCatastralEstandar != null && VAR_ClaveCatastralEstandar != "")
                                        {
                                            dbCoordenada = ws.BuscarCoordenadaPredio(VAR_ClaveCatastralEstandar);
                                            if (dbCoordenada != null)
                                            {
                                                string VAR_CoordenadaXFormat = dbCoordenada.CENT_PRED_X.ToString();
                                                string VAR_CoordenadaYFormat = dbCoordenada.CENT_PRED_Y.ToString();
                                                VAR_CoordenadaX = VAR_CoordenadaXFormat.Replace(',', '.');
                                                VAR_CoordenadaY = VAR_CoordenadaYFormat.Replace(',', '.');
                                            }
                                            else
                                            {
                                                VAR_CoordenadaX = "";
                                                VAR_CoordenadaY = "";
                                            }
                                        }

                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        string encryptcalle = Encrypt.EncryptData(calle); //Encript Calle
                                        cookieLevantamientoSolInfo.Values.Add("calle", encryptcalle);
                                        string encryptnumeroext = Encrypt.EncryptData(numeroexterior); //Encript Numero exterior
                                        cookieLevantamientoSolInfo.Values.Add("numeroexterior", encryptnumeroext);
                                        string encryptnumeroint = Encrypt.EncryptData(numerointerior); //Encript Numero Interior
                                        cookieLevantamientoSolInfo.Values.Add("numerointerior", encryptnumeroint);
                                        string encryptasentamiento = Encrypt.EncryptData(asentamiento); //Encript Asentamiento
                                        cookieLevantamientoSolInfo.Values.Add("asentamiento", encryptasentamiento);
                                        string encryptlocalidad = Encrypt.EncryptData(localidad); //Encript Localidad
                                        cookieLevantamientoSolInfo.Values.Add("localidad", encryptlocalidad);
                                        string encryptmunicipio = Encrypt.EncryptData(municipio); //Encript Municipio
                                        cookieLevantamientoSolInfo.Values.Add("municipio", encryptmunicipio);
                                        string encryptSuperficie = Encrypt.EncryptData(VAR_Superficie); //Encript Superficie
                                        cookieLevantamientoSolInfo.Values.Add("SuperficieBD", encryptSuperficie);
                                        string encryptCoordenadaX = Encrypt.EncryptData(VAR_CoordenadaX); //Encript CoordenadaX
                                        cookieLevantamientoSolInfo.Values.Add("coordenadaX", encryptCoordenadaX);
                                        string encryptCoordenadaY = Encrypt.EncryptData(VAR_CoordenadaY); //Encript CoordenadaY
                                        cookieLevantamientoSolInfo.Values.Add("coordenadaY", encryptCoordenadaY);
                                        string encryptCodigoPostal = Encrypt.EncryptData(CodigoPostal);// Encript Codigo Postal
                                        cookieLevantamientoSolInfo.Values.Add("codigopostal", encryptCodigoPostal);

                                        cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        Response.Redirect("FormularioLevantamiento.aspx");

                                    }/*Fin IF primer Ingreso*/
                                    if (dblibLev.NOTA == "SE GENERO FORMATO DE PAGO")                            /*Ya puede realizar el pago*/
                                    {
                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;

                                        /*Validar si ya fue pagado y por alguna razon no dio respuesta*/

                                        /*Validacion del CLG*/

                                        DateTime Hoy = DateTime.Now;
                                        HISTORIAL_CLG ObjetoHistorial = ws.ConsultarVigenciaCLG(ClaveCompleta);
                                        DateTime ConvertCLGExp = (DateTime)ObjetoHistorial.FECHA_EXPEDICION;
                                        if (ObjetoHistorial != null)
                                        {

                                            // Calcular la diferencia en días
                                            TimeSpan diferencia = DateTime.Now - ConvertCLGExp;
                                            int diasPasados = diferencia.Days;
                                            if (diasPasados < 90)
                                            {
                                                Response.Redirect("PagoLevantamiento.aspx");
                                            }
                                            else
                                            {
                                                string RutaDocumento = @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + ClaveCompleta + "\\CLG.pdf";
                                                if (File.Exists(RutaDocumento))
                                                {
                                                    File.Delete(RutaDocumento);
                                                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "sussessalert('Solicitud Eliminado');", true);

                                                }
                                                /*Realizar consulta al Expediente*/
                                                string result = ValidarExpedienteDigitalCompleto(dblibLev.IDENTIDAD, dblibLev.TIPOPERSONA, dblibLev.IDPORTALTRAMITE);
                                                if (result == "ok")
                                                {
                                                    string documento = "3";
                                                    if (dblibLev.TIPO_SOLICITANTE == "ALBACEA" || dblibLev.TIPO_SOLICITANTE == "APODERADO ALBACEA")
                                                    {
                                                        documento = "5";
                                                    }
                                                    else
                                                    {
                                                        documento = "4";
                                                    }
                                                    ws.ActualizarEstatusRechazo(ClaveCompleta, documento);
                                                    Response.Redirect("Requisitos.aspx?clave=" + ClaveCompleta);
                                                }
                                                else
                                                {
                                                    string documento = "3";
                                                    if (dblibLev.TIPO_SOLICITANTE == "ALBACEA" || dblibLev.TIPO_SOLICITANTE == "APODERADO ALBACEA")
                                                    {
                                                        documento = "5";
                                                    }
                                                    else
                                                    {
                                                        documento = "4";
                                                    }
                                                    ws.ActualizarEstatusRechazo(ClaveCompleta, documento);
                                                    ec.EnvioCorreoExpedienteCLG(dblibLev.SOLICITANTE, dblibLev.CORREOELECTRONICO, ClaveCompleta, dblibLev.TIPOPERSONA, dblibLev.IDENTIDAD, dblibLev.IDPORTALTRAMITE);
                                                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('El Certificado de Libertad de Gravamen Vencio antes de poder darle ficha de Levantamiento, Debera solicitar un Certificado de Libertad nuevo. Revise su Correo Electronico.');", true);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Response.Redirect("PagoLevantamiento.aspx");
                                        }
                                    }
                                    if (dblibLev.NOTA == "SE INGRESO RECIBO DE PAGO")
                                    {
                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        string encryptpago = Encrypt.EncryptData("PAGO"); //Encript ori
                                        cookieLevantamientoSolInfo.Values.Add("banderapago", encryptpago);
                                        cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        Response.Redirect("Documentoingresado.aspx");
                                    }
                                    if (dblibLev.ESTATUS_TRAMITE == "RECHAZADO")
                                    {

                                        //string encryptori = Encrypt.EncryptData(ClaveCompleta); //Encript ori
                                        //cookieLevantamientoSolInfo.Values.Add("original", encryptori);
                                        //cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        //Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        string result = ValidarExpedienteDigitalCompleto(dblibLev.IDENTIDAD, dblibLev.TIPOPERSONA, dblibLev.IDPORTALTRAMITE);
                                        if (result == "ok")
                                        {
                                            Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                            Response.Redirect("Requisitos.aspx?clave=" + ClaveCompleta);
                                        }
                                        else
                                        {
                                            string documento = "3";
                                            if (dblibLev.TIPO_SOLICITANTE == "ALBACEA" || dblibLev.TIPO_SOLICITANTE == "APODERADO ALBACEA")
                                            {
                                                documento = "5";
                                            }
                                            else
                                            {
                                                documento = "4";
                                            }
                                            //ws.ActualizarEstatusRechazo(ClaveCompleta, documento);
                                            ec.EnvioCorreoExpedienteCLG(dblibLev.SOLICITANTE, dblibLev.CORREOELECTRONICO, ClaveCompleta, dblibLev.TIPOPERSONA, dblibLev.IDENTIDAD, dblibLev.IDPORTALTRAMITE);
                                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('El Certificado de Libertad de Gravamen Vencio antes de poder darle ficha de Levantamiento, Debera solicitar un Certificado de Libertad nuevo. Revise su Correo Electronico.');", true);
                                        }

                                    }
                                    if(dblibLev.ESTATUS_TRAMITE == "AGENDAR CITA" && dblibLev.NOTA == "SE GENERÓ FICHA")
                                    {
                                        /*Enviar Correo de Ficha*/
                                        ec.EnvioCorreoFicha(dblibLev.SOLICITANTE,dblibLev.CORREOELECTRONICO,ClaveCompleta);
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Tramite en etapa de medición.');", true);
                                    }
                                    if (dblibLev.RECHAZOS == null)
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Su tramite esta en revisión.');", true);
                                    }
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('La clave Catastral ingresada se encuentra en proceso de tramite de un Traslado de Dominio. " + dblibSegTra.NumeroTramite + "');", true);
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('La clave ingresada no existe.');", true);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('La clave ingresada es incorrecta.');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Capcha no valido.');", true);
                    }
                }
                else
                {
                    // Extraer los parámetros de la URL
                    Uri uri = new Uri(urlActual);
                    string queryString = uri.Query;
                    NameValueCollection queryParams = HttpUtility.ParseQueryString(queryString);
                    string tipoParam = queryParams["tipo"];
                    string identidadParam = queryParams["identidad"];
                    string tramiteParam = queryParams["tramite"];

                    Session["tipoGlb"] = Convert.ToInt32(tipoParam);
                    Session["identidadGlb"] = identidadParam;
                    Session["tramiteGlb"] = tramiteParam;

                    // Verificar la existencia de los parámetros requeridos
                    if (string.IsNullOrEmpty(queryParams["tipo"]) || string.IsNullOrEmpty(queryParams["identidad"]) || string.IsNullOrEmpty(queryParams["tramite"]))
                    {
                        // Alguno de los parámetros requeridos falta en la URL
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('La URL le falta algun parametro');", true);
                        return;
                    }
                    else
                    {
                        if (ClaveCompleta.Length == 17)
                        {
                            /*Validar si la clave Ingresada Existe*/
                            LevantamientoEnLinea.DataModel.SIS_PC_CLAVE_CATASTRAL dblib = new SIS_PC_CLAVE_CATASTRAL();
                            dblib = ws.Predio_Clave_Catastral(ClaveCompleta);
                            /*Si Existe*/
                            if (dblib != null)
                            {
                                Session["ClaveCatastralEstandar"] = dblib.CVE_CAT_EST;
                                /*Valida si hay un levantamiento en proceso*/
                                LevantamientoEnLinea.DataModel.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO dblibLev = new SIS_TRACAT_SOLICITUD_LEVANTAMIENTO();
                                dblibLev = ws.ValidarSolicitud(ClaveCompleta);
                                /*Primer Ingreso*/
                                if (dblibLev == null)
                                {
                                    string result = ValidarExpedienteDigital();
                                    RespuestaCLG myObject = JsonConvert.DeserializeObject<RespuestaCLG>(result);
                                    string solicitante = myObject.Solicitante;
                                    string correoElectronico = myObject.CorreoElectronico;
                                    string respuesta = myObject.Respuesta;

                                    if (respuesta == "ok")
                                    {
                                        /*Obtener la Ubicación del Predio*/
                                        LevantamientoEnLinea.DataModel.SIS_PC_UBICACION dblibUbi = new SIS_PC_UBICACION();
                                        dblibUbi = ws.UbicacionPredio(ClaveCompleta);
                                        string calle = dblibUbi.NOMBRE_COMPLETO_VIALIDAD;
                                        string numeroexterior = dblibUbi.NUMERO_EXTERIOR;
                                        string numerointerior = dblibUbi.NUMERO_INTERIOR;
                                        string asentamiento = dblibUbi.NOMBRE_COMPLETO_ASENTAMIENTO;
                                        string codigopostal = dblibUbi.CP;
                                        string localidad = dblibUbi.NOM_LOCALIDAD;
                                        string municipio = dblibUbi.NOM_MUNICIPIO;

                                        if (calle == null)
                                        {
                                            calle = "";
                                        }
                                        if (numeroexterior == null)
                                        {
                                            numeroexterior = "";
                                        }
                                        if (numerointerior == null)
                                        {
                                            numerointerior = "";
                                        }
                                        if (asentamiento == null)
                                        {
                                            asentamiento = "";
                                        }
                                        if (codigopostal == null)
                                        {
                                            codigopostal = "";
                                        }
                                        if (localidad == null)
                                        {
                                            localidad = "";
                                        }
                                        if (municipio == null)
                                        {
                                            municipio = "";
                                        }
                                        /*Obtener la superficie del predio*/
                                        LevantamientoEnLinea.DataModel.SIS_PC_SUPERFICIES2 dbSuperficie = new SIS_PC_SUPERFICIES2();
                                        dbSuperficie = ws.BuscarSuperficiePredio(ClaveCompleta);
                                        string VAR_SuperficieFormat = dbSuperficie.SUP_TERR_PRIV.ToString();
                                        string VAR_Superficie = VAR_SuperficieFormat.Replace(',', '.');
                                        /*Obtener la coordenada del predio*/
                                        LevantamientoEnLinea.DataModel.SIS_PC_CENTROIDES dbCoordenada = new SIS_PC_CENTROIDES();
                                        string VAR_ClaveCatastralEstandar = dblib.CVE_CAT_EST;
                                        if (VAR_ClaveCatastralEstandar != null && VAR_ClaveCatastralEstandar != "")
                                        {
                                            dbCoordenada = ws.BuscarCoordenadaPredio(VAR_ClaveCatastralEstandar);
                                            if (dbCoordenada != null)
                                            {
                                                string VAR_CoordenadaXFormat = dbCoordenada.CENT_PRED_X.ToString();
                                                string VAR_CoordenadaYFormat = dbCoordenada.CENT_PRED_Y.ToString();
                                                VAR_CoordenadaX = VAR_CoordenadaXFormat.Replace(',', '.');
                                                VAR_CoordenadaY = VAR_CoordenadaYFormat.Replace(',', '.');
                                            }
                                            else
                                            {
                                                VAR_CoordenadaX = "";
                                                VAR_CoordenadaY = "";
                                            }
                                        }

                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        string encryptcalle = Encrypt.EncryptData(calle); //Encript Calle
                                        cookieLevantamientoSolInfo.Values.Add("calle", encryptcalle);
                                        string encryptnumeroext = Encrypt.EncryptData(numeroexterior); //Encript Numero exterior
                                        cookieLevantamientoSolInfo.Values.Add("numeroexterior", encryptnumeroext);
                                        string encryptnumeroint = Encrypt.EncryptData(numerointerior); //Encript Numero Interior
                                        cookieLevantamientoSolInfo.Values.Add("numerointerior", encryptnumeroint);
                                        string encryptasentamiento = Encrypt.EncryptData(asentamiento); //Encript Asentamiento
                                        cookieLevantamientoSolInfo.Values.Add("asentamiento", encryptasentamiento);
                                        string encryptlocalidad = Encrypt.EncryptData(localidad); //Encript Localidad
                                        cookieLevantamientoSolInfo.Values.Add("localidad", encryptlocalidad);
                                        string encryptcodigoPostal = Encrypt.EncryptData(codigopostal); //Encrypt Codigo Postal
                                        cookieLevantamientoSolInfo.Values.Add("codigopostal", encryptcodigoPostal);
                                        string encryptmunicipio = Encrypt.EncryptData(municipio); //Encript Municipio
                                        cookieLevantamientoSolInfo.Values.Add("municipio", encryptmunicipio);
                                        string encryptSuperficie = Encrypt.EncryptData(VAR_Superficie); //Encript Superficie
                                        cookieLevantamientoSolInfo.Values.Add("SuperficieBD", encryptSuperficie);
                                        string encryptCoordenadaX = Encrypt.EncryptData(VAR_CoordenadaX); //Encript CoordenadaX
                                        cookieLevantamientoSolInfo.Values.Add("coordenadaX", encryptCoordenadaX);
                                        string encryptCoordenadaY = Encrypt.EncryptData(VAR_CoordenadaY); //Encript CoordenadaY
                                        cookieLevantamientoSolInfo.Values.Add("coordenadaY", encryptCoordenadaY);
                                        cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        Response.Redirect("FormularioLevantamiento.aspx");
                                    }
                                    if (result == "error")
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Registrarse en el Expediente Digital');", true);
                                    }
                                    if (result == "false")
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('El RFC o CURP proporcionado no es valido.');", true);
                                    }
                                    if (respuesta == "noclg")
                                    {
                                        string resulttotal = ValidarExpedienteDigitalCompleto(identidadParam, tipoParam, tramiteParam);
                                        if (resulttotal == "ok")
                                        {
                                            /*Obtener la Ubicación del Predio*/
                                            LevantamientoEnLinea.DataModel.SIS_PC_UBICACION dblibUbi = new SIS_PC_UBICACION();
                                            dblibUbi = ws.UbicacionPredio(ClaveCompleta);
                                            string calle = dblibUbi.NOMBRE_COMPLETO_VIALIDAD;
                                            string numeroexterior = dblibUbi.NUMERO_EXTERIOR;
                                            string numerointerior = dblibUbi.NUMERO_INTERIOR;
                                            string asentamiento = dblibUbi.NOMBRE_COMPLETO_ASENTAMIENTO;
                                            string codigopostal = dblibUbi.CP;
                                            string localidad = dblibUbi.NOM_LOCALIDAD;
                                            string municipio = dblibUbi.NOM_MUNICIPIO;

                                            if (calle == null)
                                            {
                                                calle = "";
                                            }
                                            if (numeroexterior == null)
                                            {
                                                numeroexterior = "";
                                            }
                                            if (numerointerior == null)
                                            {
                                                numerointerior = "";
                                            }
                                            if (asentamiento == null)
                                            {
                                                asentamiento = "";
                                            }
                                            if (codigopostal == null)
                                            {
                                                codigopostal = "";
                                            }
                                            if (localidad == null)
                                            {
                                                localidad = "";
                                            }
                                            if (municipio == null)
                                            {
                                                municipio = "";
                                            }
                                            /*Obtener la superficie del predio*/
                                            LevantamientoEnLinea.DataModel.SIS_PC_SUPERFICIES2 dbSuperficie = new SIS_PC_SUPERFICIES2();
                                            dbSuperficie = ws.BuscarSuperficiePredio(ClaveCompleta);
                                            string VAR_SuperficieFormat = dbSuperficie.SUP_TERR_PRIV.ToString();
                                            string VAR_Superficie = VAR_SuperficieFormat.Replace(',', '.');
                                            /*Obtener la coordenada del predio*/
                                            LevantamientoEnLinea.DataModel.SIS_PC_CENTROIDES dbCoordenada = new SIS_PC_CENTROIDES();
                                            string VAR_ClaveCatastralEstandar = dblib.CVE_CAT_EST;
                                            if (VAR_ClaveCatastralEstandar != null && VAR_ClaveCatastralEstandar != "")
                                            {
                                                dbCoordenada = ws.BuscarCoordenadaPredio(VAR_ClaveCatastralEstandar);
                                                if (dbCoordenada != null)
                                                {
                                                    string VAR_CoordenadaXFormat = dbCoordenada.CENT_PRED_X.ToString();
                                                    string VAR_CoordenadaYFormat = dbCoordenada.CENT_PRED_Y.ToString();
                                                    VAR_CoordenadaX = VAR_CoordenadaXFormat.Replace(',', '.');
                                                    VAR_CoordenadaY = VAR_CoordenadaYFormat.Replace(',', '.');
                                                }
                                                else
                                                {
                                                    VAR_CoordenadaX = "";
                                                    VAR_CoordenadaY = "";
                                                }
                                            }

                                            Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                            string encryptcalle = Encrypt.EncryptData(calle); //Encript Calle
                                            cookieLevantamientoSolInfo.Values.Add("calle", encryptcalle);
                                            string encryptnumeroext = Encrypt.EncryptData(numeroexterior); //Encript Numero exterior
                                            cookieLevantamientoSolInfo.Values.Add("numeroexterior", encryptnumeroext);
                                            string encryptnumeroint = Encrypt.EncryptData(numerointerior); //Encript Numero Interior
                                            cookieLevantamientoSolInfo.Values.Add("numerointerior", encryptnumeroint);
                                            string encryptasentamiento = Encrypt.EncryptData(asentamiento); //Encript Asentamiento
                                            cookieLevantamientoSolInfo.Values.Add("asentamiento", encryptasentamiento);
                                            string encryptlocalidad = Encrypt.EncryptData(localidad); //Encript Localidad
                                            cookieLevantamientoSolInfo.Values.Add("localidad", encryptlocalidad);
                                            string encryptmunicipio = Encrypt.EncryptData(municipio); //Encript Municipio
                                            cookieLevantamientoSolInfo.Values.Add("municipio", encryptmunicipio);
                                            string encryptSuperficie = Encrypt.EncryptData(VAR_Superficie); //Encript Superficie
                                            cookieLevantamientoSolInfo.Values.Add("SuperficieBD", encryptSuperficie);
                                            string encryptCoordenadaX = Encrypt.EncryptData(VAR_CoordenadaX); //Encript CoordenadaX
                                            cookieLevantamientoSolInfo.Values.Add("coordenadaX", encryptCoordenadaX);
                                            string encryptCoordenadaY = Encrypt.EncryptData(VAR_CoordenadaY); //Encript CoordenadaY
                                            cookieLevantamientoSolInfo.Values.Add("coordenadaY", encryptCoordenadaY);
                                            string encryptCodigoPostal = Encrypt.EncryptData(codigopostal);// Encript Codigo Postal
                                            cookieLevantamientoSolInfo.Values.Add("codigopostal", encryptCodigoPostal);

                                            cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                            Response.Cookies.Add(cookieLevantamientoSolInfo);

                                            Response.Redirect("FormularioLevantamiento.aspx");
                                        }
                                        else
                                        {
                                            ec.EnvioCorreoExpedienteCLG(solicitante, correoElectronico, ClaveCompleta, tipoParam, identidadParam, tramiteParam);
                                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('El Certificado de Libertad de Gravamen ingresado no esta vigente, para el tramite de Levantamiento Topografico debe ser menor a 3 meses, revise su correo electronico.');", true);
                                        }


                                    }
                                    if (result == "Ex")
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Error en el servicio de Expediente Digital contacte con soporte');", true);
                                    }
                                }
                                else
                                {

                                    if (dblibLev.EXCEDENTE != null)
                                    {
                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        Response.Redirect("PagoLevantamiento.aspx?CRI=43060541&Costo=" + dblibLev.EXCEDENTE);
                                    }
                                    /*Ya puede realizar el pago*/
                                    if (dblibLev.NOTA == "SE GENERO FORMATO DE PAGO")
                                    {
                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        //string encryptpago = Encrypt.EncryptData("PAGO"); //Encript PAGO
                                        //cookieLevantamientoSolInfo.Values.Add("pago", encryptpago);
                                        //cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        //Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        //string encryptori = Encrypt.EncryptData(ClaveCompleta); //Encript ori
                                        //cookieLevantamientoSolInfo.Values.Add("original", ClaveCompleta);
                                        //cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        //Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        //Response.Redirect("FormularioPago.aspx");
                                        Response.Redirect("PagoLevantamiento.aspx");

                                    }
                                    if (dblibLev.NOTA == "SE INGRESO RECIBO DE PAGO")
                                    {
                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        string encryptpago = Encrypt.EncryptData("PAGO"); //Encript ori
                                        cookieLevantamientoSolInfo.Values.Add("banderapago", encryptpago);
                                        cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        Response.Redirect("Documentoingresado.aspx");
                                    }
                                    if (dblibLev.RECHAZOS > 0)
                                    {
                                        Session["ClaveCatastralOriginal"] = ClaveCompleta;
                                        //string encryptori = Encrypt.EncryptData(ClaveCompleta); //Encript ori
                                        //cookieLevantamientoSolInfo.Values.Add("original", encryptori);
                                        //cookieLevantamientoSolInfo.Expires = DateTime.Now.AddDays(1);
                                        //Response.Cookies.Add(cookieLevantamientoSolInfo);
                                        Response.Redirect("Retroalimentacion.aspx");
                                    }
                                    if (dblibLev.ESTATUS_TRAMITE == "AGENDAR CITA" && dblibLev.NOTA == "SE GENERO FICHA")
                                    {
                                        /*Enviar Correo de Ficha*/
                                        ec.EnvioCorreoFicha(dblibLev.SOLICITANTE, dblibLev.CORREOELECTRONICO, ClaveCompleta);
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Tramite en etapa de medición.');", true);
                                    }
                                    if (dblibLev.RECHAZOS == null && dblibLev.ESTATUS_TRAMITE =="REVISION CATASTRO")
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Su tramite esta en revisión');", true);
                                    }
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('La clave ingresada no existe.');", true);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('La clave ingresada es incorrecta.');", true);
                        }
                    }
                }

            }
            catch(Exception ex)
            {
                log.Error("Error en el metodo EnviarArchivosLev_Click",ex);
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "erroralert('Error en la Aplicación, comunicarse con soporte.');", true);
            }
        }

        public bool IsReCaptchValid()
        {
            var result = false;
            var captchaResponse = Request.Form["g-recaptcha-response"];
            var secretKey = ConfigurationManager.AppSettings["SecretKey"];
            var apiUrl = "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}";
            var requestUri = string.Format(apiUrl, secretKey, captchaResponse);
            var request = (HttpWebRequest)WebRequest.Create(requestUri);

            using (WebResponse response = request.GetResponse())
            {
                using (StreamReader stream = new StreamReader(response.GetResponseStream()))
                {
                    JObject jResponse = JObject.Parse(stream.ReadToEnd());
                    var isSuccess = jResponse.Value<bool>("success");
                    result = (isSuccess) ? true : false;
                }
            }
            return result;
        }

        public string ValidarExpedienteDigital()
        {
            HttpCookie cookieinfoExpediente = new HttpCookie("VerificacionExpedienteLevantamiento");
            string TokenExp = ConfigurationManager.AppSettings.Get("TokenManager");
            string UrlExpediente = ConfigurationManager.AppSettings.Get("UrlWebServiceExpedienteIdTramite");
            string VAR_CURP = string.Empty;
            string VAR_RFC = string.Empty;
            string VAR_NombreCompleto = string.Empty;
            string VAR_Nombre = string.Empty;
            string VAR_PrimerApellido = string.Empty;
            string VAR_SegundoApellido = string.Empty;
            string VAR_Representante = string.Empty;
            string VAR_ID_RazonSocial = string.Empty;
            string VAR_RazonSocial = string.Empty;
            string VAR_FechaNacimiento = string.Empty;
            string VAR_Nacionalidad = string.Empty;
            string VAR_IdSexo = string.Empty;
            string VAR_Sexo = string.Empty;
            string VAR_Id_LugarNacimiento = string.Empty;
            string VAR_LugarNacimiento = string.Empty;
            string VAR_Id_estado = string.Empty;
            string VAR_Estado = string.Empty;
            string VAR_Id_Municipio = string.Empty;
            string VAR_Municipio = string.Empty;
            string VAR_id_localidad = string.Empty;
            string VAR_Localidad = string.Empty;
            string VAR_Colonia = string.Empty;
            string VAR_CodigoPostal = string.Empty;
            string VAR_Calle = string.Empty;
            string VAR_NoExt = string.Empty;
            string VAR_NoInt = string.Empty;
            string VAR_TelCasa = string.Empty;
            string VAR_TelCelular = string.Empty;
            string VAR_Correo = string.Empty;
            string VAR_identidad = string.Empty;
            string VAR_porcentaje = string.Empty;
            DateTime fechaActual = DateTime.Now;
            string identidadGlb = Session["identidadGlb"] as string;
            int tipoGlb = (int)Session["tipoGlb"];
            string tramiteGlb = Session["tramiteGlb"] as string;
            List<Volante> Inscripciones = new List<Volante>();
            List<Volante> Certificados = new List<Volante>();

            //Configurar los parametros de la petición
            if (identidadGlb.Length == 18 || identidadGlb.Length == 13 || identidadGlb.Length == 12)
            {


                //Crear un cliente HTTP
                var request = (HttpWebRequest)WebRequest.Create(UrlExpediente);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";

                //Configurar los datos de la peticion
                var postData = new StringBuilder();
                postData.Append("tipo_persona=" + tipoGlb);
                postData.Append("&Identidad=" + identidadGlb);
                postData.Append("&IdTramite=" + tramiteGlb);
                postData.Append("&token=" + TokenExp);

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
                    string contentType = response.ContentType;
                    Encoding encoding = Encoding.UTF8;

                    if (!string.IsNullOrEmpty(contentType))
                    {
                        var match = Regex.Match(contentType, @"charset=([^\s;]+)");
                        if (match.Success)
                        {
                            string charset = match.Groups[1].Value;
                            try
                            {
                                encoding = Encoding.GetEncoding(charset);
                            }
                            catch (ArgumentException)
                            {
                                // En caso de que la codificación no sea válida, se mantiene el valor predeterminado (UTF-8)
                            }
                        }
                    }


                    // Leer el contenido de la respuesta como una cadena de texto
                    var responseString = new StreamReader(response.GetResponseStream(),encoding).ReadToEnd();


                    if (responseString.Contains("\"error\""))
                    {
                        return "error";
                    }
                    else
                    {
                        //var serializer = new JavaScriptSerializer();
                        //var ciudadano = serializer.Deserialize<Ciudadano>(responseString);
                        //var VAR_nombre = ciudadano.nombre; //Nombre de la persona registrada
                        //var VAR_CURP = ciudadano.d_CURP; //CURP registrado de la persona
                        //var VAR_RFC = ciudadano.d_RFC; // RFC registrado de la persona
                        //var VAR_Razon_Social = ciudadano.RazonSocial; // Razon social de la persona
                        //var var_Documentos = ciudadano.Documentos;
                        //Ciudadano responseData = JsonConvert.DeserializeObject<Ciudadano>(responseString);

                        // Analizar la cadena JSON para obtener una lista de diccionarios clave-valor
                        List<Dictionary<string, object>> ciudadanos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(responseString);
                        if (ciudadanos.Count > 0)
                        {
                            Dictionary<string, object> primerCiudadano = ciudadanos[0];

                            if (ciudadanos[0].ContainsKey("nombreCompleto"))
                            {
                                VAR_NombreCompleto = ciudadanos[0]["nombreCompleto"].ToString();

                            }
                            if (ciudadanos[0].ContainsKey("nombre"))
                            {
                                VAR_Nombre = ciudadanos[0]["nombre"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("primerApellido"))
                            {
                                VAR_PrimerApellido = ciudadanos[0]["primerApellido"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("segundoApellido"))
                            {
                                VAR_SegundoApellido = ciudadanos[0]["segundoApellido"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("FechaNac"))
                            {
                                VAR_FechaNacimiento = ciudadanos[0]["FechaNac"].ToString();
                                Session["FechaNacimientoExp"] = VAR_FechaNacimiento;
                            }
                            if (ciudadanos[0].ContainsKey("Calle"))
                            {
                                VAR_Calle = ciudadanos[0]["Calle"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("NoExt"))
                            {
                                VAR_NoExt = ciudadanos[0]["NoExt"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("NoInt"))
                            {
                                VAR_NoInt = ciudadanos[0]["NoInt"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("Colonia"))
                            {
                                VAR_Colonia = ciudadanos[0]["Colonia"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("CP"))
                            {
                                VAR_CodigoPostal = ciudadanos[0]["CP"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("Localidad"))
                            {
                                VAR_Localidad = ciudadanos[0]["Localidad"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("Municipio"))
                            {
                                VAR_Municipio = ciudadanos[0]["Municipio"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("TelCasa"))
                            {
                                VAR_TelCasa = ciudadanos[0]["TelCasa"].ToString();
                            }

                            if (ciudadanos[0].ContainsKey("TelCelular"))
                            {
                                VAR_TelCelular = ciudadanos[0]["TelCelular"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("Correo"))
                            {
                                VAR_Correo = ciudadanos[0]["Correo"].ToString();
                                Session["CorreoElectronicoExp"] = VAR_Correo;
                            }
                            if (ciudadanos[0].ContainsKey("d_CURP")) 
                            {
                                VAR_CURP = ciudadanos[0]["d_CURP"].ToString();
                            }
                            if (ciudadanos[0].ContainsKey("d_RFC"))
                            {
                                VAR_RFC = ciudadanos[0]["d_RFC"].ToString();
                            }

                            

                            if (primerCiudadano.ContainsKey("Documentos"))
                            {
                                JArray documentosArray = (JArray)primerCiudadano["Documentos"];

                                foreach (JObject documento in documentosArray)
                                {
                                    /*INE*/
                                    if (documento.ContainsKey("IdDocumento") && Convert.ToInt32(documento["IdDocumento"]) ==1 )
                                    {
                                        if (documento.ContainsKey("URLDocumento"))
                                        {
                                            string urlINE = documento["URLDocumento"].ToString();
                                            Session["urlINESolicitante"] = urlINE;
                                        }
                                        else
                                        {
                                            Session["urlINESolicitante"] = "";
                                        }
                                    }
                                    /*Certificado de Inscripcion (Escritura)*/
                                    if (documento.ContainsKey("IdDocumento") && Convert.ToInt32(documento["IdDocumento"]) == 45)
                                    {
                                        if (documento.ContainsKey("URLDocumento"))
                                        {
                                            string urlInscripcion = documento["URLDocumento"].ToString();
                                            string Volante = documento["Folio"].ToString();
                                            string Fecha = documento["Expedicion"].ToString();
                                            Volante Inscripcion = new Volante { NumeroVolante = Volante, URL = urlInscripcion, Expedicion = Fecha };
                                            Inscripciones.Add(Inscripcion);
                                        }
                                        else
                                        {
                                            Inscripciones.Add(null);
                                        }
                                    }
                                    /*Certificado de Libertad de Gravamen*/
                                    if (documento.ContainsKey("IdDocumento") && Convert.ToInt32(documento["IdDocumento"]) == 46)
                                    {
                                        if (documento.ContainsKey("URLDocumento"))
                                        {
                                            string urlCertificado = documento["URLDocumento"].ToString();
                                            string Volante = documento["Folio"].ToString();
                                            string Fecha = documento["expedicion"].ToString();
                                            DateTime fechaPasada = DateTime.ParseExact(Fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                            TimeSpan diferencia = fechaActual - fechaPasada;
                                            //int diasPasados = diferencia.Days;
                                            int diasPasados = 1; //prueba
                                            if (diasPasados < 90)
                                            {
                                                Volante Certificado = new Volante { NumeroVolante = Volante, URL = urlCertificado, Expedicion = Fecha };
                                                Certificados.Add(Certificado);
                                            }
                                            
                                        }
                                        else
                                        {
                                            Certificados.Add(null);
                                        }
                                    }
                                    /*Formato de Solicitud*/
                                    if (documento.ContainsKey("IdDocumento") && Convert.ToInt32(documento["IdDocumento"]) == 11)
                                    {
                                        if (documento.ContainsKey("URLDocumento"))
                                        {
                                            string urlFormato = documento["URLDocumento"].ToString();
                                            Session["urlFormatoSolicitudExp"] = urlFormato;
                                        }
                                        else
                                        {
                                            Session["urlFormatoSolicitudExp"] = "";
                                        }
                                    }
                                    /*Poder Notarial*/
                                    if (documento.ContainsKey("IdDocumento") && Convert.ToInt32(documento["IdDocumento"]) == 43)
                                    {
                                        if (documento.ContainsKey("URLDocumento"))
                                        {
                                            string urlPoderNotarial = documento["URLDocumento"].ToString();
                                            Session["urlPoderNotarialExp"] = urlPoderNotarial;
                                        }
                                        else
                                        {
                                            Session["urlPoderNotarialExp"] = "";
                                        }
                                    }

                                }
                                Session["Inscripciones"] = Inscripciones;
                                Session["Certificados"] = Certificados;
                            }
                        }

                        /*El certificado de Libertad de Gravamen esta vencido*/
                        if (Certificados.Count == 0)
                        {
                            string VAR_encryptNombreCompleto = Encrypt.EncryptData(VAR_NombreCompleto); // Encriptar Nombre Completo cuando es un rfc
                            cookieinfoExpediente.Values["nombreCompletoExpediente"] = VAR_encryptNombreCompleto;

                            string VAR_encryptNombre = Encrypt.EncryptData(VAR_Nombre); // Encriptar Nombre 
                            cookieinfoExpediente.Values["nombreExpediente"] = VAR_encryptNombre;

                            string VAR_encryptPrimerApellido = Encrypt.EncryptData(VAR_PrimerApellido); // Encriptar Apellido
                            cookieinfoExpediente.Values["primerapellidoExpediente"] = VAR_encryptPrimerApellido;

                            string VAR_encryptSegundoApellido = Encrypt.EncryptData(VAR_SegundoApellido);
                            cookieinfoExpediente.Values["segundoapellidoExpediente"] = VAR_encryptSegundoApellido;

                            string VAR_encryptCalle = Encrypt.EncryptData(VAR_Calle);
                            cookieinfoExpediente.Values["calleExpediente"] = VAR_encryptCalle;

                            string VAR_encryptNumeroExterior = Encrypt.EncryptData(VAR_NoExt);
                            cookieinfoExpediente.Values["numeroExteriorExpediente"] = VAR_encryptNumeroExterior;

                            string VAR_encryptNumeroInterior = Encrypt.EncryptData(VAR_NoInt);
                            cookieinfoExpediente.Values["numeroInteriorExpediente"] = VAR_encryptNumeroInterior;

                            string VAR_encryptColonia = Encrypt.EncryptData(VAR_Colonia);
                            cookieinfoExpediente.Values["coloniaExpediente"] = VAR_encryptColonia;

                            string VAR_encryptCodigoPostal = Encrypt.EncryptData(VAR_CodigoPostal);
                            cookieinfoExpediente.Values["CodigoPostalExpediente"] = VAR_encryptCodigoPostal;

                            string VAR_encryptLocalidad = Encrypt.EncryptData(VAR_Localidad);
                            cookieinfoExpediente.Values["localidadExpediente"] = VAR_encryptLocalidad;

                            string VAR_encryptMunicipio = Encrypt.EncryptData(VAR_Municipio);
                            cookieinfoExpediente.Values["municipioExpediente"] = VAR_encryptMunicipio;

                            string VAR_encryptTelCasa = Encrypt.EncryptData(VAR_TelCasa);
                            cookieinfoExpediente.Values["telcasaExpediente"] = VAR_encryptTelCasa;

                            string VAR_encryptTelCelular = Encrypt.EncryptData(VAR_TelCelular);
                            cookieinfoExpediente.Values["telcelularExpediente"] = VAR_encryptTelCelular;

                            string VAR_encryptCorreo = Encrypt.EncryptData(VAR_Correo);
                            cookieinfoExpediente.Values["correoExpediente"] = VAR_encryptCorreo;

                            string VAR_encryptCurp = Encrypt.EncryptData(VAR_CURP); //Encriptar Curp 
                            cookieinfoExpediente.Values["CurpExpediente"] = VAR_encryptCurp;

                            string VAR_encryptRfc = Encrypt.EncryptData(VAR_RFC); //Encriptar Rfc
                            cookieinfoExpediente.Values["RfcExpediente"] = VAR_encryptRfc;

                            string VAR_encryptRazonSocial = Encrypt.EncryptData(VAR_RazonSocial);
                            cookieinfoExpediente.Values["RazonSocialExpediente"] = VAR_encryptRazonSocial;
                            cookieinfoExpediente.Expires = DateTime.Now.AddDays(1);
                            HttpContext.Current.Response.Cookies.Add(cookieinfoExpediente);

                            //Crear un JSON para la respuesta
                            var solicitud = new
                            {
                                Solicitante = VAR_NombreCompleto,
                                CorreoElectronico = VAR_Correo,
                                Respuesta = "noclg"
                            };
                            string jsonResult = JsonConvert.SerializeObject(solicitud, Formatting.Indented);
                            return jsonResult;
                        }
                        else
                        {

                            string VAR_encryptNombreCompleto = Encrypt.EncryptData(VAR_NombreCompleto); // Encriptar Nombre Completo cuando es un rfc
                            cookieinfoExpediente.Values["nombreCompletoExpediente"] = VAR_encryptNombreCompleto;

                            string VAR_encryptNombre = Encrypt.EncryptData(VAR_Nombre); // Encriptar Nombre 
                            cookieinfoExpediente.Values["nombreExpediente"] = VAR_encryptNombre;

                            string VAR_encryptPrimerApellido = Encrypt.EncryptData(VAR_PrimerApellido); // Encriptar Apellido
                            cookieinfoExpediente.Values["primerapellidoExpediente"] = VAR_encryptPrimerApellido;

                            string VAR_encryptSegundoApellido = Encrypt.EncryptData(VAR_SegundoApellido);
                            cookieinfoExpediente.Values["segundoapellidoExpediente"] = VAR_encryptSegundoApellido;

                            string VAR_encryptCalle = Encrypt.EncryptData(VAR_Calle);
                            cookieinfoExpediente.Values["calleExpediente"] = VAR_encryptCalle;

                            string VAR_encryptNumeroExterior = Encrypt.EncryptData(VAR_NoExt);
                            cookieinfoExpediente.Values["numeroExteriorExpediente"] = VAR_encryptNumeroExterior;

                            string VAR_encryptNumeroInterior = Encrypt.EncryptData(VAR_NoInt);
                            cookieinfoExpediente.Values["numeroInteriorExpediente"] = VAR_encryptNumeroInterior;

                            string VAR_encryptColonia = Encrypt.EncryptData(VAR_Colonia);
                            cookieinfoExpediente.Values["coloniaExpediente"] = VAR_encryptColonia;

                            string VAR_encryptCodigoPostal = Encrypt.EncryptData(VAR_CodigoPostal);
                            cookieinfoExpediente.Values["CodigoPostalExpediente"] = VAR_encryptCodigoPostal;

                            string VAR_encryptLocalidad = Encrypt.EncryptData(VAR_Localidad);
                            cookieinfoExpediente.Values["localidadExpediente"] = VAR_encryptLocalidad;

                            string VAR_encryptMunicipio = Encrypt.EncryptData(VAR_Municipio);
                            cookieinfoExpediente.Values["municipioExpediente"] = VAR_encryptMunicipio;

                            string VAR_encryptTelCasa = Encrypt.EncryptData(VAR_TelCasa);
                            cookieinfoExpediente.Values["telcasaExpediente"] = VAR_encryptTelCasa;

                            string VAR_encryptTelCelular = Encrypt.EncryptData(VAR_TelCelular);
                            cookieinfoExpediente.Values["telcelularExpediente"] = VAR_encryptTelCelular;

                            string VAR_encryptCorreo = Encrypt.EncryptData(VAR_Correo);
                            cookieinfoExpediente.Values["correoExpediente"] = VAR_encryptCorreo;

                            string VAR_encryptCurp = Encrypt.EncryptData(VAR_CURP); //Encriptar Curp 
                            cookieinfoExpediente.Values["CurpExpediente"] = VAR_encryptCurp;

                            string VAR_encryptRfc = Encrypt.EncryptData(VAR_RFC); //Encriptar Rfc
                            cookieinfoExpediente.Values["RfcExpediente"] = VAR_encryptRfc;

                            string VAR_encryptRazonSocial = Encrypt.EncryptData(VAR_RazonSocial);
                            cookieinfoExpediente.Values["RazonSocialExpediente"] = VAR_encryptRazonSocial;
                            cookieinfoExpediente.Expires = DateTime.Now.AddDays(1);
                            HttpContext.Current.Response.Cookies.Add(cookieinfoExpediente);

                            var solicitud = new
                            {
                                Solicitante = VAR_NombreCompleto,
                                CorreoElectronico = VAR_Correo,
                                Respuesta = "ok"
                            };
                            string jsonResult = JsonConvert.SerializeObject(solicitud, Formatting.Indented);
                            return jsonResult;
                        }
                      
                    }
                }
                catch (Exception Ex)
                {
                    return "Ex";
                    
                }
            }
            else
            {
                
                return "false";
            }
        }

        public string ValidarExpedienteDigitalCompleto(string identidad, string tipo, string tramite)
        {
            
            string TokenExp = ConfigurationManager.AppSettings.Get("TokenManager");
            string UrlExpediente = ConfigurationManager.AppSettings.Get("UrlWebServiceExpediente");
            string VAR_CURP = string.Empty;
            string VAR_RFC = string.Empty;
            string VAR_NombreCompleto = string.Empty;
            string VAR_Nombre = string.Empty;
            string VAR_PrimerApellido = string.Empty;
            string VAR_SegundoApellido = string.Empty;
            string VAR_Representante = string.Empty;
            string VAR_ID_RazonSocial = string.Empty;
            string VAR_RazonSocial = string.Empty;
            string VAR_FechaNacimiento = string.Empty;
            string VAR_Nacionalidad = string.Empty;
            string VAR_IdSexo = string.Empty;
            string VAR_Sexo = string.Empty;
            string VAR_Id_LugarNacimiento = string.Empty;
            string VAR_LugarNacimiento = string.Empty;
            string VAR_Id_estado = string.Empty;
            string VAR_Estado = string.Empty;
            string VAR_Id_Municipio = string.Empty;
            string VAR_Municipio = string.Empty;
            string VAR_id_localidad = string.Empty;
            string VAR_Localidad = string.Empty;
            string VAR_Colonia = string.Empty;
            string VAR_CodigoPostal = string.Empty;
            string VAR_Calle = string.Empty;
            string VAR_NoExt = string.Empty;
            string VAR_NoInt = string.Empty;
            string VAR_TelCasa = string.Empty;
            string VAR_TelCelular = string.Empty;
            string VAR_Correo = string.Empty;
            string VAR_identidad = string.Empty;
            string VAR_porcentaje = string.Empty;
            DateTime fechaActual = DateTime.Now;
            List<Volante> Inscripciones = new List<Volante>();
            List<Volante> Certificados = new List<Volante>();

            //Configurar los parametros de la petición
            if (identidad.Length == 18 || identidad.Length == 13)
            {

                //Crear un cliente HTTP
                var request = (HttpWebRequest)WebRequest.Create(UrlExpediente);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";

                //Configurar los datos de la peticion
                var postData = new StringBuilder();
                postData.Append("tipo_persona=" + tipo);
                postData.Append("&Identidad=" + identidad);
                postData.Append("&IdTramite=" + tramite);
                postData.Append("&token=" + TokenExp);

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
                    string contentType = response.ContentType;
                    Encoding encoding = Encoding.UTF8;

                    if (!string.IsNullOrEmpty(contentType))
                    {
                        var match = Regex.Match(contentType, @"charset=([^\s;]+)");
                        if (match.Success)
                        {
                            string charset = match.Groups[1].Value;
                            try
                            {
                                encoding = Encoding.GetEncoding(charset);
                            }
                            catch (ArgumentException)
                            {
                                // En caso de que la codificación no sea válida, se mantiene el valor predeterminado (UTF-8)
                            }
                        }
                    }

                    // Leer el contenido de la respuesta como una cadena de texto
                    var responseString = new StreamReader(response.GetResponseStream(),encoding).ReadToEnd();


                    if (responseString.Contains("\"error\""))
                    {
                        return "error";
                    }
                    else
                    {
                        
                        // Analizar la cadena JSON para obtener una lista de diccionarios clave-valor
                        List<Dictionary<string, object>> ciudadanos = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(responseString);
                        if (ciudadanos.Count > 0)
                        {
                            Dictionary<string, object> primerCiudadano = ciudadanos[0];
                            if (primerCiudadano.ContainsKey("Documentos"))
                            {
                                JArray documentosArray = (JArray)primerCiudadano["Documentos"];

                                foreach (JObject documento in documentosArray)
                                {
                                    /*Certificado de Libertad de Gravamen*/
                                    if (documento.ContainsKey("IdDocumento") && Convert.ToInt32(documento["IdDocumento"]) == 46)
                                    {
                                        if (documento.ContainsKey("URLDocumento"))
                                        {
                                            string urlCertificado = documento["URLDocumento"].ToString();
                                            string Volante = documento["Folio"].ToString();
                                            string Fecha = documento["expedicion"].ToString();
                                            DateTime fechaPasada = DateTime.ParseExact(Fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                            TimeSpan diferencia = fechaActual - fechaPasada;
                                            int diasPasados = diferencia.Days;

                                            if (diasPasados < 90)
                                            {
                                                Volante Certificado = new Volante { NumeroVolante = Volante, URL = urlCertificado, Expedicion = Fecha };
                                                Certificados.Add(Certificado);
                                            }

                                        }
                                        else
                                        {
                                            Certificados.Add(null);
                                        }
                                    }
                                }
                            }
                        }

                        /*El certificado de Libertad de Gravamen esta vencido*/
                        if (Certificados.Count == 0)
                        {
                            //Crear un JSON para la respuesta
                            var solicitud = new
                            {
                                Solicitante = VAR_NombreCompleto,
                                CorreoElectronico = VAR_Correo,
                                Respuesta = "noclg"
                            };
                            string jsonResult = JsonConvert.SerializeObject(solicitud, Formatting.Indented);
                            return jsonResult;
                        }
                        else
                        {
                            return "ok";
                        }

                    }
                }
                catch (Exception Ex)
                {
                    return "Ex";

                }
            }
            else
            {

                return "false";
            }
        }

    }
}