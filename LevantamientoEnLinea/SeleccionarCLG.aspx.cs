using LevantamientoEnLinea.Clases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class SeleccionarCLG : System.Web.UI.Page
    {
        
        
        

        private EncriptadorSHA1 Decrypt = new EncriptadorSHA1();

        Clase ws = new Clase();
        protected void Page_Load(object sender, EventArgs e)
        {
            string FolioReal = Session["FolioReal"] as string;
            List<Volante> pdfurl = Session["Certificados"] as List<Volante>;
            string ClaveCatastralOriginal = Session["ClaveCatastralOriginal"] as string;
            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Selecciona el Certificado de Libertad de Gravamen que corresponda al predio.');", true);
                Txt_ClaveCatastral.Text = ClaveCatastralOriginal;
                Txt_FolioReal.Text = FolioReal;
                int pdfurltam = pdfurl.Count();
                List<string> volantes = new List<string>();
                int x = 1;

                //for(int i=0; i< pdfurltam; i++)
                //{
                //    volantes.Add(pdfurl[i].ToString());
                //}
                //foreach (var obj in pdfurl)
                //{
                //    //// Convertir objeto JSON a string JSON
                //    //string json = JsonConvert.SerializeObject(obj);

                //    //// Deserializar string JSON a objeto anónimo
                //    //var data = JsonConvert.DeserializeAnonymousType(json, new { urlInscripcion = "", foliodescripcion = "" });

                //    // Agregar folio a la lista de folios
                //    volantes.Add(obj[);
                //}

                Ddl_SeleccionarCLG.DataSource = pdfurl;
                Ddl_SeleccionarCLG.DataTextField = "NumeroVolante";
                Ddl_SeleccionarCLG.DataValueField = "URL";
                Ddl_SeleccionarCLG.DataBind();
            }
        }

        protected void Ddl_SeleccionarCLG_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            pdfIframe.Visible = false;
        }

        protected void Btn_SeleccionCLG_Click(object sender, EventArgs e)
        {
            List<Volante> pdfurl = Session["Certificados"] as List<Volante>;
            DateTime FechaActual = DateTime.Now; 
            string Fecha = string.Empty;
            string Volante = string.Empty;
            string FolioReal = Txt_FolioReal.Text;
            /*Otener el indice Seleccionado*/
            int selectIndex = Ddl_SeleccionarCLG.SelectedIndex;
            if (selectIndex >= 0 && selectIndex < pdfurl.Count)
            {
                // Obtener la fecha del elemento seleccionado
                Fecha = pdfurl[selectIndex].Expedicion;
                Volante = pdfurl[selectIndex].NumeroVolante;
            }
            string VAR_CVE_CAT_ORI = Session["ClaveCatastralOriginal"] as string;
            if (DateTime.TryParseExact(Fecha, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaConvertida))
            {
                TimeSpan diferencia = FechaActual - fechaConvertida;
                int dias = diferencia.Days;

                ws.InsertarVigenciaCLG(VAR_CVE_CAT_ORI, fechaConvertida, Volante, FolioReal, dias);
            }
            else
            {
                
            }

            string urlseleccionada = Ddl_SeleccionarCLG.SelectedValue;

            Session["CertificadoSeleccionado"] = urlseleccionada;
            

            Response.Redirect("Requisitos.aspx");
        }

        protected void Btn_VerDocumento_Click(object sender, EventArgs e)
        {
            pdfIframe.Visible = true;
            string volanteseleccionada = Ddl_SeleccionarCLG.SelectedValue;

            pdfIframe.Attributes["src"] = volanteseleccionada;
            //foreach (var obj in pdfurl)
            //{
            //    string json = JsonConvert.SerializeObject(obj);

            //    var data = JsonConvert.DeserializeAnonymousType(json, new { urlCertificado = "", foliodescripcion = "" });

            //    //Comparar el folio con el string buscado
            //    if (data.foliodescripcion == volanteseleccionada)
            //    {
            //        pdfIframe.Attributes["src"] = data.urlCertificado;
            //    }
            //}
        }
    }
}