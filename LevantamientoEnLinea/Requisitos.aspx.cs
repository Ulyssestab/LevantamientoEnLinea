using LevantamientoEnLinea.Clases;
using LevantamientoEnLinea.DataModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class Requisitos : System.Web.UI.Page
    {
        Clase ws = new Clase();
        D_EnvioCorreo cp = new D_EnvioCorreo();
        EncriptadorSHA1 Decrypt = new EncriptadorSHA1();

        public static string CorreoElectronicoReq { get; set; }
        string ServidorIP = ConfigurationManager.AppSettings["IPServidor"];
        string NombreServidor = System.Configuration.ConfigurationManager.AppSettings["NombreServidor"];


        protected void Page_Load(object sender, EventArgs e)
        {
            string[] requisitos = new string[0];
            string VAR_UrlFormato = Session["urlFormatoSolicitudExp"] as string;
            string VAR_UrlPoderNotarial = Session["urlPoderNotarialExp"] as string;
            List<Volante> VAR_CertificadoLibertad = Session["Certificados"] as List<Volante>;
            string VAR_RFCoCURP = Session["identidadGlb"] as string;
            string VAR_UrlINE = Session["urlINESolicitante"] as string;
            string Certificado = Session["CertificadoSeleccionado"] as string;
            string Inscripcion = Session["InscripcionSeleccionada"] as string;
            string FormatoNota = string.Empty;
            if (!IsPostBack)
            {

                /*Buscar si la url tiene parametros*/
                HttpContext context = HttpContext.Current;

                if (context != null)
                {

                    // Obtener la URL actual
                    string url = context.Request.Url.ToString();
                    Uri uri = new Uri(url);
                    var queryParams = HttpUtility.ParseQueryString(uri.Query);
                    string ClaveCatastral = queryParams["clave"];
                    if (!string.IsNullOrEmpty(ClaveCatastral))
                    {
                        /*Viene de un Rechazo*/
                        Txt_ClaveCatastral.Text = ClaveCatastral;

                        SIS_TRACAT_SOLICITUD_LEVANTAMIENTO levantamiento = ws.BuscarTramite(ClaveCatastral);
                        string Nombre = levantamiento.SOLICITANTE;
                        string correo = levantamiento.CORREOELECTRONICO;
                        string Tipo = levantamiento.TIPO_SOLICITANTE;
                        string Nota = levantamiento.OBSERVACION_RECHAZO;
                        string DocsRechazados = levantamiento.DOCUMENTOS_RECHAZADOS;
                        bool Subdivision = (bool)levantamiento.SUBDIVISION;
                        if (Nota != null)
                        {
                            if (Nota.Contains("<br>"))
                            {
                                FormatoNota = Nota.Replace("<br>", ", ");
                            }
                            else
                            {
                                FormatoNota = Nota;
                            }

                        }

                        Div_NotaRechazo.Style["display"] = "block";
                        Div_TipoSolicitante.Style["display"] = "block";
                        Txt_RechazoTipo.Text = Tipo;
                        Txt_NotaRechazo.Text = FormatoNota;
                        Txt_NombreSolicitante.Text = Nombre;
                        Txt_CorreoElectronico.Text = correo;
                        Div_ReqTipoSolicitate.Visible = false;
                        //Div_ReqImpresion.Visible = false;
                        Div_ReqSubdivision.Visible = false;

                        //DocumentosRechazados(Tipo, DocsRechazados, ClaveCatastral);
                        HabilitarDocumentacion(ClaveCatastral, Subdivision);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup","warningsalert('Aviso:Revisar que el formato de Solicitud de Levantamiento Topográfico tenga firma autógrafa. Revisar que su Certificado de Libertad de Gravamen tenga fecha de expedición no mayor a tres meses');",true);
                        Txt_ClaveCatastral.Text = Session["ClaveCatastralOriginal"] as string;
                        Txt_NombreSolicitante.Text = Session["NombreCompletoSolicitante"] as string;
                        /**/
                        Txt_CorreoElectronico.Text = Session["CorreoElectronicoExp"] as string;

                        if (Txt_CorreoElectronico.Text == "")
                        {
                            Txt_CorreoElectronico.ReadOnly = false;
                        }

                        string VAR_ClaveCatastral = Txt_ClaveCatastral.Text;

                        //DescargarArchivo(urlSolicitud);
                        string VAR_NombreCompletoSolicitante = Txt_NombreSolicitante.Text;
                        /*Se consulta la base de datos para buscar los propietarios*/
                        List<LevantamientoEnLinea.DataModel.SIS_PC_PROPIETARIOS> dblibProp = new List<SIS_PC_PROPIETARIOS>();
                        dblibProp = ws.BuscarPropietarioPredio(VAR_ClaveCatastral);
                        bool VAR_Espropietario = true;
                        foreach (LevantamientoEnLinea.DataModel.SIS_PC_PROPIETARIOS propietario in dblibProp)
                        {
                            string NombreCompletoBD = propietario.NOMBRE_O_RAZON_SOCIAL + " " + propietario.APELLIDO_PATERNO + " " + propietario.APELLIDO_MATERNO;
                            if (NombreCompletoBD == VAR_NombreCompletoSolicitante)
                            {
                                VAR_Espropietario = true;
                            }
                            else
                            {
                                VAR_Espropietario = false;
                            }

                        }

                        if (VAR_RFCoCURP != null)
                        {
                            if (VAR_Espropietario == true && VAR_RFCoCURP.Length == 18)//Es persona Fisica y propietario
                            {
                                if (VAR_UrlINE != null || VAR_UrlINE != "")
                                {
                                    ws.DescargarDocumento(VAR_UrlINE, VAR_ClaveCatastral, "IdentificacionPropietario.pdf");

                                }
                            }
                            if (VAR_Espropietario == true && VAR_RFCoCURP.Length == 13)//Es persona Moral y Propietario
                            {
                                if (VAR_UrlINE != null || VAR_UrlINE != "")
                                {
                                    ws.DescargarDocumento(VAR_UrlINE, VAR_ClaveCatastral, "IdentificacionPropietario.pdf");

                                }
                            }
                            if (VAR_Espropietario == false && VAR_RFCoCURP.Length == 18)//Es persona Fisica y Apoderado
                            {
                                if (VAR_UrlINE != null || VAR_UrlINE == "")
                                {
                                    ws.DescargarDocumento(VAR_UrlINE, VAR_ClaveCatastral, "IdentificacionApoderado.pdf");
                                }
                            }
                            if (VAR_Espropietario == false && VAR_RFCoCURP.Length == 13)// Es persona Moral y Apoderado
                            {
                                if (VAR_UrlINE != null || VAR_UrlINE == "")
                                {
                                    ws.DescargarDocumento(VAR_UrlINE, VAR_ClaveCatastral, "IdentificacionApoderado.pdf");
                                }
                            }


                            /*Descargar Formato*/
                            if (VAR_UrlFormato != "")
                            {
                                ws.DescargarDocumento(VAR_UrlFormato, VAR_ClaveCatastral, "SolicitudLevantamiento.pdf");
                            }
                            /*Descargar Poder Notarial*/
                            if (VAR_UrlPoderNotarial != "")
                            {
                                ws.DescargarDocumento(VAR_UrlFormato, VAR_ClaveCatastral, "PoderNotarial.pdf");
                            }
                            /*Descargar Certificado Libertad de Garavamen*/
                            if (VAR_CertificadoLibertad.Count >= 1)
                            {
                                if (Certificado != "" && Certificado != null)
                                {
                                    ws.DescargarDocumento(Certificado, VAR_ClaveCatastral, "CLG.pdf");
                                }
                                else
                                {
                                    ws.DescargarDocumento(VAR_CertificadoLibertad[0].URL, VAR_ClaveCatastral, "CLG.pdf");
                                }

                            }
                            

                            /*Descargar Inscripcion de */
                            if (Inscripcion != "")
                            {
                                ws.DescargarDocumento(Inscripcion, VAR_ClaveCatastral, "Escritura.pdf");
                            }
                        }
                        ScriptManager.RegisterStartupScript(this, GetType(), "DescargarArchivo", "DescargarArchivo('" + VAR_ClaveCatastral + "');", true);
                    }
                }
            }
        }

        protected void VerDocumentacion_Click(object sender, EventArgs e)
        {
            string ClaveCatastral = Txt_ClaveCatastral.Text;
            ClaveCatastral = Server.UrlEncode(ClaveCatastral);
            LinkButton myButtonVerDocumentacion = sender as LinkButton;
            string DocumentoSeleccionado = string.Empty;
            string TxtSeleccionado = string.Empty;
            string script = string.Empty;
            bool Subdivision = false;
            string TipoSeleccionado = Cbo_ListaTipoSolicitante.SelectedItem.Value;
            string TxtTipoSeleccionado = Txt_RechazoTipo.Text;

            string Rechazo = Txt_NotaRechazo.Text;
            HandlerDocumento handlerdoc = new HandlerDocumento();

            /*Si es rechazo*/
            /*Buscar si la url tiene parametros*/
            HttpContext context = HttpContext.Current;

            if (context != null)
            {

                // Obtener la URL actual
                string url = context.Request.Url.ToString();
                Uri uri = new Uri(url);
                var queryParams = HttpUtility.ParseQueryString(uri.Query);
                ClaveCatastral = queryParams["clave"];
                if (!string.IsNullOrEmpty(ClaveCatastral))
                {

                    SIS_TRACAT_SOLICITUD_LEVANTAMIENTO levantamiento = ws.BuscarTramite(ClaveCatastral);
                    Subdivision = (bool)levantamiento.SUBDIVISION;
                }
                else
                {
                    ClaveCatastral = Txt_ClaveCatastral.Text;
                    if (Rbt_Subdivision_Si.Checked)
                    {
                        Subdivision = true;
                    }
                    else
                    {
                        Subdivision = false;
                    }
                }
            }

            if (myButtonVerDocumentacion != null)
            {
                string rowIndexRechazar = myButtonVerDocumentacion.CommandArgument;
                int convertVerDocumentacion = Convert.ToInt32(rowIndexRechazar);
                if (convertVerDocumentacion > 9)
                {
                    convertVerDocumentacion = convertVerDocumentacion - 10;
                }

                DocumentoSeleccionado = GridRevision.Rows[convertVerDocumentacion].Cells[0].Text;
                TxtSeleccionado = HttpUtility.HtmlDecode(GridRevision.Rows[convertVerDocumentacion].Cells[1].Text);




                handlerdoc.DocumentoHandler(ServidorIP, ClaveCatastral, NombreServidor, false, DocumentoSeleccionado, this);

                if (TipoSeleccionado != "0")
                {
                    handlerdoc.ProcesarDocumentoSeleccionado(DocumentoSeleccionado, TipoSeleccionado);
                }
                else
                {
                    if (TxtSeleccionado.Contains("Solicitud"))
                    {
                        DocumentoSeleccionado = "1";
                    }
                    if (TxtSeleccionado.Contains("Escritura"))
                    {
                        DocumentoSeleccionado = "2";
                    }
                    if (TxtSeleccionado.Contains("Sentencia"))
                    {
                        DocumentoSeleccionado = "3";
                    }
                    if (TxtSeleccionado.Contains("Gravamen"))
                    {
                        DocumentoSeleccionado = "4";
                    }
                    if (TxtSeleccionado.Contains("Predial"))
                    {
                        DocumentoSeleccionado = "5";
                    }
                    if (TxtSeleccionado.Contains("Albacea"))
                    {
                        DocumentoSeleccionado = "8";
                    }
                    if (TxtSeleccionado.Contains("Croquis"))
                    {
                        DocumentoSeleccionado = "7";
                    }
                    if (TxtSeleccionado.Contains("Poder"))
                    {
                        DocumentoSeleccionado = "10";
                    }
                    if (TxtSeleccionado.Contains("Subdivisión"))
                    {
                        DocumentoSeleccionado = "15";
                    }
                    if (TxtSeleccionado.Contains("Propietario"))
                    {
                        DocumentoSeleccionado = "6";
                    }
                    if (TxtSeleccionado.Contains("Apoderado"))
                    {
                        DocumentoSeleccionado = "9";
                    }
                    if (TxtSeleccionado.Contains("Constitutiva"))
                    {
                        DocumentoSeleccionado = "11";
                    }
                    if (TxtSeleccionado.Contains("Designado"))
                    {
                        DocumentoSeleccionado = "12";
                    }
                    if (TxtSeleccionado.Contains("Escrito"))
                    {
                        DocumentoSeleccionado = "13";
                    }
                    if (TxtSeleccionado.Contains("Representante"))
                    {
                        DocumentoSeleccionado = "14";
                    }
                    handlerdoc.ProcesarDocumentoSeleccionadoTxt(DocumentoSeleccionado, TxtTipoSeleccionado);
                }

            }
        }

        protected void SubirDocumentacion_Click(object sender, EventArgs e)
        {
            string ClaveCatastral = Txt_ClaveCatastral.Text;
            string TipoSeleccionado = Cbo_ListaTipoSolicitante.SelectedValue;
            string Txt_TipoSeleccionado = Txt_RechazoTipo.Text;
            LinkButton myButtonVerDocumentacion = sender as LinkButton;
            string DocumentoSeleccionado = string.Empty;
            string TxtSeleccionado = string.Empty;
            Handler handler = new Handler();
            if (myButtonVerDocumentacion != null)
            {
                string rowIndexRechazar = myButtonVerDocumentacion.CommandArgument;
                int convertVerDocumentacion = Convert.ToInt32(rowIndexRechazar);

                DocumentoSeleccionado = GridRevision.Rows[convertVerDocumentacion].Cells[0].Text;
                TxtSeleccionado = HttpUtility.HtmlDecode(GridRevision.Rows[convertVerDocumentacion].Cells[1].Text);



                handler.DocumentoHandler(ServidorIP, ClaveCatastral, NombreServidor, false, DocumentoSeleccionado, this);
                if (TipoSeleccionado != "0")
                {
                    handler.ProcesarDocumentoSeleccionado(DocumentoSeleccionado, TipoSeleccionado);
                }
                else
                {
                    if (TxtSeleccionado.Contains("Solicitud"))
                    {
                        DocumentoSeleccionado = "1";
                    }
                    if (TxtSeleccionado.Contains("Escritura"))
                    {
                        DocumentoSeleccionado = "2";
                    }
                    if (TxtSeleccionado.Contains("Sentencia"))
                    {
                        DocumentoSeleccionado = "3";
                    }
                    if (TxtSeleccionado.Contains("Gravamen"))
                    {
                        DocumentoSeleccionado = "4";
                    }
                    if (TxtSeleccionado.Contains("Predial"))
                    {
                        DocumentoSeleccionado = "5";
                    }
                    if (TxtSeleccionado.Contains("Albacea"))
                    {
                        DocumentoSeleccionado = "8";
                    }
                    if (TxtSeleccionado.Contains("Croquis"))
                    {
                        DocumentoSeleccionado = "7";
                    }
                    if (TxtSeleccionado.Contains("Poder"))
                    {
                        DocumentoSeleccionado = "10";
                    }
                    if (TxtSeleccionado.Contains("Subdivisión"))
                    {
                        DocumentoSeleccionado = "15";
                    }
                    if (TxtSeleccionado.Contains("Propietario"))
                    {
                        DocumentoSeleccionado = "6";
                    }
                    if (TxtSeleccionado.Contains("Apoderado"))
                    {
                        DocumentoSeleccionado = "9";
                    }
                    if (TxtSeleccionado.Contains("Constitutiva"))
                    {
                        DocumentoSeleccionado = "11";
                    }
                    if (TxtSeleccionado.Contains("Designado"))
                    {
                        DocumentoSeleccionado = "12";
                    }
                    if (TxtSeleccionado.Contains("Escrito"))
                    {
                        DocumentoSeleccionado = "13";
                    }
                    if (TxtSeleccionado.Contains("Representante"))
                    {
                        DocumentoSeleccionado = "14";
                    }
                    handler.ProcesarDocumentoSeleccionadoTxt(DocumentoSeleccionado, Txt_TipoSeleccionado);
                }


            }



        }

        protected void EliminarDocumentacion_Click(object sender, EventArgs e)
        {
            string ClaveCatastral = string.Empty;
            LinkButton myButtonVerDocumentacion = sender as LinkButton;
            string DocumentoSeleccionado = string.Empty;
            string TxtSeleccionado = string.Empty;
            string script = string.Empty;
            string TipoSolicitante = Cbo_ListaTipoSolicitante.SelectedValue;
            string TxtSolicitante = Txt_RechazoTipo.Text;
            bool Subdivision = false;
            HandlerEliminar handlerEliminar = new HandlerEliminar();

            /*Si es rechazo*/
            /*Buscar si la url tiene parametros*/
            HttpContext context = HttpContext.Current;

            if (context != null)
            {

                ClaveCatastral = (context?.Request?.QueryString["clave"] ?? Txt_ClaveCatastral.Text)?.Trim();

                SIS_TRACAT_SOLICITUD_LEVANTAMIENTO levantamiento = null;
                if (!string.IsNullOrWhiteSpace(ClaveCatastral))
                {
                    levantamiento = ws.BuscarTramite(ClaveCatastral);
                }

                // Si levantamiento.SUBDIVISION es bool?, toma ese valor; si no hay, usa el radio
                bool subdivision = levantamiento?.SUBDIVISION ?? Rbt_Subdivision_Si.Checked;
            }



            if (myButtonVerDocumentacion != null)
            {
                string rowIndexRechazar = myButtonVerDocumentacion.CommandArgument;
                int convertVerDocumentacion = Convert.ToInt32(rowIndexRechazar);
                if (convertVerDocumentacion > 9)
                {
                    convertVerDocumentacion = convertVerDocumentacion - 10;
                }

                DocumentoSeleccionado = GridRevision.Rows[convertVerDocumentacion].Cells[0].Text;
                TxtSeleccionado = HttpUtility.HtmlDecode(GridRevision.Rows[convertVerDocumentacion].Cells[1].Text);


                handlerEliminar.DocumentoEliminarHandler(ServidorIP, ClaveCatastral, NombreServidor, false, DocumentoSeleccionado, this);

                if (TipoSolicitante != "0")
                {
                    handlerEliminar.ProcesarDocumentoSeleccionado(DocumentoSeleccionado, TipoSolicitante);
                }
                else
                {
                    if (TxtSeleccionado.Contains("Solicitud"))
                    {
                        DocumentoSeleccionado = "1";
                    }
                    if (TxtSeleccionado.Contains("Escritura"))
                    {
                        DocumentoSeleccionado = "2";
                    }
                    if (TxtSeleccionado.Contains("Sentencia"))
                    {
                        DocumentoSeleccionado = "3";
                    }
                    if (TxtSeleccionado.Contains("Gravamen"))
                    {
                        DocumentoSeleccionado = "4";
                    }
                    if (TxtSeleccionado.Contains("Predial"))
                    {
                        DocumentoSeleccionado = "5";
                    }
                    if (TxtSeleccionado.Contains("Albacea"))
                    {
                        DocumentoSeleccionado = "8";
                    }
                    if (TxtSeleccionado.Contains("Croquis"))
                    {
                        DocumentoSeleccionado = "7";
                    }
                    if (TxtSeleccionado.Contains("Poder"))
                    {
                        DocumentoSeleccionado = "10";
                    }
                    if (TxtSeleccionado.Contains("Subdivisión"))
                    {
                        DocumentoSeleccionado = "15";
                    }
                    if (TxtSeleccionado.Contains("Propietario"))
                    {
                        DocumentoSeleccionado = "6";
                    }
                    if (TxtSeleccionado.Contains("Apoderado"))
                    {
                        DocumentoSeleccionado = "9";
                    }
                    if (TxtSeleccionado.Contains("Constitutiva"))
                    {
                        DocumentoSeleccionado = "11";
                    }
                    if (TxtSeleccionado.Contains("Designado"))
                    {
                        DocumentoSeleccionado = "12";
                    }
                    if (TxtSeleccionado.Contains("Escrito"))
                    {
                        DocumentoSeleccionado = "13";
                    }
                    if (TxtSeleccionado.Contains("Representante"))
                    {
                        DocumentoSeleccionado = "14";
                    }
                    handlerEliminar.ProcesarDocumentoSeleccionadoTxt(DocumentoSeleccionado, TipoSolicitante);
                }
            }
            RefrescarBandeja();
        }

        protected void Cbo_ListaTipoSolicitante_SelectedIndexChanged(object sender, EventArgs e)
        {
            string VAR_ClaveCatastral = Txt_ClaveCatastral.Text;
            string valorSeleccionado = Cbo_ListaTipoSolicitante.SelectedValue;
            string VAR_SeleccionadoSubdivision = string.Empty;
            bool Subdivision = false;

            if (Rbt_Subdivision_Si.Checked)
            {
                Subdivision = true;
            }
            else
            {
                Subdivision = false;
            }



            string[] requisitos = new string[0];
            string[] urls = new string[0];

            /*ALBACEA*/
            if (valorSeleccionado == "1" && Subdivision == false)
            {
                // Ruta original del archivo PDF
                string rutaOriginal = @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveCatastral + "\\IdentificacionApoderado.pdf";

                // Nuevo nombre para el archivo PDF
                string nuevoNombre = @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveCatastral + "\\IdentificacionPropietario.pdf";

                try
                {
                    // Verificamos si el archivo original existe
                    if (File.Exists(rutaOriginal))
                    {
                        // Usamos el método Move para cambiar el nombre del archivo
                        File.Move(rutaOriginal, nuevoNombre);

                    }

                }
                catch (Exception Ex)
                {

                }
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

            };
            }
            /*APODERADO PERSONA FISICA*/
            if (valorSeleccionado == "2" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

            };
            }
            /*APODERADO PERSONA MORAL*/
            if (valorSeleccionado == "3" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

            };
            }
            /*APODERADO ALBACEA*/
            if (valorSeleccionado == "4" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

            };
            }
            /*PROPIETARIO PERSONA FISICA */
            if (valorSeleccionado == "5" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

            };
            }
            /*PROPIETARIO PERSONA MORAL*/
            if (valorSeleccionado == "6" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

            };
            }
            /*NOTARIA*/
            if (valorSeleccionado == "7" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que realiza tramite y entrega de puntos fisicos",
                "Escrito de motivo de solicitud",
                "Croquis"
                };
                urls = new string[]
             {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf"


            };

            }
            /*DEPENDENCIAS*/
            if(valorSeleccionado == "8" && Subdivision == false)
            {
                requisitos = new string[]{
                    "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Copia de Identificación de Propietario en caso de no ser un bien municipal ",
                

                };
                urls = new string[]
                 {
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf"
                

                };
            }

            if (valorSeleccionado == "1" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

            };
            }
            /*APODERADO PERSONA FISICA*/
            if (valorSeleccionado == "2" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                 "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};
            }
            /*APODERADO PERSONA MORAL*/
            if (valorSeleccionado == "3" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};
            }
            /*APODERADO ALBACEA*/
            if (valorSeleccionado == "4" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };

                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

};

            }
            /*PROPIETARIO PERSONA FISICA */
            if (valorSeleccionado == "5" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};

            }
            /*PROPIETARIO PERSONA MORAL*/
            if (valorSeleccionado == "6" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión",
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};

            }
            /*NOTARIA*/
            if (valorSeleccionado == "7" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que realiza tramite y entrega de puntos fisicos",
                "Escrito de motivo de solicitud",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};

            }
            if (valorSeleccionado == "8" && Subdivision == true)
            {
                requisitos = new string[]{
                    "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Copia de Identificación de Propietario en caso de no ser un bien municipal",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"

                };
                urls = new string[]
                 {
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

                };
            }



            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Estatus");


            for (int i = 0; i < requisitos.Length; i++)
            {
                DataRow row = dt.NewRow();
                row["Id"] = i + 1;
                row["Documento"] = requisitos[i];
                if (File.Exists(urls[i]))
                {
                    row["Estatus"] = "Cargado";
                }
                else
                {
                    row["Estatus"] = "Pendiente";
                }
                dt.Rows.Add(row);
            }

            GridRevision.DataSource = dt;
            GridRevision.DataBind();

        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string ClaveCatastral = Txt_ClaveCatastral.Text;
            //string Archivo = Txt_Archivo.Text;
            string miValor = Session["NombreDocumento"] as string;

            HandlerGuardar handlerGuardar = new HandlerGuardar(ServidorIP, ClaveCatastral, this.Page);

            handlerGuardar.ProcesarDocumentoSeleccionado(miValor, fileUpload);



            RefrescarBandeja();


        }

        protected void Btn_EnviarSolicitud_Click(object sender, EventArgs e)
        {

            string CorreoElectronico = Txt_CorreoElectronico.Text;
            CorreoElectronicoReq = CorreoElectronico;
            string cuentacatastro = Txt_ClaveCatastral.Text;
            
            string nombreSolicitante = Txt_NombreSolicitante.Text;
            
            SIS_TRACAT_SOLICITUD_LEVANTAMIENTO Tramite = ws.BuscarTramite(cuentacatastro);
            string FechaNacimiento = Session["FechaNacimientoExp"] as string;
            int selectedIndex = Cbo_ListaTipoSolicitante.SelectedIndex;
            string TipoSolicitante = Cbo_ListaTipoSolicitante.Items[selectedIndex].Text;
            /*Variables*/
            bool containsNumber = false;
            string documentosrechazados = string.Empty;
            string FechaExpedicionCLG = string.Empty;
            int tipoPersona=0;
            string identidad = string.Empty;
            string idtramite = string.Empty;
            string cuentaestandar = string.Empty;
            List<Volante> VAR_CertificadoLibertad = new List<Volante>();
            



            bool impresion = false;
            bool Subdivision = false;
            /*Si es rechazo*/
            /*Buscar si la url tiene parametros*/
            HttpContext context = HttpContext.Current;

            if (context != null)
            {

                // Obtener la URL actual
                string url = context.Request.Url.ToString();
                Uri uri = new Uri(url);
                var queryParams = HttpUtility.ParseQueryString(uri.Query);
                cuentacatastro = queryParams["clave"];
                if (!string.IsNullOrEmpty(cuentacatastro))
                {

                    SIS_TRACAT_SOLICITUD_LEVANTAMIENTO levantamiento = ws.BuscarTramite(cuentacatastro);
                    Subdivision = (bool)levantamiento.SUBDIVISION;
                    Session["tipoGlb"] = levantamiento.TIPOPERSONA;
                    Session["identidadGlb"] =levantamiento.IDENTIDAD;
                    Session["tramiteGlb"] =levantamiento.IDPORTALTRAMITE;
                }
                else
                {
                    cuentacatastro = Txt_ClaveCatastral.Text;
                    tipoPersona = (int)Session["tipoGlb"];
                    identidad = Session["identidadGlb"] as string;
                    idtramite = Session["tramiteGlb"] as string;
                    cuentaestandar = Session["ClaveCatastralEstandar"] as string;
                    VAR_CertificadoLibertad = Session["Certificados"] as List<Volante>;
                    if (VAR_CertificadoLibertad.Count > 0 && Hf_FechaExpedicion.Value == "")
                    {
                        FechaExpedicionCLG = VAR_CertificadoLibertad[0].Expedicion;
                    }
                    else
                    {
                        FechaExpedicionCLG = Hf_FechaExpedicion.Value;
                    }
                    if (Rbt_Subdivision_Si.Checked)
                    {
                        Subdivision = true;
                    }
                    else
                    {
                        Subdivision = false;
                    }
                }
            }

            if (Tramite != null)
            {
                documentosrechazados = Tramite.DOCUMENTOS_RECHAZADOS;
                containsNumber = documentosrechazados.Any(char.IsDigit);
            }


            /*es el primer ingreso */
            if (documentosrechazados == null || documentosrechazados == "")
            {
                if (TipoSolicitante != "SELECCIONE...")
                {
                    if (Tramite != null && Tramite.ESTATUS_TRAMITE == "RECHAZADO")
                    {
                        /*Actualiza otra vez a Revision Catastro*/
                        ws.actualizarestatus(cuentacatastro);
                        ws.InsertarBitacoraLevantamientoActualizacion(cuentacatastro, cuentaestandar);
                        //cp.EnvioCorreoLevantamiento(CorreoElectronico, cuentacatastro);
                        cp.EnvioCorreoExpedienteDigital(nombreSolicitante, CorreoElectronico, cuentacatastro);
                        Response.Redirect("SolicitudIngresada.aspx");
                    }
                    else
                    {
                        /*Realizar Validacion de Documentos*/

                        if (TipoSolicitante == "ALBACEA")
                        {
                            List<string> filestocheckAlbacea = new List<string>
                        {
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Sentencia.pdf",
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionAlbacea.pdf",
                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf"
                        };
                            if (Subdivision == true)
                            {
                                filestocheckAlbacea.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                            }
                            bool allFilesExist = true;
                            foreach (string file in filestocheckAlbacea)
                            {
                                if (!File.Exists(file))
                                {
                                    allFilesExist = false;
                                }
                            }

                            if (allFilesExist)
                            {
                                FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG,Subdivision);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                            }

                        }
                        else
                        {
                            if (TipoSolicitante == "APODERADO PERSONA FISICA")
                            {
                                List<string> filestocheckApoderadoPersonaFisica = new List<string>
                            {
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionPropietario.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionApoderado.pdf",
                                @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\PoderNotarial.pdf"
                            };
                                if (Subdivision == true)
                                {
                                    filestocheckApoderadoPersonaFisica.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                }
                                bool allFilesExist = true;
                                foreach (string file in filestocheckApoderadoPersonaFisica)
                                {
                                    if (!File.Exists(file))
                                    {
                                        allFilesExist = false;
                                    }
                                }

                                if (allFilesExist)
                                {
                                    FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                }
                            }
                            else
                            {
                                if (TipoSolicitante == "APODERADO PERSONA MORAL")
                                {
                                    List<string> filestocheckApoderadoPersonaMoral = new List<string>
                               {
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionRepresentante.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\ActaConstitutiva.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionApoderado.pdf",
                                    @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\PoderNotarial.pdf"
                                };
                                    if (Subdivision == true)
                                    {
                                        filestocheckApoderadoPersonaMoral.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                    }

                                    bool allFilesExist = true;
                                    foreach (string file in filestocheckApoderadoPersonaMoral)
                                    {
                                        if (!File.Exists(file))
                                        {
                                            allFilesExist = false;
                                        }
                                    }

                                    if (allFilesExist)
                                    {
                                        FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                    }
                                }
                                else
                                {
                                    if (TipoSolicitante == "APODERADO ALBACEA")
                                    {
                                        List<string> filestocheckApoderadoAlbacea = new List<string>
                                      {
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Sentencia.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionAlbacea.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionApoderado.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\PoderNotarial.pdf"
                                        };
                                        if (Subdivision == true)
                                        {
                                            filestocheckApoderadoAlbacea.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                        }


                                        bool allFilesExist = true;
                                        foreach (string file in filestocheckApoderadoAlbacea)
                                        {
                                            if (!File.Exists(file))
                                            {
                                                allFilesExist = false;
                                            }
                                        }

                                        if (allFilesExist)
                                        {
                                            FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                        }
                                        else
                                        {
                                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                        }
                                    }
                                    else
                                    {
                                        if (TipoSolicitante == "PROPIETARIO PERSONA FISICA")
                                        {
                                            List<string> filestocheckPropietarioPersonaFisica = new List<string>
                                      {
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionPropietario.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf"
                                        };
                                            if (Subdivision == true)
                                            {
                                                filestocheckPropietarioPersonaFisica.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                            }
                                            bool allFilesExist = true;
                                            foreach (string file in filestocheckPropietarioPersonaFisica)
                                            {
                                                if (!File.Exists(file))
                                                {
                                                    allFilesExist = false;
                                                }
                                            }

                                            if (allFilesExist)
                                            {
                                                FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                            }
                                            else
                                            {
                                                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                            }
                                        }
                                        else
                                        {
                                            if (TipoSolicitante == "PROPIETARIO PERSONA MORAL")
                                            {
                                                List<string> filestocheckPropietarioPersonaMoral = new List<string>
                                            {
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionRepresentante.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\ActaConstitutiva.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf"
                                            };
                                                if (Subdivision == true)
                                                {
                                                    filestocheckPropietarioPersonaMoral.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                                }

                                                bool allFilesExist = true;
                                                foreach (string file in filestocheckPropietarioPersonaMoral)
                                                {
                                                    if (!File.Exists(file))
                                                    {
                                                        allFilesExist = false;
                                                    }
                                                }

                                                if (allFilesExist)
                                                {
                                                    FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                                }
                                                else
                                                {
                                                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                                }
                                            }
                                            else
                                            {
                                                if (TipoSolicitante == "NOTARIA")
                                                {
                                                    List<string> filestocheckNotaria = new List<string>
                                            {
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\SolicitudLevantamiento.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Predial.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\IdentificacionDesignado.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escrito.pdf",
                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Croquis.pdf"
                                            };
                                                    if (Subdivision == true)
                                                    {
                                                        filestocheckNotaria.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                                    }

                                                    bool allFilesExist = true;
                                                    foreach (string file in filestocheckNotaria)
                                                    {
                                                        if (!File.Exists(file))
                                                        {
                                                            allFilesExist = false;
                                                        }
                                                    }

                                                    if (allFilesExist)
                                                    {
                                                        FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                                    }
                                                    else
                                                    {
                                                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                                    }
                                                }
                                                else
                                                {
                                                    if(TipoSolicitante == "DEPENDENCIAS")
                                                    {
                                                        List<string> filestocheckNotaria = new List<string>
                                                        {
                                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escrito.pdf",
                                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Escritura.pdf",
                                                            @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\CLG.pdf"

                                                        };
                                                        if (Subdivision == true)
                                                        {
                                                            filestocheckNotaria.Add(@"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + cuentacatastro + "\\Subdivision.pdf");
                                                        }

                                                        bool allFilesExist = true;
                                                        foreach (string file in filestocheckNotaria)
                                                        {
                                                            if (!File.Exists(file))
                                                            {
                                                                allFilesExist = false;
                                                            }
                                                        }

                                                        if (allFilesExist)
                                                        {
                                                            FlujoTramite(cuentacatastro, nombreSolicitante, CorreoElectronico, tipoPersona, identidad, idtramite, FechaNacimiento, TipoSolicitante, impresion, cuentaestandar, FechaExpedicionCLG, Subdivision);
                                                        }
                                                        else
                                                        {
                                                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Falta cargar por lo menos un documento.');", true);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Seleccione un Tipo de Solicitante');", true);
                }
            }
            else
            {
                /*tiene un rechazo individualizado*/
                if (containsNumber)
                {
                    /*rechazo individializado*/
                    if (Hf_FechaExpedicion.Value != "")
                    {
                        string FechaExpedicionrechazo = Hf_FechaExpedicion.Value;
                        DateTime fecha = DateTime.ParseExact(FechaExpedicionrechazo, "yyyy-MM-dd", null);
                        string resultado = fecha.ToString("dd/MM/yyyy");
                        DateTime FechaActual = DateTime.Now;
                        int dias = 0;
                        if (DateTime.TryParseExact(resultado, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaConvertidarechazo))
                        {
                            TimeSpan diferencia = FechaActual - fechaConvertidarechazo;
                            dias = diferencia.Days;
                        }
                        ws.ActualizarEstatusVigenciaCLG(cuentacatastro);
                        ws.InsertarVigenciaCLG(cuentacatastro, FechaActual, "", Tramite.FOLIO_REAL, dias);
                    }

                    ws.actualizarestatus(cuentacatastro);
                    ws.ActualizarEstatusExpediente(Tramite.TIPOPERSONA, Tramite.IDENTIDAD, Tramite.IDPORTALTRAMITE, cuentacatastro, this);
                    ws.InsertarBitacoraLevantamientoActualizacion(cuentacatastro, cuentaestandar);
                    //cp.EnvioCorreoLevantamiento(CorreoElectronico, cuentacatastro);
                    cp.EnvioCorreoExpedienteDigital(nombreSolicitante, CorreoElectronico, cuentacatastro);
                    Response.Redirect("SolicitudIngresada.aspx");
                }
                else
                {
                    
                    /*rechazo general*/
                    if (Hf_FechaExpedicion.Value != "")
                    {
                        string FechaExpedicionrechazo = Hf_FechaExpedicion.Value;
                        DateTime FechaActual = DateTime.Now;
                        int dias = 0;
                        if (DateTime.TryParseExact(FechaExpedicionrechazo, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaConvertidarechazo))
                        {
                            TimeSpan diferencia = FechaActual - fechaConvertidarechazo;
                            dias = diferencia.Days;
                        }
                        ws.ActualizarEstatusVigenciaCLG(cuentacatastro);
                        ws.InsertarVigenciaCLG(cuentacatastro, fechaConvertidarechazo, "", Tramite.FOLIO_REAL, dias);
                    }
                    ws.actualizarestatus(cuentacatastro);
                    ws.ActualizarEstatusExpediente(Tramite.TIPOPERSONA, Tramite.IDENTIDAD, Tramite.IDPORTALTRAMITE, cuentacatastro, this);
                    ws.InsertarBitacoraLevantamientoActualizacion(cuentacatastro, cuentaestandar);
                    //cp.EnvioCorreoLevantamiento(CorreoElectronico, cuentacatastro);
                    cp.EnvioCorreoExpedienteDigital(nombreSolicitante, CorreoElectronico, cuentacatastro);
                    Response.Redirect("SolicitudIngresada.aspx");
                }
            }
        }

        public void RefrescarBandeja()
        {
            /*Checar si es de rechazo*/
            /*Buscar si la url tiene parametros*/
            HttpContext context = HttpContext.Current;

            if (context != null)
            {
                // Obtener la URL actual
                string url = context.Request.Url.ToString();
                Uri uri = new Uri(url);
                var queryParams = HttpUtility.ParseQueryString(uri.Query);
                string ClaveCatastral = queryParams["clave"];
                if (!string.IsNullOrEmpty(ClaveCatastral))
                {
                    SIS_TRACAT_SOLICITUD_LEVANTAMIENTO levantamiento = ws.BuscarTramite(ClaveCatastral);
                    string Nombre = levantamiento.SOLICITANTE;
                    string correo = levantamiento.CORREOELECTRONICO;
                    string Tipo = levantamiento.TIPO_SOLICITANTE;
                    string Nota = levantamiento.OBSERVACION_RECHAZO;
                    string DocsRechazados = levantamiento.DOCUMENTOS_RECHAZADOS;
                    bool subdivision = (bool)levantamiento.SUBDIVISION;
                    //DocumentosRechazados(Tipo, DocsRechazados, ClaveCatastral);
                    HabilitarDocumentacion(ClaveCatastral, subdivision);
                }
                else
                {
                    string VAR_ClaveCatastral = Txt_ClaveCatastral.Text;
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Id");
                    dt.Columns.Add("Documento");
                    dt.Columns.Add("Estatus");
                    string valorSeleccionado = Cbo_ListaTipoSolicitante.SelectedValue;
                    string[] requisitos = new string[0];
                    string[] urls = new string[0];

                    bool Subdivision = false;

                    if (Rbt_Subdivision_Si.Checked)
                    {
                        Subdivision = true;
                    }
                    else
                    {
                        Subdivision = false;
                    }

                    /*ALBACEA*/
                    if (valorSeleccionado == "1" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión",
                };

                        urls = new string[]
                    {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionAlbacea.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

                    };
                    }
                    /*APODERADO PERSONA FISICA*/
                    if (valorSeleccionado == "2" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                        urls = new string[]
                    {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

                    };
                    }
                    /*APODERADO PERSONA MORAL*/
                    if (valorSeleccionado == "3" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"


                   };
                    }
                    /*APODERADO ALBACEA*/
                    if (valorSeleccionado == "4" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión",
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionAlbacea.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf",

                   };
                    }
                    /*PROPIETARIO PERSONA FISICA */
                    if (valorSeleccionado == "5" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
                   };
                    }
                    /*PROPIETARIO PERSONA MORAL*/
                    if (valorSeleccionado == "6" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial del Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

                   };
                    }
                    /*NOTARIA*/
                    if (valorSeleccionado == "7" && Subdivision == true)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que entrega los puntos",
                "Escrito Motivo de solicitud",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionDesignado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

                   };
                    }

                    /*DEPENDENCIAS*/
                    if (valorSeleccionado == "8" && Subdivision == true)
                    {
                        requisitos = new string[]{
                            "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                            "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                            "Copia fotostática simple del Certificado de Libertad o Existencia de Gravámenes con una fecha de expedición no mayor a tres meses, expedido por la Dirección General del Registro Público de la Propiedad",
                            "Copia de Identificación de Propietario en caso de no ser un bien municipal ",
                            "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                            };

                        urls = new string[]
                        {
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
                        };
                    }

                    /*ALBACEA*/
                    if (valorSeleccionado == "1" && Subdivision == false)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionAlbacea.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

                   };
                    }
                    /*APODERADO PERSONA FISICA*/
                    if (valorSeleccionado == "2" && Subdivision == false)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

                   };
                    }
                    /*APODERADO PERSONA MORAL*/
                    if (valorSeleccionado == "3" && Subdivision == false)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial del Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

                   };
                    }
                    /*APODERADO ALBACEA*/
                    if (valorSeleccionado == "4" && Subdivision == false)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionAlbacea.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

                   };
                    }
                    /*PROPIETARIO PERSONA FISICA */
                    if (valorSeleccionado == "5" && Subdivision == false)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

                   };
                    }
                    /*PROPIETARIO PERSONA MORAL*/
                    if (valorSeleccionado == "6" && Subdivision == false)
                    {
                        requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial del Representante Legal",
                "Acta Constitutiva",
                "Croquis"
                };
                        urls = new string[]
                   {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf"

                   };
                    }
                    /*NOTARIA*/
                    if (valorSeleccionado == "7" && Subdivision == false)
                    {
                        requisitos = new string[]{
                            "Solicitud de Levantamiento",
                            "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                            "Copia Fotostatica simple del Certificado libertad de Gravamen",
                            "Recibo Predial",
                            "Identificación Oficial de Persona que entrega los puntos",
                            "Escrito Motivo de solicitud",
                            "Croquis"
                            };
                        urls = new string[]
                        {
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionDesignado.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

                        };
                    }
                    /*DEPENDENCIAS*/
                    if(valorSeleccionado == "8" && Subdivision == false)
                    {
                        requisitos = new string[]{
                            "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                            "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                            "Copia fotostática simple del Certificado de Libertad o Existencia de Gravámenes con una fecha de expedición no mayor a tres meses, expedido por la Dirección General del Registro Público de la Propiedad",
                            "Copia de Identificación de Propietario en caso de no ser un bien municipal "
                            };

                        urls = new string[]
                        {
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                            @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                            
                        };
                    }


                    for (int i = 0; i < requisitos.Length; i++)
                    {
                        DataRow row = dt.NewRow();
                        row["Id"] = i + 1;
                        row["Documento"] = requisitos[i];
                        if (File.Exists(urls[i]))
                        {
                            row["Estatus"] = "Cargado";
                        }
                        else
                        {
                            row["Estatus"] = "Pendiente";
                        }

                        dt.Rows.Add(row);
                    }

                    GridRevision.DataSource = dt;
                    GridRevision.DataBind();
                }
            }
        }

        protected void GridRevision_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Encuentra el valor del estatus en la fila actual
                string estatus = DataBinder.Eval(e.Row.DataItem, "ESTATUS").ToString();

                // Encuentra el control BoundField para el estatus
                TableCell cellEstatus = e.Row.Cells[2]; // El índice puede variar según el orden de las columnas

                // Aplica el estilo condicional basado en el valor del estatus
                if (estatus == "Cargado")
                {
                    cellEstatus.CssClass = "TextoListadoDocumentos text-center font-weight-bold text-success";
                }
                else
                {
                    cellEstatus.CssClass = "TextoListadoDocumentos text-center font-weight-bold text-danger";
                }
            }
        }

        protected void Rbt_Subdivision_Si_CheckedChanged(object sender, EventArgs e)
        {
            string VAR_CuentaOriginal = Txt_ClaveCatastral.Text;
            string valorSeleccionado = Cbo_ListaTipoSolicitante.SelectedValue;
            string[] requisitos = new string[0];
            string[] urls = new string[0];
            /*ALBACEA*/
            if (valorSeleccionado == "1")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                 "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión",
                };

                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"

                };
            }
            /*APODERADO PERSONA FISICA*/
            if (valorSeleccionado == "2")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                 "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                };
            }
            /*APODERADO PERSONA MORAL*/
            if (valorSeleccionado == "3")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Oficial de Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\ActaConstitutiva.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf",

                };
            }
            /*APODERADO ALBACEA*/
            if (valorSeleccionado == "4")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                };
            }
            /*PROPIETARIO PERSONA FISICA */
            if (valorSeleccionado == "5")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };

                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                };
            }
            /*PROPIETARIO PERSONA MORAL*/
            if (valorSeleccionado == "6")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionRepresentante.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\ActaConstitutiva.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                };
            }
            /*NOTARIA*/
            if (valorSeleccionado == "7")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que realiza tramite y entrega de puntos fisicos",
                "Escrito de motivo de solicitud",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionDesignado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                      @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                };
            }
            /*DEPENDENCIAS*/
            if (valorSeleccionado == "8")
            {
                requisitos = new string[]{
                    "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                    "Copia de Escritura o Título de Propiedad Inscrito en el Registro Público de la Propiedad",
                    "Copia fotostática simple del Certificado de Libertad o Existencia de Gravámenes con una fecha de expedición no mayor a tres meses, expedido por la Dirección General del Registro Público de la Propiedad",
                    "Copia de Identificación de Propietario en caso de no ser un bien municipal",
                    "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                };
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Estatus");

            for (int i = 0; i < requisitos.Length; i++)
            {
                DataRow row = dt.NewRow();
                row["Id"] = i + 1;
                row["Documento"] = requisitos[i];
                if (File.Exists(urls[i]))
                {
                    row["Estatus"] = "Cargado";
                }
                else
                {
                    row["Estatus"] = "Pendiente";
                }

                dt.Rows.Add(row);
            }

            GridRevision.DataSource = dt;
            GridRevision.DataBind();

        }

        protected void Rbt_Subdivision_No_CheckedChanged(object sender, EventArgs e)
        {
            string VAR_CuentaOriginal = Txt_ClaveCatastral.Text;
            string valorSeleccionado = Cbo_ListaTipoSolicitante.SelectedValue;
            string[] requisitos = new string[0];
            string[] urls = new string[0];

            if (valorSeleccionado == "1")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis"
                };

                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf"

                };
            }
            /*APODERADO PERSONA FISICA*/
            if (valorSeleccionado == "2")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf"
                };
            }
            /*APODERADO PERSONA MORAL*/
            if (valorSeleccionado == "3")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\ActaConstitutiva.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf"

                };
            }
            /*APODERADO ALBACEA*/
            if (valorSeleccionado == "4")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf"
                };
            }
            /*PROPIETARIO PERSONA FISICA */
            if (valorSeleccionado == "5")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis"
                };

                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf"
                };
            }
            /*PROPIETARIO PERSONA MORAL*/
            if (valorSeleccionado == "6")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\ActaConstitutiva.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf",
                };
            }
            if (valorSeleccionado == "7")
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que realiza tramite y entrega de puntos fisicos",
                "Escrito de motivo de solicitud",
                "Croquis"
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf"
                };
            }
            if (valorSeleccionado == "8")
            {
                requisitos = new string[]{
                    "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                    "Copia de Escritura o Título de Propiedad Inscrito en el Registro Público de la Propiedad",
                    "Copia fotostática simple del Certificado de Libertad o Existencia de Gravámenes con una fecha de expedición no mayor a tres meses, expedido por la Dirección General del Registro Público de la Propiedad",
                    "Copia de Identificación de Propietario en caso de no ser un bien municipal",
                };
                urls = new string[]
                {
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf"
                };
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Estatus");

            for (int i = 0; i < requisitos.Length; i++)
            {
                DataRow row = dt.NewRow();
                row["Id"] = i + 1;
                row["Documento"] = requisitos[i];
                if (File.Exists(urls[i]))
                {
                    row["Estatus"] = "Cargado";
                }
                else
                {
                    row["Estatus"] = "Pendiente";
                }

                dt.Rows.Add(row);
            }

            GridRevision.DataSource = dt;
            GridRevision.DataBind();
        }
        public void DocumentosRechazados(string TipoSolicitante, string docsRechazados, string VAR_CuentaOriginal)
        {
            List<string> Listrequisitos = new List<string>();
            List<string> ListUrl = new List<string>();

            if (docsRechazados.Contains("SOLICITUD"))
            {
                Listrequisitos.AddRange(new string[]{
                    "Solicitud de Levantamiento"
                });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\SolicitudLevantamiento.pdf"
                });

            }
            if (docsRechazados.Contains("ESCRITURA"))
            {
                Listrequisitos.AddRange(new string[]
                {
                    "Copia de Escritura inscrita en el Registro Público de la Propiedad"
                });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escritura.pdf"
                });
            }
            if (docsRechazados.Contains("SUBDIVISION"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Subdivision.pdf"
                });
            }
            if (docsRechazados.Contains("SENTENCIA"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Sentencia de Adjudicación con nombramiento de Albacea"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Sentencia.pdf"
                });
            }
            if (docsRechazados.Contains("CLG"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Copia Fotostatica simple del Certificado libertad de Gravamen"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\CLG.pdf"
                });
            }

            if (docsRechazados.Contains("PREDIAL"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Recibo Predial"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Predial.pdf"
                });
            }
            if (docsRechazados.Contains("PROPIETARIO"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Identificación Oficial del Propietario"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionPropietario.pdf"
                });
            }
            if (docsRechazados.Contains("CROQUIS"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Croquis"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Croquis.pdf"
                });
            }
            if (docsRechazados.Contains("APODERADO"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Identificación Apoderado"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf"
                });
            }
            if (docsRechazados.Contains("PODER"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Poder Notarial"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\PoderNotarial.pdf"
                });
            }
            if (docsRechazados.Contains("CONSTITUTIVA"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Acta Consitutiva"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\ActaConstitutiva.pdf"
                        });
            }
            if (docsRechazados.Contains("ALBACEA"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Identificación Albacea"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionAlbacea.pdf"
                });
            }
            if (docsRechazados.Contains("REPRESENTANTE"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Identificación Apoderado"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionApoderado.pdf"
                });
            }
            if (docsRechazados.Contains("ESCRITO"))
            {
                Listrequisitos.AddRange(new string[]
               {
                                "Escrito de motivo de solicitud"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\Escrito.pdf"
                        });
            }
            if (docsRechazados.Contains("DESIGNADO"))
            {
                Listrequisitos.AddRange(new string[]
               {
                    "Identificación Persona Designada"
               });

                ListUrl.AddRange(new string[]{
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_CuentaOriginal+"\\IdentificacionDesignado.pdf"
                });
            }


            string[] Requisitos = Listrequisitos.ToArray();
            string[] urls = ListUrl.ToArray();

            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Estatus");


            for (int i = 0; i < Requisitos.Length; i++)
            {
                DataRow row = dt.NewRow();
                row["Id"] = i + 1;
                row["Documento"] = Requisitos[i];
                if (File.Exists(urls[i]))
                {
                    row["Estatus"] = "Cargado";
                }
                else
                {
                    row["Estatus"] = "Pendiente";
                }
                dt.Rows.Add(row);
            }

            GridRevision.DataSource = dt;
            GridRevision.DataBind();
        }

        public void FlujoTramite(string cuentacatastro, string nombreSolicitante, string CorreoElectronico, int tipoPersona, string identidad, string idtramite, string FechaNacimiento, string TipoSolicitante, bool impresion, string cuentaestandar, string FechaExpedicion, bool subdivision)
        {
            string VAR_NombreCompletoSolicitante = string.Empty;
            string VAR_NombreSolicitante = string.Empty;
            string VAR_PrimerApellidoSolicitante = string.Empty;
            string VAR_SegundoApellidoSolicitante = string.Empty;
            string VAR_CalleSolicitante = string.Empty;
            string VAR_NumeroExteriorSolicitante = string.Empty;
            string VAR_NumeroInteriorSolicitante = string.Empty;
            string VAR_ColoniaSolicitante = string.Empty;
            string VAR_LocalidadSolicitante = string.Empty;
            string VAR_MunicipioSolicitante = string.Empty;
            string VAR_CodigoPostalSolicitante = string.Empty;
            string VAR_CURPSolicitante = string.Empty;
            string VAR_RFCSolicitante = string.Empty;
            string VAR_Solicitante = string.Empty;
            string VAR_Motivo = string.Empty;
            DateTime FechaActual = DateTime.Now;
            int dias = 0;
            if (DateTime.TryParseExact(FechaExpedicion, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaConvertida))
            {
                TimeSpan diferencia = FechaActual - fechaConvertida;
                dias = diferencia.Days;
            }

            if (identidad != null)/*Si se realizo consulta al expediente obtener los datos del solicitante desde el expediente si no desde el formulario*/
            {
                /*Datos del Solicitante*/
                string VAR_DesencriptarNombreCompleto = Request.Cookies["VerificacionExpedienteLevantamiento"]["nombreCompletoExpediente"];
                VAR_NombreCompletoSolicitante = Decrypt.DecryptData(VAR_DesencriptarNombreCompleto);

                string VAR_DesencriptarNombre = Request.Cookies["VerificacionExpedienteLevantamiento"]["nombreExpediente"];
                VAR_NombreSolicitante = Decrypt.DecryptData(VAR_DesencriptarNombre);

                string VAR_DesencriptarPrimerApellido = Request.Cookies["VerificacionExpedienteLevantamiento"]["primerapellidoExpediente"];
                VAR_PrimerApellidoSolicitante = Decrypt.DecryptData(VAR_DesencriptarPrimerApellido);

                string VAR_DesencriptarSegundoApellido = Request.Cookies["VerificacionExpedienteLevantamiento"]["segundoapellidoExpediente"];
                VAR_SegundoApellidoSolicitante = Decrypt.DecryptData(VAR_DesencriptarSegundoApellido);

                string VAR_DesencriptarCalleExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["calleExpediente"];
                VAR_CalleSolicitante = Decrypt.DecryptData(VAR_DesencriptarCalleExpediente);

                string VAR_DesencriptarNumeroExteriorExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["numeroExteriorExpediente"];
                VAR_NumeroExteriorSolicitante = Decrypt.DecryptData(VAR_DesencriptarNumeroExteriorExpediente);

                string VAR_DesencriptarNumeroInteriorExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["numeroInteriorExpediente"];
                VAR_NumeroInteriorSolicitante = Decrypt.DecryptData(VAR_DesencriptarNumeroInteriorExpediente);

                string VAR_DesencriptarColoniaExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["coloniaExpediente"];
                VAR_ColoniaSolicitante = Decrypt.DecryptData(VAR_DesencriptarColoniaExpediente);

                string VAR_DesencriptarCodigoPostalExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["CodigoPostalExpediente"];
                VAR_CodigoPostalSolicitante = Decrypt.DecryptData(VAR_DesencriptarCodigoPostalExpediente);

                string VAR_DesencriptarLocalidadExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["localidadExpediente"];
                VAR_LocalidadSolicitante = Decrypt.DecryptData(VAR_DesencriptarLocalidadExpediente);

                string VAR_DesencriptarMunicipioExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["municipioExpediente"];
                VAR_MunicipioSolicitante = Decrypt.DecryptData(VAR_DesencriptarMunicipioExpediente);

                string VAR_DesencriptarCURPExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["CURPExpediente"];
                VAR_CURPSolicitante = Decrypt.DecryptData(VAR_DesencriptarCURPExpediente);

                string VAR_DesencriptarRFCExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["RFCExpediente"];
                VAR_RFCSolicitante = Decrypt.DecryptData(VAR_DesencriptarRFCExpediente);
            }
            else
            {
                string VAR_DesencriptarNombreCompleto = Request.Cookies["FormularioSolicitudLevantamiento"]["nombreCompletoFormulario"];
                VAR_NombreCompletoSolicitante = Decrypt.DecryptData(VAR_DesencriptarNombreCompleto);

                string VAR_DesencriptarNombre = Request.Cookies["FormularioSolicitudLevantamiento"]["nombreFormulario"];
                VAR_NombreSolicitante = Decrypt.DecryptData(VAR_DesencriptarNombre);

                string VAR_DesencriptarPrimerApellido = Request.Cookies["FormularioSolicitudLevantamiento"]["primerapellidoFormulario"];
                VAR_PrimerApellidoSolicitante = Decrypt.DecryptData(VAR_DesencriptarPrimerApellido);

                string VAR_DesencriptarSegundoApellido = Request.Cookies["FormularioSolicitudLevantamiento"]["segundoapellidoFormulario"];
                VAR_SegundoApellidoSolicitante = Decrypt.DecryptData(VAR_DesencriptarSegundoApellido);

                string VAR_DesencriptarLocalidadExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["localidadExpediente"];
                VAR_LocalidadSolicitante = Decrypt.DecryptData(VAR_DesencriptarLocalidadExpediente);

                string VAR_DesencriptarMunicipioExpediente = Request.Cookies["VerificacionExpedienteLevantamiento"]["municipioExpediente"];
                VAR_MunicipioSolicitante = Decrypt.DecryptData(VAR_DesencriptarMunicipioExpediente);

                string VAR_DesencriptarCalleExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["calleFormulario"];
                VAR_CalleSolicitante = Decrypt.DecryptData(VAR_DesencriptarCalleExpediente);

                string VAR_DesencriptarNumeroExteriorExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["numeroExteriorFormulario"];
                VAR_NumeroExteriorSolicitante = Decrypt.DecryptData(VAR_DesencriptarNumeroExteriorExpediente);

                string VAR_DesencriptarNumeroInteriorExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["numeroInteriorFormulario"];
                VAR_NumeroInteriorSolicitante = Decrypt.DecryptData(VAR_DesencriptarNumeroInteriorExpediente);

                string VAR_DesencriptarColoniaExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["coloniaFormulario"];
                VAR_ColoniaSolicitante = Decrypt.DecryptData(VAR_DesencriptarColoniaExpediente);

                string VAR_DesencriptarCodigoPostalExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["CodigoPostalFormulario"];
                VAR_CodigoPostalSolicitante = Decrypt.DecryptData(VAR_DesencriptarCodigoPostalExpediente);

                string VAR_DesencriptarCURPExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["CURPFormulario"];
                VAR_CURPSolicitante = Decrypt.DecryptData(VAR_DesencriptarCURPExpediente);

                string VAR_DesencriptarRFCExpediente = Request.Cookies["FormularioSolicitudLevantamiento"]["RFCFormulario"];
                VAR_RFCSolicitante = Decrypt.DecryptData(VAR_DesencriptarRFCExpediente);

                string VAR_DesencriptarSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["Solicitante"];
                VAR_Solicitante = Decrypt.DecryptData(VAR_DesencriptarSolicitante);

                string VAR_DesencriptarMotivo = Request.Cookies["FormularioSolicitudLevantamiento"]["Motivo"];
                VAR_Motivo = Decrypt.DecryptData(VAR_DesencriptarMotivo);
            }


            /*Datos del Predio*/
            string VAR_DesencriptarTelefonoPropietario = Request.Cookies["FormularioSolicitudLevantamiento"]["TelefonoPropietario"];
            string VAR_TelefonoPropietario = Decrypt.DecryptData(VAR_DesencriptarTelefonoPropietario);

            string VAR_DesncriptarTelefonoSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["TelefonoApoderado"];
            string VAR_TelefonoSolicitante = Decrypt.DecryptData(VAR_DesncriptarTelefonoSolicitante);

            string VAR_DesencriptarCallePredio = Request.Cookies["FormularioSolicitudLevantamiento"]["CallePredio"];
            string VAR_CallePredio = Decrypt.DecryptData(VAR_DesencriptarCallePredio);

            string VAR_DesencriptarNumeroExteriorPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["NumeroExteriorPredio"];
            string VAR_NumeroExteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroExteriorPredio);

            string VAR_DesencriptarNumeroInteriorPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["NumeroInteriorPredio"];
            string VAR_NumeroInteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroInteriorPredio);

            string VAR_DesencriptarFraccionamientoPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["FraccionamientoPredio"];
            string VAR_AsentamientoPredio = Decrypt.DecryptData(VAR_DesencriptarFraccionamientoPredio);

            string VAR_DesencriptarLocalidadPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["LocalidadPredio"];
            string VAR_LocalidadPredio = Decrypt.DecryptData(VAR_DesencriptarLocalidadPredio);

            string VAR_DesencriptarMunicipioPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["MunicipioPredio"];
            string VAR_MunicipioPredio = Decrypt.DecryptData(VAR_DesencriptarMunicipioPredio);

            string VAR_DesencriptarFolioRealPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["FolioRealPredio"];
            string VAR_FolioRealPredio = Decrypt.DecryptData(VAR_DesencriptarFolioRealPredio);

            string VAR_DesencriptarCoordenadaXPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["CoordenadaX"];
            string VAR_CoordenadaX = Decrypt.DecryptData(VAR_DesencriptarCoordenadaXPredio);

            string VAR_DesencriptarCoordenadaYPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["CoordenadaY"];
            string VAR_CoordenadaY = Decrypt.DecryptData(VAR_DesencriptarCoordenadaYPredio);

            string VAR_DesencriptarSuperficiePredio = Request.Cookies["FormularioSolicitudLevantamiento"]["SuperficiePredio"];
            string VAR_SuperficiePredio = Decrypt.DecryptData(VAR_DesencriptarSuperficiePredio);

            string VAR_DesencriptarSuperficieEscritura = Request.Cookies["FormularioSolicitudLevantamiento"]["SuperficieEscritura"];
            string VAR_SuperficieEscritura = Decrypt.DecryptData(VAR_DesencriptarSuperficieEscritura);

            string VAR_DesencriptarFichaAnterior = Request.Cookies["FormularioSolicitudLevantamiento"]["FichaAnterior"];
            string VAR_FichaAnterior = Decrypt.DecryptData(VAR_DesencriptarFichaAnterior);

            string VAR_DesencriptarCodigoPostal = Request.Cookies["FormularioSolicitudLevantamiento"]["CodigoPostal"];
            string VAR_CodigoPostalPredio = Decrypt.DecryptData(VAR_DesencriptarCodigoPostal);

            /*Insertar registro Tabla SIS_TRACAT_SOLICITUD_LEVANTAMIENTO*/
            ws.InsertarSolicitudLevantamientoFormulario(cuentacatastro, nombreSolicitante, CorreoElectronico, VAR_CalleSolicitante, VAR_NumeroExteriorSolicitante, VAR_NumeroInteriorSolicitante, VAR_ColoniaSolicitante, VAR_LocalidadSolicitante, VAR_MunicipioSolicitante, VAR_TelefonoPropietario, VAR_TelefonoSolicitante, VAR_CallePredio, VAR_NumeroExteriorPredio, VAR_NumeroInteriorPredio, VAR_AsentamientoPredio, VAR_LocalidadPredio, VAR_MunicipioPredio, VAR_FolioRealPredio, VAR_CoordenadaX, VAR_CoordenadaY, VAR_SuperficiePredio, VAR_FichaAnterior, tipoPersona.ToString(), identidad, idtramite, FechaNacimiento, TipoSolicitante, VAR_CodigoPostalSolicitante, VAR_CodigoPostalPredio, VAR_Solicitante, VAR_Motivo, impresion, VAR_SuperficieEscritura, VAR_CURPSolicitante,VAR_RFCSolicitante, subdivision);
            /*Inserta registro en la tabla SIS_TRACAT_LTC_MOVIMIENTOS*/
            ws.InsertarBitacoraLevantamiento(cuentacatastro, cuentaestandar);
            /*Crear una ficha temporal*/
            FICHATEMPLEVANTAMIENTO ObjetoFichaTemp = ws.ConsultarTablaFichaTemporal();
            string FichaTemp = ObjetoFichaTemp.FICHA;
            string Ficha = ws.IncremetarFicha(FichaTemp);
            /*Insertar la Ficha Temporal en la Tabla FICHATEMPLEVANTAMIENTO*/
            ws.InsertarFichaTemporal(cuentacatastro, Ficha);
            /*Insertar registro en la Tabla Seguimiento */
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 5, "SOLICITUD DE LEVANTAMIENTO TOPOGRÁFICO", "Normal", "", 20, 1, 1224);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 2, "REVISION DE DOCUMENTOS", "Normal", "", 20, 2, 5303);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "RECIBO DE PAGO", "Normal", "", 20, 3, 5304);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "FICHA LEVANTAMIENTO", "Normal", "", 20, 4, 5305);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "ASIGNACION A TOPOGRAFO", "Normal", "", 20, 5, 5306);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "AGENDAR CITA", "Normal", "", 20, 6, 5307);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "INSPECCION FICHA", "Normal", "", 20, 7, 5308);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "INTEGRACION", "Normal", "", 20, 8, 5309);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "INVESTIGACION", "Normal", "", 20, 9, 5310);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "GENERACION DE PLANO Y OFICIO", "Normal", "", 20, 10, 5311);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "REVISION ESPECIALISTA", "Normal", "", 20, 11, 5312);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "REVISION JEFATURA", "Normal", "", 20, 12, 5313);
            ws.InsertarSeguimientoLevantamiento(Ficha, 4026, 1, 7, "FIRMA DIRECCION LEVANTAMIENTO", "Normal", "", 20, 13, 5314);
            /*Insertar registro en la tabla Tramite*/
            ws.InsertarTramite(cuentacatastro, cuentaestandar, Ficha);
           
            /*Envia un correo al solicitante*/
            cp.EnvioCorreoExpedienteDigital(nombreSolicitante, CorreoElectronico, cuentacatastro);

            CambiarEstatusRevisionDocumentos(tipoPersona, identidad, idtramite);

            Response.Redirect("SolicitudIngresada.aspx");
        }

        private void DescargarArchivo(string url)
        {
            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AppendHeader("Content-Disposition", "attachment; filename=SolicitudLevantamiento");

            using (System.Net.WebClient client = new System.Net.WebClient())
            {
                try
                {
                    // Descargar el archivo y escribirlo en la respuesta
                    byte[] buffer = client.DownloadData(url);
                    Response.BinaryWrite(buffer);
                    Response.Flush();
                    Response.End();
                }
                catch (Exception ex)
                {
                    Response.Write("Error al descargar el archivo: " + ex.Message);
                }
            }
        }

        protected void CambiarEstatusRevisionDocumentos(int tipoExp, string identidadExp, string tramite)
        {

            string TokenExp = ConfigurationManager.AppSettings["TokenManager"];
            int pagina = 0;
            string IdArchivo = string.Empty;
            string FechaExpedicion = string.Empty;
            string Folio = string.Empty;

            // Crear un cliente HTTP
            string UrlExpVal = ConfigurationManager.AppSettings["UrlWebServiceRespuesta"];
            var request = (HttpWebRequest)WebRequest.Create(UrlExpVal);

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            //Configurar los datos de la peticion
            var postData = new StringBuilder();
            postData.Append("Tipopersona=" + tipoExp);
            postData.Append("&Identidad=" + identidadExp);
            postData.Append("&token=" + TokenExp);
            postData.Append("&Tramite=" + tramite);
            postData.Append("&Respuesta=" + "SU TRAMITE SE ENCUENTRA EN REVISION POR PERSONAL DE LA DIRECCION GENERAL DEL INSTITUTO CATASTRAL");
            postData.Append("&Estatus=" + 4);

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
                    ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Error en el Expediente Digital, contacte con soporte.');", true);
                }

            }
            catch (Exception Exv)
            {

            }
        }

        protected void Btn_GuardarCLG_Click(object sender, EventArgs e)
        {
            //string VAR_DesencriptarFolioRealPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["FolioRealPredio"];
            //string VAR_FolioRealPredio = Decrypt.DecryptData(VAR_DesencriptarFolioRealPredio);
            DateTime fechaActual = DateTime.Now;
            string ClaveCatastral = Txt_ClaveCatastral.Text;
            //string Archivo = Txt_Archivo.Text;
            string valorFecha = Hf_FechaExpedicion.Value;
            DateTime fechaValor = DateTime.ParseExact(valorFecha, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            TimeSpan diferencia = fechaActual - fechaValor;
            int diasTranscurridos = (int)diferencia.TotalDays;
            string miValor = Session["NombreDocumento"] as string;
            string NumVolante = Txt_VolanteCLGModal.Text;

            /*Consultar Historial CLG*/
            HISTORIAL_CLG CLG =  ws.ConsultarVigenciaCLG(ClaveCatastral);
            if(CLG != null)
            {
                ws.ActualizarEstatusVigenciaCLG(ClaveCatastral);
            }
            ws.InsertarVigenciaCLG(ClaveCatastral, fechaValor, NumVolante, "", diasTranscurridos);
            HandlerGuardar handlerGuardar = new HandlerGuardar(ServidorIP, ClaveCatastral, this.Page);
            handlerGuardar.ProcesarDocumentoSeleccionado(miValor, fileUploadCLG);
            

            RefrescarBandeja();
        }

        public void HabilitarDocumentacion(string VAR_ClaveCatastral,bool Subdivision)
        {
            string[] requisitos = new string[0];
            string[] urls = new string[0];
            string valorSeleccionado = Txt_RechazoTipo.Text;
            
            /*ALBACEA*/
            if (valorSeleccionado == "ALBACEA" && Subdivision == false)
            {
                // Ruta original del archivo PDF
                string rutaOriginal = @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveCatastral + "\\IdentificacionApoderado.pdf";

                // Nuevo nombre para el archivo PDF
                string nuevoNombre = @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + VAR_ClaveCatastral + "\\IdentificacionPropietario.pdf";

                try
                {
                    // Verificamos si el archivo original existe
                    if (File.Exists(rutaOriginal))
                    {
                        // Usamos el método Move para cambiar el nombre del archivo
                        File.Move(rutaOriginal, nuevoNombre);

                    }

                }
                catch (Exception Ex)
                {

                }
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

            };
            }
            /*APODERADO PERSONA FISICA*/
            if (valorSeleccionado == "APODERADO PERSONA FISICA" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

            };
            }
            /*APODERADO PERSONA MORAL*/
            if (valorSeleccionado == "APODERADO PERSONA MORAL" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

            };
            }
            /*APODERADO ALBACEA*/
            if (valorSeleccionado == "APODERADO ALBACEA" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",

            };
            }
            /*PROPIETARIO PERSONA FISICA */
            if (valorSeleccionado == "PROPIETARIO PERSONA FISICA" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

            };
            }
            /*PROPIETARIO PERSONA MORAL*/
            if (valorSeleccionado == "PROPIETARIO PERSONA MORAL" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionRepresentante.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",

            };
            }
            /*NOTARIA*/
            if (valorSeleccionado == "NOTARIA" && Subdivision == false)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que realiza tramite y entrega de puntos fisicos",
                "Escrito de motivo de solicitud",
                "Croquis"
                };
                urls = new string[]
             {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf"


            };

            }
            /*DEPENDENCIAS*/
            if (valorSeleccionado == "DEPENDENCIAS" && Subdivision == false)
            {
                requisitos = new string[]{
                    "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Copia de Identificación de Propietario en caso de no ser un bien municipal ",


                };
                urls = new string[]
                 {
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf"


                };
            }

            if (valorSeleccionado == "ALBACEA" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
            {
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

            };
            }
            /*APODERADO PERSONA FISICA*/
            if (valorSeleccionado == "APODERADO PERSONA FISICA" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                 "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};
            }
            /*APODERADO PERSONA MORAL*/
            if (valorSeleccionado == "APODERADO PERSONA MORAL" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};
            }
            /*APODERADO ALBACEA*/
            if (valorSeleccionado == "APODERADO ALBACEA" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Sentencia de Adjudicación con nombramiento de Albacea",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Albacea",
                "Croquis",
                "Identificación Apoderado",
                "Poder Notarial",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };

                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Sentencia.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionApoderado.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\PoderNotarial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

};

            }
            /*PROPIETARIO PERSONA FISICA */
            if (valorSeleccionado == "PROPIETARIO PERSONA FISICA" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Propietario",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};

            }
            /*PROPIETARIO PERSONA MORAL*/
            if (valorSeleccionado == "PROPIETARIO PERSONA MORAL" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Representante Legal",
                "Acta Constitutiva",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión",
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\ActaConstitutiva.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                 @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};

            }
            /*NOTARIA*/
            if (valorSeleccionado == "NOTARIA" && Subdivision == true)
            {
                requisitos = new string[]{
                "Solicitud de Levantamiento",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Recibo Predial",
                "Identificación Oficial de Persona que realiza tramite y entrega de puntos fisicos",
                "Escrito de motivo de solicitud",
                "Croquis",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"
                };
                urls = new string[]
{
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\SolicitudLevantamiento.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Predial.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Croquis.pdf",
                @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"
};

            }
            if (valorSeleccionado == "DEPENDENCIAS" && Subdivision == true)
            {
                requisitos = new string[]{
                    "Escrito dirigido al Director General Del Instituto Catastral, en el que indique y justifique el motivo de solicitud de Levantamiento Topográfico Catastral así como datos generales del predio (clave catastral, ubicación, superficie).",
                "Copia de Escritura inscrita en el Registro Público de la Propiedad",
                "Copia Fotostatica simple del Certificado libertad de Gravamen",
                "Copia de Identificación de Propietario en caso de no ser un bien municipal",
                "Copia de Subdivisión Protocolizada, en caso si el Predio deriva de subdivisión"

                };
                urls = new string[]
                 {
                     @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escrito.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Escritura.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\CLG.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\IdentificacionPropietario.pdf",
                    @"\\"+ ServidorIP +"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\"+VAR_ClaveCatastral+"\\Subdivision.pdf"

                };
            }



            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Estatus");


            for (int i = 0; i < requisitos.Length; i++)
            {
                DataRow row = dt.NewRow();
                row["Id"] = i + 1;
                row["Documento"] = requisitos[i];
                if (File.Exists(urls[i]))
                {
                    row["Estatus"] = "Cargado";
                }
                else
                {
                    row["Estatus"] = "Pendiente";
                }
                dt.Rows.Add(row);
            }

            GridRevision.DataSource = dt;
            GridRevision.DataBind();
        }



    }
}
