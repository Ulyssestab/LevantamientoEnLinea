using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using LevantamientoEnLinea.Clases;

namespace LevantamientoEnLinea.Reportes
{
    public partial class FormularioSolicitudLevantamiento : System.Web.UI.Page
    {
        private EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        protected void Page_Load(object sender, EventArgs e)
        {
            CrearReporte();
            RedirigirWeb();
        }

        public void CrearReporte()
        {
            //Desencriptar varaibles de el formularios
            string VAR_DesencriptarRFC_CURP = Request.Cookies["VerificacionExpedienteLevantamiento"]["credencial"];
            string VAR_rfc_curp = Decrypt.DecryptData(VAR_DesencriptarRFC_CURP);

            string VAR_DesencriptarNombreSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["NombreSolicitante"];
            string VAR_NombreSolicitante = Decrypt.DecryptData(VAR_DesencriptarNombreSolicitante);

            string VAR_DesencriptarApellidoPaternoSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["ApellidoPaternoSolicitante"];
            string VAR_ApellidoPaternoSolicitante = Decrypt.DecryptData(VAR_DesencriptarApellidoPaternoSolicitante);

            string VAR_DesencriptarApellidoMaternoSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["ApellidoMaternoSolicitante"];
            string VAR_ApellidoMaternoSolicitante = Decrypt.DecryptData(VAR_DesencriptarApellidoMaternoSolicitante);

            string VAR_DesencriptarCalleSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["CalleSolicitante"];
            string VAR_CalleSolicitante = Decrypt.DecryptData(VAR_DesencriptarCalleSolicitante);

            string VAR_DesencriptarNumeroExteriorSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["NumeroExteriorSolicitante"];
            string VAR_NumeroExteriorSolicitante = Decrypt.DecryptData(VAR_DesencriptarNumeroExteriorSolicitante);

            string VAR_DesencriptarNumeroInteriorSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["NumeroInteriorSolicitante"];
            string VAR_NumeroInteriorSolicitante = Decrypt.DecryptData(VAR_DesencriptarNumeroInteriorSolicitante);

            string VAR_DesencriptarFraccionamientoSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["FraccionamientoSolicitante"];
            string VAR_FraccionamientoSolicitante = Decrypt.DecryptData(VAR_DesencriptarFraccionamientoSolicitante);

            string VAR_DesencriptarLocalidadSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["LocalidadSolicitante"];
            string VAR_LocalidadSolicitante = Decrypt.DecryptData(VAR_DesencriptarLocalidadSolicitante);

            string VAR_DesencriptarMunicipioSolicitante = Request.Cookies["FormularioSolicitudLevantamiento"]["MunicipioSolicitante"];
            string VAR_MunicipioSolcitante = Decrypt.DecryptData(VAR_DesencriptarMunicipioSolicitante);

            string VAR_DesencriptarTelefonoPropietario = Request.Cookies["FormularioSolicitudLevantamiento"]["TelefonoPropietario"];
            string VAR_TelefonoPropietario = Decrypt.DecryptData(VAR_DesencriptarTelefonoPropietario);

            string VAR_DesencriptarTelefonoApoderado = Request.Cookies["FormularioSolicitudLevantamiento"]["TelefonoApoderado"];
            string VAR_TelefonoApoderado = Decrypt.DecryptData(VAR_DesencriptarTelefonoApoderado);

            string VAR_DesencriptarCallePredio = Request.Cookies["FormularioSolicitudLevantamiento"]["CallePredio"];
            string VAR_CallePredio = Decrypt.DecryptData(VAR_DesencriptarCallePredio);

            //string VAR_DesencriptarNumeroExteriorPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["NumeroExteriorPredio"];
            //string VAR_NumeroExteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroExteriorPredio);

            //string VAR_DesencriptarNumeroInteriorPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["NumeroInteriorPredio"];
            //string VAR_NumeroInteriorPredio = Decrypt.DecryptData(VAR_DesencriptarNumeroInteriorPredio);

            string VAR_DesencriptarFraccionamientoPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["FraccionamientoPredio"];
            string VAR_FraccionamientoPredio = Decrypt.DecryptData(VAR_DesencriptarFraccionamientoPredio);

            string VAR_DesencriptarLocalidadPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["LocalidadPredio"];
            string VAR_LocalidadPredio = Decrypt.DecryptData(VAR_DesencriptarLocalidadPredio);

            string VAR_DesencriptarMunicipioPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["MunicipioPredio"];
            string VAR_MunicipioPredio = Decrypt.DecryptData(VAR_DesencriptarMunicipioPredio);

            string VAR_DesencriptarFolioRealPredio = Request.Cookies["FormularioSolicitudLevantamiento"]["FolioRealPredio"];
            string VAR_FolioRealPredio = Decrypt.DecryptData(VAR_DesencriptarFolioRealPredio);

            string VAR_DesencriptarClaveMunicipio = Request.Cookies["FormularioSolicitudLevantamiento"]["ClaveMunicipio"];
            string VAR_ClaveMunicipio = Decrypt.DecryptData(VAR_DesencriptarClaveMunicipio);

            string VAR_DesencriptarClaveLocalidad = Request.Cookies["FormularioSolicitudLevantamiento"]["ClaveLocalidad"];
            string VAR_ClaveLocalidad = Decrypt.DecryptData(VAR_DesencriptarClaveLocalidad);

            string VAR_DesencriptarClaveSector = Request.Cookies["FormularioSolicitudLevantamiento"]["ClaveSector"];
            string VAR_ClaveSector = Decrypt.DecryptData(VAR_DesencriptarClaveSector);

            string VAR_DesencriptarClaveManzana = Request.Cookies["FormularioSolicitudLevantamiento"]["ClaveManzana"];
            string VAR_ClaveManzana = Decrypt.DecryptData(VAR_DesencriptarClaveManzana);

            string VAR_DesencriptarClaveLote = Request.Cookies["FormularioSolicitudLevantamiento"]["ClaveLote"];
            string VAR_ClaveLote = Decrypt.DecryptData(VAR_DesencriptarClaveLote);

            string VAR_DesencriptarClaveCondominio = Request.Cookies["FormularioSolicitudLevantamiento"]["ClaveCondominio"];
            string VAR_ClaveCondominio = Decrypt.DecryptData(VAR_DesencriptarClaveCondominio);

            string VAR_DesencriptarCoordenadaX = Request.Cookies["FormularioSolicitudLevantamiento"]["CoordenadaX"];
            string VAR_CoordenadaX = Decrypt.DecryptData(VAR_DesencriptarCoordenadaX);

            string VAR_DesencriptarCoordenadaY = Request.Cookies["FormularioSolicitudLevantamiento"]["CoordenadaY"];
            string VAR_CoordenadaY = Decrypt.DecryptData(VAR_DesencriptarCoordenadaY);

            string VAR_DesencriptarSuperficie = Request.Cookies["FormularioSolicitudLevantamiento"]["SuperficiePredio"];
            string VAR_SuperficiePredio = Decrypt.DecryptData(VAR_DesencriptarSuperficie);

            string VAR_DesencriptarFichaAnterior = Request.Cookies["FormularioSolicitudLevantamiento"]["FichaAnterior"];
            string VAR_FichaAnterior = Decrypt.DecryptData(VAR_DesencriptarFichaAnterior);

            //Parametros del documento
            string VAR_Dia = string.Empty;
            string VAR_Mes = string.Empty;
            string VAR_Anio = string.Empty;
            string VAR_CadenaFirma = string.Empty;
            string VAR_CodigoVerificacion = string.Empty;
            string VAR_NombreMes = string.Empty;
            //Llenar variables con datos ingresados
            DateTime FechaActual = DateTime.Now;

            VAR_Dia = FechaActual.Day.ToString();
            VAR_Mes = FechaActual.Month.ToString();
            VAR_Anio = FechaActual.Year.ToString();
            if (VAR_Mes == "1")
            {
                VAR_NombreMes = "Enero";
            }
            if (VAR_Mes == "2")
            {
                VAR_NombreMes = "Febrero";
            }
            if (VAR_Mes == "3")
            {
                VAR_NombreMes = "Marzo";
            }
            if (VAR_Mes == "4")
            {
                VAR_NombreMes = "Abril";
            }
            if (VAR_Mes == "5")
            {
                VAR_NombreMes = "Mayo";
            }
            if (VAR_Mes == "6")
            {
                VAR_NombreMes = "Junio";
            }
            if (VAR_Mes == "7")
            {
                VAR_NombreMes = "Julio";
            }
            if (VAR_Mes == "8")
            {
                VAR_NombreMes = "Agosto";
            }
            if (VAR_Mes == "9")
            {
                VAR_NombreMes = "Septiembre";
            }
            if (VAR_Mes == "10")
            {
                VAR_NombreMes = "Octubre";
            }
            if (VAR_Mes == "11")
            {
                VAR_NombreMes = "Noviembre";
            }
            if (VAR_Mes == "12")
            {
                VAR_NombreMes = "Diciembre";
            }

            string VAR_NombreSolicitanteCompleto = VAR_NombreSolicitante +" "+ VAR_ApellidoPaternoSolicitante +" "+ VAR_ApellidoMaternoSolicitante; 

            ReportDocument reporte = new ReportDocument();
            CrystalReportViewerReporteLevantamiento.ParameterFieldInfo.Clear();
            Reportes.DataSet.DataSet_SolicitudLevantamiento dataset = new Reportes.DataSet.DataSet_SolicitudLevantamiento();
            dataset.Clear();
            reporte.Load(Server.MapPath("SolicitudLevantamiento.rpt").ToString());
            dataset.Tables["SOLICITUD_LEVANTAMIENTO"].Rows.Add(VAR_Dia, VAR_NombreMes, VAR_Anio, VAR_NombreSolicitanteCompleto,VAR_CalleSolicitante,VAR_NumeroExteriorSolicitante,VAR_NumeroInteriorSolicitante,VAR_FraccionamientoSolicitante,VAR_LocalidadSolicitante,VAR_MunicipioSolcitante,VAR_CallePredio,"",VAR_FraccionamientoPredio,VAR_LocalidadPredio,VAR_MunicipioPredio,VAR_FolioRealPredio,VAR_TelefonoPropietario,VAR_TelefonoApoderado,VAR_ClaveMunicipio,VAR_ClaveLocalidad,VAR_ClaveSector,VAR_ClaveManzana,VAR_ClaveLote,VAR_ClaveCondominio,VAR_CoordenadaX,VAR_CoordenadaY,VAR_SuperficiePredio,VAR_FichaAnterior,"","","","");
            reporte.SetDataSource(dataset);

            CrystalReportViewerReporteLevantamiento.RefreshReport();

            CrystalReportViewerReporteLevantamiento.PageZoomFactor = 125;
            CrystalReportViewerReporteLevantamiento.HasCrystalLogo = false;
            CrystalReportViewerReporteLevantamiento.HasGotoPageButton = true;
            CrystalReportViewerReporteLevantamiento.HasRefreshButton = false;
            CrystalReportViewerReporteLevantamiento.HasSearchButton = false;
            CrystalReportViewerReporteLevantamiento.HasDrillUpButton = false;
            CrystalReportViewerReporteLevantamiento.HasToggleGroupTreeButton = false;
            CrystalReportViewerReporteLevantamiento.HasDrilldownTabs = false;
            CrystalReportViewerReporteLevantamiento.HasToggleParameterPanelButton = false;
            CrystalReportViewerReporteLevantamiento.ShowAllPageIds = true;
            CrystalReportViewerReporteLevantamiento.HasPageNavigationButtons = true;
            CrystalReportViewerReporteLevantamiento.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;
            CrystalReportViewerReporteLevantamiento.ReportSource = reporte;

            string rutacompleta = System.IO.Path.Combine("C:\\", "CONSTANCIAS", VAR_rfc_curp);
            //string rutacompleta = @"\\10.1.111.188\\compartida\\LEVANTAMIENTOS\\" + CVE_CAT_ORI + "_ACT"; //Desarrollo
            //string rutacompleta = @"\\192.168.1.104\\irc\\Archivos\\LEVANTAMIENTOS\\" + CVE_CAT_ORI + "_ACT"; //Produccion
            //string rutacompleta = @"\\192.168.1.19\\irc\\CatastroInterno\\archivos";
            if (!System.IO.Directory.Exists(rutacompleta))
            {
                System.IO.Directory.CreateDirectory(rutacompleta);
            }

            reporte.ExportToDisk(ExportFormatType.PortableDocFormat, System.IO.Path.Combine(rutacompleta, VAR_rfc_curp + "_formatoact.pdf"));
        }

        public void RedirigirWeb()
        {
            Response.Redirect("~/Archivos.aspx");
        }
    }
}