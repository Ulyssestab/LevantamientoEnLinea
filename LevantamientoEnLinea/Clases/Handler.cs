using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace LevantamientoEnLinea.Clases
{
    public class Handler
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
                { "1", HandleSolicitud },
                { "2", HandleEscritura },
                { "3", HandleSentencia },
                { "4", HandleCLG },
                { "5", HandlePredial },
                { "6", HandleIdentificacionPropietario },
                { "7", HandleCroquis },
                { "8", HandleIdentificacionAlbacea },
                { "9", HandleIdentificacionApoderado},
                { "10",HandlePoderNotarial},
                {"11",HandleActaConstitutiva },
                { "12",HandleIdentificacionDesignado },
                {"13", HandleEscritoNotaria},
                {"14", HandleIdentificacionRepresentante },
                {"15", HandleProtocolizacionSubdivison }
            };
        }

        public void ProcesarDocumentoSeleccionado(string documentoSeleccionado,string TipoSeleccionado)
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
                        documentoSeleccionado = "14"; /*Identificacion Representante Legal*/
                        break;
                    case "6":
                        documentoSeleccionado = "11"; /*Acta Consitutiva*/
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
            /*DEPENDENCIA*/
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
                        documentoSeleccionado = "12"; /*Identificacion Designado*/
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
        private void HandleSolicitud(Page page)
        {
            
            string rutaDocumentox = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "SolicitudLevantamiento.pdf");

            if (File.Exists(rutaDocumentox))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else 
            {
                ModuloCargaDocumento(page, "SolicitudLevantamiento.pdf", ClaveCatastral);
            }

        }

        /*ESCRITURA*/
        private void HandleEscritura(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escritura.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "Escritura.pdf", ClaveCatastral);
            }
        }

        /*SENTENCIA*/
        private void HandleSentencia(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Sentencia.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "Sentencia.pdf", ClaveCatastral);
            }
        }
        /*CLG*/
        private void HandleCLG(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "CLG.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {

                ModuloCargaDocumentoCLG(page, "CLG.pdf", ClaveCatastral);
            }
        }

        /*PREDIAL*/
        private void HandlePredial(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Predial.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "Predial.pdf", ClaveCatastral);
            }
        }

        /*PROPIETARIO*/
        private void HandleIdentificacionPropietario(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionPropietario.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "IdentificacionPropietario.pdf", ClaveCatastral);
            }
        }
        
        /*CROQUIS*/
        private void HandleCroquis(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Croquis.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "Croquis.pdf", ClaveCatastral);
            }
        }

        /*ALBACEA*/
        private void HandleIdentificacionAlbacea(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionAlbacea.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "IdentificacionAlbacea.pdf", ClaveCatastral);
            }
        }

        /*APODERADO*/
        private void HandleIdentificacionApoderado(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionApoderado.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "IdentificacionApoderado.pdf", ClaveCatastral);
            }
        }

        /*PODER NOTARIAL*/
        private void HandlePoderNotarial(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "PoderNotarial.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "PoderNotarial.pdf", ClaveCatastral);
            }
        }

        /*ACTA CONSTITUTIVA*/
        private void HandleActaConstitutiva(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "ActaConstitutiva.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "ActaConstitutiva.pdf", ClaveCatastral);
            }
        }

        /*DESIGNADO*/
        private void HandleIdentificacionDesignado(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionDesignado.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "IdentificacionDesignado.pdf", ClaveCatastral);
            }
        }
        /*ESCRITO NOTARIA*/
        private void HandleEscritoNotaria(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escrito.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "Escrito.pdf", ClaveCatastral);
            }
        }
        /*SUBDIVISION*/
        private void HandleProtocolizacionSubdivison(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Subdivision.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "Subdivision.pdf", ClaveCatastral);
            }
        }

        private void HandleIdentificacionRepresentante(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionRepresentante.pdf");

            if (File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Eliminar el documento incorrecto primero');", true);
            }
            else
            {
                ModuloCargaDocumento(page, "IdentificacionRepresentante.pdf", ClaveCatastral);
            }
        }

        private void ModuloCargaDocumento(Page page, string nombreDocumento, string claveCatastral)
        {
            string script = string.Format("showModal('{0}', '{1}');", claveCatastral, nombreDocumento);
            HttpContext.Current.Session["NombreDocumento"] = nombreDocumento;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "showModalScript", script, true);
        }

        private void ModuloCargaDocumentoCLG(Page page, string nombreDocumento, string claveCatastral)
        {
            string script = string.Format("showModalCLG('{0}', '{1}');", claveCatastral, nombreDocumento);
            HttpContext.Current.Session["NombreDocumento"] = nombreDocumento;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "showModalScript", script, true);
        }
    }
}