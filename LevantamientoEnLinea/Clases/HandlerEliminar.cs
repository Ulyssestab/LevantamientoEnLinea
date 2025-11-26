using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace LevantamientoEnLinea.Clases
{
    public class HandlerEliminar
    {
        private string ServidorIP;
        private string ClaveCatastral;
        private string NombreServidor;
        private bool Subdivision;
        private string TipoSeleccionado;
        private Page page; // Contexto de la página
        private Dictionary<string, Action<Page>> documentoEliminarActions;

        public void DocumentoEliminarHandler(string servidorIP, string claveCatastral, string nombreServidor, bool subdivision, string tipoSeleccionado, Page page)
        {
            ServidorIP = servidorIP;
            ClaveCatastral = claveCatastral;
            NombreServidor = nombreServidor;
            Subdivision = subdivision;
            TipoSeleccionado = tipoSeleccionado;
            this.page = page;

            documentoEliminarActions = new Dictionary<string, Action<Page>>
            {
               { "1", HandleEliminarSolicitud },
                { "2", HandleEliminarEscritura },
                { "3", HandleEliminarSentencia },
                { "4", HandleEliminarCLG },
                { "5", HandleEliminarPredial },
                { "6", HandleEliminarIdentificacionPropietario },
                { "7", HandleEliminarCroquis },
                { "8", HandleEliminarIdentificacionAlbacea },
                { "9", HandleEliminarIdentificacionApoderado},
                { "10",HandleEliminarPoderNotarial},
                {"11",HandleEliminarActaConstitutiva },
                { "12",HandleEliminarIdentificacionDesignado },
                {"13", HandleEliminarEscritoNotaria},
                {"14", HandleEliminarIdentificacionRepresentante },
                {"15", HandleEliminarProtocolizacionSubdivison }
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
                        documentoSeleccionado = "6"; /*Identificacion Designado*/
                        break;
                }
            }


            if (documentoEliminarActions.TryGetValue(documentoSeleccionado, out Action<Page> action))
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
            /*ALBACEA*/
            if (TipoSeleccionado == "ALBACEA")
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
            if (TipoSeleccionado == "APODERADO PERSONA FISICA")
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
            if (TipoSeleccionado == "APODERADO PERSONA MORAL")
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
            if (TipoSeleccionado == "APODERADO ALBACEA")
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
            if (TipoSeleccionado == "PROPIETARIO PERSONA FISICA")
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
            if (TipoSeleccionado == "PROPIETARIO PERSONA MORAL")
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

            /*NOTARIA*/
            if (TipoSeleccionado == "NOTARIA")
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

            if (documentoEliminarActions.TryGetValue(documentoSeleccionado, out Action<Page> action))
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
        private void HandleEliminarSolicitud(Page page)
        {

            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "SolicitudLevantamiento.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Solicitud Eliminado');", true);
            }

        }

        /*ESCRITURA*/
        private void HandleEliminarEscritura(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escritura.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Escritura Eliminado');", true);
            }
        }

        /*SENTENCIA*/
        private void HandleEliminarSentencia(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Sentencia.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Sentencia de Adjudicación Eliminado');", true);
            }
        }
        /*CLG*/
        private void HandleEliminarCLG(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "CLG.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Certificado de Libertad Eliminado');", true);
            }
        }

        /*PREDIAL*/
        private void HandleEliminarPredial(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Predial.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Predial Eliminado');", true);
            }
        }

        /*PROPIETARIO*/
        private void HandleEliminarIdentificacionPropietario(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionPropietario.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Identificacion de Propietario Eliminado');", true);
            }
        }

        /*CROQUIS*/
        private void HandleEliminarCroquis(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Croquis.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Croquis Eliminado');", true);
            }
        }

        /*ALBACEA*/
        private void HandleEliminarIdentificacionAlbacea(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionAlbacea.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Indentificación de Albacea Eliminado');", true);
            }
        }

        /*APODERADO*/
        private void HandleEliminarIdentificacionApoderado(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionApoderado.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Identificación Apoderado Eliminado');", true);
            }
        }

        /*PODER NOTARIAL*/
        private void HandleEliminarPoderNotarial(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "PoderNotarial.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Poder Notarial Eliminado');", true);
            }
        }

        /*ACTA CONSTITUTIVA*/
        private void HandleEliminarActaConstitutiva(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "ActaConstitutiva.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Acta constitutiva Eliminado');", true);
            }
        }

        /*DESIGNADO*/
        private void HandleEliminarIdentificacionDesignado(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionDesignado.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Identificación Designado Eliminado');", true);
            }
        }
        /*ESCRITO NOTARIA*/
        private void HandleEliminarEscritoNotaria(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Escrito.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Escrito motivo Eliminado');", true);
            }
        }
        /*SUBDIVISION*/
        private void HandleEliminarProtocolizacionSubdivison(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "Subdivision.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Subdivision Eliminado');", true);
            }
        }
        /*IDENTIFICACION REPRESENTANTE*/
        private void HandleEliminarIdentificacionRepresentante(Page page)
        {
            string rutaDocumento = Path.Combine(@"\\", ServidorIP, "irc", "Archivos", "LevantamientoTopograficoEnLinea", ClaveCatastral, "IdentificacionRepresentante.pdf");

            if (!File.Exists(rutaDocumento))
            {
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('No se puede eliminar un documento, subir pdf.');", true);
            }
            else
            {
                File.Delete(rutaDocumento);
                ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('Identificación Representante Eliminado');", true);
            }
        }
    }
}