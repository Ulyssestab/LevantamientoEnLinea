using LevantamientoEnLinea.Clases;
using LevantamientoEnLinea.DataModel;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class PagoLevantamiento : System.Web.UI.Page
    {
        Clase Objeto = new Clase();
        string UrlRetorno = ConfigurationManager.AppSettings["UrlRetorno"];
        public static readonly ILog log = LogManager.GetLogger(typeof(PagoLevantamiento));
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                string referenciapagobd = string.Empty;
                string referenciaPagoNuevo = string.Empty;
                string nombresolicitante = string.Empty;
                string PagoTotal = string.Empty;

                if (!Page.IsPostBack)
                {
                    string urlActual = HttpContext.Current.Request.Url.ToString();
                    if (urlActual.Contains("?"))
                    {
                        Session["ClaveCatastralOriginal"] = Request["clave"];
                    }
                    string CuentaCatastral = Session["ClaveCatastralOriginal"] as string;
                    SIS_TRACAT_SOLICITUD_LEVANTAMIENTO dbSolLev = new SIS_TRACAT_SOLICITUD_LEVANTAMIENTO();
                    dbSolLev = Objeto.BuscarTramite(CuentaCatastral);
                    HttpRequest request = HttpContext.Current.Request;
                    string urlCompleta = request.Url.ToString();
                    // Obtener los valores de los parámetros
                    string costo = request.QueryString["Costo"];
                    string cri = request.QueryString["CRI"];

                    /*El usuario ingreso mediante otro metodo */
                    if (String.IsNullOrEmpty(costo) && String.IsNullOrEmpty(cri))
                    {
                        /*Buscar los datos del cobro en la Tabla PAGOSLEVANTAMIENTOS*/
                        PAGOSLEVANTAMIENTOS dbPagosLev = new PAGOSLEVANTAMIENTOS();
                        dbPagosLev = Objeto.ObtenerFolioPagoLevantamiento(CuentaCatastral);
                        /*Datos Solicitante*/
                        Txt_NombreFormularioPago.Text = dbSolLev.SOLICITANTE; /*Nombre */
                        Txt_CURPFormularioPago.Text = dbSolLev.CURP_SOLICITANTE; /*CURP SOLICITANTE*/
                        Txt_RFCFormularioPago.Text = dbSolLev.RFC_SOLICITANTE; /*RFC SOLICITANTE*/
                        Txt_CalleSolicitanteFormuarioPago.Text = dbSolLev.CALLE; /*Calle*/
                        Txt_NumeroExtFormularioPago.Text = dbSolLev.NUMERO_EXT; /*Numero exterior*/
                        Txt_NumeroIntFormularioPago.Text = dbSolLev.NUMERO_INT; /*Numero interior*/
                        Txt_ColoniaFormularioPago.Text = dbSolLev.ASENTAMIENTO; /*Fraccionamiento o Colonia*/
                        Txt_CodigoPostalFormularioPago.Text = dbSolLev.CODIGOPOSTAL_SOLICITANTE; /*Codigo Postal*/
                        Txt_CorreoElectronico.Text = dbSolLev.CORREOELECTRONICO; /*Correo Electronico*/

                        /*Datos Predio*/
                        Txt_CuentaCatFormularioPago.Text = CuentaCatastral;
                        Txt_PropietarioFormularioPago.Text = dbSolLev.PROPIETARIO;
                        Txt_UbicacionFormularioPago.Text = dbSolLev.CALLE_PREDIO + " No. Ext. " + dbSolLev.NUMERO_EXT + " No. Int. " + dbSolLev.NUM_INT_PREDIO + " " + dbSolLev.ASENTAMIENTO_PREDIO + " " + dbSolLev.LOCALIDAD_PREDIO + " " + dbSolLev.MUNICIPIO_PREDIO;

                        /*Datos del Pago*/
                        Txt_ClavePagoFormularioPago.Text = dbPagosLev.CLAVE_PAGO;
                        Txt_ReferenciaCatastro.Text = dbPagosLev.FOLIO_PAGO;
                        Txt_ObservacionesFormularioPago.Text = dbPagosLev.NOTA;
                        /*Validar si el pago tiene descuento*/
                        if (!string.IsNullOrEmpty(dbPagosLev.CLAVE_DESCUENTO) && !string.IsNullOrEmpty(dbPagosLev.DESCUENTO))
                        {
                            GridPagoLevantamiento.Columns[3].Visible = true;
                        }

                        ///*Validar si ya tiene generado un pase a caja y si esta vigente*/
                        IEnumerable<PAGOSLEVANTAMIENTOS> DatosPago = Objeto.DatosParaGridPago(CuentaCatastral);
                        GridPagoLevantamiento.DataSource = DatosPago;
                        GridPagoLevantamiento.DataBind();

                        Lbl_Total.Text = "Total a pagar $ " + DatosPago.First().TOTALPAGO.ToString();



                    }
                    else /*El usuario Ingreso Mediante la Liga del correo*/
                    {
                        /*Datos del Solicitante*/
                        Txt_NombreFormularioPago.Text = dbSolLev.SOLICITANTE;

                        if (dbSolLev.IDENTIDAD != null)
                        {
                            if (dbSolLev.IDENTIDAD.Length > 13)
                            {
                                Txt_RFCFormularioPago.Text = "";
                                Txt_CURPFormularioPago.Text = dbSolLev.IDENTIDAD;
                            }
                            else
                            {
                                Txt_RFCFormularioPago.Text = dbSolLev.IDENTIDAD;
                                Txt_CURPFormularioPago.Text = "";
                            }
                        }
                        Txt_CalleSolicitanteFormuarioPago.Text = dbSolLev.CALLE;
                        Txt_NumeroExtFormularioPago.Text = dbSolLev.NUMERO_EXT;
                        Txt_NumeroIntFormularioPago.Text = dbSolLev.NUMERO_INT;
                        Txt_ColoniaFormularioPago.Text = dbSolLev.ASENTAMIENTO;
                        Txt_CodigoPostalFormularioPago.Text = dbSolLev.CODIGOPOSTAL_SOLICITANTE;
                        Txt_CorreoElectronico.Text = dbSolLev.CORREOELECTRONICO;

                        /*Datos Predio*/
                        Txt_CuentaCatFormularioPago.Text = CuentaCatastral;
                        Txt_PropietarioFormularioPago.Text = dbSolLev.PROPIETARIO;
                        Txt_UbicacionFormularioPago.Text = dbSolLev.CALLE_PREDIO + " No. Ext. " + dbSolLev.NUMERO_EXT + " No. Int. " + dbSolLev.NUM_INT_PREDIO + " " + dbSolLev.ASENTAMIENTO_PREDIO + " " + dbSolLev.LOCALIDAD_PREDIO + " " + dbSolLev.MUNICIPIO_PREDIO;
                        /*Datos del Pago*/
                        Txt_ClavePagoFormularioPago.Text = cri;

                        //Objeto.actualizarEliminarPago(CuentaCatastral);
                        //PAGOSLEVANTAMIENTOS ObjetoLev = Objeto.ObtenerFolioPagoExcedente();
                        //referenciapagobd = ObjetoLev.FOLIO_PAGO;
                        //referenciaPagoNuevo = Objeto.GeneraReferenciaPago(referenciapagobd);
                        //Txt_ReferenciaCatastro.Text = referenciaPagoNuevo;

                        //Objeto.InsertarPagoLevantamientoNuevo(CuentaCatastral, referenciaPagoNuevo, dbSolLev.SOLICITANTE, costo, cri);
                    }
                }
            }catch(Exception ex)
            {
                log.Error("Error el el Page Load de PagoLevantamiento.aspx", ex);
            }
        }

        protected void Btn_PagarLevantamiento_Click(object sender, EventArgs e)
        {
            string clavecatastral = Txt_CuentaCatFormularioPago.Text;
            Session["ClaveCatastral"] = clavecatastral;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            try
            {
                PAGOSLEVANTAMIENTOS DatosPago = Objeto.DatosPago(clavecatastral);

                string VAR_NombreSolicitante = Txt_NombreFormularioPago.Text;
                string VAR_CURPSolicitante = Txt_CURPFormularioPago.Text;
                string VAR_RFCSolicitante = Txt_RFCFormularioPago.Text;
                string VAR_CalleSolicitante = Txt_CalleSolicitanteFormuarioPago.Text;
                string VAR_NumeroExtSolicitante = Txt_NumeroExtFormularioPago.Text;
                string VAR_NumeroIntSolicitante = Txt_NumeroIntFormularioPago.Text;
                string VAR_ColoniaSolicitante = Txt_ColoniaFormularioPago.Text;
                string VAR_CodigoPostal = Txt_CodigoPostalFormularioPago.Text;
                int ConvertCodigoPostal = 0;
                if (VAR_CodigoPostal != "")
                {
                    ConvertCodigoPostal = Convert.ToInt32(VAR_CodigoPostal);
                }

                string VAR_TelefonoSolicitante = Txt_TelefonoFormularioPago.Text;
                string VAR_CorreoElectronico = Txt_CorreoElectronico.Text;
                string VAR_ClaveCatastral = Txt_CuentaCatFormularioPago.Text;
                string VAR_ReferenciaPago = Txt_ReferenciaCatastro.Text;
                //string VAR_TotalPago = Txt_TotalPagoLevantamiento.Text;
                Decimal ConvertTotal = Convert.ToDecimal(DatosPago.TOTALPAGO);
                //string VAR_CRI = Txt_ClavePagoFormularioPago.Text;

                //ClaveCatastralOriginal = VAR_ClaveCatastral;
                string valorformadepago = Ddl_FormadePago.SelectedValue;
                //string ClaveDescuento = Txt_ClaveDescuento.Text;
                if (string.IsNullOrEmpty(DatosPago.CLAVE_DESCUENTO))
                {
                    var JsonPaseaCaja = new
                    {
                        Rfc = VAR_RFCSolicitante,
                        Curp = VAR_CURPSolicitante,
                        Nombre = VAR_NombreSolicitante,
                        Calle = VAR_CalleSolicitante,
                        no_ext = VAR_NumeroExtSolicitante,
                        no_int = VAR_NumeroIntSolicitante,
                        Colonia = VAR_ColoniaSolicitante,
                        Codpos = ConvertCodigoPostal,
                        Teléfono = VAR_TelefonoSolicitante,
                        Entidad = 1,
                        municipio = 1,
                        poblacion = 1,
                        observaciones = "Levantamiento Topografico Catastral, " + VAR_ClaveCatastral,
                        Servicio = 67,
                        referencia = VAR_ReferenciaPago,
                        Total = ConvertTotal,
                        Vigencia = DateTime.Now,
                        urlRetorno = UrlRetorno + VAR_ClaveCatastral,
                        //urlRetorno = "https://desarrolloweb.aguascalientes.gob.mx/irc/LevantamientoEnLinea/Retroalimentacion.aspx?clave=" + VAR_ClaveCatastral,
                        //urlRetorno = "https://localhost:44398/Retroalimentacion.aspx?clave=" + VAR_ClaveCatastral,
                        conceptos = new[]
                        {
                            new { Concepto = DatosPago.CLAVE_PAGO, cantidad = 1, precio = ConvertTotal },


                        }
                    };

                    string jsonData = JsonConvert.SerializeObject(JsonPaseaCaja, Formatting.Indented);

                    ServicioPago.ServicePaseCajaSoapClient ObjetoPago = new ServicioPago.ServicePaseCajaSoapClient(); /*Produccion*/
                    string respuesta = ObjetoPago.getPaseDiversoJSON(jsonData);

                    JArray miJsonArray = JArray.Parse(respuesta);
                    string paseacaja = (string)miJsonArray[0]["PaseCaja"];
                    string valorMensaje = (string)miJsonArray[0]["Mensaje"];

                    if (valorMensaje == "0")
                    {
                        Objeto.ActualizarPaseACaja(paseacaja, VAR_ClaveCatastral);
                        Response.Redirect("Motor.aspx?paseacaja=" + paseacaja + "&importe=" + ConvertTotal + "&correo=" + VAR_CorreoElectronico + "&contribuyente=" + VAR_NombreSolicitante + "&formadepago=" + valorformadepago);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Error al generar pase a caja.');", true);
                    }
                }
                else
                {
                    string Importe = DatosPago.IMPORTE;
                    Decimal ImporteDecimal = Convert.ToDecimal(Importe);
                    string Descuento = DatosPago.DESCUENTO;
                    Decimal DescuentoDecimal = Convert.ToDecimal(Descuento);
                    var JsonPaseaCaja = new
                    {
                        Rfc = VAR_RFCSolicitante,
                        Curp = VAR_CURPSolicitante,
                        Nombre = VAR_NombreSolicitante,
                        Calle = VAR_CalleSolicitante,
                        no_ext = VAR_NumeroExtSolicitante,
                        no_int = VAR_NumeroIntSolicitante,
                        Colonia = VAR_ColoniaSolicitante,
                        Codpos = ConvertCodigoPostal,
                        Teléfono = VAR_TelefonoSolicitante,
                        Entidad = 1,
                        municipio = 1,
                        poblacion = 1,
                        observaciones = "Levantamiento Topografico Catastral, " + VAR_ClaveCatastral,
                        Servicio = 67,
                        referencia = VAR_ReferenciaPago,
                        Total = ConvertTotal,
                        Vigencia = DateTime.Now,
                        urlRetorno = UrlRetorno + VAR_ClaveCatastral,
                        //urlRetorno = "https://desarrolloweb.aguascalientes.gob.mx/irc/LevantamientoEnLinea/Retroalimentacion.aspx?clave=" + VAR_ClaveCatastral,
                        //urlRetorno = "https://localhost:44398/Retroalimentacion.aspx?clave=" + VAR_ClaveCatastral,
                        conceptos = new[]
                         {
                            new { Concepto = DatosPago.CLAVE_PAGO, cantidad = 1, precio = ImporteDecimal },
                            new { Concepto = DatosPago.CLAVE_DESCUENTO,cantidad=1,precio=DescuentoDecimal*-1}

                        }
                    };

                    string jsonData = JsonConvert.SerializeObject(JsonPaseaCaja, Formatting.Indented);

                    ServicioPago.ServicePaseCajaSoapClient ObjetoPago = new ServicioPago.ServicePaseCajaSoapClient(); /*Produccion*/
                    string respuesta = ObjetoPago.getPaseDiversoJSON(jsonData);

                    JArray miJsonArray = JArray.Parse(respuesta);
                    string paseacaja = (string)miJsonArray[0]["PaseCaja"];
                    string valorMensaje = (string)miJsonArray[0]["Mensaje"];
                    //string valorMensaje = "0";
                    //string respuesta = "9000000840019";
                    if (valorMensaje == "0")
                    {
                        Objeto.ActualizarPaseACaja(paseacaja, VAR_ClaveCatastral);
                        Response.Redirect("Motor.aspx?paseacaja=" + paseacaja + "&importe=" + ConvertTotal + "&correo=" + VAR_CorreoElectronico + "&contribuyente=" + VAR_NombreSolicitante + "&formadepago=" + valorformadepago);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Error al generar pase a caja.');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Error en el metodo Btn_PagarLevantamiento_Click", ex);

                // Mensaje para el usuario + detalle técnico del error
                string msg = "Ocurrió un error al procesar el pago. Detalle: " + ex.Message;

                // Escapar el texto para que no rompa el JavaScript
                msg = HttpUtility.JavaScriptStringEncode(msg);

                // Mandar SweetAlert
                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "swalErrorExcepcion",
                    $"warningsalert('{msg}');",
                    true
                );
            }

        }

        protected void GridPagoLevantamiento_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Obtenemos el valor de CLAVE_PAGO
                var clavePago = DataBinder.Eval(e.Row.DataItem, "CLAVE_PAGO")?.ToString();

                // Obtenemos la etiqueta del TemplateField
                var lblDescripcion = (Label)e.Row.FindControl("LblDescripcion");

                // Asignamos la descripción según el valor de CLAVE_PAGO
                Dictionary<string, string> descripciones = new Dictionary<string, string>
                {
                    { "43060501", "De 0.00 a 2,000.00 m²" },
                    { "43060502", "De 2,000.01 a 4,000.00 m²" },
                    { "43060503", "De 4,000.01 a 6,000.00 m²" },
                    { "43060504", "De 6,000.01 a 10,000.00 m²" },
                    { "43060505", "De 1-00-01 a 3-00-00 hectáreas" },
                    { "43060506", "De 3-00-01 a 6-00-00 hectáreas" },
                    { "43060507", "De 6-00-01 a 10-00-00 hectáreas" },
                    { "43060508", "De 10-00-01 a 20-00-00 hectáreas" },
                    { "43060509", "De 20-00-01 a 30-00-00 hectáreas" },
                    { "43060510", "De 30-00-01 a 40-00-00 hectáreas" },
                    { "43060511", "De 40-00-01 a 60-00-00 hectáreas" },
                    { "43060512", "De 60-00-01 a 100-00-00 hectáreas" },
                    { "43060513", "De 100-00-01 a 150-00-00 hectáreas" },
                    { "43060514", "De 150-00-01 a 200-00-00 hectáreas" },
                    { "43060515", "De 200-00-01 a 300-00-00 hectáreas" },
                    { "43060516", "De 300-00-01 a 400-00-00 hectáreas" },
                    { "43060517", "De 400-00-01 a 600-00-00 hectáreas" },
                    { "43060518", "Superiores a 600-00-00 hectáreas" },
                    { "43060519", "De 0.00 a 2,000.00 m²" },
                    { "43060520", "De 2,000.01 a 4,000.00 m²" },
                    { "43060521", "De 4,000.01 a 6,000.00 m²" },
                    { "43060522", "De 6,000.01 a 10,000.00 m²" },
                    { "43060523", "De 1-00-01 a 3-00-00 hectáreas" },
                    { "43060524", "De 3-00-01 a 6-00-00 hectáreas" },
                    { "43060525", "De 6-00-01 a 10-00-00 hectáreas" },
                    { "43060526", "De 10-00-01 a 20-00-00 hectáreas" },
                    { "43060527", "De 20-00-01 a 30-00-00 hectáreas" },
                    { "43060528", "De 30-00-01 a 40-00-00 hectáreas" },
                    { "43060529", "De 40-00-01 a 60-00-00 hectáreas"},
                    { "43060530", "De 60-00-01 a 100-00-00 hectáreas" },
                    { "43060531", "De 100-00-01 a 150-00-00 hectáreas" },
                    { "43060532", "De 150-00-01 a 200-00-00 hectáreas"  },
                    { "43060533", "De 200-00-01 a 300-00-00 hectáreas" },
                    { "43060534", "De 300-00-01 a 400-00-00 hectáreas" },
                    { "43060535", "De 400-00-01 a 600-00-00 hectáreas" },
                    { "43060536", "Superiores a 600-00-00 hectáreas"}
                };

                // Verificar si la clave existe en el diccionario
                if (descripciones.TryGetValue(clavePago, out string descripcion))
                {
                    lblDescripcion.Text = descripcion;
                }
                else
                {
                    lblDescripcion.Text = "DESCRIPCIÓN NO DEFINIDA";
                }
            }
        }
    } 
}