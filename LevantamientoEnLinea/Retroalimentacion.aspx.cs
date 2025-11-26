using iTextSharp.text;
using LevantamientoEnLinea.Clases;
using LevantamientoEnLinea.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Rectangle = iTextSharp.text.Rectangle;
using Font = iTextSharp.text.Font;
using iTextSharp.text.pdf;
using Image = iTextSharp.text.Image;
using QRCoder;
using LevantamientoEnLinea.ControldeFolios;
using System.Configuration;
using System.Net;
using System.Text;

namespace LevantamientoEnLinea
{
    public partial class Retroalimentacion : System.Web.UI.Page
    {
        Clase ws = new Clase();
        D_EnvioCorreo mail = new D_EnvioCorreo();
        string ServidorIP = ConfigurationManager.AppSettings["IPServidor"];
        EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        protected void Page_Load(object sender, EventArgs e)
        {
            Uri url = System.Web.HttpContext.Current.Request.Url;
            string cuentacatastral = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(url.Query))
                {
                    cuentacatastral = HttpContext.Current.Request.QueryString["clave"];
                    Session["RespuestaClaveCatastral"] = cuentacatastral;
                    string paseCaja = Request.Form["paseCaja"];
                    string respuestaBanco = Request.Form["respuestaBanco"];
                    string numeroAutorizacion = Request.Form["numeroAutorizacion"];
                    string fechaPago = Request.Form["fechaPago"];
                    string monto = Request.Form["monto"];
                    //produccion
                    string urlDescarga = "https://eservicios2.aguascalientes.gob.mx/contribuciones/Kiosco%20UI/ConsultaFacturasPaseCaja.aspx?pasecaja=" + paseCaja;
                    //respuestaBanco = "PAGO APROBADO";
                    //lblrespuesta.Text = respuestaBanco;
                    //lblpasecaja.Text = paseCaja;
                    lblfecha.Text = fechaPago.Substring(0, 10);
                    lblautorizacion.Text = numeroAutorizacion;
                    lblmonto.Text = "$ " + monto;
                    LigaDescarga.HRef = urlDescarga;

                    //Registrar movimiento

                    if (respuestaBanco.ToUpper() == "PAGO APROBADO")
                    {
                        //ws.ActualizarPaseACaja(paseCaja, cuentacatastral);
                        string Estandar = ws.obtenerClaveGeneral(cuentacatastral);
                        SIS_TRACAT_SOLICITUD_LEVANTAMIENTO ObjSolicitud = ws.ValidarSolicitud(cuentacatastral);
                        string Propietario = ObjSolicitud.PROPIETARIO;
                        string Ubicacion = ObjSolicitud.CALLE_PREDIO + " " + ObjSolicitud.NUMERO_PREDIO + " " + ObjSolicitud.NUM_INT_PREDIO + " " + ObjSolicitud.ASENTAMIENTO + " " + ObjSolicitud.LOCALIDAD_PREDIO + " " + ObjSolicitud.MUNICIPIO_PREDIO;
                        string Solicitante = ObjSolicitud.SOLICITANTE;
                        string Telefono1 = ObjSolicitud.TELEFONO1;
                        string Telefono2 = ObjSolicitud.TELEFONO2;
                        string TipoProf = ObjSolicitud.TIPO_SOLICITANTE;
                        string UsuarioLog = "UsuarioExterno";
                        string FolioReal = ObjSolicitud.FOLIO_REAL;
                        string CallePredio = ObjSolicitud.CALLE_PREDIO;
                        string NumeroExtPredio = ObjSolicitud.NUMERO_EXT;
                        string NumeroIntPredio = ObjSolicitud.NUM_INT_PREDIO;
                        string AsentamientoPredio = ObjSolicitud.ASENTAMIENTO_PREDIO;
                        string LocalidadPredio = ObjSolicitud.LOCALIDAD_PREDIO;
                        string MunicipioPredio = ObjSolicitud.MUNICIPIO_PREDIO;
                        string CoordenadaX = ObjSolicitud.COORDENADAUTM_X;
                        string CoordenadaY = ObjSolicitud.COORDENADAUTM_Y;
                        string SuperficiePriv = ObjSolicitud.SUPERFICIE_PREDIO;
                        string FolioPago = ObjSolicitud.REFERENCIA_PAGO;
                        string CorreoElectronico = ObjSolicitud.CORREOELECTRONICO;
                        string ControldeFolios = "";
                        DateTime fechaActual = DateTime.Now;
                        string FechaFormateada = fechaActual.ToString("dd/MM/yyyy");
                        string Tipo = ObjSolicitud.TIPOPERSONA;
                        int TipoPersona = Convert.ToInt32(Tipo);
                        string Identidad = ObjSolicitud.IDENTIDAD;
                        string tramite = ObjSolicitud.IDPORTALTRAMITE;
                        int IDPortal = Convert.ToInt32(tramite);
                        bool impresion = (bool)ObjSolicitud.IMPRESION;

                        string Ficha = CrearFicha(cuentacatastral, Propietario, Ubicacion, Solicitante, Telefono1, Telefono2, TipoProf, UsuarioLog, FolioReal, CallePredio, NumeroExtPredio, NumeroIntPredio, AsentamientoPredio, LocalidadPredio, MunicipioPredio, CoordenadaX, CoordenadaY, SuperficiePriv, FolioPago, CorreoElectronico, ControldeFolios);

                        if (Ficha != null)
                        {
                            string[] parte = Ficha.Split(',');
                            CrearFichaPDF(cuentacatastral, parte[0], FechaFormateada, Estandar, cuentacatastral, parte[1], Propietario, Ubicacion, TipoProf, Solicitante, Telefono1, Telefono2, impresion);
                            //mail.EnvioCorreoLevantamientoDocs(CorreoElectronico, cuentacatastral);
                            /*Actualizar Estatus del Tramite a 'AGENDAR CITA' en la Tabla SIS_TRACAT_SOLICITUD_LEVANTAMIENTO */
                            ws.ActualizarEstatusTramite(cuentacatastral, parte[0]);
                            /*Actualizar en la tabla PAGOSLEVANTAMIENTOS*/
                            ws.ActualizarEstatusPago(cuentacatastral);
                            /*Buscar la Ficha Temporal*/
                            FICHATEMPLEVANTAMIENTO Fichatemp = ws.BuscarFichaTemporal(cuentacatastral);
                            string FichaTemporal = Fichatemp.FICHA;
                            /*Actualizar la ficha en Seguimiento Tramite*/
                            ws.ActualizarFichaSeguimiento(FichaTemporal, parte[0]);
                            /*Actualizar Estatus en Seguimiento Tramite*/
                            ws.ActualizarSeguimientoTramiteFichayPago(parte[0]);
                            /*Actualizar Ficha en Tramite*/
                            ws.ActualizarFichaenTramite(cuentacatastral, FichaTemporal, parte[0]);
                            /*Actualizar en el Expediente Digital el Estatus por Validado*/
                            //ws.ActualizarEstatusExpediente(TipoPersona, Identidad, IDPortal, cuentacatastral, parte[0]);
                            /*Insertar en la Bitacora*/
                            ws.InsertarBitacoraLevantamientoPago(cuentacatastral, Estandar);
                            /*Actualizar status */
                            CambiarEstatus(TipoPersona, Identidad, IDPortal.ToString(), cuentacatastral, parte[0]);
                            /*Enviar Correo con la Ficha*/
                            mail.EnvioCorreoFicha(Solicitante, CorreoElectronico, cuentacatastral);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "sussessalert(Ficha Generada, revisar su correo.);", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert(Pago no Aprobado: " + respuestaBanco + ");", true);
                    }
                }
                else
                {

                }
            }
            catch (Exception Ex)
            {

            }
        }

        public string CrearFicha(string clavetxt, string propietario, string ubicacion, string solicitante, string Telef1, string Telef2, string tipoProp, string UsuarioLog, string FolioReal, string CallePredio, string NumeroExtPredio, string NumeroIntPredio, string AsentamientoPredio, string LocalidadPredio, string MunicipioPredio, string CoordenadaUTMX, string CoordenadaUTMY, string SuperficiePriv, string FolioPago, string CorreoElectronico, string ControlFolios)
        {
            string INFOCVE = string.Empty;
            int resValLev = ws.ValidarTramiteLevantamiento(clavetxt);
            string tramiLeva = "UsuarioExterno";
            string FormatoFicha = string.Empty;
            int control;
            string FolioControl = string.Empty;
            string convertfolio;
            string Contraseña;
            string Respuesta;
            string mensaje;
            if (resValLev == 0)
            {
                /*Genera el numero de la ficha*/
                int resFolio = ws.GenerarFolioLevantamiento();
                DateTime fechaHoy = DateTime.Now;
                int anios = fechaHoy.Year;
                FormatoFicha = resFolio.ToString() + "/" + anios.ToString();
                string formattedDate = fechaHoy.ToString("dd/MM/yyyy");
                HttpCookie cookieinfo = new HttpCookie("info");
                INFOCVE = ws.obtenerClaveGeneral(clavetxt); // llamada al metodo para buscar la estandar o la ori
                ControldeFolios.CatastroControlFoliosSoapClient cf = new CatastroControlFoliosSoapClient(); //Produccion
                ControldeFolios.FolioSolicitud f = new ControldeFolios.FolioSolicitud(); //Produccion
                f.nombreSolicitante = solicitante;
                f.observacion = resFolio.ToString() + "/" + anios;
                f.folio_SIC = "";
                f.mani_con_avaluo = true;
                var res = cf.AgregarLevantamiento(f, "Av@ge14#");
                control = res.id_folio;
                FolioControl = control.ToString();
                Contraseña = res.clave;
                Respuesta = res.res;
                mensaje = res.msg;
                ws.ActualizarControldeFolios(clavetxt,FolioControl);
                ws.InsertarLevantamientoSQLTOLINQ(UsuarioLog, resFolio, INFOCVE, clavetxt, propietario, ubicacion, solicitante, Telef1, Telef2, tipoProp, FolioControl, tramiLeva);
                return FormatoFicha + "," + FolioControl;

            }
            else
            {

                return null;
            }
        }

        public void CrearFichaPDF(string cve_cat_ori, string NumeroFicha, string FechaRecepcion, string Estandar, string Original, string Folio, string Propietario, string Ubicacion, string TipoSolicitante, string Solicitante, string Telefono1, string Telefono2, bool impresion)
        {
            string CuentaCatastral = cve_cat_ori;
            string Estado = Estandar.Substring(0, 2);
            string Region = Estandar.Substring(2, 3);
            string Municipio = Estandar.Substring(5, 3);
            string Zona = Estandar.Substring(8, 2);
            string Localidad = Estandar.Substring(10, 4);
            string Sector = Estandar.Substring(14, 3);
            string Manzana = Estandar.Substring(17, 3);
            string Predio = Estandar.Substring(20, 5);
            string Edificio = Estandar.Substring(25, 2);
            string Unidad = Estandar.Substring(27, 4);

            string MunicipioOri = Original.Substring(0, 2);
            string LocalidadOri = Original.Substring(2, 3);
            string SectorOri = Original.Substring(5, 2);
            string ManzanaOri = Original.Substring(7, 4);
            string PredioOri = Original.Substring(11, 3);
            string CondominioOri = Original.Substring(14, 3);

            string EstandarFormateada = Estado + " - " + Region + " - " + Municipio + " - " + Zona + " - " + Localidad + " - " + Sector + " - " + Manzana + " - " + Predio + " - " + Edificio + " - " + Unidad;
            string OriginalFormateada = MunicipioOri + " - " + LocalidadOri + " - " + SectorOri + " - " + ManzanaOri + " - " + PredioOri + " - " + CondominioOri;

            if (Folio == "")
            {
                Folio = "N/A";
            }
            if (Telefono2 == "")
            {
                Telefono2 = "N/A";
            }

            // Ruta donde se guardará el archivo PDF
            //string filePath = @"\\192.168.1.104\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + CuentaCatastral + "\\FICHA.pdf";
            string filePath = @"\\"+ServidorIP+"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + CuentaCatastral + "\\FICHA.pdf";

            // Tamaño carta (8.5 x 11 pulgadas) en puntos
            float width = 612;
            float height = 792;

            // Creamos el documento
            Document doc = new Document(new Rectangle(width, height));

            doc.SetMargins(doc.LeftMargin, doc.RightMargin, 36f, doc.BottomMargin);

            try
            {
                // Creamos un objeto PdfWriter para escribir en el archivo PDF
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));

                // Abrimos el documento
                doc.Open();

                // Creamos una tabla con dos columnas
                PdfPTable table = new PdfPTable(1);
                table.WidthPercentage = 100f;

                // Agregamos la imagen a la primera columna de la tabla
                string nombreImagen = "Logo_IRC.png";
                string rutaImagen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes", nombreImagen);
                Image img = Image.GetInstance(rutaImagen);
                img.ScaleToFit(210, 210);
                PdfPCell imageCell = new PdfPCell(img);
                imageCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alineación de la imagen a la izquierda
                imageCell.Border = Rectangle.NO_BORDER; // Sin bordes para la celda de la imagen
                table.AddCell(imageCell);

                PdfPTable TableTitulo = new PdfPTable(1);
                TableTitulo.TotalWidth = 400; // Definir un ancho adecuado para la tabla
                TableTitulo.LockedWidth = true;
                //// Agregamos el título 
                Font fontTitulo = new Font(Font.FontFamily.HELVETICA, 9, Font.BOLD); // Definimos la fuente con tamaño de 12 y negrita
                Paragraph titulo = new Paragraph("DIRECCIÓN GENERAL DEL INSTITUTO CATASTRAL DEL ESTADO DE AGUASCALIENTES", fontTitulo);
                titulo.Leading = 12; // Espaciado entre líneas
                titulo.Alignment = Element.ALIGN_LEFT; // Alineación del título a la izquierda
                PdfPCell titleCell = new PdfPCell(titulo);
                titleCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alineación del contenido del título a la izquierda
                titleCell.VerticalAlignment = Element.ALIGN_BOTTOM; // Alineación vertical del contenido del título en la parte inferior
                titleCell.Border = Rectangle.NO_BORDER; // Sin bordes para la celda del título
                TableTitulo.AddCell(titleCell);

                PdfPTable TableTitulo2 = new PdfPTable(1);
                TableTitulo2.TotalWidth = 400; // Definir un ancho adecuado para la tabla
                TableTitulo2.LockedWidth = true;
                //// Agregamos el título 
                Font fontTitulo2 = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD); // Definimos la fuente con tamaño de 12 y negrita
                Paragraph titulo2 = new Paragraph("LEVANTAMIENTO TOPOGRÁFICO CATASTRAL", fontTitulo2);
                titulo2.Leading = 12; // Espaciado entre líneas
                titulo2.Alignment = Element.ALIGN_LEFT; // Alineación del título a la izquierda
                PdfPCell titleCell2 = new PdfPCell(titulo2);
                titleCell2.HorizontalAlignment = Element.ALIGN_LEFT; // Alineación del contenido del título a la izquierda
                titleCell2.VerticalAlignment = Element.ALIGN_BOTTOM; // Alineación vertical del contenido del título en la parte inferior
                titleCell2.Border = Rectangle.NO_BORDER; // Sin bordes para la celda del título
                TableTitulo2.AddCell(titleCell2);

                // Definir el tamaño de fuente deseado (9)
                Font fontCabeceras = new Font(Font.FontFamily.HELVETICA, 9, Font.BOLD, BaseColor.WHITE);
                Font fontClaves = new Font(Font.FontFamily.HELVETICA, 9);
                Font fontFicha = new Font(Font.FontFamily.HELVETICA, 14, Font.BOLD);
                Font fontSeparadores = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD, BaseColor.WHITE);

                // Crear una tabla para la ficha
                PdfPTable tableFicha = new PdfPTable(1);
                tableFicha.TotalWidth = 100; // Definir un ancho adecuado para la tabla
                tableFicha.LockedWidth = true;

                // Agregar cabecera "Número de Ficha"
                PdfPCell headerCellFicha = new PdfPCell(new Phrase("Número de Ficha", fontCabeceras));
                headerCellFicha.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellFicha.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableFicha.AddCell(headerCellFicha);

                // Agregar texto "Ficha"
                PdfPCell dataCellFicha = new PdfPCell(new Phrase(NumeroFicha, fontFicha));
                dataCellFicha.HorizontalAlignment = Element.ALIGN_CENTER;
                dataCellFicha.VerticalAlignment = Element.ALIGN_MIDDLE;
                dataCellFicha.FixedHeight = 28.3465f;
                tableFicha.AddCell(dataCellFicha);

                // Crear una tabla para la fecha
                PdfPTable tableFecha = new PdfPTable(1);
                tableFecha.TotalWidth = 100; // Definir un ancho adecuado para la tabla
                tableFecha.LockedWidth = true;

                // Agregar cabecera "Número de Ficha"
                PdfPCell headerCellFecha = new PdfPCell(new Phrase("Fecha de recepción", fontCabeceras));
                headerCellFecha.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellFecha.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableFecha.AddCell(headerCellFecha);

                // Agregar texto "Fecha"
                PdfPCell dataCellFecha = new PdfPCell(new Phrase(FechaRecepcion, fontClaves));
                dataCellFecha.HorizontalAlignment = Element.ALIGN_CENTER;
                dataCellFecha.VerticalAlignment = Element.ALIGN_MIDDLE;
                dataCellFecha.FixedHeight = 28.3465f;
                tableFecha.AddCell(dataCellFecha);

                // Crear una tabla para la Clave Estandar
                PdfPTable tableEstandar = new PdfPTable(1);
                tableEstandar.TotalWidth = 250; // Definir un ancho adecuado para la tabla
                tableEstandar.LockedWidth = true;

                // Agregar cabecera "Clave catastral estandar"
                PdfPCell headerCellEstandar = new PdfPCell(new Phrase("Clave catastral estandar", fontCabeceras));
                headerCellEstandar.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEstandar.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEstandar.AddCell(headerCellEstandar);

                // Agregar texto "Estandar"
                PdfPCell dataCellEstandar = new PdfPCell(new Phrase(EstandarFormateada, fontClaves));
                dataCellEstandar.HorizontalAlignment = Element.ALIGN_CENTER;
                dataCellEstandar.VerticalAlignment = Element.ALIGN_MIDDLE;
                dataCellEstandar.FixedHeight = 28.3465f;
                tableEstandar.AddCell(dataCellEstandar);

                // Crear una tabla para la Clave Original
                PdfPTable tableOriginal = new PdfPTable(1);
                tableOriginal.TotalWidth = 150; // Definir un ancho adecuado para la tabla
                tableOriginal.LockedWidth = true;

                // Agregar cabecera "Clave catastral original"
                PdfPCell headerCellOriginal = new PdfPCell(new Phrase("Clave catastral original", fontCabeceras));
                headerCellOriginal.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellOriginal.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableOriginal.AddCell(headerCellOriginal);

                // Agregar texto "Original"
                PdfPCell dataCellOriginal = new PdfPCell(new Phrase(OriginalFormateada, fontClaves));
                dataCellOriginal.HorizontalAlignment = Element.ALIGN_CENTER;
                dataCellOriginal.VerticalAlignment = Element.ALIGN_MIDDLE;
                dataCellOriginal.FixedHeight = 28.3465f;
                tableOriginal.AddCell(dataCellOriginal);

                // Crear una tabla para el Folio
                PdfPTable tableFolio = new PdfPTable(1);
                tableFolio.TotalWidth = 100; // Definir un ancho adecuado para la tabla
                tableFolio.LockedWidth = true;

                // Agregar cabecera "Folio de Seguimiento"
                PdfPCell headerCellFolio = new PdfPCell(new Phrase("Folio", fontCabeceras));
                headerCellFolio.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellFolio.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                headerCellFolio.Border = PdfPCell.BOX; // Establecer el estilo de borde
                headerCellFolio.BorderColor = BaseColor.BLACK; // Color del borde
                tableFolio.AddCell(headerCellFolio);

                // Agregar texto "Folio"
                PdfPCell dataCellFolio = new PdfPCell(new Phrase(Folio, fontClaves));
                dataCellFolio.HorizontalAlignment = Element.ALIGN_CENTER;
                dataCellFolio.VerticalAlignment = Element.ALIGN_MIDDLE;
                dataCellFolio.FixedHeight = 28.3465f;
                dataCellFolio.Border = PdfPCell.BOX; // Establecer el estilo de borde
                dataCellFolio.BorderColor = BaseColor.BLACK; // Color del borde
                tableFolio.AddCell(dataCellFolio);

                // Crear una tabla para el Separador "DATOS DEL INMUEBLE"
                PdfPTable tableSeparadorInmueble = new PdfPTable(1);
                tableSeparadorInmueble.TotalWidth = 515; // Definir un ancho adecuado para la tabla
                tableSeparadorInmueble.LockedWidth = true;

                // Agregar Celda del separador
                PdfPCell headerCellSeperadorInmueble = new PdfPCell(new Phrase("DATOS DEL INMUEBLE", fontSeparadores));
                headerCellSeperadorInmueble.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellSeperadorInmueble.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableSeparadorInmueble.AddCell(headerCellSeperadorInmueble);

                // Crear una tabla para la Etiqueta Propietario
                PdfPTable tableEtiquetaPropietario = new PdfPTable(1);
                tableEtiquetaPropietario.TotalWidth = 85; // Definir un ancho adecuado para la tabla
                tableEtiquetaPropietario.LockedWidth = true;

                // Agregar Celda dela Etiqueta Propietario
                PdfPCell headerCellEtiquetaPropietario = new PdfPCell(new Phrase("Propietario", fontCabeceras));
                headerCellEtiquetaPropietario.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEtiquetaPropietario.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEtiquetaPropietario.AddCell(headerCellEtiquetaPropietario);

                // Crear una tabla para los Datos Propietario
                PdfPTable tablePropietario = new PdfPTable(1);
                tablePropietario.TotalWidth = 420; // Definir un ancho adecuado para la tabla
                tablePropietario.LockedWidth = true;

                // Agregar Celda del Propietario
                PdfPCell headerCellPropietario = new PdfPCell(new Phrase(Propietario));
                headerCellPropietario.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellPropietario.BackgroundColor = BaseColor.WHITE;
                tablePropietario.AddCell(headerCellPropietario);

                // Crear una tabla para la Etiqueta Ubicación
                PdfPTable tableEtiquetaUbicacion = new PdfPTable(1);
                tableEtiquetaUbicacion.TotalWidth = 85; // Definir un ancho adecuado para la tabla
                tableEtiquetaUbicacion.LockedWidth = true;

                // Agregar Celda dela Etiqueta Ubicación
                PdfPCell headerCellEtiquetaUbicacion = new PdfPCell(new Phrase("Ubicacion", fontCabeceras));
                headerCellEtiquetaUbicacion.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEtiquetaUbicacion.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEtiquetaUbicacion.AddCell(headerCellEtiquetaUbicacion);

                // Crear una tabla para los Datos Ubicacion
                PdfPTable tableUbicacion = new PdfPTable(1);
                tableUbicacion.TotalWidth = 420; // Definir un ancho adecuado para la tabla
                tableUbicacion.LockedWidth = true;

                // Agregar Celda del Ubicacion
                PdfPCell headerCellUbicacion = new PdfPCell(new Phrase(Ubicacion));
                headerCellUbicacion.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellUbicacion.BackgroundColor = BaseColor.WHITE;
                tableUbicacion.AddCell(headerCellUbicacion);

                // Crear una tabla para el Separador "DATOS DEL SOLICITANTE"
                PdfPTable tableSeparadorSolicitante = new PdfPTable(1);
                tableSeparadorSolicitante.TotalWidth = 515; // Definir un ancho adecuado para la tabla
                tableSeparadorSolicitante.LockedWidth = true;

                // Agregar Celda del separador
                PdfPCell headerCellSeperadorSolicitante = new PdfPCell(new Phrase("DATOS DEL SOLICITANTE", fontSeparadores));
                headerCellSeperadorSolicitante.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellSeperadorSolicitante.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableSeparadorSolicitante.AddCell(headerCellSeperadorSolicitante);

                // Crear una tabla para la Etiqueta Tipo Solicitante
                PdfPTable tableEtiquetaTipoSolicitante = new PdfPTable(1);
                tableEtiquetaTipoSolicitante.TotalWidth = 85; // Definir un ancho adecuado para la tabla
                tableEtiquetaTipoSolicitante.LockedWidth = true;

                // Agregar Celda dela Etiqueta Tipo Solicitante
                PdfPCell headerCellEtiquetaTipoSolicitante = new PdfPCell(new Phrase("Tipo Solicitante", fontCabeceras));
                headerCellEtiquetaTipoSolicitante.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEtiquetaTipoSolicitante.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEtiquetaTipoSolicitante.AddCell(headerCellEtiquetaTipoSolicitante);

                // Crear una tabla para los Datos Tipo Solicitante
                PdfPTable tableTipoSolicitante = new PdfPTable(1);
                tableTipoSolicitante.TotalWidth = 420; // Definir un ancho adecuado para la tabla
                tableTipoSolicitante.LockedWidth = true;

                // Agregar Celda del Tipo Solicitante
                PdfPCell headerCellTipoSolicitante = new PdfPCell(new Phrase(TipoSolicitante));
                headerCellTipoSolicitante.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellTipoSolicitante.BackgroundColor = BaseColor.WHITE;
                tableTipoSolicitante.AddCell(headerCellTipoSolicitante);

                // Crear una tabla para la Etiqueta Solicitante
                PdfPTable tableEtiquetaSolicitante = new PdfPTable(1);
                tableEtiquetaSolicitante.TotalWidth = 85; // Definir un ancho adecuado para la tabla
                tableEtiquetaSolicitante.LockedWidth = true;

                // Agregar Celda dela Etiqueta Tipo Solicitante
                PdfPCell headerCellEtiquetaSolicitante = new PdfPCell(new Phrase("Solicitante", fontCabeceras));
                headerCellEtiquetaSolicitante.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEtiquetaSolicitante.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEtiquetaSolicitante.AddCell(headerCellEtiquetaSolicitante);

                // Crear una tabla para los Datos Tipo Solicitante
                PdfPTable tableSolicitante = new PdfPTable(1);
                tableSolicitante.TotalWidth = 420; // Definir un ancho adecuado para la tabla
                tableSolicitante.LockedWidth = true;

                // Agregar Celda del Tipo Solicitante
                PdfPCell headerCellSolicitante = new PdfPCell(new Phrase(Solicitante));
                headerCellSolicitante.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellSolicitante.BackgroundColor = BaseColor.WHITE;
                tableSolicitante.AddCell(headerCellSolicitante);

                // Crear una tabla para la Etiqueta Telefono Propietario
                PdfPTable tableEtiquetaTelefonoPropietario = new PdfPTable(1);
                tableEtiquetaTelefonoPropietario.TotalWidth = 85; // Definir un ancho adecuado para la tabla
                tableEtiquetaTelefonoPropietario.LockedWidth = true;

                // Agregar Celda dela Etiqueta Telefono Propietario
                PdfPCell headerCellEtiquetaTelefonoPropietario = new PdfPCell(new Phrase("Teléfono (Propietario)", fontCabeceras));
                headerCellEtiquetaTelefonoPropietario.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEtiquetaTelefonoPropietario.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEtiquetaTelefonoPropietario.AddCell(headerCellEtiquetaTelefonoPropietario);

                // Crear una tabla para los Datos Telefono Propietario
                PdfPTable tableTelefonoPropietario = new PdfPTable(1);
                tableTelefonoPropietario.TotalWidth = 420; // Definir un ancho adecuado para la tabla
                tableTelefonoPropietario.LockedWidth = true;

                // Agregar Celda del Telefono Propietario
                PdfPCell headerCellTelefonoPropietario = new PdfPCell(new Phrase(Telefono1));
                headerCellTelefonoPropietario.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellTelefonoPropietario.BackgroundColor = BaseColor.WHITE;
                tableTelefonoPropietario.AddCell(headerCellTelefonoPropietario);

                // Crear una tabla para la Etiqueta Telefono Apoderado
                PdfPTable tableEtiquetaTelefonoApoderado = new PdfPTable(1);
                tableEtiquetaTelefonoApoderado.TotalWidth = 85; // Definir un ancho adecuado para la tabla
                tableEtiquetaTelefonoApoderado.LockedWidth = true;

                // Agregar Celda dela Etiqueta Telefono Apoderado
                PdfPCell headerCellEtiquetaTelefonoApoderado = new PdfPCell(new Phrase("Teléfono (Apoderado)", fontCabeceras));
                headerCellEtiquetaTelefonoApoderado.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellEtiquetaTelefonoApoderado.BackgroundColor = new BaseColor(0x2F, 0x32, 0x8A);
                tableEtiquetaTelefonoApoderado.AddCell(headerCellEtiquetaTelefonoApoderado);

                // Crear una tabla para los Datos Telefono Apoderado
                PdfPTable tableTelefonoApoderado = new PdfPTable(1);
                tableTelefonoApoderado.TotalWidth = 420; // Definir un ancho adecuado para la tabla
                tableTelefonoApoderado.LockedWidth = true;

                // Agregar Celda del Telefono Apoderado
                PdfPCell headerCellTelefonoApoderado = new PdfPCell(new Phrase(Telefono2));
                headerCellTelefonoApoderado.HorizontalAlignment = Element.ALIGN_CENTER;
                headerCellTelefonoApoderado.BackgroundColor = BaseColor.WHITE;
                headerCellTelefonoApoderado.Border = PdfPCell.BOX; // Establecer el estilo de borde
                headerCellTelefonoApoderado.BorderColor = BaseColor.BLACK; // Color del borde
                tableTelefonoApoderado.AddCell(headerCellTelefonoApoderado);

                // Agregamos la tabla al documento
                doc.Add(table);

                /*Posicionar El titulo*/
                PdfContentByte contentByte = writer.DirectContent;
                float xPosition = 250; // Coordenada X en puntos
                float yPosition = 750; // Coordenada Y en puntos
                TableTitulo.WriteSelectedRows(0, -1, xPosition, yPosition, contentByte);

                /*Posicionar El titulo 2*/
                PdfContentByte contentByteTitulo2 = writer.DirectContent;
                float xPositionTitulo2 = 260; // Coordenada X en puntos
                float yPositionTitulo2 = 725; // Coordenada Y en puntos
                TableTitulo2.WriteSelectedRows(0, -1, xPositionTitulo2, yPositionTitulo2, contentByteTitulo2);

                /*Posicionar Numero Ficha*/
                PdfContentByte contentByteFicha = writer.DirectContent;
                float xPositionFicha = 310; // Coordenada X en puntos
                float yPositionFicha = 700; // Coordenada Y en puntos
                tableFicha.WriteSelectedRows(0, -1, xPositionFicha, yPositionFicha, contentByteFicha);

                /*Posicionar Fecha*/
                PdfContentByte contentByteFecha = writer.DirectContent;
                float xPositionFecha = 450; // Coordenada X en puntos
                float yPositionFecha = 700; // Coordenada Y en puntos
                tableFecha.WriteSelectedRows(0, -1, xPositionFecha, yPositionFecha, contentByteFecha);

                /*Posicionar Estandar*/
                PdfContentByte contentByteEstandar = writer.DirectContent;
                float xPositionEstandar = 27; // Coordenada X en puntos
                float yPositionEstandar = 650; // Coordenada Y en puntos
                tableEstandar.WriteSelectedRows(0, -1, xPositionEstandar, yPositionEstandar, contentByteEstandar);

                /*Posicionar Original*/
                PdfContentByte contentByteOriginal = writer.DirectContent;
                float xPositionOriginal = 290; // Coordenada X en puntos
                float yPositionOriginal = 650; // Coordenada Y en puntos
                tableOriginal.WriteSelectedRows(0, -1, xPositionOriginal, yPositionOriginal, contentByteOriginal);

                /*Posicionar Folio*/
                PdfContentByte contentByteFolio = writer.DirectContent;
                float xPositionFolio = 450; // Coordenada X en puntos
                float yPositionFolio = 650; // Coordenada Y en puntos
                tableFolio.WriteSelectedRows(0, -1, xPositionFolio, yPositionFolio, contentByteOriginal);

                /*Posicionar Separador Inmueble*/
                PdfContentByte contentByteSeparadorInmueble = writer.DirectContent;
                float xPositionSeparadorInmueble = 27; // Coordenada X en puntos
                float yPositionSeparadorInmueble = 585; // Coordenada Y en puntos
                tableSeparadorInmueble.WriteSelectedRows(0, -1, xPositionSeparadorInmueble, yPositionSeparadorInmueble, contentByteSeparadorInmueble);

                /*Posicionar Etiqueta Propietario*/
                PdfContentByte contentByteEtiquetaPropietario = writer.DirectContent;
                float xPositionEtiquetaPropietario = 27; // Coordenada X en puntos
                float yPositionEtiquetaPropietario = 565; // Coordenada Y en puntos
                tableEtiquetaPropietario.WriteSelectedRows(0, -1, xPositionEtiquetaPropietario, yPositionEtiquetaPropietario, contentByteEtiquetaPropietario);

                /*Posicionar Propietario*/
                PdfContentByte contentBytePropietario = writer.DirectContent;
                float xPositionPropietario = 120; // Coordenada X en puntos
                float yPositionPropietario = 565; // Coordenada Y en puntos
                tablePropietario.WriteSelectedRows(0, -1, xPositionPropietario, yPositionPropietario, contentBytePropietario);

                /*Posicionar Etiqueta Ubicacion*/
                PdfContentByte contentByteEtiquetaUbicacion = writer.DirectContent;
                float xPositionEtiquetaUbicacion = 27; // Coordenada X en puntos
                float yPositionEtiquetaUbicacion = 540; // Coordenada Y en puntos
                tableEtiquetaUbicacion.WriteSelectedRows(0, -1, xPositionEtiquetaUbicacion, yPositionEtiquetaUbicacion, contentByteEtiquetaUbicacion);

                /*Posicionar Ubicacion*/
                PdfContentByte contentByteUbicacion = writer.DirectContent;
                float xPositionUbicacion = 120; // Coordenada X en puntos
                float yPositionUbicacion = 540; // Coordenada Y en puntos
                tableUbicacion.WriteSelectedRows(0, -1, xPositionUbicacion, yPositionUbicacion, contentByteUbicacion);

                /*Posicionar Separador Solicitante*/
                PdfContentByte contentByteSeparadorSolicitante = writer.DirectContent;
                float xPositionSeperadorSolicitante = 27; // Coordenada X en puntos
                float yPositionSeparadorSolicitante = 495; // Coordenada Y en puntos
                tableSeparadorSolicitante.WriteSelectedRows(0, -1, xPositionSeperadorSolicitante, yPositionSeparadorSolicitante, contentByteSeparadorSolicitante);

                /*Posicionar Etiqueta Tipo Solicitante*/
                PdfContentByte contentByteEtiquetaTipoSolicitante = writer.DirectContent;
                float xPositionEtiquetaTipoSolicitante = 27; // Coordenada X en puntos
                float yPositionEtiquetaTipoSolicitante = 470; // Coordenada Y en puntos
                tableEtiquetaTipoSolicitante.WriteSelectedRows(0, -1, xPositionEtiquetaTipoSolicitante, yPositionEtiquetaTipoSolicitante, contentByteEtiquetaTipoSolicitante);

                /*Posicionar Tipo Solicitante*/
                PdfContentByte contentByteTipoSolicitante = writer.DirectContent;
                float xPositionTipoSolicitante = 120; // Coordenada X en puntos
                float yPositionTipoSolicitante = 470; // Coordenada Y en puntos
                tableTipoSolicitante.WriteSelectedRows(0, -1, xPositionTipoSolicitante, yPositionTipoSolicitante, contentByteTipoSolicitante);

                /*Posicionar Etiqueta Nombre Solicitante*/
                PdfContentByte contentByteEtiquetaSolicitante = writer.DirectContent;
                float xPositionEtiquetaSolicitante = 27; // Coordenada X en puntos
                float yPositionEtiquetaSolicitante = 445; // Coordenada Y en puntos
                tableEtiquetaSolicitante.WriteSelectedRows(0, -1, xPositionEtiquetaSolicitante, yPositionEtiquetaSolicitante, contentByteEtiquetaSolicitante);

                /*Posicionar Nombre Solicitante*/
                PdfContentByte contentByteSolicitante = writer.DirectContent;
                float xPositionSolicitante = 120; // Coordenada X en puntos
                float yPositionSolicitante = 445; // Coordenada Y en puntos
                tableSolicitante.WriteSelectedRows(0, -1, xPositionSolicitante, yPositionSolicitante, contentByteSolicitante);

                /*Posicionar Etiqueta Telefono*/
                PdfContentByte contentByteEtiquetaTelefonoPropietario = writer.DirectContent;
                float xPositionEtiquetaTelefonoPropietario = 27; // Coordenada X en puntos
                float yPositionEtiquetaTelefonoPropietario = 420; // Coordenada Y en puntos
                tableEtiquetaTelefonoPropietario.WriteSelectedRows(0, -1, xPositionEtiquetaTelefonoPropietario, yPositionEtiquetaTelefonoPropietario, contentByteEtiquetaTelefonoPropietario);

                /*Pocionar Dato Telefono Propietario*/
                PdfContentByte contentByteTelefonoPropietario = writer.DirectContent;
                float xPositionTelefonoPropietario = 120; // Coordenada X en puntos
                float yPositionTelefonoPropietario = 420; // Coordenada Y en puntos
                tableTelefonoPropietario.WriteSelectedRows(0, -1, xPositionTelefonoPropietario, yPositionTelefonoPropietario, contentByteTelefonoPropietario);

                /*Posicionar Etiqueta Telefono Apoderado*/
                PdfContentByte contentByteEtiquetaTelefonoApoderado = writer.DirectContent;
                float xPositionEtiquetaTelefonoApoderado = 27; // Coordenada X en puntos
                float yPositionEtiquetaTelefonoApoderado = 390; // Coordenada Y en puntos
                tableEtiquetaTelefonoApoderado.WriteSelectedRows(0, -1, xPositionEtiquetaTelefonoApoderado, yPositionEtiquetaTelefonoApoderado, contentByteEtiquetaTelefonoApoderado);

                /*Pocionar Dato Telefono Apoderado*/
                PdfContentByte contentByteTelefonoApoderado = writer.DirectContent;
                float xPositionTelefonoApoderado = 120; // Coordenada X en puntos
                float yPositionTelefonoApoderado = 390; // Coordenada Y en puntos
                tableTelefonoApoderado.WriteSelectedRows(0, -1, xPositionTelefonoApoderado, yPositionTelefonoApoderado, contentByteTelefonoApoderado);

                PdfPTable TableSeguimiento = new PdfPTable(1);
                TableSeguimiento.TotalWidth = 500; // Definir un ancho adecuado para la tabla
                TableSeguimiento.LockedWidth = true;
                //// Agregamos el título 
                Font fontSeguimiento = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD); // Definimos la fuente con tamaño de 12 y negrita
                Paragraph Seguimiento = new Paragraph("PARA CONOCER LA SITUACIÓN DE SU TRÁMITE INGRESE A LA SIGUIENTE PÁGINA WEB https://eservicios2.aguascalientes.gob.mx/seguot/seguimientomovil/Catastro.aspx, DESCARGUE LA APP EN GOOGLE PLAY O APP STORE AGUASCALIENTES DIGITAL, O LEA EL CÓDIGO QR CON SU TELÉFONO CELULAR Y PROPORCIONE SU NÚMERO DE FOLIO.", fontTitulo);
                Seguimiento.Leading = 12; // Espaciado entre líneas
                Seguimiento.Alignment = Element.ALIGN_LEFT; // Alineación del título a la izquierda
                PdfPCell titleCellSeguimiento = new PdfPCell(Seguimiento);
                titleCellSeguimiento.HorizontalAlignment = Element.ALIGN_LEFT; // Alineación del contenido del título a la izquierda
                titleCellSeguimiento.VerticalAlignment = Element.ALIGN_BOTTOM; // Alineación vertical del contenido del título en la parte inferior
                titleCellSeguimiento.Border = Rectangle.NO_BORDER; // Sin bordes para la celda del título
                TableSeguimiento.AddCell(titleCellSeguimiento);

                /*Posicionar Seguimeinto*/
                PdfContentByte contentByteSeguimiento = writer.DirectContent;
                float xPositionSeguimiento = 27; // Coordenada X en puntos
                float yPositionSeguimiento = 94; // Coordenada Y en puntos
                TableSeguimiento.WriteSelectedRows(0, -1, xPositionSeguimiento, yPositionSeguimiento, contentByteSeguimiento);

                if (impresion == true)
                {
                    PdfPTable TableEntrega = new PdfPTable(1);
                    TableEntrega.TotalWidth = 500; // Definir un ancho adecuado para la tabla
                    TableEntrega.LockedWidth = true;
                    //// Agregamos el título 
                    Font fontEntrega = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD); // Definimos la fuente con tamaño de 12 y negrita
                    Paragraph Entrega = new Paragraph("Horario de entrega de levantamiento de Lunes a Viernes de 8:00 am a 2:30pm debera acudir el solicitante con copia de su idetificación al momento de la entrega Tel. 4499102520 EXT. 5154 EXT 5171 EXT. 5160", fontTitulo);
                    Entrega.Leading = 12; // Espaciado entre líneas
                    Entrega.Alignment = Element.ALIGN_LEFT; // Alineación del título a la izquierda
                    PdfPCell titleCellEntrega = new PdfPCell(Entrega);
                    titleCellEntrega.HorizontalAlignment = Element.ALIGN_LEFT; // Alineación del contenido del título a la izquierda
                    titleCellEntrega.VerticalAlignment = Element.ALIGN_BOTTOM; // Alineación vertical del contenido del título en la parte inferior
                    titleCellEntrega.Border = Rectangle.NO_BORDER; // Sin bordes para la celda del título
                    TableEntrega.AddCell(titleCellEntrega);

                    /*Posicionar Entrega*/
                    PdfContentByte contentByteEntrega = writer.DirectContent;
                    float xPositionEntrega = 27; // Coordenada X en puntos
                    float yPositionEntrega = 54; // Coordenada Y en puntos
                    TableEntrega.WriteSelectedRows(0, -1, xPositionEntrega, yPositionEntrega, contentByteEntrega);

                    PdfPTable TableResponsabilidad = new PdfPTable(1);
                    TableResponsabilidad.TotalWidth = 400; // Definir un ancho adecuado para la tabla
                    TableResponsabilidad.LockedWidth = true;
                    //// Agregamos el título 
                    Font fontResponsabilidad = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD); // Definimos la fuente con tamaño de 12 y negrita
                    Paragraph Responsabilidad = new Paragraph("NOTA: ES RESPONSABILIDAD DEL SOLICITANTE PRESENTAR ESTE DOCUMENTO AL MOMENTO DE LA ENTREGA DE LEVANTAMIENTO", fontTitulo);
                    Responsabilidad.Leading = 12; // Espaciado entre líneas
                    Responsabilidad.Alignment = Element.ALIGN_LEFT; // Alineación del título a la izquierda
                    PdfPCell titleCellResponsabilidad = new PdfPCell(Responsabilidad);
                    titleCellResponsabilidad.HorizontalAlignment = Element.ALIGN_LEFT; // Alineación del contenido del título a la izquierda
                    titleCellResponsabilidad.VerticalAlignment = Element.ALIGN_BOTTOM; // Alineación vertical del contenido del título en la parte inferior
                    titleCellResponsabilidad.Border = Rectangle.NO_BORDER; // Sin bordes para la celda del título
                    TableResponsabilidad.AddCell(titleCellResponsabilidad);


                    /*Posicionar Responsabilidad*/
                    PdfContentByte contentByteResponsabilidad = writer.DirectContent;
                    float xPositionResponsabilidad = 140; // Coordenada X en puntos
                    float yPositionResponsabilidad = 135; // Coordenada Y en puntos
                    TableResponsabilidad.WriteSelectedRows(0, -1, xPositionResponsabilidad, yPositionResponsabilidad, contentByteResponsabilidad);
                }

                string url = "https://eservicios2.aguascalientes.gob.mx/seguot/seguimientomovil/Catastro.aspx";
                string contenidoQR = url + "?folio=" + Folio;

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(contenidoQR, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20); // 20 es el tamaño de los módulos en pixeles

                // Convertir la imagen del código QR a un objeto iTextSharp
                iTextSharp.text.Image qrImage = iTextSharp.text.Image.GetInstance(qrCodeImage, System.Drawing.Imaging.ImageFormat.Png);

                // Ajustar tamaño de la imagen
                qrImage.ScaleToFit(100, 100); // Tamaño deseado de la imagen en el PDF

                // Definir coordenadas para la posición de la imagen
                float xPositionQR = 27; // Cambia estos valores según tu necesidad
                float yPositionQR = 115;// Cambia estos valores según tu necesidad

                // Obtener el contenido gráfico del documento
                PdfContentByte content = writer.DirectContent;

                // Posicionar la imagen en el contenido gráfico en las coordenadas especificadas
                qrImage.SetAbsolutePosition(xPositionQR, yPositionQR);
                content.AddImage(qrImage);

                // Cerramos el documento
                doc.Close();
                writer.Close();


            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "warningsalert('Error al Generar el Documento');", true);
            }

        }

        protected void CambiarEstatus(int tipoExp, string identidadExp, string tramite,string ClaveCatastral, string Ficha)
        {

            string TokenExp = ConfigurationManager.AppSettings["TokenManager"];
            int pagina = 0;
            string IdArchivo = string.Empty;
            string FechaExpedicion = string.Empty;
            string Folio = string.Empty;

            // Crear un cliente HTTP
            string UrlExpVal = ConfigurationManager.AppSettings["UrlWebServiceRespuesta"];
            var request = (HttpWebRequest)WebRequest.Create(UrlExpVal);//Desarrollo

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            //Configurar los datos de la peticion
            var postData = new StringBuilder();
            postData.Append("Tipopersona=" + tipoExp);
            postData.Append("&Identidad=" + identidadExp);
            postData.Append("&token=" + TokenExp);
            postData.Append("&Tramite=" + tramite);
            postData.Append("&Respuesta=" + "EL TRAMITE DE LEVANTAMIENTO TOPOGRAFICO CATASTRAL CON LA CLAVE "+ ClaveCatastral + "FUE ACEPTADO, SE GENERO EL NUMERO DE FICHA:"+ Ficha + ", EN BREVE EL TOPOGRAFO SE CONTACTARA POR TELEFONO PARA AGENDAR LA CITA DE LA INSPECCION");
            postData.Append("&Estatus=" + 1);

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
    }
}