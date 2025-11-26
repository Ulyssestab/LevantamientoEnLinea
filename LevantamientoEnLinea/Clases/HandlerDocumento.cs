using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace LevantamientoEnLinea.Clases
{
    public class HandlerDocumento
    {
        private string ServidorIP;
        private string ClaveCatastral;
        private string NombreServidor;
        private bool Subdivision;
        private string TipoSeleccionado;
        private Page page; // Contexto de la página
        private Dictionary<string, Action<Page>> documentoActions;

        public void DocumentoHandler(string servidorIP, string claveCatastral, string nombreServidor, bool subdivision, string tipoSeleccionado, Page page)
        {
            ServidorIP = servidorIP;
            ClaveCatastral = claveCatastral;
            NombreServidor = nombreServidor;
            Subdivision = subdivision;
            TipoSeleccionado = tipoSeleccionado;
            this.page = page;

            documentoActions = new Dictionary<string, Action<Page>>
            {
                { "1", HandleVerSolicitud },
                { "2", HandleVerEscritura },
                { "3", HandleVerSentencia },
                { "4", HandleVerCLG },
                { "5", HandleVerPredial },
                { "6", HandleVerIdentificacionPropietario },
                { "7", HandleVerCroquis },
                { "8", HandleVerIdentificacionAlbacea },
                { "9", HandleVerIdentificacionApoderado},
                { "10",HandleVerPoderNotarial},
                {"11",HandleVerActaConstitutiva },
                { "12",HandleVerIdentificacionDesignado },
                {"13", HandleVerEscritoNotaria},
                {"14", HandleVerIdentificacionRepresentante },
                {"15", HandleVerProtocolizacionSubdivison }
            };
        }

        public void ProcesarDocumentoSeleccionado(string documentoSeleccionado, string TipoSeleccionado)
        {
            /*ALBACEA*/
            if (TipoSeleccionado == "1")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud de Levantamiento*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "3"; /*Sentencia de Adjudicacion*/
                        break;
                    case "4":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "5":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "6":
                        documentoSeleccionado = "8"; /*Identificacion de Albacea*/
                        break;
                    case "7":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "8":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;

                }
            }
            /*APODERADO PERSONA FISICA*/
            if (TipoSeleccionado == "2")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "4":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "5":
                        documentoSeleccionado = "6"; /*Identificacion Propietario*/
                        break;
                    case "6":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "7":
                        documentoSeleccionado = "9"; /*Identificacion Apoderado*/
                        break;
                    case "8":
                        documentoSeleccionado = "10"; /*Poder Notarial*/
                        break;
                    case "9":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;
                }
            }
            /*APODERADO PERSONA MORAL*/
            if (TipoSeleccionado == "3")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "4":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "5":
                        documentoSeleccionado = "14"; /*Identificacion Representante*/
                        break;
                    case "6":
                        documentoSeleccionado = "11"; /*Acta Constitutiva*/
                        break;
                    case "7":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "8":
                        documentoSeleccionado = "9"; /*Identificacion Apoderado*/
                        break;
                    case "9":
                        documentoSeleccionado = "10"; /*Poder Notarial*/
                        break;
                    case "10":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;
                }
            }

            /*APODERADO ALBACEA*/
            if (TipoSeleccionado == "4")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "3"; /*Sentencia*/
                        break;
                    case "4":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "5":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "6":
                        documentoSeleccionado = "8"; /*Identificacion Albacea*/
                        break;
                    case "7":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "8":
                        documentoSeleccionado = "9"; /*Identificacion Apoderado*/
                        break;
                    case "9":
                        documentoSeleccionado = "10"; /*Poder Notarial*/
                        break;
                    case "10":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;
                }
            }
            /*PROPIETARIO PERSONA FISICA*/
            if (TipoSeleccionado == "5")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "4":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "5":
                        documentoSeleccionado = "6"; /*Identificacion Propietario*/
                        break;
                    case "6":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "7":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;

                }
            }

            /*PROPIETARIO PERSONA MORAL*/
            if (TipoSeleccionado == "6")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "4":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "5":
                        documentoSeleccionado = "14"; /*Identificacion Representante*/
                        break;
                    case "6":
                        documentoSeleccionado = "11"; /*Acta Constitutiva*/
                        break;
                    case "7":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "8":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;
                }
            }

            /*NOTARIA*/
            if (TipoSeleccionado == "7")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "1"; /*Solicitud*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "4":
                        documentoSeleccionado = "5"; /*Predial*/
                        break;
                    case "5":
                        documentoSeleccionado = "12"; /*Identificacion Designado*/
                        break;
                    case "6":
                        documentoSeleccionado = "13"; /*Escrito Notaria*/
                        break;
                    case "7":
                        documentoSeleccionado = "7"; /*Croquis*/
                        break;
                    case "8":
                        documentoSeleccionado = "15"; /*Subdivision*/
                        break;
                }
            }
            /*DEPENDENCIAS*/
            if (TipoSeleccionado == "8")
            {
                switch (documentoSeleccionado)
                {
                    case "1":
                        documentoSeleccionado = "13"; /*Escrito*/
                        break;
                    case "2":
                        documentoSeleccionado = "2"; /*Escritura*/
                        break;
                    case "3":
                        documentoSeleccionado = "4"; /*CLG*/
                        break;
                    case "4":
                        documentoSeleccionado = "6"; /*Identificacion*/
                        break;
                 
                }
            }


            if (documentoActions.TryGetValue(documentoSeleccionado, out Action<Page> action))
            {
                action(page);
            }
            else
            {
                // Manejar caso por defecto si es necesario
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Documento no reconocido.');", true);
            }
        }

        public void ProcesarDocumentoSeleccionadoTxt(string documentoSeleccionado, string TipoSeleccionado)
        {
            ///*ALBACEA*/
            //if (TipoSeleccionado == "ALBACEA")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud de Levantamiento*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "3"; /*Sentencia de Adjudicacion*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "8"; /*Identificacion de Albacea*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "8":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;

            //    }
            //}
            ///*APODERADO PERSONA FISICA*/
            //if (TipoSeleccionado == "APODERADO PERSONA FISICA")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "6"; /*Identificacion Propietario*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "9"; /*Identificacion Apoderado*/
            //            break;
            //        case "8":
            //            documentoSeleccionado = "10"; /*Poder Notarial*/
            //            break;
            //        case "9":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;
            //    }
            //}
            ///*APODERADO PERSONA MORAL*/
            //if (TipoSeleccionado == "APODERADO PERSONA MORAL")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "14"; /*Identificacion Representante*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "11"; /*Acta Constitutiva*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "8":
            //            documentoSeleccionado = "9"; /*Identificacion Apoderado*/
            //            break;
            //        case "9":
            //            documentoSeleccionado = "10"; /*Poder Notarial*/
            //            break;
            //        case "10":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;
            //    }
            //}

            ///*APODERADO ALBACEA*/
            //if (TipoSeleccionado == "APODERADO ALBACEA")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "3"; /*Sentencia*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "8"; /*Identificacion Albacea*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "8":
            //            documentoSeleccionado = "9"; /*Identificacion Apoderado*/
            //            break;
            //        case "9":
            //            documentoSeleccionado = "10"; /*Poder Notarial*/
            //            break;
            //        case "10":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;
            //    }
            //}
            ///*PROPIETARIO PERSONA FISICA*/
            //if (TipoSeleccionado == "PROPIETARIO PERSONA FISICA")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "6"; /*Identificacion Propietario*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;

            //    }
            //}

            ///*PROPIETARIO PERSONA MORAL*/
            //if (TipoSeleccionado == "PROPIETARIO PERSONA MORAL")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "12"; /*Identificacion Designado*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "13"; /*Escrito Notaria*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "8":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;
            //    }
            //}

            ///*NOTARIA*/
            //if (TipoSeleccionado == "NOTARIA")
            //{
            //    switch (documentoSeleccionado)
            //    {
            //        case "1":
            //            documentoSeleccionado = "1"; /*Solicitud*/
            //            break;
            //        case "2":
            //            documentoSeleccionado = "2"; /*Escritura*/
            //            break;
            //        case "3":
            //            documentoSeleccionado = "4"; /*CLG*/
            //            break;
            //        case "4":
            //            documentoSeleccionado = "5"; /*Predial*/
            //            break;
            //        case "5":
            //            documentoSeleccionado = "12"; /*Identificacion Designado*/
            //            break;
            //        case "6":
            //            documentoSeleccionado = "13"; /*Escrito Notaria*/
            //            break;
            //        case "7":
            //            documentoSeleccionado = "7"; /*Croquis*/
            //            break;
            //        case "8":
            //            documentoSeleccionado = "15"; /*Subdivision*/
            //            break;
            //    }
            //}


            if (documentoActions.TryGetValue(documentoSeleccionado, out Action<Page> action))
            {
                action(page);
            }
            else
            {
                // Manejar caso por defecto si es necesario
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Documento no reconocido.');", true);
            }
        }

        /* SOLICITUD DE LEVANTAMIENTO*/
        private void HandleVerSolicitud(Page page)
        {

            string rutaDocumentox = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "SolicitudLevantamiento.pdf");

            if (File.Exists(rutaDocumentox))
            {
                GenerarScriptAperturaPDF("SolicitudLevantamiento.pdf",page);
               
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }

        }

        /*ESCRITURA*/
        private void HandleVerEscritura(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escritura.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("Escritura.pdf",page);
                
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*SENTENCIA*/
        private void HandleVerSentencia(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Sentencia.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("Sentencia.pdf",page);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }
        /*CLG*/
        private void HandleVerCLG(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "CLG.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("CLG.pdf",page);
               
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*PREDIAL*/
        private void HandleVerPredial(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Predial.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("Predial.pdf",page);
                
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*PROPIETARIO*/
        private void HandleVerIdentificacionPropietario(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionPropietario.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("IdentificacionPropietario.pdf",page);
                
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*CROQUIS*/
        private void HandleVerCroquis(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Croquis.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("Croquis.pdf",page);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*ALBACEA*/
        private void HandleVerIdentificacionAlbacea(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionAlbacea.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("IdentificacionAlbacea.pdf",page);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*APODERADO*/
        private void HandleVerIdentificacionApoderado(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionApoderado.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("IdentificacionApoderado.pdf",page);
              
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*PODER NOTARIAL*/
        private void HandleVerPoderNotarial(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "PoderNotarial.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("PoderNotarial.pdf",page);
               
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*ACTA CONSTITUTIVA*/
        private void HandleVerActaConstitutiva(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "ActaConstitutiva.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("ActaConstitutiva.pdf",page);
                
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }

        /*DESIGNADO*/
        private void HandleVerIdentificacionDesignado(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionDesignado.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("IdentificacionDesignado.pdf",page);
                
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }
        /*ESCRITO NOTARIA*/
        private void HandleVerEscritoNotaria(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escrito.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("Escrito.pdf",page);
                
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }
        /*SUBDIVISION*/
        private void HandleVerProtocolizacionSubdivison(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Subdivision.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("Subdivision.pdf",page);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }
        private void HandleVerIdentificacionRepresentante(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionRepresentante.pdf");

            if (File.Exists(rutaDocumento))
            {
                GenerarScriptAperturaPDF("IdentificacionRepresentante.pdf", page);

            }
            else
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No hay documento para mostrar.');", true);
            }
        }





        private void GenerarScriptAperturaPDF(string nombreDocumento, Page page)
        {
            string pdfUrl = $"https://{NombreServidor}.aguascalientes.gob.mx/irc/Archivos/LevantamientoTopograficoEnLinea/{ClaveCatastral}/{nombreDocumento}";
            string script = $@"
        <script type='text/javascript'>
            console.log('Intentando abrir el PDF en una nueva pestaña');
            function abrirPestanaConPdf() {{
                var nuevaPestana = window.open('{pdfUrl}', '_blank');
                if (!nuevaPestana) {{
                    alert('La ventana emergente fue bloqueada. Habilita las ventanas emergentes en tu navegador para ver el PDF.');
                }}
            }}
            abrirPestanaConPdf();
        </script>";

            ScriptManager.RegisterStartupScript(page, page.GetType(), "Popup", script, false);
        }
    }
}