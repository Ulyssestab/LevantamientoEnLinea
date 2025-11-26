using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea.Clases
{
    public class HandlerGuardar
    {
        private string ServidorIP;
        private string ClaveCatastral;
        private string NombreServidor;
        private bool Subdivision;
        private string TipoSeleccionado;
        private Page page; // Contexto de la página
        private Dictionary<string, Action<Page,FileUpload>> documentoGuardarActions;

        public HandlerGuardar(string servidorIP, string claveCatastral, Page page)
        {
            ServidorIP = servidorIP;
            ClaveCatastral = claveCatastral;
            this.page = page;

            documentoGuardarActions = new Dictionary<string, Action<Page,FileUpload>>
            {
                { "SolicitudLevantamiento.pdf", HandleGuardarSolicitud },
                { "Escritura.pdf", HandleGuardarEscritura },
                { "Sentencia.pdf", HandleGuardarSentencia },
                { "CLG.pdf", HandleGuardarCLG },
                { "Predial.pdf", HandleGuardarPredial },
                { "IdentificacionPropietario.pdf", HandleGuardarIdentificacionPropietario },
                { "Croquis.pdf", HandleGuardarCroquis },
                { "IdentificacionAlbacea.pdf", HandleGuardarIdentificacionAlbacea },
                { "IdentificacionApoderado.pdf", HandleGuardarIdentificacionApoderado},
                { "PoderNotarial.pdf", HandleGuardarPoderNotarial },
                { "ActaConstitutiva.pdf", HandleGuardarActaConstitutiva },
                { "IdentificacionDesignado.pdf", HandleGuardarIdentificacionDesignado },
                { "Escrito.pdf", HandleGuardarEscritoNotaria },
                { "IdentificacionRepresentante.pdf", HandleGuardarIdentificacionRepresentante },
                { "Subdivision.pdf", HandleGuardarProtocolizacionSubdivison }


            };
        }

        public void ProcesarDocumentoSeleccionado(string documentoSeleccionado, FileUpload fileUpload)
        {
            if (documentoGuardarActions.TryGetValue(documentoSeleccionado, out Action<Page,FileUpload> action))
            {
                action(page,fileUpload);
            }
            else
            {
                // Manejar caso por defecto si es necesario
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Documento no reconocido.');", true);
            }
        }

        /* SOLICITUD DE LEVANTAMIENTO*/
        private void HandleGuardarSolicitud(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "SolicitudLevantamiento.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('"+ex.ToString()+"');", true);
            }
            

        }

        /*ESCRITURA*/
        private void HandleGuardarEscritura(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escritura.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*SENTENCIA*/
        private void HandleGuardarSentencia(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Sentencia.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
           
        }
        /*CLG*/
        private void HandleGuardarCLG(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "CLG.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
           
        }

        /*PREDIAL*/
        private void HandleGuardarPredial(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Predial.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*PROPIETARIO*/
        private void HandleGuardarIdentificacionPropietario(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionPropietario.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
        }

        /*CROQUIS*/
        private void HandleGuardarCroquis(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Croquis.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*ALBACEA*/
        private void HandleGuardarIdentificacionAlbacea(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionAlbacea.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*APODERADO*/
        private void HandleGuardarIdentificacionApoderado(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionApoderado.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
           
        }

        /*PODER NOTARIAL*/
        private void HandleGuardarPoderNotarial(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "PoderNotarial.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*ACTA CONSTITUTIVA*/
        private void HandleGuardarActaConstitutiva(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "ActaConstitutiva.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*DESIGNADO*/
        private void HandleGuardarIdentificacionDesignado(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionDesignado.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }
        /*ESCRITO NOTARIA*/
        private void HandleGuardarEscritoNotaria(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escrito.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
           
        }
        /*SUBDIVISION*/
        private void HandleGuardarProtocolizacionSubdivison(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Subdivision.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch(Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }
            
        }

        /*APODERADO*/
        private void HandleGuardarIdentificacionRepresentante(Page page, FileUpload fileUpload)
        {
            try
            {
                string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionRepresentante.pdf");

                if (fileUpload.HasFile)
                {

                    fileUpload.SaveAs(rutaDocumento);
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Documento Cargado');", true);

                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Por Favor Cargar el PDF');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "erroralert('" + ex.ToString() + "');", true);
            }

        }
    }
}