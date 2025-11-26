using LevantamientoEnLinea.Clases;
using LevantamientoEnLinea.DataModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace LevantamientoEnLinea
{
    public partial class FormularioPago : System.Web.UI.Page
    {
        Clase ws = new Clase();
        EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        public static string rfc { get; set; }
        public static string curp { get; set; }
        public static string nombresolicitante { get; set; }
        public static string callesolicitante { get; set; }
        public static string numeroexteriorsolicitante { get; set; }
        public static string numerointeriorsolicitante { get; set; }
        public static string colonia { get; set; }
        public static string codigopostal { get; set; }
        public static string telefono { get; set; }
        public static string observacion { get; set; }
        public static string referencia { get; set; }
        public static string total { get; set; }
        public static string concepto { get; set; }
        



        public static string RespuestaJson { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!Page.IsPostBack)
            {

                string urlActual = HttpContext.Current.Request.Url.ToString();
                // Validar la estructura de la URL y los parámetros
                if (urlActual.Contains("?"))
                {
                    NameValueCollection parametros = HttpUtility.ParseQueryString(new Uri(urlActual).Query);

                    // Acceder a los valores de los parámetros
                    string parametro1 = parametros["Clave"];
                    Txt_CuentaCatFormularioPago.Text = parametro1;

                     SIS_TRACAT_SOLICITUD_LEVANTAMIENTO objectpago = ws.ValidarSolicitud(parametro1);
                    Txt_NombreFormularioPago.Text = objectpago.SOLICITANTE;
                    Txt_CURPFormularioPago.Text = objectpago.IDENTIDAD;
                    Txt_RFCFormularioPago.Text = "";
                    Txt_CalleSolicitanteFormuarioPago.Text = objectpago.CALLE;
                    Txt_NumeroExtFormularioPago.Text = objectpago.NUMERO_EXT;
                    Txt_NumeroIntFormularioPago.Text = objectpago.NUMERO_INT;
                    Txt_ColoniaFormularioPago.Text = objectpago.ASENTAMIENTO;
                    Txt_CodigoPostalFormularioPago.Text = objectpago.CODIGOPOSTAL_SOLICITANTE;
                    Txt_TelefonoFormularioPago.Text = "";
                    Txt_PropietarioFormularioPago.Text = objectpago.PROPIETARIO;

                    PAGOSLEVANTAMIENTOS ObjectPagoLevantamiento = new PAGOSLEVANTAMIENTOS();
                    ObjectPagoLevantamiento = ws.ObtenerFolioPagoLevantamiento(parametro1);

                    Txt_ReferenciaCatastro.Text = ObjectPagoLevantamiento.FOLIO_PAGO;
                    Txt_ClavePagoFormularioPago.Text = ObjectPagoLevantamiento.CLAVE_PAGO;

                }
                else
                {
                    string ClaveCatastral = Session["ClaveCatastralOriginal"] as string;
                    if(ClaveCatastral == "" || ClaveCatastral == null)
                    {
                        Txt_CuentaCatFormularioPago.Text = ClaveCatastral;

                        SIS_TRACAT_SOLICITUD_LEVANTAMIENTO objectpago = ws.ValidarSolicitud(ClaveCatastral);
                        Txt_NombreFormularioPago.Text = objectpago.SOLICITANTE;
                        Txt_CURPFormularioPago.Text = objectpago.IDENTIDAD;
                        Txt_RFCFormularioPago.Text = "";
                        Txt_CalleSolicitanteFormuarioPago.Text = objectpago.CALLE;
                        Txt_NumeroExtFormularioPago.Text = objectpago.NUMERO_EXT;
                        Txt_NumeroIntFormularioPago.Text = objectpago.NUMERO_INT;
                        Txt_ColoniaFormularioPago.Text = objectpago.ASENTAMIENTO;
                        Txt_CodigoPostalFormularioPago.Text = objectpago.CODIGOPOSTAL_SOLICITANTE;
                        Txt_TelefonoFormularioPago.Text = "";
                        Txt_PropietarioFormularioPago.Text = objectpago.PROPIETARIO;

                        PAGOSLEVANTAMIENTOS ObjectPagoLevantamiento = new PAGOSLEVANTAMIENTOS();
                        ObjectPagoLevantamiento = ws.ObtenerFolioPagoLevantamiento(ClaveCatastral);

                        Txt_ReferenciaCatastro.Text = ObjectPagoLevantamiento.FOLIO_PAGO;
                        Txt_ClavePagoFormularioPago.Text = ObjectPagoLevantamiento.CLAVE_PAGO;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('No se encontro Clave Catastral.');", true);
                    }
                    
                }
                    ///*Hacer  busqueda de pago en Linea activo*/
                    ////string decryptest = Request.Cookies["SolLevantamiento"]["original"];
                    ////string cve_ori = Decrypt.DecryptData(decryptest);
                    //string cve_ori = LevantamientoEnLinea.index.ClaveCatastralOriginal;
                    //string pago = string.Empty;

                    //Txt_CuentaCatFormularioPago.Text = cve_ori;

                    //SIS_TRACAT_SOLICITUD_LEVANTAMIENTO objectpago = ws.ValidarSolicitud(cve_ori);
                    //Txt_NombreFormularioPago.Text = objectpago.SOLICITANTE;
                    //Txt_CURPFormularioPago.Text = objectpago.IDENTIDAD;
                    //Txt_RFCFormularioPago.Text = "";
                    //Txt_CalleSolicitanteFormuarioPago.Text = objectpago.CALLE;
                    //Txt_NumeroExtFormularioPago.Text = objectpago.NUMERO_EXT;
                    //Txt_NumeroIntFormularioPago.Text = objectpago.NUMERO_INT;
                    //Txt_ColoniaFormularioPago.Text = objectpago.ASENTAMIENTO;
                    ////Txt_CodigoPostalFormularioPago.Text = ;
                    //Txt_TelefonoFormularioPago.Text = "";
                    //Txt_PropietarioFormularioPago.Text = objectpago.PROPIETARIO;

                    //SIS_PC_UBICACION objectubi = ws.UbicacionPredio(cve_ori);

                    //Txt_UbicacionFormularioPago.Text = objectubi.NOMBRE_COMPLETO_VIALIDAD + " " + objectubi.NUMERO_EXTERIOR + " " + objectubi.NUMERO_INTERIOR + " " + objectubi.NOMBRE_COMPLETO_ASENTAMIENTO + ", " + objectubi.NOM_LOCALIDAD + ", " + objectubi.NOM_MUNICIPIO;
                    //Txt_ClavePagoFormularioPago.Text = objectpago.CLAVEDEPAGO;
                    //pago = objectpago.COSTO.ToString();

                    //Txt_ReferenciaCatastro.Text = "";
                    //Txt_TotalPagoLevantamiento.Text = pago.Replace(',', '.');

                    //Txt_CantidadFormularioPago.Text = "1";
                    //Txt_ImporteFormularioPago.Text = "";



                }
        }

        protected void PagarLevantamiento_Click(object sender, EventArgs e)
        {
            string ClaveCatastral = Txt_CuentaCatFormularioPago.Text;
            string NombreSolicitante = Txt_NombreFormularioPago.Text;
            string Referencia = Txt_ReferenciaCatastro.Text;
            string Propietario = Txt_PropietarioFormularioPago.Text;
            string ClavePago = Txt_ClavePagoFormularioPago.Text;
            Response.Redirect("Pago.aspx?Clave="+ ClaveCatastral +"&Referencia="+ Referencia+"&Nombre="+ NombreSolicitante+"&Propietario="+ Propietario + "&CIE="+ ClavePago);
        }
        
        protected void Regresar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Retroalimentacion.aspx");
        }

        //protected void BtnactualizarPago_Click(object sender, EventArgs e)
        //{
        //    string ClaveCatastral = Txt_CuentaCatFormularioPago.Text;
        //    PAGOSENLINEA ObjectPago = ws.BuscarPagoActivo(ClaveCatastral);
        //    ws.actualizarestatusPago(ClaveCatastral, ObjectPago.OBJECTID);
        //    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "sussessalert('Da clic nuevamente en Realizar Pago.');", true);

        //}

        protected void SubirCobro_Click(object sender, EventArgs e)
        {
            string cuentacatastro = Txt_CuentaCatFormularioPago.Text;
            //if (FileUploadCobro.HasFiles)
            //{
            //    string strFolder = @"\\192.168.1.85\\compartida\\Archivos\\LevantamientoEnLinea";
            //    string path = strFolder + "\\" + cuentacatastro;

            //    if (!System.IO.Directory.Exists(path))
            //    {
            //        System.IO.Directory.CreateDirectory(path);
            //        foreach (HttpPostedFile htfiles in FileUploadCobro.PostedFiles)
            //        {
            //            string strFileName = Path.GetFileName(htfiles.FileName);
            //            htfiles.SaveAs(path + "\\" + strFileName);

            //        }
                    
                    
            //    }
            //    else
            //    {
            //        foreach (HttpPostedFile htfiles in FileUploadCobro.PostedFiles)
            //        {
            //            string strFileName = Path.GetFileName(htfiles.FileName);
            //            htfiles.SaveAs(path + "\\" + strFileName);

            //        }

            //    }

            //    ws.actualizarNotaRecibo(cuentacatastro);

            //    HttpCookie cookieLevantamientoSolPago = new HttpCookie("SolLevantamientoPago");
            //    string encryptBanPago = Decrypt.EncryptData("PAGO"); //Encript Calle               
            //    cookieLevantamientoSolPago.Values.Add("banderapago", encryptBanPago);
            //    cookieLevantamientoSolPago.Expires = DateTime.Now.AddDays(1);
            //    Response.Cookies.Add(cookieLevantamientoSolPago);
            //    Response.Redirect("DocumentoIngresado.aspx");

            }
            
        
    }
}