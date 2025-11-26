using LevantamientoEnLinea.Clases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class SeleccionarDocumento : System.Web.UI.Page
    {
        private EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        Clase ws = new Clase();

        protected void Page_Load(object sender, EventArgs e)
        {
            List<Volante> pdfInscripciones = Session["Inscripciones"] as List<Volante>;
            List<Volante> pdfCertificado = Session["Certificados"] as List<Volante>;
            string ClaveCatastralOriginal = Session["ClaveCatastralOriginal"] as string;
            string FolioReal = Session["FolioReal"] as string;
            if (!IsPostBack)
            {
                //string VAR_DesencriptarFolioRealPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["FolioRealPredio"];
                //string VAR_FolioRealPredio = Decrypt.DecryptData(VAR_DesencriptarFolioRealPredio);
                Txt_ClaveCatastral.Text = ClaveCatastralOriginal;
                Txt_FolioReal.Text = FolioReal;
                //int pdfurltam = pdfInscripciones.Count();
                //List<string> volantes = new List<string>();
                //int x = 1;

                //foreach (var obj in pdfInscripciones)
                //{
                //    // Convertir objeto JSON a string JSON
                //    string json = JsonConvert.SerializeObject(obj);

                //    // Deserializar string JSON a objeto anónimo
                //    var data = JsonConvert.DeserializeAnonymousType(json, new { urlInscripcion = "", foliodescripcion = "" });

                //    // Agregar folio a la lista de folios
                //    volantes.Add(data.foliodescripcion);
                //}

                Ddl_SeleccionarInscripcion.DataSource = pdfInscripciones;
                Ddl_SeleccionarInscripcion.DataTextField = "NumeroVolante";
                Ddl_SeleccionarInscripcion.DataValueField = "URL";
                Ddl_SeleccionarInscripcion.DataBind();

                //Establecer el primre PDF como valor inicial
                //pdfIframe.Attributes["src"] = pdfurl[0];
            }
            
        }

        protected void Btn_SeleccionInscripcion_Click(object sender, EventArgs e)
        {
            string urlseleccionada = Ddl_SeleccionarInscripcion.SelectedValue;
            List<Volante> pdfCertificado = Session["Certificados"] as List<Volante>;
            string InscripcionSeleccionado = "";
            string VAR_CVE_CAT_ORI = Session["ClaveCatastralOriginal"] as string;
            Session["InscripcionSeleccionada"] = urlseleccionada;

            //foreach (var obj in pdfInscripciones)
            //{
            //    string json = JsonConvert.SerializeObject(obj);

            //    var data = JsonConvert.DeserializeAnonymousType(json, new { urlInscripcion = "", foliodescripcion = "" });

            //    //Comparar el folio con el string buscado
            //    if (data.foliodescripcion == urlseleccionada)
            //    {
            //        InscripcionSeleccionado = data.urlInscripcion;
            //    }
            //}
            //string urlInscripcion = PlanosEnLinea.Login.urlCopiaInscripcion;
            if (InscripcionSeleccionado != "")
            {
                //ws.DescargarDocumento(InscripcionSeleccionado, VAR_CVE_CAT_ORI, "CopiaInscripcion.pdf");
                if(pdfCertificado.Count > 1)
                {
                    Response.Redirect("SeleccionarCLG.aspx");
                }
                else
                {
                    Response.Redirect("Requisitos.aspx");
                }
                
            }
            else
            {

            }
        }

        //protected void Ddl_SeleccionarInscripcion_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //Obtener la url seleccionado del DropDownList
        //        string selectedPdfUrl = Ddl_SeleccionarInscripcion.SelectedValue;
        //    //Actualizar la fuente del iframe con el nuevo pdf seleccionado
        //    pdfIframe.Attributes["src"] = selectedPdfUrl;
        //}

        protected void Btn_VerDocumento_Click(object sender, EventArgs e)
        {
            List<Volante> pdfInscripciones = Session["Inscripciones"] as List<Volante>;
            pdfIframe.Visible = true;
            string volanteseleccionada = Ddl_SeleccionarInscripcion.SelectedValue;
            foreach(var obj in pdfInscripciones)
            {
                string json = JsonConvert.SerializeObject(obj);

                var data = JsonConvert.DeserializeAnonymousType(json, new { urlInscripcion ="", foliodescripcion = "" });

                //Comparar el folio con el string buscado
                if(data.foliodescripcion == volanteseleccionada)
                {
                    pdfIframe.Attributes["src"] = data.urlInscripcion;
                }
            }
            
        }

        protected void Ddl_SeleccionarInscripcion_SelectedIndexChanged(object sender, EventArgs e)
        {
            pdfIframe.Visible = false;
        }
    }
}