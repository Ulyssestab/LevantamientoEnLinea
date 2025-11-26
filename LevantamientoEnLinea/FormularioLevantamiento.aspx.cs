using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LevantamientoEnLinea.DataModel;
using LevantamientoEnLinea.Clases;
using System.IO;
using iTextSharp.text.pdf;
using System.Drawing;
using iTextSharp.text;
using System.Globalization;
using System.Configuration;

namespace LevantamientoEnLinea
{
    public partial class FormularioLevantamiento : System.Web.UI.Page
    {

        Clase ws = new Clase();
        
        private EncriptadorSHA1 Encrypt = new EncriptadorSHA1();

        private EncriptadorSHA1 Decrypt = new EncriptadorSHA1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string VAR_Identidad = Session["identidadGlb"] as string;
                /*Si realizo consulta en El Expediente vendra la CURP o el RFC*/
                if (VAR_Identidad == "" || VAR_Identidad == null)
                {
                    string VAR_CVEORI = Session["ClaveCatastralOriginal"] as string;

                    /*Activar los campos readOnly*/
                    Txt_NombreSolicitante.ReadOnly = false;
                    Txt_ApellidoPaternoSolicitante.ReadOnly = false;
                    Txt_ApellidoMaternoSolicitante.ReadOnly = false;
                    Txt_CalleSolicitante.ReadOnly = false;
                    Txt_NumeroExtSolicitante.ReadOnly = false;
                    Txt_NumeroIntSolicitante.ReadOnly = false;
                    Txt_AsentamientoSolicitante.ReadOnly = false;
                    Txt_LocalidadSolicitante.ReadOnly = false;
                    Txt_MunicipioSolicitante.ReadOnly = false;

                    /*Divir la clave en partes para ponerla en los Txtbox*/
                    string VAR_ClaveMunicipio = VAR_CVEORI.Substring(0, 2);
                    string VAR_ClaveLocalidad = VAR_CVEORI.Substring(2, 3);
                    string VAR_ClaveSector = VAR_CVEORI.Substring(5, 2);
                    string VAR_ClaveManzana = VAR_CVEORI.Substring(7, 4);
                    string VAR_ClavePedio = VAR_CVEORI.Substring(11, 3);
                    string VAR_ClaveCondominio = VAR_CVEORI.Substring(14, 3);

                    Txt_FormMUN.Text = VAR_ClaveMunicipio;
                    Txt_FormLOC.Text = VAR_ClaveLocalidad;
                    Txt_FormSECT.Text = VAR_ClaveSector;
                    Txt_FormMANZ.Text = VAR_ClaveManzana;
                    Txt_FormLOTE.Text = VAR_ClavePedio;
                    Txt_FormCOND.Text = VAR_ClaveCondominio;

                    //Desecriptar datos del predio 
                    string VAR_DesencriptarCalle = Request.Cookies["DatosPredioLevantamiento"]["calle"];
                    string VAR_CallePredio = Decrypt.DecryptData(VAR_DesencriptarCalle);

                    string VAR_DesencriptarNumeroExterior = Request.Cookies["DatosPredioLevantamiento"]["numeroexterior"];
                    string VAR_NumeroExteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroExterior);

                    string VAR_DesencriptarNumeroInterior = Request.Cookies["DatosPredioLevantamiento"]["numerointerior"];
                    string VAR_NumeroInteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroInterior);

                    string VAR_DesencriptarAsentamiento = Request.Cookies["DatosPredioLevantamiento"]["asentamiento"];
                    string VAR_AsentamientoPredio = Decrypt.DecryptData(VAR_DesencriptarAsentamiento);

                    string VAR_DesencriptarCodigoPostal = Request.Cookies["DatosPredioLevantamiento"]["codigopostal"];
                    string VAR_CodigoPostalPredio = Decrypt.DecryptData(VAR_DesencriptarCodigoPostal);

                    string VAR_DesencriptarLocalidad = Request.Cookies["DatosPredioLevantamiento"]["localidad"];
                    string VAR_LocalidadPredio = Decrypt.DecryptData(VAR_DesencriptarLocalidad);

                    string VAR_DesencriptarMunicipio = Request.Cookies["DatosPredioLevantamiento"]["municipio"];
                    string VAR_MunicipioPredio = Decrypt.DecryptData(VAR_DesencriptarMunicipio);

                    string VAR_DesencriptarSuperficie = Request.Cookies["DatosPredioLevantamiento"]["SuperficieBD"];
                    string VAR_SuperficieBD = Decrypt.DecryptData(VAR_DesencriptarSuperficie);

                    string VAR_DesencriptarCoordenadaX = Request.Cookies["DatosPredioLevantamiento"]["coordenadaX"];
                    string VAR_CoordenadaUTMX = Decrypt.DecryptData(VAR_DesencriptarCoordenadaX);

                    string VAR_DesencriptarCoordenadaY = Request.Cookies["DatosPredioLevantamiento"]["coordenadaY"];
                    string VAR_CoordenadaUTMY = Decrypt.DecryptData(VAR_DesencriptarCoordenadaY);


                    Txt_CallePredio.Text = VAR_CallePredio;
                    Txt_NumeroExteriorPredio.Text = VAR_NumeroExteriorPredio;
                    Txt_NumeroInteriorPredio.Text = VAR_NumeroInteriorPredio;
                    Txt_AsentamientoPredio.Text = VAR_AsentamientoPredio;
                    Txt_LocalidadPredio.Text = VAR_LocalidadPredio;
                    Txt_MunicipioPredio.Text = VAR_MunicipioPredio;
                    Txt_SuperficiePredio.Text = VAR_SuperficieBD;
                    Txt_CoordenadasX.Text = VAR_CoordenadaUTMX;
                    Txt_CoordenadasY.Text = VAR_CoordenadaUTMY;
                    Txt_CodigoPostalPredio.Text = VAR_CodigoPostalPredio;
                }
                else
                {
                    //Desencriptar clave original
                    string VAR_CVEORI = Session["ClaveCatastralOriginal"] as string;

                    string VAR_ClaveMunicipio = VAR_CVEORI.Substring(0, 2);
                    string VAR_ClaveLocalidad = VAR_CVEORI.Substring(2, 3);
                    string VAR_ClaveSector = VAR_CVEORI.Substring(5, 2);
                    string VAR_ClaveManzana = VAR_CVEORI.Substring(7, 4);
                    string VAR_ClavePedio = VAR_CVEORI.Substring(11, 3);
                    string VAR_ClaveCondominio = VAR_CVEORI.Substring(14, 3);

                    Txt_FormMUN.Text = VAR_ClaveMunicipio;
                    Txt_FormLOC.Text = VAR_ClaveLocalidad;
                    Txt_FormSECT.Text = VAR_ClaveSector;
                    Txt_FormMANZ.Text = VAR_ClaveManzana;
                    Txt_FormLOTE.Text = VAR_ClavePedio;
                    Txt_FormCOND.Text = VAR_ClaveCondominio;
                    //Desencriptar datos del Solicitante
                    string VAR_DesencriptarNombreCompleto = Request.Cookies["VerificacionExpedienteLevantamiento"]["nombreCompletoExpediente"];
                    string VAR_NombreCompleto = Decrypt.DecryptData(VAR_DesencriptarNombreCompleto);

                    string VAR_DesencriptarNombre = Request.Cookies["VerificacionExpedienteLevantamiento"]["nombreExpediente"];
                    string VAR_Nombre = Decrypt.DecryptData(VAR_DesencriptarNombre);

                    string VAR_DesencriptarPrimerApellido = Request.Cookies["VerificacionExpedienteLevantamiento"]["primerapellidoExpediente"];
                    string VAR_PrimerApellido = Decrypt.DecryptData(VAR_DesencriptarPrimerApellido);

                    string VAR_DesencriptarSegundoApellido = Request.Cookies["VerificacionExpedienteLevantamiento"]["segundoapellidoExpediente"];
                    string VAR_SegundoApellido = Decrypt.DecryptData(VAR_DesencriptarSegundoApellido);

                    string VAR_DesencriptarCalleExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["calleExpediente"];
                    string VAR_CalleExpediente = Decrypt.DecryptData(VAR_DesencriptarCalleExpediente);

                    string VAR_DesencriptarNumeroExteriorExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["numeroExteriorExpediente"];
                    string VAR_NumeroExteriorExpediente = Decrypt.DecryptData(VAR_DesencriptarNumeroExteriorExpediente);

                    string VAR_DesencriptarNumeroInteriorExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["numeroInteriorExpediente"];
                    string VAR_NumeroInteriorExpediente = Decrypt.DecryptData(VAR_DesencriptarNumeroInteriorExpediente);

                    string VAR_DesencriptarColoniaExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["coloniaExpediente"];
                    string VAR_ColoniaExpediente = Decrypt.DecryptData(VAR_DesencriptarColoniaExpediente);

                    string VAR_DesencriptarCodigoPostalExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["CodigoPostalExpediente"];
                    string VAR_CodigoPostalExpediente = Decrypt.DecryptData(VAR_DesencriptarCodigoPostalExpediente);

                    string VAR_DesencriptarLocalidadExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["localidadExpediente"];
                    string VAR_LocalidadExpediente = Decrypt.DecryptData(VAR_DesencriptarLocalidadExpediente);

                    string VAR_DesencriptarMunicipioExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["municipioExpediente"];
                    string VAR_MunicipioExpediente = Decrypt.DecryptData(VAR_DesencriptarMunicipioExpediente);

                    string VAR_DesencriptarTelCasaExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["telcasaExpediente"];
                    string VAR_TelCasaExpediente = Decrypt.DecryptData(VAR_DesencriptarTelCasaExpediente);

                    string VAR_DesencriptarTelCelularExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["telcelularExpediente"];
                    string VAR_CelularExpediente = Decrypt.DecryptData(VAR_DesencriptarTelCelularExpediente);

                    string VAR_DesencriptarCorreoExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["correoExpediente"];
                    string VAR_CorreoExpediente = Decrypt.DecryptData(VAR_DesencriptarCorreoExpediente);


                    //Desecriptar datos del predio 
                    string VAR_DesencriptarCalle = Request.Cookies["DatosPredioLevantamiento"]["calle"];
                    string VAR_CallePredio = Decrypt.DecryptData(VAR_DesencriptarCalle);

                    string VAR_DesencriptarNumeroExterior = Request.Cookies["DatosPredioLevantamiento"]["numeroexterior"];
                    string VAR_NumeroExteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroExterior);

                    string VAR_DesencriptarNumeroInterior = Request.Cookies["DatosPredioLevantamiento"]["numerointerior"];
                    string VAR_NumeroInteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroInterior);

                    string VAR_DesencriptarAsentamiento = Request.Cookies["DatosPredioLevantamiento"]["asentamiento"];
                    string VAR_AsentamientoPredio = Decrypt.DecryptData(VAR_DesencriptarAsentamiento);

                    string VAR_DesencriptarCodigoPostal = Request.Cookies["DatosPredioLevantamiento"]["codigopostal"];
                    string VAR_CodigoPostalPredio = Decrypt.DecryptData(VAR_DesencriptarCodigoPostal);

                    string VAR_DesencriptarLocalidad = Request.Cookies["DatosPredioLevantamiento"]["localidad"];
                    string VAR_LocalidadPredio = Decrypt.DecryptData(VAR_DesencriptarLocalidad);

                    string VAR_DesencriptarMunicipio = Request.Cookies["DatosPredioLevantamiento"]["municipio"];
                    string VAR_MunicipioPredio = Decrypt.DecryptData(VAR_DesencriptarMunicipio);

                    string VAR_DesencriptarSuperficie = Request.Cookies["DatosPredioLevantamiento"]["SuperficieBD"];
                    string VAR_SuperficieBD = Decrypt.DecryptData(VAR_DesencriptarSuperficie);

                    string VAR_DesencriptarCoordenadaX = Request.Cookies["DatosPredioLevantamiento"]["coordenadaX"];
                    string VAR_CoordenadaUTMX = Decrypt.DecryptData(VAR_DesencriptarCoordenadaX);

                    string VAR_DesencriptarCoordenadaY = Request.Cookies["DatosPredioLevantamiento"]["coordenadaY"];
                    string VAR_CoordenadaUTMY = Decrypt.DecryptData(VAR_DesencriptarCoordenadaY);

                    string RFC_CURP = Session["identidadGlb"] as string;
                    if (RFC_CURP.Length == 13 || RFC_CURP.Length == 12)
                    {
                        Txt_NombreSolicitante.Text = VAR_NombreCompleto;
                        Txt_CalleSolicitante.Text = VAR_CalleExpediente;
                        Txt_NumeroExtSolicitante.Text = VAR_NumeroExteriorExpediente;
                        Txt_NumeroIntSolicitante.Text = VAR_NumeroInteriorExpediente;
                        Txt_AsentamientoSolicitante.Text = VAR_ColoniaExpediente;
                        Txt_LocalidadSolicitante.Text = VAR_LocalidadExpediente;
                        Txt_MunicipioSolicitante.Text = VAR_MunicipioExpediente;
                        Txt_CodigoPostalSolicitante.Text = VAR_CodigoPostalExpediente;
                        Txt_TelefonoPropietario.Text = VAR_CelularExpediente;
                        Txt_RFC.Text = RFC_CURP;
                    }
                    if (RFC_CURP.Length == 18)
                    {
                        Txt_NombreSolicitante.Text = VAR_Nombre;
                        Txt_ApellidoPaternoSolicitante.Text = VAR_PrimerApellido;
                        Txt_ApellidoMaternoSolicitante.Text = VAR_SegundoApellido;
                        Txt_CalleSolicitante.Text = VAR_CalleExpediente;
                        Txt_NumeroExtSolicitante.Text = VAR_NumeroExteriorExpediente;
                        Txt_NumeroIntSolicitante.Text = VAR_NumeroInteriorExpediente;
                        Txt_AsentamientoSolicitante.Text = VAR_ColoniaExpediente;
                        Txt_LocalidadSolicitante.Text = VAR_LocalidadExpediente;
                        Txt_MunicipioSolicitante.Text = VAR_MunicipioExpediente;
                        Txt_CodigoPostalSolicitante.Text = VAR_CodigoPostalExpediente;
                        Txt_CURP.Text = RFC_CURP;

                    }
                    Txt_CallePredio.Text = VAR_CallePredio;
                    Txt_NumeroExteriorPredio.Text = VAR_NumeroExteriorPredio;
                    Txt_NumeroInteriorPredio.Text = VAR_NumeroInteriorPredio;
                    Txt_AsentamientoPredio.Text = VAR_AsentamientoPredio;
                    Txt_CodigoPostalPredio.Text = VAR_CodigoPostalPredio;
                    Txt_LocalidadPredio.Text = VAR_LocalidadPredio;
                    Txt_MunicipioPredio.Text = VAR_MunicipioPredio;
                    Txt_SuperficiePredio.Text = VAR_SuperficieBD;
                    Txt_CoordenadasX.Text = VAR_CoordenadaUTMX;
                    Txt_CoordenadasY.Text = VAR_CoordenadaUTMY;
                }
            }
        }

        protected void BotonFormulario_Click(object sender, EventArgs e)
        {
            /*Variables*/
            //Datos del solicitante
            string VAR_NombreSolicitante = Txt_NombreSolicitante.Text; //Nombre del Solicitante
            string VAR_ApellidoPaternoSolicitante = Txt_ApellidoPaternoSolicitante.Text; //Apellido Paterno del Solicitante
            string VAR_ApellidoMaternoSolicitante = Txt_ApellidoMaternoSolicitante.Text; //Apellido Materno del Solicitante
            string VAR_NombreCompletoSolicitante = VAR_NombreSolicitante + " " + VAR_ApellidoPaternoSolicitante + " " + VAR_ApellidoMaternoSolicitante;
            string VAR_CURP = Txt_CURP.Text; //CURP del Solicitante
            string VAR_RFC = Txt_RFC.Text; //RFC del solicitante
            string VAR_CalleSolicitante = Txt_CalleSolicitante.Text; //Calle del Solicitante
            string VAR_NumeroExteriorSolicitante = Txt_NumeroExtSolicitante.Text; //Numero Exterior del solicitante
            string VAR_NumeroInteriorSolicitante = Txt_NumeroIntSolicitante.Text; //Numero Interior del solcitante
            string VAR_FraccionamientoSolcitante = Txt_AsentamientoSolicitante.Text; //Nombre del Fraccionamiento del Solicitante
            string VAR_CodigoPostalSolicitante = Txt_CodigoPostalSolicitante.Text; //Codigo Postal Solicitante
            string VAR_LocalidadSolicitante = Txt_LocalidadSolicitante.Text; //nombre de la Localidad del solicitante
            string VAR_MunicipioSolicitante = Txt_MunicipioSolicitante.Text; //Nombre del muncipio del solicitante
            string VAR_TelefonoPropietario = Txt_TelefonoPropietario.Text; //Numero telefonico del propietario
            string VAR_TelefonoApoderado = Txt_TelefonoApoderado.Text; //Numero telefonico del solicitante
            string VAR_SolicitanteDato = Ddl_TipoSolicitante.SelectedValue;
            string VAR_Motivo = Ddl_Motivo.SelectedValue;
            string VAR_OtroSolicitante = Txt_OtroSolicitante.Text;
            string VAR_OtroMotivo = Txt_OtroMotivo.Text;

            //Datos del predio a medir/levantar
            string VAR_CallePredio = Txt_CallePredio.Text; //calle del predio 
            string VAR_NumeroExteriorPredio = Txt_NumeroExteriorPredio.Text; //Numero Exterior del Predio
            string VAR_NumeroInteriorPredio = Txt_NumeroInteriorPredio.Text; //Numero Interior del predio
            string VAR_FraccionamientoPredio = Txt_AsentamientoPredio.Text; //Nombre del asentamiento del predio
            string VAR_CodigoPostalPredio = Txt_CodigoPostalPredio.Text; //Codigo Postal del Predio a Medir
            string VAR_LocalidadPredio = Txt_LocalidadPredio.Text; //Nombre de la localidad del predio
            string VAR_MuncipioPredio = Txt_MunicipioPredio.Text; //Nombre del municipio predio
            string VAR_FolioRealPredio = Txt_FolioRealPredio.Text; // Folio real del predio
            string VAR_ClaveCatastralMunicipio = Txt_FormMUN.Text; // Clave Municipio
            string VAR_ClaveCatastralLocalidad = Txt_FormLOC.Text; // Clave Localidad
            string VAR_ClaveCatastralSector = Txt_FormSECT.Text; // Clave Sector
            string VAR_ClaveCatastralManzana = Txt_FormMANZ.Text; // Clave Manzana
            string VAR_ClaveCatastralLote = Txt_FormLOTE.Text; // Clave Lote
            string VAR_ClaveCatastralCondominio = Txt_FormCOND.Text; // Clave Condominio
            string VAR_CoordenadaXPredio = Txt_CoordenadasX.Text; // Coordenada X
            string VAR_CoordenadaYPredio = Txt_CoordenadasY.Text; // Coordenada Y
            string VAR_SuperficiePredio = Txt_SuperficiePredio.Text; // Superficie del predio 
            string VAR_FichaAnterior = Txt_FichaAnterior.Text; // Dato de n levantamiento anterior
            string VAR_SuperficieEscritura = Txt_SuperficieEscritura.Text;
            Session["FolioReal"] = Txt_FolioRealPredio.Text;

            /*Validacion */
            if (VAR_Motivo == "SELECCIONAR..." || VAR_SolicitanteDato == "SELECCIONAR...")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Seleccione Motivo o Solicitante');", true);
            }
            else
            {
                HttpCookie cookieinfoFormularioSolicitud = new HttpCookie("FormularioSolicitudLevantamiento");

                //string dia = hoy.Day();
                DateTime fechaAlta = System.DateTime.Now;
                int year = fechaAlta.Year;
                int Mes = fechaAlta.Month;
                int dia = fechaAlta.Day;
                string MesHoy = string.Empty;
                string diahoy = dia.ToString();
                string AnioHoy = year.ToString();

                string VAR_EncriptarNombreCompletoSolcitante = Encrypt.EncryptData(VAR_NombreCompletoSolicitante); //Encriptar Nombre Completo Solicitante
                cookieinfoFormularioSolicitud.Values["nombreCompletoFormulario"] = VAR_EncriptarNombreCompletoSolcitante;

                string VAR_EncriptarNombreSolicitante = Encrypt.EncryptData(VAR_NombreSolicitante); //Encriptar Nombre Solicitante
                cookieinfoFormularioSolicitud.Values["nombreFormulario"] = VAR_EncriptarNombreSolicitante;

                string VAR_EncriptarPrimerApellidoSolicitante = Encrypt.EncryptData(VAR_ApellidoPaternoSolicitante); //Encriptar Apellido Paterno Solicitante
                cookieinfoFormularioSolicitud.Values["primerapellidoFormulario"] = VAR_EncriptarPrimerApellidoSolicitante;

                string VAR_EncriptarSegundoApellidoSolicitante = Encrypt.EncryptData(VAR_ApellidoMaternoSolicitante); //Encriptar Apellido Materno Solicitante
                cookieinfoFormularioSolicitud.Values["segundoapellidoFormulario"] = VAR_EncriptarSegundoApellidoSolicitante;

                string VAR_EncriptarCURP = Encrypt.EncryptData(VAR_CURP); //Encriptar CURP
                cookieinfoFormularioSolicitud.Values["CURPFormulario"] = VAR_EncriptarCURP;

                string VAR_EncriptarRFC = Encrypt.EncryptData(VAR_RFC); //Encriptar RFC
                cookieinfoFormularioSolicitud.Values["RFCFormulario"] = VAR_EncriptarRFC;

                string VAR_EncriptarCalleSolicitante = Encrypt.EncryptData(VAR_CalleSolicitante); //Encriptar calle Solicitante
                cookieinfoFormularioSolicitud.Values["calleFormulario"] = VAR_EncriptarCalleSolicitante;

                string VAR_EncriptarNumeroExteriorSolicitante = Encrypt.EncryptData(VAR_NumeroExteriorSolicitante); //Encriptar Numero Exterior Solicitante
                cookieinfoFormularioSolicitud.Values["numeroExteriorFormulario"] = VAR_EncriptarNumeroExteriorSolicitante;

                string VAR_EncriptarNumeroInteriorSolicitante = Encrypt.EncryptData(VAR_NumeroInteriorSolicitante); //Encriptar Numero Interior Solcitante
                cookieinfoFormularioSolicitud.Values["numeroInteriorFormulario"] = VAR_EncriptarNumeroInteriorSolicitante;

                string VAR_EncriptarColoniaSolicitante = Encrypt.EncryptData(VAR_FraccionamientoSolcitante); //Encriptar Colonia Soliciante
                cookieinfoFormularioSolicitud.Values["coloniaFormulario"] = VAR_EncriptarColoniaSolicitante;

                string VAR_EncriptarCodigoPostalSolicitante = Encrypt.EncryptData(VAR_CodigoPostalSolicitante);
                cookieinfoFormularioSolicitud.Values["CodigoPostalFormulario"] = VAR_EncriptarCodigoPostalSolicitante;

                string VAR_EncriptarLocalidadSolicitante = Encrypt.EncryptData(VAR_LocalidadSolicitante); //Encriptar Localidad Solicitante
                cookieinfoFormularioSolicitud.Values["localidadFormulario"] = VAR_EncriptarLocalidadSolicitante;

                string VAR_EncriptarMunicipioSolicitante = Encrypt.EncryptData(VAR_MunicipioSolicitante); //Encriptar Municipio Solicitante
                cookieinfoFormularioSolicitud.Values["municipioFormulario"] = VAR_EncriptarMunicipioSolicitante;

                string VAR_EncriptarTelefonoPropietario = Encrypt.EncryptData(VAR_TelefonoPropietario); //Encriptar Telefono Propietario
                cookieinfoFormularioSolicitud.Values["TelefonoPropietario"] = VAR_EncriptarTelefonoPropietario;

                string VAR_EncriptarTelefonoSolicitante = Encrypt.EncryptData(VAR_TelefonoApoderado); //Encriptar Telefono solicitante
                cookieinfoFormularioSolicitud.Values["TelefonoApoderado"] = VAR_EncriptarTelefonoSolicitante;

                string VAR_EncriptarSolicitante = Encrypt.EncryptData(VAR_SolicitanteDato); //Encriptar Solicitante
                cookieinfoFormularioSolicitud.Values["Solicitante"] = VAR_EncriptarSolicitante;

                string VAR_EncriptarMotivo = Encrypt.EncryptData(VAR_Motivo); //Encriptar Motivo
                cookieinfoFormularioSolicitud.Values["Motivo"] = VAR_EncriptarMotivo;

                string VAR_EncriptarCallePredio = Encrypt.EncryptData(VAR_CallePredio); //Encriptar Calle Predio
                cookieinfoFormularioSolicitud.Values["CallePredio"] = VAR_EncriptarCallePredio;

                string VAR_EncriptarNumeroExteriorPredio = Encrypt.EncryptData(VAR_NumeroExteriorPredio); //Encriptar Numero Exterior predio
                cookieinfoFormularioSolicitud.Values["NumeroExteriorPredio"] = VAR_EncriptarNumeroExteriorPredio;

                string VAR_EncriptarNumeroInteriorPredio = Encrypt.EncryptData(VAR_NumeroInteriorPredio); //Encriptar Numero Interior predio
                cookieinfoFormularioSolicitud.Values["NumeroInteriorPredio"] = VAR_EncriptarNumeroInteriorPredio;

                string VAR_EncriptarFraccionamientoPredio = Encrypt.EncryptData(VAR_FraccionamientoPredio); //Encriptar Fraciconamiento Predio
                cookieinfoFormularioSolicitud.Values["FraccionamientoPredio"] = VAR_EncriptarFraccionamientoPredio;

                string VAR_EncriptarCodigoPostalPredio = Encrypt.EncryptData(VAR_CodigoPostalPredio);
                cookieinfoFormularioSolicitud.Values["CodigoPostal"] = VAR_EncriptarCodigoPostalPredio; //Encriptar Codigo Postal Predio

                string VAR_EncriptarLocalidadPredio = Encrypt.EncryptData(VAR_LocalidadPredio); //Encriptar Localidad Predio
                cookieinfoFormularioSolicitud.Values["LocalidadPredio"] = VAR_EncriptarLocalidadPredio;

                string VAR_EncriptarMunicipioPredio = Encrypt.EncryptData(VAR_MuncipioPredio); //Encriptar Municipio Predio
                cookieinfoFormularioSolicitud.Values["MunicipioPredio"] = VAR_EncriptarMunicipioPredio;

                string VAR_EncriptarFolioRealPredio = Encrypt.EncryptData(VAR_FolioRealPredio); //Encriptar Folio Real Predio
                cookieinfoFormularioSolicitud.Values["FolioRealPredio"] = VAR_EncriptarFolioRealPredio;

                string VAR_EncriptarCoordenadaXPredio = Encrypt.EncryptData(VAR_CoordenadaXPredio); //Encriptar Coordenada X Predio
                cookieinfoFormularioSolicitud.Values["CoordenadaX"] = VAR_EncriptarCoordenadaXPredio;

                string VAR_EncriptarCoordenadaYPredio = Encrypt.EncryptData(VAR_CoordenadaYPredio); //Encriptar Coordenada Y Predio
                cookieinfoFormularioSolicitud.Values["CoordenadaY"] = VAR_EncriptarCoordenadaYPredio;

                string VAR_EncriptarSuperficiePredio = Encrypt.EncryptData(VAR_SuperficiePredio); //Encriptar Superficie Predio
                cookieinfoFormularioSolicitud.Values["SuperficiePredio"] = VAR_EncriptarSuperficiePredio;

                string VAR_EncriptarSuperficieEscritura = Encrypt.EncryptData(VAR_SuperficiePredio); //Encriptar Superficie Escritura
                cookieinfoFormularioSolicitud.Values["SuperficieEscritura"] = VAR_EncriptarSuperficieEscritura;

                string VAR_EncriptarFichaAnterior = Encrypt.EncryptData(VAR_FichaAnterior); //Encriptar FichaAnterior Predio
                cookieinfoFormularioSolicitud.Values["FichaAnterior"] = VAR_EncriptarFichaAnterior;



                cookieinfoFormularioSolicitud.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Add(cookieinfoFormularioSolicitud);

                //Response.Redirect("~/Reportes/FormularioLevantamientoSinFirma.aspx");
                string VAR_ClaveCatastralCompleta = VAR_ClaveCatastralMunicipio + VAR_ClaveCatastralLocalidad + VAR_ClaveCatastralSector + VAR_ClaveCatastralManzana + VAR_ClaveCatastralLote + VAR_ClaveCatastralCondominio;
                string NombreCompleto = VAR_NombreSolicitante + " " + VAR_ApellidoPaternoSolicitante + " " + VAR_ApellidoMaternoSolicitante;
                Session["NombreCompletoSolicitante"] = NombreCompleto;
                string NumeroSol = "EXT. " + VAR_NumeroExteriorSolicitante + " INT. " + VAR_NumeroInteriorSolicitante;
                string NumeroPre = "EXT. " + VAR_NumeroExteriorPredio + " INT. " + VAR_NumeroInteriorPredio;
                string formato = Session["urlFormatoSolicitudExp"] as string;
                if (formato == "" || formato == null)
                {
                    RellenarPDF(VAR_ClaveCatastralCompleta, NombreCompleto, VAR_CalleSolicitante, NumeroSol, VAR_FraccionamientoSolcitante, VAR_LocalidadSolicitante, VAR_MunicipioSolicitante, VAR_CallePredio, NumeroPre, VAR_FraccionamientoPredio, VAR_LocalidadPredio, VAR_MuncipioPredio, VAR_TelefonoPropietario, VAR_TelefonoApoderado, VAR_FolioRealPredio, VAR_CoordenadaXPredio, VAR_CoordenadaYPredio, VAR_SuperficiePredio, VAR_FichaAnterior, VAR_SolicitanteDato, VAR_OtroSolicitante, VAR_Motivo, VAR_OtroMotivo);
                    //CrearPdf(VAR_ClaveCatastralCompleta, NombreCompleto, VAR_CalleSolicitante, NumeroSol, VAR_FraccionamientoSolcitante, VAR_LocalidadSolicitante, VAR_MunicipioSolicitante, VAR_CallePredio, NumeroPre, VAR_FraccionamientoPredio, VAR_LocalidadPredio, VAR_MuncipioPredio, VAR_TelefonoPropietario, VAR_TelefonoApoderado, VAR_FolioRealPredio, VAR_CoordenadaXPredio, VAR_CoordenadaYPredio, VAR_SuperficiePredio, VAR_FichaAnterior);
                    RedirigirWeb();
                    //Response.Redirect("Requisitos.aspx");
                }
                else
                {
                    RedirigirWeb();
                    //Response.Redirect("Requisitos.aspx");

                }
            }
            

            //string opcFirma = Llevafirma.Value;
            //if (opcFirma == "Sin_Firma")
            //{
            //    
            //}
            //else
            //{
            //    Response.Redirect("~/Reportes/FormularioSolicitudLevantamiento.aspx");
            //}

            //CrearPdf(VAR_ClaveCatastralCompleta);
            //Response.Redirect("Archivos.aspx");



        }

        //public void RellenarPDF(string VAR_ClaveOriginal, string VAR_NombreSolcitante, string VAR_CalleSolicitante, string VAR_NumeroSolicitante, string VAR_ColoniaSolicitante, string VAR_LocalidadSolicitante, string VAR_MunicipioSolicitante, string VAR_CallePredio, string VAR_NumeroPredio, string VAR_ColoniaPredio, string VAR_LocalidadPredio, string VAR_MunicipioPredio, string VAR_Telefono1, string VAR_Telefono2, string VAR_FolioReal, string VAR_CoordenadaUTMX, string VAR_CoordenadaUTMY, string VAR_SuperficiePredio, string VAR_FichaAnterior, string VAR_Solicitante,string VAR_OtroSolicitante,string VAR_Motivo, string VAR_OtroMotivo)
        //{
        //    string urlAlmacenarArchivos = ConfigurationManager.AppSettings["IPServidor"];
        //    string FormatoAlmacenado = ConfigurationManager.AppSettings["UrlFormatosAlmacenados"];
        //    string Veda = ConfigurationManager.AppSettings["Veda"];

        //    string pdfFilePath = @"\\"+urlAlmacenarArchivos+"\\irc\\Formatos\\"+ FormatoAlmacenado; // Reemplaza con la ruta de tu archivo PDF existente.

        //    string outputFolderPath = @"\\"+ urlAlmacenarArchivos + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveOriginal; // Ruta para el archivo PDF resultante con la firma.

        //    string outputFileName = "SolicitudLevantamiento.pdf";
        //    string outputFilePath = Path.Combine(outputFolderPath, outputFileName);

        //    DateTime FechaActal = DateTime.Now;
        //    int dia = FechaActal.Day;
        //    int Mes = FechaActal.Month;
        //    CultureInfo cultura = new CultureInfo("es-MX");
        //    string nombreDelMes = cultura.DateTimeFormat.GetMonthName(FechaActal.Month);
        //    int Year = FechaActal.Year;
        //    string anio = Year.ToString();
        //    string anio_2 = anio.Substring(2, 2);

        //    float xPositionDia =0;
        //    float xPositionMes = 0;
        //    float xPositionYear = 0;
        //    float xPositionNombre = 0;
        //    float xPositionCalle = 0;
        //    float xPositionNumero = 0;
        //    float xPositionLocalidad = 0;
        //    float xPositionTelefono1 = 0;
        //    float xPositionTelefono2 = 0;
        //    float xPositionFolioReal = 0;
        //    float xPositionFichaAnterior = 0;
        //    float xPositionMUN = 0;
        //    float xPositionLOC = 0;
        //    float xPositionSEC = 0;
        //    float xPositionMANZ = 0;
        //    float xPositionLOTE = 0;
        //    float xPositionCOND = 0;
        //    float xPositionutm = 0;
        //    float xPositionSuperficie = 0;
        //    float xPositionSolicitante = 0;
        //    float xPositionMotivo = 0;
        //    float xPositionOtroSolicitante = 0;
        //    float xPositionOtroMotivo = 0;

        //    float yPositionFecha = 0;
        //    float yPositionNombre = 0;
        //    float yPositionCalle = 0;
        //    float yPositionNumero = 0;
        //    float yPositionColonia = 0;
        //    float yPositionMunicipio = 0;
        //    float yPositionTelefono = 0;
        //    float yPositionFichaAnterior = 0;
        //    float yPositionFolioReal = 0;
        //    float yPositionCve = 0;
        //    float yPositionutmx = 0;
        //    float yPositionutmy = 0;
        //    float yPositionSup = 0;

        //    string VAR_MUN = VAR_ClaveOriginal.Substring(0, 2);
        //    string VAR_LOC = VAR_ClaveOriginal.Substring(2, 3);
        //    string VAR_SEC = VAR_ClaveOriginal.Substring(5, 2);
        //    string VAR_MANZ = VAR_ClaveOriginal.Substring(7, 4);
        //    string VAR_LOTE = VAR_ClaveOriginal.Substring(10, 3);
        //    string VAR_COND = VAR_ClaveOriginal.Substring(13, 3);

        //    if (!Directory.Exists(outputFolderPath))
        //    {
        //        Directory.CreateDirectory(outputFolderPath);
        //        PdfReader reader = new PdfReader(pdfFilePath);
        //        iTextSharp.text.Rectangle pageSize = reader.GetPageSizeWithRotation(1);
        //        //bool isLandscape = pageSize.Width > pageSize.Height;

        //        // Crear un nuevo documento PDF con iTextSharp.
        //        using (FileStream fs = new FileStream(outputFilePath, FileMode.Create))
        //        {
        //            using (Document doc = new Document(pageSize))
        //            {
        //                PdfWriter writer = PdfWriter.GetInstance(doc, fs);
        //                doc.Open();

        //                // Agregar el contenido del PDF existente.
        //                PdfImportedPage page = writer.GetImportedPage(reader, 1);
        //                PdfContentByte cb = writer.DirectContent;
        //                cb.AddTemplate(page, 0, 0);
        //                //for (int pageNumber = 1; pageNumber <= reader.NumberOfPages; pageNumber++)
        //                //{
        //                //    doc.NewPage();
        //                //    PdfImportedPage page = writer.GetImportedPage(reader, pageNumber);
        //                //    cb.AddTemplate(page, 0, 0);
        //                //}

        //                // Agregar la firma digital como texto.
        //                iTextSharp.text.Font font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
        //                Phrase diap = new Phrase(dia.ToString(), font);
        //                Phrase mesp = new Phrase(nombreDelMes, font);
        //                Phrase yearp = new Phrase(anio_2, font);
        //                Phrase Nombre = new Phrase(VAR_NombreSolcitante, font); // Nombre Solicitante
        //                Phrase Calle = new Phrase(VAR_CallePredio , font);
        //                Phrase Numero = new Phrase(VAR_NumeroPredio , font);
        //                Phrase Colonia = new Phrase(VAR_ColoniaPredio, font);
        //                Phrase Localidad = new Phrase(VAR_LocalidadPredio, font);
        //                Phrase Municipio = new Phrase(VAR_MunicipioPredio, font);
        //                Phrase Telefono1 = new Phrase(VAR_Telefono1, font);
        //                Phrase Telefono2 = new Phrase(VAR_Telefono2, font);
        //                Phrase FolioReal = new Phrase(VAR_FolioReal, font);
        //                Phrase FichaAnterior = new Phrase(VAR_FichaAnterior, font);
        //                Phrase MUN = new Phrase(VAR_MUN, font);
        //                Phrase LOC = new Phrase(VAR_LOC, font);
        //                Phrase SECT = new Phrase(VAR_SEC, font);
        //                Phrase MANZ = new Phrase(VAR_MANZ, font);
        //                Phrase LOTE = new Phrase(VAR_LOTE, font);
        //                Phrase COND = new Phrase(VAR_COND, font);
        //                Phrase CoordenadasUTMX = new Phrase(VAR_CoordenadaUTMX, font);
        //                Phrase CoordenadasUTMY = new Phrase(VAR_CoordenadaUTMY, font);
        //                Phrase SuperficiePredio = new Phrase(VAR_SuperficiePredio, font);
        //                Phrase Particular = new Phrase("", font);
        //                Phrase Motivo = new Phrase("", font);

        //                float cmToPoints = 28.35f;

        //                if(Veda == "true")
        //                {
        //                    // Posición desde el margen izquierdo (30 cm)
        //                    xPositionDia = 14 * cmToPoints;
        //                    xPositionMes = 15.5f * cmToPoints;
        //                    xPositionYear = 20 * cmToPoints;
        //                    xPositionNombre = 3 * cmToPoints;
        //                    xPositionCalle = 15 * cmToPoints;
        //                    xPositionNumero = 4 * cmToPoints;
        //                    xPositionLocalidad = 13 * cmToPoints;
        //                    xPositionTelefono1 = 8 * cmToPoints;
        //                    xPositionTelefono2 = 16 * cmToPoints;
        //                    xPositionFolioReal = 5 * cmToPoints;
        //                    xPositionFichaAnterior = 15.5f * cmToPoints;
        //                    xPositionMUN = 2.5f * cmToPoints;
        //                    xPositionLOC = 3.8f * cmToPoints;
        //                    xPositionSEC = 5.2f * cmToPoints;
        //                    xPositionMANZ = 6.3f * cmToPoints;
        //                    xPositionLOTE = 7.8f * cmToPoints;
        //                    xPositionCOND = 9.2f * cmToPoints;
        //                    xPositionutm = 15f * cmToPoints;
        //                    xPositionSuperficie = 5.6f * cmToPoints;
        //                    xPositionSolicitante = 4.3f * cmToPoints;
        //                    xPositionMotivo = 11 * cmToPoints;
        //                    xPositionOtroSolicitante = 5 * cmToPoints;
        //                    xPositionOtroMotivo = 11.5f * cmToPoints;

        //                    // Posición desde el margen inferior (4 cm desde abajo)
        //                    yPositionFecha = 24.3f * cmToPoints;
        //                    yPositionNombre = 21.8f * cmToPoints;
        //                    yPositionCalle = 21.5f * cmToPoints;
        //                    yPositionNumero = 21f * cmToPoints;
        //                    yPositionColonia = 20.4f * cmToPoints;
        //                    yPositionMunicipio = 20.2f * cmToPoints;
        //                    yPositionTelefono = 19.7f * cmToPoints;
        //                    yPositionFolioReal = 18.5f * cmToPoints;
        //                    yPositionCve = 17.2f * cmToPoints;
        //                    yPositionutmx = 17.3f * cmToPoints;
        //                    yPositionutmy = 16.5f * cmToPoints;
        //                    yPositionSup = 15.8f * cmToPoints;
        //                }
        //                else
        //                {
        //                    // Posición desde el margen izquierdo (30 cm)
        //                    xPositionDia = 13 * cmToPoints;
        //                    xPositionMes = 14.5f * cmToPoints;
        //                    xPositionYear = 19 * cmToPoints;
        //                    xPositionNombre = 3 * cmToPoints;
        //                    xPositionCalle = 15 * cmToPoints;
        //                    xPositionNumero = 3.5f * cmToPoints;
        //                    xPositionLocalidad = 13 * cmToPoints;
        //                    xPositionTelefono1 = 8 * cmToPoints;
        //                    xPositionTelefono2 = 16 * cmToPoints;
        //                    xPositionFolioReal = 5 * cmToPoints;
        //                    xPositionFichaAnterior = 15.5f * cmToPoints;
        //                    xPositionMUN = 2.5f * cmToPoints;
        //                    xPositionLOC = 3.8f * cmToPoints;
        //                    xPositionSEC = 5.2f * cmToPoints;
        //                    xPositionMANZ = 6.3f * cmToPoints;
        //                    xPositionLOTE = 7.8f * cmToPoints;
        //                    xPositionCOND = 9.2f * cmToPoints;
        //                    xPositionutm = 15f * cmToPoints;
        //                    xPositionSuperficie = 5.6f * cmToPoints;
        //                    xPositionSolicitante = 4.3f * cmToPoints;
        //                    xPositionMotivo = 11 * cmToPoints;
        //                    xPositionOtroSolicitante = 5 * cmToPoints;
        //                    xPositionOtroMotivo = 11.5f * cmToPoints;

        //                    // Posición desde el margen inferior (4 cm desde abajo)
        //                    yPositionFecha = 24.5f * cmToPoints;
        //                    yPositionNombre = 22.3f * cmToPoints;
        //                    yPositionCalle = 21.8f * cmToPoints;
        //                    yPositionNumero = 21.4f * cmToPoints;
        //                    yPositionColonia = 21 * cmToPoints;
        //                    yPositionMunicipio = 20.6f * cmToPoints;
        //                    yPositionTelefono = 20 * cmToPoints;
        //                    yPositionFichaAnterior = 19.5f * cmToPoints;
        //                    yPositionFolioReal = 19 * cmToPoints;
        //                    yPositionCve = 17.5f * cmToPoints;
        //                    yPositionutmx = 17.8f * cmToPoints;
        //                    yPositionutmy = 17f * cmToPoints;
        //                    yPositionSup = 16.3f * cmToPoints;
        //                }


        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, diap, xPositionDia, yPositionFecha, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, mesp, xPositionMes, yPositionFecha, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, yearp, xPositionYear, yPositionFecha, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Nombre, xPositionNombre, yPositionNombre, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Calle, xPositionCalle, yPositionCalle, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Numero, xPositionNumero, yPositionNumero, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Colonia, xPositionNumero, yPositionColonia, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Localidad, xPositionLocalidad, yPositionColonia, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Municipio, xPositionNombre, yPositionMunicipio, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Telefono1, xPositionTelefono1, yPositionTelefono, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Telefono2, xPositionTelefono2, yPositionTelefono, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, FolioReal, xPositionFolioReal, yPositionFolioReal, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, FichaAnterior, xPositionFichaAnterior, yPositionFichaAnterior, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, MUN, xPositionMUN, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, LOC, xPositionLOC, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, SECT, xPositionSEC, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, MANZ, xPositionMANZ, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, LOTE, xPositionLOTE, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, COND, xPositionCOND, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, CoordenadasUTMX, xPositionutm, yPositionutmx, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, CoordenadasUTMY, xPositionutm, yPositionutmy, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, SuperficiePredio, xPositionSuperficie, yPositionSup, 0);

        //                if (VAR_Solicitante != "OTRO")
        //                {
        //                    Particular = new Phrase("X", font);
        //                    float yPositionSolicitante = 0f;
        //                    if (VAR_Solicitante == "PARTICULAR")
        //                    {
        //                        yPositionSolicitante = 15.3f * cmToPoints;

        //                    }
        //                    else
        //                    {
        //                        if (VAR_Solicitante == "DESARROLLADOR")
        //                        {
        //                            yPositionSolicitante = 14.9f * cmToPoints;
        //                        }
        //                        else
        //                        {
        //                            if (VAR_Solicitante == "NOTARIA")
        //                            {
        //                                yPositionSolicitante = 14.5f * cmToPoints;
        //                            }
        //                            else
        //                            {
        //                                if (VAR_Solicitante == "JUZGADO")
        //                                {
        //                                    yPositionSolicitante = 14.1f * cmToPoints;
        //                                }

        //                            }
        //                        }
        //                    }
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Particular, xPositionSolicitante, yPositionSolicitante, 0);
        //                }
        //                else
        //                {
        //                    Particular = new Phrase(VAR_OtroSolicitante, font);
        //                    float yPositionSolicitante = 13.6f;
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Particular, xPositionOtroSolicitante, yPositionSolicitante, 0);
        //                }
        //                if (VAR_Motivo != "OTRO")
        //                {
        //                    Motivo = new Phrase("X", font);

        //                    float yPositionSolicitante = 0f;
        //                    if (VAR_Motivo == "SUBDIVISIÓN O FUSIÓN")
        //                    {
        //                        yPositionSolicitante = 15.3f * cmToPoints;

        //                    }
        //                    else
        //                    {
        //                        if (VAR_Motivo == "RECTIFICACIÓN DE MEDIDAS")
        //                        {
        //                            yPositionSolicitante = 14.8f * cmToPoints;
        //                        }
        //                        else
        //                        {
        //                            if (VAR_Motivo == "PROYECTO HABITACIONAL O ESPECIAL")
        //                            {
        //                                yPositionSolicitante = 14.4f * cmToPoints;
        //                            }
        //                            else
        //                            {
        //                                if (VAR_Motivo == "JUICIO")
        //                                {
        //                                    yPositionSolicitante = 14f * cmToPoints;
        //                                }

        //                            }
        //                        }
        //                    }
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Motivo, xPositionMotivo, yPositionSolicitante, 0);
        //                }
        //                else
        //                {
        //                    Motivo = new Phrase(VAR_OtroMotivo, font);
        //                    float yPositionSolicitante = 13.6f;
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Motivo, xPositionOtroMotivo, yPositionSolicitante, 0);
        //                }

        //                doc.Close();
        //            }
        //        }

        //    }
        //    else
        //    {
        //        PdfReader reader = new PdfReader(pdfFilePath);
        //        iTextSharp.text.Rectangle pageSize = reader.GetPageSizeWithRotation(1);
        //        //bool isLandscape = pageSize.Width > pageSize.Height;

        //        // Crear un nuevo documento PDF con iTextSharp.
        //        using (FileStream fs = new FileStream(outputFilePath, FileMode.Create))
        //        {
        //            using (Document doc = new Document(pageSize))
        //            {
        //                PdfWriter writer = PdfWriter.GetInstance(doc, fs);
        //                doc.Open();

        //                // Agregar el contenido del PDF existente.
        //                PdfImportedPage page = writer.GetImportedPage(reader, 1);
        //                PdfContentByte cb = writer.DirectContent;
        //                cb.AddTemplate(page, 0, 0);
        //                //for (int pageNumber = 1; pageNumber <= reader.NumberOfPages; pageNumber++)
        //                //{
        //                //    doc.NewPage();
        //                //    PdfImportedPage page = writer.GetImportedPage(reader, pageNumber);
        //                //    cb.AddTemplate(page, 0, 0);
        //                //}

        //                // Agregar la firma digital como texto.
        //                iTextSharp.text.Font font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);
        //                Phrase diap = new Phrase(dia.ToString(), font);
        //                Phrase mesp = new Phrase(nombreDelMes, font);
        //                Phrase yearp = new Phrase(anio_2, font);
        //                Phrase Nombre = new Phrase(VAR_NombreSolcitante, font); // Nombre Solicitante
        //                Phrase Calle = new Phrase(VAR_CallePredio, font);
        //                Phrase Numero = new Phrase(VAR_NumeroPredio, font);
        //                Phrase Colonia = new Phrase(VAR_ColoniaPredio, font);
        //                Phrase Localidad = new Phrase(VAR_LocalidadPredio, font);
        //                Phrase Municipio = new Phrase(VAR_MunicipioPredio, font);
        //                Phrase Telefono1 = new Phrase(VAR_Telefono1, font);
        //                Phrase Telefono2 = new Phrase(VAR_Telefono2, font);
        //                Phrase FolioReal = new Phrase(VAR_FolioReal, font);
        //                Phrase FichaAnterior = new Phrase(VAR_FichaAnterior, font);
        //                Phrase MUN = new Phrase(VAR_MUN, font);
        //                Phrase LOC = new Phrase(VAR_LOC, font);
        //                Phrase SECT = new Phrase(VAR_SEC, font);
        //                Phrase MANZ = new Phrase(VAR_MANZ, font);
        //                Phrase LOTE = new Phrase(VAR_LOTE, font);
        //                Phrase COND = new Phrase(VAR_COND, font);
        //                Phrase CoordenadasUTMX = new Phrase(VAR_CoordenadaUTMX, font);
        //                Phrase CoordenadasUTMY = new Phrase(VAR_CoordenadaUTMY, font);
        //                Phrase SuperficiePredio = new Phrase(VAR_SuperficiePredio, font);
        //                Phrase Particular = new Phrase("", font);
        //                Phrase Motivo = new Phrase("", font);

        //                float cmToPoints = 28.35f;

        //                if(Veda == "true")
        //                {
        //                    // Posición desde el margen izquierdo (30 cm)
        //                    xPositionDia = 14 * cmToPoints;
        //                    xPositionMes = 15.5f * cmToPoints;
        //                    xPositionYear = 20 * cmToPoints;
        //                    xPositionNombre = 3 * cmToPoints;
        //                    xPositionCalle = 15 * cmToPoints;
        //                    xPositionNumero = 4 * cmToPoints;
        //                    xPositionLocalidad = 13 * cmToPoints;
        //                    xPositionTelefono1 = 8 * cmToPoints;
        //                    xPositionTelefono2 = 16 * cmToPoints;
        //                    xPositionFolioReal = 5 * cmToPoints;
        //                    xPositionFichaAnterior = 15.5f * cmToPoints;
        //                    xPositionMUN = 2.5f * cmToPoints;
        //                    xPositionLOC = 3.8f * cmToPoints;
        //                    xPositionSEC = 5.2f * cmToPoints;
        //                    xPositionMANZ = 6.3f * cmToPoints;
        //                    xPositionLOTE = 7.8f * cmToPoints;
        //                    xPositionCOND = 9.2f * cmToPoints;
        //                    xPositionutm = 15f * cmToPoints;
        //                    xPositionSuperficie = 5.6f * cmToPoints;
        //                    xPositionSolicitante = 4.3f * cmToPoints;
        //                    xPositionMotivo = 11 * cmToPoints;
        //                    xPositionOtroSolicitante = 5 * cmToPoints;
        //                    xPositionOtroMotivo = 11.5f * cmToPoints;

        //                    // Posición desde el margen inferior (4 cm desde abajo)
        //                    yPositionFecha = 24.3f * cmToPoints;
        //                    yPositionNombre = 21.8f * cmToPoints;
        //                    yPositionCalle = 21.5f * cmToPoints;
        //                    yPositionNumero = 21f * cmToPoints;
        //                    yPositionColonia = 20.6f * cmToPoints;
        //                    yPositionMunicipio = 20.2f * cmToPoints;
        //                    yPositionTelefono = 19.7f * cmToPoints;
        //                    yPositionFolioReal = 18.5f * cmToPoints;
        //                    yPositionCve = 17.2f * cmToPoints;
        //                    yPositionutmx = 17.3f * cmToPoints;
        //                    yPositionutmy = 16.5f * cmToPoints;
        //                    yPositionSup = 15.8f * cmToPoints;
        //                }
        //                else
        //                {
        //                    // Posición desde el margen izquierdo (30 cm)
        //                    xPositionDia = 13 * cmToPoints;
        //                    xPositionMes = 14.5f * cmToPoints;
        //                    xPositionYear = 19 * cmToPoints;
        //                    xPositionNombre = 3 * cmToPoints;
        //                    xPositionCalle = 15 * cmToPoints;
        //                    xPositionNumero = 4 * cmToPoints;
        //                    xPositionLocalidad = 13 * cmToPoints;
        //                    xPositionTelefono1 = 8 * cmToPoints;
        //                    xPositionTelefono2 = 16 * cmToPoints;
        //                    xPositionFolioReal = 5 * cmToPoints;
        //                    xPositionFichaAnterior = 15.5f * cmToPoints;
        //                    xPositionMUN = 2.5f * cmToPoints;
        //                    xPositionLOC = 3.8f * cmToPoints;
        //                    xPositionSEC = 5.2f * cmToPoints;
        //                    xPositionMANZ = 6.3f * cmToPoints;
        //                    xPositionLOTE = 7.8f * cmToPoints;
        //                    xPositionCOND = 9.2f * cmToPoints;
        //                    xPositionutm = 15f * cmToPoints;
        //                    xPositionSuperficie = 5.6f * cmToPoints;
        //                    xPositionSolicitante = 4.3f * cmToPoints;
        //                    xPositionMotivo = 11 * cmToPoints;
        //                    xPositionOtroSolicitante = 5 * cmToPoints;
        //                    xPositionOtroMotivo = 11.5f * cmToPoints;

        //                    // Posición desde el margen inferior (4 cm desde abajo)
        //                    yPositionFecha = 24.5f * cmToPoints;
        //                    yPositionNombre = 22.3f * cmToPoints;
        //                    yPositionCalle = 21.8f * cmToPoints;
        //                    yPositionNumero = 21.4f * cmToPoints;
        //                    yPositionColonia = 21 * cmToPoints;
        //                    yPositionMunicipio = 20.6f * cmToPoints;
        //                    yPositionTelefono = 20 * cmToPoints;
        //                    yPositionFolioReal = 19 * cmToPoints;
        //                    yPositionCve = 17.5f * cmToPoints;
        //                    yPositionutmx = 17.8f * cmToPoints;
        //                    yPositionutmy = 17f * cmToPoints;
        //                    yPositionSup = 16.3f * cmToPoints;
        //                }


        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, diap, xPositionDia, yPositionFecha, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, mesp, xPositionMes, yPositionFecha, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, yearp, xPositionYear, yPositionFecha, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Nombre, xPositionNombre, yPositionNombre, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Calle, xPositionCalle, yPositionCalle, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Numero, xPositionNumero, yPositionNumero, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Colonia, xPositionNumero, yPositionColonia, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Localidad, xPositionLocalidad, yPositionColonia, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Municipio, xPositionNombre, yPositionMunicipio, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Telefono1, xPositionTelefono1, yPositionTelefono, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Telefono2, xPositionTelefono2, yPositionTelefono, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, FolioReal, xPositionFolioReal, yPositionFolioReal, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, FichaAnterior, xPositionFichaAnterior, yPositionFolioReal, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, MUN, xPositionMUN, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, LOC, xPositionLOC, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, SECT, xPositionSEC, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, MANZ, xPositionMANZ, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, LOTE, xPositionLOTE, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, COND, xPositionCOND, yPositionCve, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, CoordenadasUTMX, xPositionutm, yPositionutmx, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, CoordenadasUTMY, xPositionutm, yPositionutmy, 0);
        //                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, SuperficiePredio, xPositionSuperficie, yPositionSup, 0);

        //                if (VAR_Solicitante != "OTRO")
        //                {
        //                    Particular = new Phrase("X", font);
        //                    float yPositionSolicitante = 0f;
        //                    if (VAR_Solicitante == "PARTICULAR")
        //                    {
        //                        if(Veda == "true")
        //                        {
        //                            yPositionSolicitante = 14.8f * cmToPoints;
        //                        }
        //                        else
        //                        {
        //                            yPositionSolicitante = 15.3f * cmToPoints;
        //                        }


        //                    }
        //                    else
        //                    {
        //                        if (VAR_Solicitante == "DESARROLLADOR")
        //                        {
        //                            yPositionSolicitante = 14.9f * cmToPoints;
        //                        }
        //                        else
        //                        {
        //                            if (VAR_Solicitante == "NOTARIA")
        //                            {
        //                                yPositionSolicitante = 14.5f * cmToPoints;
        //                            }
        //                            else
        //                            {
        //                                if (VAR_Solicitante == "JUZGADO")
        //                                {
        //                                    yPositionSolicitante = 14.1f * cmToPoints;
        //                                }

        //                            }
        //                        }
        //                    }
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Particular, xPositionSolicitante, yPositionSolicitante, 0);
        //                }
        //                else
        //                {
        //                    Particular = new Phrase(VAR_OtroSolicitante, font);
        //                    float yPositionSolicitante = 13.6f;
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Particular, xPositionOtroSolicitante, yPositionSolicitante, 0);
        //                }
        //                if (VAR_Motivo != "OTRO")
        //                {
        //                    Motivo = new Phrase("X", font);

        //                    float yPositionSolicitante = 0f;
        //                    if (VAR_Motivo == "SUBDIVISIÓN O FUSIÓN")
        //                    {
        //                        yPositionSolicitante = 15.3f * cmToPoints;

        //                    }
        //                    else
        //                    {
        //                        if (VAR_Motivo == "RECTIFICACIÓN DE MEDIDAS")
        //                        {
        //                            yPositionSolicitante = 14.8f * cmToPoints;
        //                        }
        //                        else
        //                        {
        //                            if (VAR_Motivo == "PROYECTO HABITACIONAL O ESPECIAL")
        //                            {
        //                                yPositionSolicitante = 14.4f * cmToPoints;
        //                            }
        //                            else
        //                            {
        //                                if (VAR_Motivo == "JUICIO")
        //                                {
        //                                    yPositionSolicitante = 14f * cmToPoints;
        //                                }

        //                            }
        //                        }
        //                    }
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Motivo, xPositionMotivo, yPositionSolicitante, 0);
        //                }
        //                else
        //                {
        //                    Motivo = new Phrase(VAR_OtroMotivo, font);
        //                    float yPositionSolicitante = 13.6f;
        //                    ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, Motivo, xPositionOtroMotivo, yPositionSolicitante, 0);
        //                }

        //                doc.Close();
        //            }
        //        }
        //    }
        //}

        public void RellenarPDF(string VAR_ClaveOriginal, string VAR_NombreSolcitante, string VAR_CalleSolicitante,
    string VAR_NumeroSolicitante, string VAR_ColoniaSolicitante, string VAR_LocalidadSolicitante,
    string VAR_MunicipioSolicitante, string VAR_CallePredio, string VAR_NumeroPredio,
    string VAR_ColoniaPredio, string VAR_LocalidadPredio, string VAR_MunicipioPredio,
    string VAR_Telefono1, string VAR_Telefono2, string VAR_FolioReal, string VAR_CoordenadaUTMX,
    string VAR_CoordenadaUTMY, string VAR_SuperficiePredio, string VAR_FichaAnterior,
    string VAR_Solicitante, string VAR_OtroSolicitante, string VAR_Motivo, string VAR_OtroMotivo)
        {
            // Configuración inicial
            var config = new
            {
                UrlAlmacenarArchivos = ConfigurationManager.AppSettings["IPServidor"],
                FormatoAlmacenado = ConfigurationManager.AppSettings["UrlFormatosAlmacenados"],
                Veda = ConfigurationManager.AppSettings["Veda"] == "true"
            };

            // Rutas de archivos
            var paths = new
            {
                PdfTemplate = $@"\\{config.UrlAlmacenarArchivos}\irc\Formatos\{config.FormatoAlmacenado}",
                OutputFolder = $@"\\{config.UrlAlmacenarArchivos}\irc\Archivos\LevantamientoTopograficoEnLinea\{VAR_ClaveOriginal}",
                OutputFile = "SolicitudLevantamiento.pdf"
            };

            // Crear directorio si no existe
            if (!Directory.Exists(paths.OutputFolder))
            {
                Directory.CreateDirectory(paths.OutputFolder);
            }

            string outputFilePath = Path.Combine(paths.OutputFolder, paths.OutputFile);

            // Procesar fecha actual
            var fecha = DateTime.Now;
            var culture = new CultureInfo("es-MX");
            var fechaInfo = new
            {
                Dia = fecha.Day.ToString(),
                Mes = culture.DateTimeFormat.GetMonthName(fecha.Month),
                Anio = fecha.Year.ToString().Substring(2, 2)
            };

            // Procesar clave original
            var clave = new
            {
                MUN = VAR_ClaveOriginal.Substring(0, 2),
                LOC = VAR_ClaveOriginal.Substring(2, 3),
                SEC = VAR_ClaveOriginal.Substring(5, 2),
                MANZ = VAR_ClaveOriginal.Substring(7, 4),
                LOTE = VAR_ClaveOriginal.Substring(10, 3),
                COND = VAR_ClaveOriginal.Substring(13, 3)
            };

            // Configuración de posiciones según Veda
            var positions = GetPositions(config.Veda);

            // Procesar el PDF
            using (var reader = new PdfReader(paths.PdfTemplate))
            using (var fs = new FileStream(outputFilePath, FileMode.Create))
            {
                var pageSize = reader.GetPageSizeWithRotation(1);
                using (var doc = new Document(pageSize))
                {
                    var writer = PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    var cb = writer.DirectContent;
                    cb.AddTemplate(writer.GetImportedPage(reader, 1), 0, 0);

                    var font = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL);

                    // Agregar campos comunes
                    AddField(cb, font, fechaInfo.Dia, positions.XPositionDia, positions.YPositionFecha);
                    AddField(cb, font, fechaInfo.Mes, positions.XPositionMes, positions.YPositionFecha);
                    AddField(cb, font, fechaInfo.Anio, positions.XPositionYear, positions.YPositionFecha);

                    AddField(cb, font, VAR_NombreSolcitante, positions.XPositionNombre, positions.YPositionNombre);
                    AddField(cb, font, VAR_CallePredio, positions.XPositionCalle, positions.YPositionCalle);
                    AddField(cb, font, VAR_NumeroPredio, positions.XPositionNumero, positions.YPositionNumero);
                    AddField(cb, font, VAR_ColoniaPredio, positions.XPositionNumero, positions.YPositionColonia);
                    AddField(cb, font, VAR_LocalidadPredio, positions.XPositionLocalidad, positions.YPositionColonia);
                    AddField(cb, font, VAR_MunicipioPredio, positions.XPositionNombre, positions.YPositionMunicipio);

                    AddField(cb, font, VAR_Telefono1, positions.XPositionTelefono1, positions.YPositionTelefono);
                    AddField(cb, font, VAR_Telefono2, positions.XPositionTelefono2, positions.YPositionTelefono);
                    AddField(cb, font, VAR_FolioReal, positions.XPositionFolioReal, positions.YPositionFolioReal);
                    AddField(cb, font, VAR_FichaAnterior, positions.XPositionFichaAnterior, positions.YPositionFichaAnterior);

                    AddField(cb, font, clave.MUN, positions.XPositionMUN, positions.YPositionCve);
                    AddField(cb, font, clave.LOC, positions.XPositionLOC, positions.YPositionCve);
                    AddField(cb, font, clave.SEC, positions.XPositionSEC, positions.YPositionCve);
                    AddField(cb, font, clave.MANZ, positions.XPositionMANZ, positions.YPositionCve);
                    AddField(cb, font, clave.LOTE, positions.XPositionLOTE, positions.YPositionCve);
                    AddField(cb, font, clave.COND, positions.XPositionCOND, positions.YPositionCve);

                    AddField(cb, font, VAR_CoordenadaUTMX, positions.XPositionUTM, positions.YPositionUTMX);
                    AddField(cb, font, VAR_CoordenadaUTMY, positions.XPositionUTM, positions.YPositionUTMY);
                    AddField(cb, font, VAR_SuperficiePredio, positions.XPositionSuperficie, positions.YPositionSup);

                    // Procesar solicitante
                    ProcessSolicitante(cb, font, VAR_Solicitante, VAR_OtroSolicitante, positions, config.Veda);

                    // Procesar motivo
                    ProcessMotivo(cb, font, VAR_Motivo, VAR_OtroMotivo, positions);

                    doc.Close();
                }
            }
        }
        private void ProcessMotivo(PdfContentByte cb, iTextSharp.text.Font font, string motivo,
            string otroMotivo, PdfPositions positions){
            if (motivo != "OTRO")
            {
                float yPosition = 0f;
                switch (motivo)
                {
                    case "SUBDIVISIÓN O FUSIÓN":
                        yPosition = 15.3f * 28.35f;
                        break;
                    case "RECTIFICACIÓN DE MEDIDAS":
                        yPosition = 14.8f * 28.35f;
                        break;
                    case "PROYECTO HABITACIONAL O ESPECIAL":
                        yPosition = 14.4f * 28.35f;
                        break;
                    case "JUICIO":
                        yPosition = 14f * 28.35f;
                        break;
                }
                AddField(cb, font, "X", positions.XPositionMotivo, yPosition);
            }
            else
            {
                AddField(cb, font, otroMotivo, positions.XPositionOtroMotivo, 13.6f * 28.35f);
            }
        }

        private void ProcessSolicitante(PdfContentByte cb, iTextSharp.text.Font font, string solicitante,
    string otroSolicitante, PdfPositions positions, bool veda)
        {
            if (solicitante != "OTRO")
            {
                float yPosition = 0f;
                switch (solicitante)
                {
                    case "PARTICULAR":
                        yPosition = veda ? 14.8f * 28.35f : 15.3f * 28.35f;
                        break;
                    case "DESARROLLADOR":
                        yPosition = 14.9f * 28.35f;
                        break;
                    case "NOTARIA":
                        yPosition = 14.5f * 28.35f;
                        break;
                    case "JUZGADO":
                        yPosition = 14.1f * 28.35f;
                        break;
                }
                AddField(cb, font, "X", positions.XPositionSolicitante, yPosition);
            }
            else
            {
                AddField(cb, font, otroSolicitante, positions.XPositionOtroSolicitante, 13.6f * 28.35f);
            }
        }

        private void AddField(PdfContentByte cb, iTextSharp.text.Font font, string text, float x, float y)
        {
            if (!string.IsNullOrEmpty(text))
            {
                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, new Phrase(text, font), x, y, 0);
            }
        }

        private PdfPositions GetPositions(bool veda)
        {
            float cmToPoints = 28.35f;
            var positions = new PdfPositions();

            if (veda)
            {
                // X Positions
                positions.XPositionDia = 14 * cmToPoints;
                positions.XPositionMes = 15.5f * cmToPoints;
                positions.XPositionYear = 20 * cmToPoints;
                positions.XPositionNombre = 3 * cmToPoints;
                positions.XPositionCalle = 15 * cmToPoints;
                positions.XPositionNumero = 4 * cmToPoints;
                positions.XPositionLocalidad = 13 * cmToPoints;
                positions.XPositionTelefono1 = 8 * cmToPoints;
                positions.XPositionTelefono2 = 16 * cmToPoints;
                positions.XPositionFolioReal = 5 * cmToPoints;
                positions.XPositionFichaAnterior = 15.5f * cmToPoints;
                positions.XPositionMUN = 2.5f * cmToPoints;
                positions.XPositionLOC = 3.8f * cmToPoints;
                positions.XPositionSEC = 5.2f * cmToPoints;
                positions.XPositionMANZ = 6.3f * cmToPoints;
                positions.XPositionLOTE = 7.8f * cmToPoints;
                positions.XPositionCOND = 9.2f * cmToPoints;
                positions.XPositionUTM = 15f * cmToPoints;
                positions.XPositionSuperficie = 5.6f * cmToPoints;
                positions.XPositionSolicitante = 4.3f * cmToPoints;
                positions.XPositionMotivo = 11 * cmToPoints;
                positions.XPositionOtroSolicitante = 5.6f * cmToPoints;
                positions.XPositionOtroMotivo = 13.3f * cmToPoints;

                // Y Positions
                positions.YPositionFecha = 24.3f * cmToPoints;
                positions.YPositionNombre = 21.8f * cmToPoints;
                positions.YPositionCalle = 21.5f * cmToPoints;
                positions.YPositionNumero = 21f * cmToPoints;
                positions.YPositionColonia = 20.6f * cmToPoints;
                positions.YPositionMunicipio = 20.2f * cmToPoints;
                positions.YPositionTelefono = 19.7f * cmToPoints;
                positions.YPositionFolioReal = 18.5f * cmToPoints;
                positions.YPositionCve = 17.2f * cmToPoints;
                positions.YPositionUTMX = 17.3f * cmToPoints;
                positions.YPositionUTMY = 16.5f * cmToPoints;
                positions.YPositionSup = 15.8f * cmToPoints;
            }
            else
            {
                // X Positions
                positions.XPositionDia = 13 * cmToPoints;
                positions.XPositionMes = 14.5f * cmToPoints;
                positions.XPositionYear = 19 * cmToPoints;
                positions.XPositionNombre = 3 * cmToPoints;
                positions.XPositionCalle = 15 * cmToPoints;
                positions.XPositionNumero = 4 * cmToPoints;
                positions.XPositionLocalidad = 13 * cmToPoints;
                positions.XPositionTelefono1 = 8 * cmToPoints;
                positions.XPositionTelefono2 = 16 * cmToPoints;
                positions.XPositionFolioReal = 5 * cmToPoints;
                positions.XPositionFichaAnterior = 15.5f * cmToPoints;
                positions.XPositionMUN = 2.5f * cmToPoints;
                positions.XPositionLOC = 3.8f * cmToPoints;
                positions.XPositionSEC = 5.2f * cmToPoints;
                positions.XPositionMANZ = 6.3f * cmToPoints;
                positions.XPositionLOTE = 7.8f * cmToPoints;
                positions.XPositionCOND = 9.2f * cmToPoints;
                positions.XPositionUTM = 15f * cmToPoints;
                positions.XPositionSuperficie = 5.6f * cmToPoints;
                positions.XPositionSolicitante = 4.3f * cmToPoints;
                positions.XPositionMotivo = 11 * cmToPoints;
                positions.XPositionOtroSolicitante = 5.6f * cmToPoints;
                positions.XPositionOtroMotivo = 13.3f * cmToPoints;

                // Y Positions
                positions.YPositionFecha = 24.5f * cmToPoints;
                positions.YPositionNombre = 22.3f * cmToPoints;
                positions.YPositionCalle = 21.8f * cmToPoints;
                positions.YPositionNumero = 21.4f * cmToPoints;
                positions.YPositionColonia = 21 * cmToPoints;
                positions.YPositionMunicipio = 20.6f * cmToPoints;
                positions.YPositionTelefono = 20 * cmToPoints;
                positions.YPositionFolioReal = 19 * cmToPoints;
                positions.YPositionCve = 17.5f * cmToPoints;
                positions.YPositionUTMX = 17.8f * cmToPoints;
                positions.YPositionUTMY = 17f * cmToPoints;
                positions.YPositionSup = 16.3f * cmToPoints;
            }

            return positions;
        }

        public void CrearPdf(string VAR_ClaveOriginal, string VAR_NombreSolcitante, string VAR_CalleSolicitante, string VAR_NumeroSolicitante, string VAR_ColoniaSolicitante, string VAR_LocalidadSolicitante, string VAR_MunicipioSolicitante, string VAR_CallePredio, string VAR_NumeroPredio, string VAR_ColoniaPredio, string VAR_LocalidadPredio, string VAR_MunicipioPredio, string VAR_Telefono1, string VAR_Telefono2, string VAR_FolioReal, string VAR_CoordenadaUTMX, string VAR_CoordenadaUTMY, string VAR_SuperficiePredio, string VAR_FichaAnterior)
        {
            //DateTime FechaActual = DateTime.Now;
            //int dia = FechaActual.Day;
            //int mes = FechaActual.Month;
            //int year = FechaActual.Year;
            //string nombreMes = FechaActual.ToString("MMMM");
            //string nombre = VAR_NombreSolcitante;
            //string direccion1 = VAR_CalleSolicitante;
            //string numero1 = VAR_NumeroSolicitante;
            //string colonia1 = VAR_ColoniaSolicitante;
            //string localidad1 = VAR_LocalidadSolicitante;
            //string municipio1 = VAR_MunicipioSolicitante;
            //string telefono1 = VAR_Telefono1;
            //string telefono2 = VAR_Telefono2;

            //string direccion2 = VAR_CallePredio;
            //string numero2 = VAR_NumeroPredio;
            //string colonia2 = VAR_ColoniaPredio;
            //string localidad2 = VAR_LocalidadPredio;
            //string municipio2 = VAR_MunicipioPredio;
            //string folioreal = VAR_FolioReal;
            //string coordenadax = VAR_CoordenadaUTMX;
            //string coordenaday = VAR_CoordenadaUTMY;
            //string superficie = VAR_SuperficiePredio;
            //string ficha = VAR_FichaAnterior;

            //string mun = VAR_ClaveOriginal.Substring(0,2);
            //string loc = VAR_ClaveOriginal.Substring(2,3);
            //string sect = VAR_ClaveOriginal.Substring(5,2);
            //string manz = VAR_ClaveOriginal.Substring(7,4);
            //string lote = VAR_ClaveOriginal.Substring(11,3);
            //string cond = VAR_ClaveOriginal.Substring(14,3);

            //try
            //{
                
            //    /*Crear el Directorio si no Existe*/
            //    string rutaCarpeta = @"\\192.168.1.104\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveOriginal;

            //    if (!Directory.Exists(rutaCarpeta))
            //    {
            //        // La carpeta no existe, así que la creamos
            //        try
            //        {
            //            Directory.CreateDirectory(rutaCarpeta);
                        
            //        }
            //        catch (Exception ex)
            //        {
            //            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Error al crear carpeta del tramite.');", true);
            //        }
            //    }
                
            //    // Crear el archivo PDF y el escritor
            //    PdfWriter writer = new PdfWriter(@"\\192.168.1.104\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveOriginal + "\\SolicitudLevantamiento.pdf");
            //    //string rutaLogo = "Reportes/Logo_IRC.png";
            //    PdfDocument pdf = new PdfDocument(writer);

            //    //Establecer el tamaño de pagina a carta
            //    PageSize pageSize = PageSize.LETTER;
            //    pdf.SetDefaultPageSize(pageSize);

            //    // Crear el documento
            //    Document document = new Document(pdf);

            //    //Establecer los margenes de la pagina
            //    document.SetMargins(25, 50, 25, 50);

            //    // Agregar contenido al documento
            //    string fontPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "calibri.ttf");

            //    PdfFont calibriFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            //    PdfFont boldCalibriFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H, true);

            //    //Crear el parrafo del titulo centrado
            //    Paragraph titulo = new Paragraph()
            //      .SetFont(calibriFont)
            //      .SetFontSize(14)
            //      .SetBold()
            //      .SetMultipliedLeading(1)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);

            //    titulo.Add("SOLICITUD DE LEVANTAMIENTO \n");
            //    titulo.Add("TOPOGRÁFICO CATASTRAL");

            //    titulo.SetFixedPosition(265f,695f,200f);
            //    // Agregar el título al documento
            //    document.Add(titulo);

            //    string nombreImagen = "Logo_IRC.png";
            //    string rutaImagen = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reportes", nombreImagen);
            //    Image img = new Image(ImageDataFactory.Create(rutaImagen));
            //    img.ScaleToFit(210, 210);
            //    float headerHeight = 75; // Altura de la cabecera
            //    float marginLeft = document.GetLeftMargin(); // Margen izquierdo del documento
            //    float marginTop = document.GetTopMargin() + headerHeight; // Margen superior del documento + altura de la cabecera
            //    float pageHeight = pdf.GetDefaultPageSize().GetHeight();
            //    float imgY = pageHeight - marginTop;
            //    img.SetFixedPosition(marginLeft, imgY);
            //    document.Add(img);


            //    Paragraph fecha = new Paragraph("Aguascalientes, Ags. a " + dia + " de " + nombreMes + " del " + year)
            //        .SetFont(calibriFont)
            //        .SetFontSize(10)
            //        .SetMarginTop(85f)
            //        .SetTextAlignment(TextAlignment.RIGHT);

            //    document.Add(fecha);

            //    Paragraph texto = new Paragraph("C. DIRECTOR GENERAL DEL INSTITUTO CATASTRAL DEL ESTADO DE AGUASCALIENTES.").SetFontSize(10)
            //      .SetFont(calibriFont)
            //      .SetBold()
            //      .SetMultipliedLeading(1)
            //      .SetMarginBottom(0)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);


            //    Paragraph presente = new Paragraph("P R E S E N T E").SetFontSize(10)
            //      .SetFont(calibriFont)
            //      .SetMultipliedLeading(1)
            //      .SetMarginTop(0)
            //      .SetMarginBottom(0)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);

            //    Paragraph datosPersonales = new Paragraph()
            //       .SetFontSize(10)
            //       .SetFont(calibriFont)
            //       .SetMultipliedLeading(1)
            //       .SetMarginBottom(0)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);

            //    datosPersonales.Add(new Text("C. "));
            //    datosPersonales.Add(new Text(nombre).SetUnderline());
            //    datosPersonales.Add(new Text("________________, señalado como domicilio el ubicado en "));
            //    datosPersonales.Add(new Text(direccion1).SetUnderline());
            //    datosPersonales.Add(new Text("________________, número "));
            //    datosPersonales.Add(new Text(numero1).SetUnderline());
            //    datosPersonales.Add(new Text("________, colonia "));
            //    datosPersonales.Add(new Text(colonia1).SetUnderline());
            //    datosPersonales.Add(new Text("________, de la localidad de "));
            //    datosPersonales.Add(new Text(localidad1).SetUnderline());
            //    datosPersonales.Add(new Text("________ del municipio de "));
            //    datosPersonales.Add(new Text(municipio1).SetUnderline());
            //    datosPersonales.Add(new Text("________, solicito a usted se efectúe el levantamiento topográfico catastral del inmueble de mi propiedad o de mi representado, ubicado en "));
            //    datosPersonales.Add(new Text(direccion2).SetUnderline());
            //    datosPersonales.Add(new Text("________, número "));
            //    datosPersonales.Add(new Text(numero2).SetUnderline());
            //    datosPersonales.Add(new Text("_________ colonia "));
            //    datosPersonales.Add(new Text(colonia2).SetUnderline());
            //    datosPersonales.Add(new Text("_________, localidad"));
            //    datosPersonales.Add(new Text(localidad2).SetUnderline());
            //    datosPersonales.Add(new Text("_______, municipio de "));
            //    datosPersonales.Add(new Text(municipio2).SetUnderline());
            //    datosPersonales.Add(new Text("_______"));

            //    document.Add(texto);
            //    document.Add(presente);
            //    document.Add(datosPersonales);

            //    Paragraph infoAdicional1 = new Paragraph()
            //      .SetFont(calibriFont)
            //      .SetFontSize(10)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);

            //    infoAdicional1.Add(new Text("Teléfono 1(Propietario Obligatorio):").SetBold());
            //    infoAdicional1.Add(new Text(telefono1).SetUnderline());
            //    //infoAdicional1.Add(new Text("_____________________"));

            //    Paragraph infoAdicional2 = new Paragraph()
            //      .SetFont(calibriFont)
            //      .SetFontSize(10)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT);

            //    infoAdicional2.Add(new Text(" \u00A0 \u00A0 Folio Real: ").SetBold());
            //    infoAdicional2.Add(new Text(folioreal).SetUnderline());
            //    infoAdicional2.Add(new Text("______________"));
            //    infoAdicional2.Add(new Text("\u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 "));
                
            //    infoAdicional2.Add(new Text("Teléfono 2 (Apoderado): ").SetBold());
            //    infoAdicional2.Add(new Text(telefono2).SetUnderline());
            //    //infoAdicional2.Add(new Text("_____________________________"));
            //    infoAdicional2.SetMarginBottom(12f);

            //    document.Add(infoAdicional1);
            //    document.Add(infoAdicional2);

            //    // Crear una tabla para los cuadros y etiquetas
            //    //Table tabla = new Table(6)
            //    //    .SetHorizontalAlignment(HorizontalAlignment.LEFT)
            //    //    .SetMarginTop(20);

            //    //// Agregar los números a la tabla
            //    //tabla.AddCell(new Cell().Add(new Paragraph(mun)).SetBorderTop(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph(loc)).SetBorderTop(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph(sect)).SetBorderTop(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph(manz)).SetBorderTop(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph(lote)).SetBorderTop(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph(cond)).SetBorderTop(new SolidBorder(1)));

            //    //// Agregar las etiquetas a la tabla
            //    //tabla.AddCell(new Cell().Add(new Paragraph("MUN").SetFontSize(8)).SetBorderBottom(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph("LOC").SetFontSize(8)).SetBorderBottom(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph("SECT").SetFontSize(8)).SetBorderBottom(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph("MANZ")).SetBorderBottom(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph("LOTE")).SetBorderBottom(new SolidBorder(1)));
            //    //tabla.AddCell(new Cell().Add(new Paragraph("COND")).SetBorderBottom(new SolidBorder(1)));
            //    Paragraph tituloTablas = new Paragraph("\u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 Clave Catastral Original")
            //        .SetFont(calibriFont)
            //        .SetFontSize(9)
            //        .SetBold()
            //        .SetMultipliedLeading(1)
            //        .SetMarginTop(0)
            //        .SetMarginBottom(0)
            //        .SetTextAlignment(TextAlignment.LEFT);

            //    document.Add(tituloTablas);
            //    Paragraph paragraphTablas = new Paragraph()
            //        .SetFontSize(9)
            //        .SetMultipliedLeading(1)
            //        .SetMarginTop(0)
            //        .SetMarginBottom(0)
            //        .SetWidth(UnitValue.CreatePercentValue(100));

            //    Table tablaMun = new Table(1)
            //        .SetHorizontalAlignment(HorizontalAlignment.LEFT)
            //        .SetWidth(25);
            //    tablaMun.AddCell(new Cell().Add(new Paragraph(mun)).SetBorderTop(new SolidBorder(1)));

            //    paragraphTablas.Add(tablaMun);

            //    paragraphTablas.Add(new Text("\u00A0\u00A0"));

            //    Table tablaLoc = new Table(1).SetHorizontalAlignment(HorizontalAlignment.LEFT);
            //    tablaLoc.AddCell(new Cell().Add(new Paragraph(loc)).SetBorderTop(new SolidBorder(1)));
            //    paragraphTablas.Add(tablaLoc);

            //    paragraphTablas.Add(new Text("\u00A0\u00A0"));

            //    Table tablaSect = new Table(1).SetHorizontalAlignment(HorizontalAlignment.LEFT);
            //    tablaSect.AddCell(new Cell().Add(new Paragraph(sect)).SetBorderTop(new SolidBorder(1)));
            //    paragraphTablas.Add(tablaSect);

            //    paragraphTablas.Add(new Text("\u00A0\u00A0"));

            //    Table tablaManz = new Table(1).SetHorizontalAlignment(HorizontalAlignment.LEFT);
            //    tablaManz.AddCell(new Cell().Add(new Paragraph(manz)).SetBorderTop(new SolidBorder(1)));
            //    paragraphTablas.Add(tablaManz);

            //    paragraphTablas.Add(new Text("\u00A0\u00A0"));

            //    Table tablaLote = new Table(1).SetHorizontalAlignment(HorizontalAlignment.LEFT);
            //    tablaLote.AddCell(new Cell().Add(new Paragraph(lote)).SetBorderTop(new SolidBorder(1)));
            //    paragraphTablas.Add(tablaLote);

            //    paragraphTablas.Add(new Text("\u00A0\u00A0"));

            //    Table tablaCond = new Table(1).SetHorizontalAlignment(HorizontalAlignment.LEFT);
            //    tablaCond.AddCell(new Cell().Add(new Paragraph(cond)).SetBorderTop(new SolidBorder(1)));
            //    paragraphTablas.Add(tablaCond);

            //    paragraphTablas.Add(new Text("\u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0"));

            //    paragraphTablas.Add(new Text("Coordenadas UTM: X=").SetFontSize(9).SetBold());
            //    paragraphTablas.Add(new Text(coordenadax).SetUnderline());
            //    //paragraphTablas.Add(new Text("_________________"));

            //    document.Add(paragraphTablas);

            //    Paragraph etiquetasTabla = new Paragraph("MUN \u00A0\u00A0\u00A0\u00A0\u00A0 LOC \u00A0\u00A0\u00A0\u00A0\u00A0 SECT \u00A0\u00A0\u00A0\u00A0 MANZ \u00A0\u00A0 LOTE \u00A0\u00A0 COND")
            //        .SetFontSize(8)
            //        .SetFont(calibriFont)
            //        .SetHorizontalAlignment(HorizontalAlignment.LEFT)
            //        .SetMultipliedLeading(1)
            //        .SetMarginTop(0)
            //        .SetMarginBottom(0);

            //    Paragraph CoordenadaY = new Paragraph()
            //        .SetFont(calibriFont)
            //        .SetFontSize(9);
            //    CoordenadaY.Add(new Text("\u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0  Y=").SetBold());
            //    CoordenadaY.Add(new Text(coordenaday).SetUnderline());
            //    //CoordenadaY.Add(new Text("_______________"));
            //    etiquetasTabla.Add(CoordenadaY);
            //    document.Add(etiquetasTabla);

            //    // Agregar la línea de Superficie del Predio
            //    Paragraph linea1 = new Paragraph()
            //        .SetFontSize(9)
            //        .SetFont(calibriFont)
            //        .SetTextAlignment(TextAlignment.LEFT);

            //    linea1.Add(new Text(" \u00A0  \u00A0 Superficie del Predio: ").SetBold());
            //    linea1.Add(new Text(superficie).SetUnderline());
            //    linea1.Add(new Text("______________"));
            //    linea1.Add(new Text("\u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 No.Ficha de levantamiento anterior:").SetBold());
            //    linea1.Add(new Text(ficha).SetUnderline());
            //    linea1.Add(new Text("__________________________"));

            //    // Agregar la línea de No. Ficha de levantamiento anterior
            //    Paragraph linea2 = new Paragraph().SetFontSize(9).SetBold()
            //        .SetFont(calibriFont)
            //        .SetMarginLeft(100)
            //        .SetMarginTop(0)
            //        .SetMultipliedLeading(1)
            //        .SetTextAlignment(TextAlignment.LEFT);

            //    linea2.Add(new Text(" \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 \u00A0 (Solo en el caso de contar con el registro)"));

            //    document.Add(linea1);
            //    document.Add(linea2);

            //    Paragraph TituloConsideraciones = new Paragraph("Así mismo hago de mi conocimiento y acepto las siguientes consideraciones").SetFont(calibriFont).SetFontSize(10).SetBold();
            //    document.Add(TituloConsideraciones);
            //    Paragraph texto1 = new Paragraph("1. El trámite de esta solicitud no modificará el nombre de los propietarios del inmueble hasta la presentación ante este Instituto Catastral del aviso de traslado de dominio correspondiente a la protocolización de la operación respectiva; así mismo el documento resultado del Levantamiento Topográfico Catastral no acredita posesión, ni propiedad.").SetFontSize(11)
            //      .SetFont(calibriFont)
            //      .SetBold()
            //      .SetMultipliedLeading(1)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);

            //    Paragraph texto2 = new Paragraph("2. Ante la falta de elementos físicos y/o documentales que no permitan realizar los trabajos técnicos de Levantamiento Topográfico Catastral podrán dar paso a la cancelación de la ficha.").SetFontSize(11)
            //      .SetFont(calibriFont)
            //      .SetBold()
            //      .SetMultipliedLeading(1)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);

            //    Paragraph texto3 = new Paragraph("3. Los resultados del Levantamiento Topográfico Catastral son de carácter dictaminativo mas no resolutivo, por lo que las controversias derivadas de los trabajos técnicos deberán resolverse ante las autoridades correspondientes o bien podrán quedar sujetos hasta que los colindantes soliciten su propio levantamiento topográfico a fin de poder esclarecer alguna problemática.").SetFontSize(11)
            //      .SetFont(calibriFont)
            //      .SetBold()
            //      .SetMultipliedLeading(1)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);

            //    Paragraph texto4 = new Paragraph("4. El desconocimiento de uno o más puntos físicos por parte del propietario o su representante legal deslinda de responsabilidad a este Instituto Catastral en la posibilidad de errores en los trabajos técnicos generando un cobro en caso de reposición de puntos por parte del solicitante a fin de volver a trazar la poligonal del Levantamiento Topográfico Catastral.").SetFontSize(11)
            //      .SetFont(calibriFont)
            //      .SetBold()
            //      .SetMultipliedLeading(1)
            //      .SetTextAlignment(iText.Layout.Properties.TextAlignment.JUSTIFIED);

            //    document.Add(texto1);
            //    document.Add(texto2);
            //    document.Add(texto3);
            //    document.Add(texto4);

            //    // Agregar el logotipo al documento
                

            //    Paragraph atentamente = new Paragraph("A T E N T A M E N T E")
            //        .SetFont(calibriFont)
            //        .SetBold()
            //        .SetMarginTop(40)
            //        .SetTextAlignment(TextAlignment.CENTER);
            //    document.Add(atentamente);

            //    Paragraph firmaLinea = new Paragraph("__________________________________")
            //        .SetMarginTop(20)
            //        .SetMarginBottom(0)
            //        .SetTextAlignment(TextAlignment.CENTER);
            //    document.Add(firmaLinea);

            //    Paragraph firmaConformidad = new Paragraph("FIRMA DE CONFORMIDAD")
            //        .SetFont(calibriFont)
            //        .SetBold()
            //        .SetTextAlignment(TextAlignment.CENTER);
            //    document.Add(firmaConformidad);

            //    // Cerrar el documento
            //    document.Close();

            //    Console.WriteLine("Se ha creado el archivo PDF correctamente.");
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}
        }

        public void RedirigirWeb()
        {
            List<Volante> CopiaInscripciones =  Session["Inscripciones"] as List<Volante>;
            List<Volante> CopiaCertificado = Session["Certificados"] as List<Volante>;
            string VAR_CVE_CAT_ORI = Session["ClaveCatastralOriginal"] as string;

            if(CopiaInscripciones != null && CopiaCertificado != null)
            {
                if (CopiaInscripciones.Count > 1)
                {
                    Response.Redirect("~/SeleccionarDocumento.aspx");
                }
                else
                {
                    if (CopiaCertificado.Count > 1)
                    {
                        Response.Redirect("~/SeleccionarCLG.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/Requisitos.aspx");
                    }

                }
            }
            else
            {
                Response.Redirect("~/Requisitos.aspx");
            }

            
        }
    }
}