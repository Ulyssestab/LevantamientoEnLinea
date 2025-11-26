using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Windows.Forms;
using LevantamientoEnLinea.DataModel;

namespace LevantamientoEnLinea.Clases
{

    public class Clase
    {
        GDB01001DataContext ContextoGDB = new GDB01001DataContext();
        WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();
        string ServidorIP = ConfigurationManager.AppSettings["IPServidor"];

        public SIS_PC_CLAVE_CATASTRAL Predio_Clave_Catastral(string CuentaOriginal)
        {
            try
            {
                string muni = "GDB01";
                string NombreGDB = "";
                if (CuentaOriginal.Length == 17)
                {
                    NombreGDB = muni + "0" + CuentaOriginal.Substring(0, 2);
                }
                else
                {
                    NombreGDB = muni + CuentaOriginal.Substring(5, 3);
                }
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
                GDB01001DataContext ContextoGDB = new GDB01001DataContext(conexionGDB);

                if (CuentaOriginal.Length == 17)
                {
                    
                    SIS_PC_CLAVE_CATASTRAL Info = (from record in ContextoGDB.SIS_PC_CLAVE_CATASTRAL
                                                   where record.CVE_CAT_ORI == CuentaOriginal && record.STATUSREGISTROTABLA == "ACTIVO"
                                                   select record).FirstOrDefault();
                    return Info;
                }
                else
                {
                    SIS_PC_CLAVE_CATASTRAL Info = (from record in ContextoGDB.SIS_PC_CLAVE_CATASTRAL
                                                   where record.CVE_CAT_EST == CuentaOriginal && record.STATUSREGISTROTABLA == "ACTIVO"
                                                   select record).FirstOrDefault();
                    return Info;
                }
            }
            catch (Exception ex)
            {
                return null;
            } 
        }

        public SIS_TRACAT_SOLICITUD_LEVANTAMIENTO ValidarSolicitud(string CuentaOriginal)
        {
            try
            {
                
                string NombreGDB = "WFTRAMITES";
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
                WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();

                if (CuentaOriginal.Length == 17)
                {

                    SIS_TRACAT_SOLICITUD_LEVANTAMIENTO Info = (from record in ContextoWftramites.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO
                                                               where record.CVE_CAT_ORI == CuentaOriginal && record.STATUSREGISTROTABLA == "ACTIVO"
                                                   select record).FirstOrDefault();
                    return Info;
                }
                else
                {
                    return null;
                }
                
            }
            catch (Exception ex)
            {
                
                return null;
            }
            
        }
        public void InsertarSolicitudLevantamientoFormulario(string cve_cat_ori, string solicitante,string CorreoElectronico, string callesolicitante,string NumExtSol, string NumIntSol, string AsentSol, string LocalidadSol, string MunicipioSol, string Tel1, string Tel2, string CallePredio, string NumeroExteriorPredio, string NumeroInteriorPredio, string AsentPredio, string LocalidadPredio, string MunicipioPredio, string FolioReal, string CoordX, string CoordY, string SupPredio, string FichaLevAnt, string tipopersona, string identidad, string tramite, string FechaNacimientoSolicitante, string TipoSolicitante, string CodigoPostalSolicitante, string CodigoPostalPredio, string Solicitante, string Motivo, bool impresion,string superficieEscritura, string CURP, string RFC, bool Subdivision)
        {
            DateTime fechahoy = DateTime.Now;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SolicitudLev = new SIS_TRACAT_SOLICITUD_LEVANTAMIENTO();
            SolicitudLev.STATUSREGISTROTABLA = "ACTIVO";
            SolicitudLev.CVE_CAT_ORI = cve_cat_ori;
            SolicitudLev.FECHAALTA = fechahoy;
            SolicitudLev.USUARIOALTA = "UsuarioExterno";
            SolicitudLev.SOLICITANTE = solicitante; 
            SolicitudLev.CALLE = callesolicitante; //Solicitante
            SolicitudLev.NUMERO_EXT = NumExtSol; //Solicitante
            SolicitudLev.NUMERO_INT = NumIntSol; //Solicitante
            SolicitudLev.ASENTAMIENTO = AsentSol; //Solicitante
            SolicitudLev.CODIGOPOSTAL_SOLICITANTE = CodigoPostalSolicitante;
            SolicitudLev.LOCALIDAD = LocalidadSol; //Solicitante
            SolicitudLev.MUNICIPIO = MunicipioSol; //Solicitante
            SolicitudLev.TELEFONO1 = Tel1; //Solicitante
            SolicitudLev.TELEFONO2 = Tel2; //Solicitante
            SolicitudLev.CALLE_PREDIO = CallePredio; //Predio
            SolicitudLev.NUMERO_PREDIO = NumeroExteriorPredio; //Predio
            SolicitudLev.NUM_INT_PREDIO = NumeroInteriorPredio;
            SolicitudLev.ASENTAMIENTO_PREDIO = AsentPredio; //Predio
            SolicitudLev.CODIGOPOSTAL_PREDIO = CodigoPostalPredio;
            SolicitudLev.LOCALIDAD_PREDIO = LocalidadPredio; //Predio
            SolicitudLev.MUNICIPIO_PREDIO = MunicipioPredio;//Predio
            SolicitudLev.FOLIO_REAL = FolioReal;//Predio
            SolicitudLev.COORDENADAUTM_X = CoordX; //Predio
            SolicitudLev.COORDENADAUTM_Y = CoordY; //Predio
            SolicitudLev.SUPERFICIE_PREDIO = SupPredio;//Predio
            SolicitudLev.FICHA_LEVANTAMIENTO_ANT = FichaLevAnt;//Predio
            SolicitudLev.CORREOELECTRONICO = CorreoElectronico;
            SolicitudLev.TIPOPERSONA = tipopersona;
            SolicitudLev.IDENTIDAD = identidad;
            SolicitudLev.IDPORTALTRAMITE = tramite;
            SolicitudLev.ESTATUS_TRAMITE = "REVISION CATASTRO";
            SolicitudLev.FECHA_NACIMIENTO_SOLICITANTE = FechaNacimientoSolicitante;
            SolicitudLev.TIPO_SOLICITANTE = TipoSolicitante;
            SolicitudLev.SOLICITANTE_DATO = Solicitante;
            SolicitudLev.MOTIVO = Motivo;
            SolicitudLev.IMPRESION = impresion;
            SolicitudLev.SUPERFICIE_ESCRITURA = superficieEscritura;
            SolicitudLev.CURP_SOLICITANTE = CURP;
            SolicitudLev.RFC_SOLICITANTE = RFC;
            SolicitudLev.SUBDIVISION = Subdivision;
            contextLev.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO.InsertOnSubmit(SolicitudLev);
            contextLev.SubmitChanges();
        }

        public Tramite ValidarTramites(string claveoriginal)
        {
            try
            {

                string NombreGDB = "WFTRAMITES";
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
                WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();

                if (claveoriginal.Length == 17)
                {

                    Tramite Info = (from record in ContextoWftramites.Tramite
                                                               where record.ClaveCatastralOriginal == claveoriginal && record.FK_CatEstatus == 2
                                                               select record).FirstOrDefault();
                    return Info;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public SIS_TRACAT_SOLICITUD_LEVANTAMIENTO obtenerFolioPago(string ClaveCatastral)
        {
            string Municipio = ClaveCatastral.Substring(0, 2);
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();

            try
            {
                SIS_TRACAT_SOLICITUD_LEVANTAMIENTO Info = (from record in ContextoWftramites.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO
                                        where record.PAGO.StartsWith("LC0" + Municipio)
                                        orderby record.OBJECTID descending
                                        select record).FirstOrDefault();
                return Info;



            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public void actualizarReferenciaPago(string cuentacatastral, string folio,string estatus)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET PAGO ='" + folio + "', ESTATUS_PAGO='"+ estatus + "'  WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void actualizarNota(string cuentacatastral)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET NOTA ='SE INGRESO DOCUMENTO FALTANTE'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void actualizarNotaRecibo(string cuentacatastral)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET NOTA ='SE INGRESO RECIBO DE PAGO'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void actualizarNotaPago(string cuentacatastral)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET NOTA ='SE INGRESO DOCUMENTO DE PAGO'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void InsertarenPagosEnLinea(string clave, string FolioPago)
        {
            DateTime fechahoy = DateTime.Now;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            PAGOSENLINEA SolicitudPagoLev = new PAGOSENLINEA();
            SolicitudPagoLev.STATUSREGISTROTABLA = "ACTIVO";
            SolicitudPagoLev.FOLIO_PAGO = FolioPago;
            SolicitudPagoLev.CVE_CAT_ORI = clave;
            SolicitudPagoLev.STATUS_PAGO = "PENDIENTE";
            SolicitudPagoLev.FECHAALTA = fechahoy;
            SolicitudPagoLev.TRAMITE = "LEVANTAMIENTO";

            contextLev.PAGOSENLINEA.InsertOnSubmit(SolicitudPagoLev);
            contextLev.SubmitChanges();
        }

        public PAGOSENLINEA BuscarfolioPagoEnLinea(string cvecatastral)
        {
            string Municipio = cvecatastral.Substring(0, 2);
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();

            try
            {
                PAGOSENLINEA Info = (from record in ContextoWftramites.PAGOSENLINEA
                                     where record.FOLIO_PAGO.StartsWith("LC0" + Municipio)
                                                           orderby record.OBJECTID descending
                                                           select record).FirstOrDefault();
                return Info;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PAGOSENLINEA BuscarPagoActivo(string cvecatastral)
        {
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();
            try
            {
                PAGOSENLINEA Info = (from record in ContextoWftramites.PAGOSENLINEA
                                     where record.CVE_CAT_ORI == cvecatastral && record.STATUSREGISTROTABLA =="ACTIVO" && record.TRAMITE =="LEVANTAMIENTO"
                                     select record).FirstOrDefault();
                return Info;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PAGOSENLINEA CrearReferenciaPago(string ClaveCatastral)
        {
            string Municipio = ClaveCatastral.Substring(0, 2);

            try
            {
                PAGOSENLINEA Info = (from record in ContextoWftramites.PAGOSENLINEA
                                     where record.FOLIO_PAGO.StartsWith("LTC0" + Municipio)
                                     orderby record.OBJECTID descending
                                     select record).FirstOrDefault();
                return Info;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void InsertarPagoLevantamiento(string CuentaOriginal, string UltimoFolio, string NombreConstribuyente)
        {
            DateTime fechahoy = DateTime.Now;
            string anio = fechahoy.Year.ToString();
            string FolioPago = string.Empty;
            string Municipio = CuentaOriginal.Substring(0, 2);

            if (UltimoFolio == "")
            {
                FolioPago = "LC0" + Municipio + anio + "000001";

            }
            else
            {
                string numerodeFolio = UltimoFolio.Substring(9, 6);
                int ConvertirNumeroFolio = Convert.ToInt32(numerodeFolio);

                if (ConvertirNumeroFolio < 9)
                {
                    int Incremento = ConvertirNumeroFolio + 1;
                    FolioPago = "LC0" + Municipio + anio + "00000" + Incremento.ToString();
                }
                if (ConvertirNumeroFolio >= 9 && ConvertirNumeroFolio < 99)
                {
                    int Incremento = ConvertirNumeroFolio + 1;
                    FolioPago = "LC0" + Municipio + anio + "0000" + Incremento.ToString();
                }
                if (ConvertirNumeroFolio >= 99 && ConvertirNumeroFolio < 999)
                {
                    int Incremento = ConvertirNumeroFolio + 1;
                    FolioPago = "LC0" + Municipio + anio + "000" + Incremento.ToString();
                }
                if (ConvertirNumeroFolio >= 9999 && ConvertirNumeroFolio < 9999)
                {
                    int Incremento = ConvertirNumeroFolio + 1;
                    FolioPago = "LC0" + Municipio + anio + "00" + Incremento.ToString();
                }
                if (ConvertirNumeroFolio >= 9999 && ConvertirNumeroFolio < 99999)
                {
                    int Incremento = ConvertirNumeroFolio + 1;
                    FolioPago = "LC0" + Municipio + anio + "0" + Incremento.ToString();
                }
                if (ConvertirNumeroFolio >= 99999 && ConvertirNumeroFolio < 999999)
                {
                    int Incremento = ConvertirNumeroFolio + 1;
                    FolioPago = "LC0" + Municipio + anio + Incremento.ToString();
                }



            }
            PAGOSENLINEA PagoLevantamiento = new PAGOSENLINEA();
            PagoLevantamiento.STATUSREGISTROTABLA = "ACTIVO";
            PagoLevantamiento.CVE_CAT_ORI = CuentaOriginal;
            PagoLevantamiento.FOLIO_PAGO = FolioPago;
            PagoLevantamiento.FECHAALTA = fechahoy;
            PagoLevantamiento.USUARIOALTA = NombreConstribuyente;
            PagoLevantamiento.STATUS_PAGO = "PENDIENTE";
            PagoLevantamiento.TRAMITE = "LEVANTAMIENTO";

            ContextoWftramites.PAGOSENLINEA.InsertOnSubmit(PagoLevantamiento);
            ContextoWftramites.SubmitChanges();
        }
        public string CrearFolioPagoLevantamiento(string cvecatastral)
        {
            
            string foliopago = string.Empty;
            string municipio = cvecatastral.Substring(0, 2);
            DateTime fechahoy = DateTime.Now;
            int year = fechahoy.Year;

            PAGOSENLINEA folio = BuscarfolioPagoEnLinea(cvecatastral);

            
            
            if (folio != null)
            {
                string refe = folio.FOLIO_PAGO;
                string consecutivo = refe.Substring(9, 6);
                int convert = Convert.ToInt32(consecutivo);
                if (convert < 9)
                {
                    int Incremento = convert + 1;
                    foliopago = "LC0" + municipio + year.ToString() + "00000" + Incremento.ToString();
                }
                if (convert >= 9 && convert < 99)
                {
                    int Incremento = convert + 1;
                    foliopago = "LC0" + municipio + year.ToString() + "0000" + Incremento.ToString();
                }
                if (convert >= 99 && convert < 999)
                {
                    int Incremento = convert + 1;
                    foliopago = "LC0" + municipio + year.ToString() + "000" + Incremento.ToString();
                }
                if (convert >= 9999 && convert < 9999)
                {
                    int Incremento = convert + 1;
                    foliopago = "LC0" + municipio + year.ToString() + "00" + Incremento.ToString();
                }
                if (convert >= 9999 && convert < 99999)
                {
                    int Incremento = convert + 1;
                    foliopago = "LC0" + municipio + year.ToString() + "0" + Incremento.ToString();
                }
                if (convert >= 99999 && convert < 999999)
                {
                    int Incremento = convert + 1;
                    foliopago = "LC0" + municipio + year.ToString() + Incremento.ToString();
                }
            }
            else
            {
                foliopago = "LC0" + municipio + year.ToString() + "000001";
            }
            return foliopago;
        }
        public void actualizarSolicitante(string cuentacatastral, string solicitante)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE PAGOSENLINEA SET USUARIOALTA ='"+ solicitante + "'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void actualizarSolicitudReferencia(string cuentacatastral, string referencia)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET PAGO ='"+ referencia + "'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void ActualizarEstatusPago(string cuentacatastral)
        {
            try
            {
                
                DateTime fecha = DateTime.Now;

                using (var contextoWftramites = new WFTramitesDataContext())
                {
                    var pago = contextoWftramites.PAGOSLEVANTAMIENTOS
                        .Where(p => p.CVE_CAT_ORI == cuentacatastral && p.ESTATUSREGISTROTABLA == "ACTIVO")
                        .FirstOrDefault();

                    if (pago != null)
                    {
                        pago.ESTATUS_PAGO = "PAGO APROBADO";
                        pago.FECHA_APLICADO = fecha;

                        contextoWftramites.SubmitChanges();  // Guarda los cambios en el contexto

                        Console.WriteLine("Actualización exitosa");
                    }
                    else
                    {
                        Console.WriteLine("No se encontró el registro para actualizar");
                    }
                }
            }
            catch (Exception Ex)
            {

            }
            //DateTime Fecha = DateTime.Now;
            //string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            //System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            //System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            //cmd.CommandType = System.Data.CommandType.Text;

            //cmd.CommandText = "UPDATE PAGOSLEVANTAMIENTOS SET ESTATUS_PAGO ='PAGO APROBADO',FECHA_APLICADO="+ Fecha + " WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND ESTATUSREGISTROTABLA= 'ACTIVO'";
            //cmd.Connection = sqlConnection1;
            //sqlConnection1.Open();
            //cmd.ExecuteNonQuery();
            //sqlConnection1.Close();
        }

        public SIS_PC_UBICACION UbicacionPredio(string cuentaoriginal)
        {
            try
            {
                string muni = "GDB01";
                string NombreGDB = "";
                if (cuentaoriginal.Length == 17)
                {
                    NombreGDB = muni + "0" + cuentaoriginal.Substring(0, 2);
                }
                else
                {
                    NombreGDB = muni + cuentaoriginal.Substring(5, 3);
                }
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
                GDB01001DataContext ContextoGDB = new GDB01001DataContext(conexionGDB);

                if (cuentaoriginal.Length == 17)
                {

                    SIS_PC_UBICACION Info = (from record in ContextoGDB.SIS_PC_UBICACION
                                             where record.CVE_CAT_ORI == cuentaoriginal && record.STATUSREGISTROTABLA == "ACTIVO"
                                                   select record).FirstOrDefault();
                    return Info;
                }
                else
                {
                    SIS_PC_UBICACION Info = (from record in ContextoGDB.SIS_PC_UBICACION
                                             where record.CVE_CAT_EST == cuentaoriginal && record.STATUSREGISTROTABLA == "ACTIVO"
                                                   select record).FirstOrDefault();
                    return Info;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
          
        }

        public SIS_PC_CENTROIDES BuscarCoordenadaPredio(string CVE_ESTANDAR)
        {

            try
            {
                string muni = "GDB01";
                string NombreGDB = "";
                if (CVE_ESTANDAR.Length == 17)
                {
                    NombreGDB = muni + "0" + CVE_ESTANDAR.Substring(0, 2);
                }
                else
                {
                    NombreGDB = muni + CVE_ESTANDAR.Substring(5, 3);
                }
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
                GDB01001DataContext ContextoGDB = new GDB01001DataContext(conexionGDB);
                SIS_PC_CENTROIDES InfoCoordenado = (from record in ContextoGDB.SIS_PC_CENTROIDES
                                                    where record.CVE_CAT_EST == CVE_ESTANDAR && record.STATUSREGISTROTABLA == "ACTIVO"
                                                      select record).FirstOrDefault();
                return InfoCoordenado;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public SIS_PC_SUPERFICIES2 BuscarSuperficiePredio(string ClaveCatastral)
        {
            string muni = "GDB01";
            string NombreGDB = "";
            if (ClaveCatastral.Length == 17)
            {
                NombreGDB = muni + "0" + ClaveCatastral.Substring(0, 2);
            }

            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            GDB01001DataContext ContextoGDB = new GDB01001DataContext(conexionGDB);
            try
            {
                SIS_PC_SUPERFICIES2 InfoSuperficie = (from record in ContextoGDB.SIS_PC_SUPERFICIES2
                                                      where record.CVE_CAT_ORI == ClaveCatastral && record.STATUSREGISTROTABLA == "ACTIVO"
                                                      select record).FirstOrDefault();
                return InfoSuperficie;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public void DescargarDocumento(string url, string ClaveCatastral, string NombreDocumento)
        {
            string urlAlmacenarArchivos = ConfigurationManager.AppSettings["UrlAlmacenarArchivos"];

            //string path = @"\\192.168.1.104\irc\Archivos\LevantamientoTopograficoEnLinea\" + ClaveCatastral;

            string path = @"\\"+ServidorIP+"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + ClaveCatastral;

            //string strFolder = @"\\192.168.1.104\irc\Archivos\LevantamientoTopograficoEnLinea\" + ClaveCatastral + "\\" + NombreDocumento;
            string strFolder = @"\\"+ServidorIP+"\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + ClaveCatastral + "\\" + NombreDocumento;

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                try
                {
                    using (WebClient webClient = new WebClient())
                    {
                        webClient.DownloadFile(url, strFolder);
                    }
                    
                }
                catch (Exception ex)
                {
                    
                }

            }
            else
            {
                try
                {
                    using (WebClient webClient = new WebClient())
                    {
                        webClient.DownloadFile(url, strFolder);
                    }
                    
                }
                catch (Exception EX)
                {
                    
                }

            }


        }

        public List<SIS_PC_PROPIETARIOS> BuscarPropietarioPredio(string ClaveCatastral)
        {
            
            string muni = "GDB01";
            string NombreGDB = "";
            
            NombreGDB = muni + "0" + ClaveCatastral.Substring(0, 2);
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            GDB01001DataContext ContextoGDB = new GDB01001DataContext(conexionGDB);
            try
            {
                List<SIS_PC_PROPIETARIOS> InfoSuperficie = (from record in ContextoGDB.SIS_PC_PROPIETARIOS
                                                      where record.CVE_CAT_ORI == ClaveCatastral && record.STATUSREGISTROTABLA == "ACTIVO"
                                                      select record).ToList();
                return InfoSuperficie;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public SIS_TRACAT_SOLICITUD_LEVANTAMIENTO BuscarTramite(string ClaveCatastral)
        {
            string NombreGDB = "";

            NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoGDB = new WFTramitesDataContext(conexionGDB);
            try
            {
                SIS_TRACAT_SOLICITUD_LEVANTAMIENTO InfoTramite = (from record in ContextoGDB.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO
                                                                  where record.CVE_CAT_ORI == ClaveCatastral && record.STATUSREGISTROTABLA == "ACTIVO"
                                                            select record).FirstOrDefault();
                return InfoTramite;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void actualizarestatus(string cuentacatastral)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET ESTATUS_TRAMITE ='REVISIÓN CATASTRO' WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND STATUSREGISTROTABLA = 'ACTIVO'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void ActualizarEstatusTramite(string cuentacatastral, string FICHA)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET ESTATUS_TRAMITE ='AGENDAR CITA',NOTA='SE GENERÓ FICHA' FOLIO_CATASTRO='" + FICHA + "' WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND STATUSREGISTROTABLA = 'ACTIVO'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void InsertarBitacoraLevantamiento(string ClaveCatastralOriginal, string ClaveCatastralEstandar)
        {
            DateTime fechahoy = DateTime.Now;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            SIS_TRACAT_LTC_MOVIMIENTOS MovimientoLevantamiento = new SIS_TRACAT_LTC_MOVIMIENTOS();
            MovimientoLevantamiento.STATUSREGISTROTABLA = "ACTIVO";
            MovimientoLevantamiento.FECHAALTAREGISTRO = fechahoy;
            MovimientoLevantamiento.USUARIOALTA = "UsuarioExterno";
            MovimientoLevantamiento.MOVIMIENTO = "El solicitante envio su tramite a revisión";
            MovimientoLevantamiento.CVE_CAT_ORI = ClaveCatastralOriginal;
            MovimientoLevantamiento.CVE_CAT_EST = ClaveCatastralEstandar;

            contextLev.SIS_TRACAT_LTC_MOVIMIENTOS.InsertOnSubmit(MovimientoLevantamiento);
            contextLev.SubmitChanges();
        }

        public void InsertarBitacoraLevantamientoActualizacion(string ClaveCatastralOriginal, string ClaveCatastralEstandar)
        {
            DateTime fechahoy = DateTime.Now;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            SIS_TRACAT_LTC_MOVIMIENTOS MovimientoLevantamiento = new SIS_TRACAT_LTC_MOVIMIENTOS();
            MovimientoLevantamiento.STATUSREGISTROTABLA = "ACTIVO";
            MovimientoLevantamiento.FECHAALTAREGISTRO = fechahoy;
            MovimientoLevantamiento.USUARIOALTA = "UsuarioExterno";
            MovimientoLevantamiento.MOVIMIENTO = "El solicitante corrigio y envio a catastro";
            MovimientoLevantamiento.CVE_CAT_ORI = ClaveCatastralOriginal;
            MovimientoLevantamiento.CVE_CAT_EST = ClaveCatastralEstandar;

            contextLev.SIS_TRACAT_LTC_MOVIMIENTOS.InsertOnSubmit(MovimientoLevantamiento);
            contextLev.SubmitChanges();
        }

        public void InsertarBitacoraLevantamientoPago(string ClaveCatastralOriginal, string ClaveCatastralEstandar)
        {
            DateTime fechahoy = DateTime.Now;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            SIS_TRACAT_LTC_MOVIMIENTOS MovimientoLevantamiento = new SIS_TRACAT_LTC_MOVIMIENTOS();
            MovimientoLevantamiento.STATUSREGISTROTABLA = "ACTIVO";
            MovimientoLevantamiento.FECHAALTAREGISTRO = fechahoy;
            MovimientoLevantamiento.USUARIOALTA = "UsuarioExterno";
            MovimientoLevantamiento.MOVIMIENTO = "El solicitante pago el Levantamiento, se generó ficha en espera de cita";
            MovimientoLevantamiento.CVE_CAT_ORI = ClaveCatastralOriginal;
            MovimientoLevantamiento.CVE_CAT_EST = ClaveCatastralEstandar;

            contextLev.SIS_TRACAT_LTC_MOVIMIENTOS.InsertOnSubmit(MovimientoLevantamiento);
            contextLev.SubmitChanges();
        }

        public PAGOSLEVANTAMIENTOS ObtenerFolioPagoLevantamiento(string ClaveCatastral)
        {
            string Municipio = ClaveCatastral.Substring(0, 2);
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();

            try
            {
                PAGOSLEVANTAMIENTOS Info = (from record in ContextoWftramites.PAGOSLEVANTAMIENTOS
                                            where record.CVE_CAT_ORI == ClaveCatastral && record.ESTATUSREGISTROTABLA== "ACTIVO"
                                                           orderby record.OBJECTID descending
                                                           select record).FirstOrDefault();
                return Info;



            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void ActualizarPaseACaja(string pasecaja, string cuentacatastral)
        {
            try
            {

                string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
                System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.CommandType = System.Data.CommandType.Text;

                cmd.CommandText = "UPDATE WFTRAMITES.dbo.PAGOSLEVANTAMIENTOS SET PASEACAJA ='" + pasecaja + "' WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND ESTATUSREGISTROTABLA = 'ACTIVO'";
                cmd.Connection = sqlConnection1;
                sqlConnection1.Open();
                cmd.ExecuteNonQuery();
                sqlConnection1.Close();
            }
            catch(Exception ex)
            {
                
            }
        }

        public int ValidarTramiteLevantamiento(string cveestandar)
        {
            int fichainv = 0;
            string nombreBD = "WFTRAMITES";
            string conexionGDBVal = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            SqlConnection cnnVal;
            cnnVal = new SqlConnection(conexionGDBVal);
            cnnVal.Open();
            if (cveestandar.Length == 17)
            {
                String sqlValLev = @"SELECT top 1 * FROM [" + nombreBD + "].[dbo].[SIS_TRACAT_LEVANTAMIENTOS] WHERE CVE_CAT_ORI='" + cveestandar + "' and STATUSREGISTROTABLA='ACTIVO' order by OBJECTID desc";
                SqlCommand cmdValLev = new SqlCommand(sqlValLev, cnnVal);
                SqlDataReader readerValLev = cmdValLev.ExecuteReader();
                if (readerValLev.HasRows)
                {
                    while (readerValLev.Read())
                    {
                        fichainv = readerValLev.GetInt32(3);
                    }
                }
                else
                {
                    fichainv = 0;
                }
            }
            if (cveestandar.Length == 31)
            {
                String sqlValLev = @"SELECT top 1 * FROM [" + nombreBD + "].[dbo].[SIS_TRACAT_LEVANTAMIENTOS] WHERE CVE_CAT_EST='" + cveestandar + "' and STATUSREGISTROTABLA='ACTIVO' order by OBJECTID desc";
                SqlCommand cmdValLev = new SqlCommand(sqlValLev, cnnVal);
                SqlDataReader readerValLev = cmdValLev.ExecuteReader();
                if (readerValLev.HasRows)
                {
                    while (readerValLev.Read())
                    {
                        fichainv = readerValLev.GetInt32(3);
                    }
                }
                else
                {
                    fichainv = 0;
                }

            }

            cnnVal.Close();

            return fichainv;
        }

        public int GenerarFolioLevantamiento()
        {
            DateTime fechahoy = DateTime.Now;
            int anio = fechahoy.Year;
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            SqlConnection cnn;
            cnn = new SqlConnection(conexionGDB);
            cnn.Open();
            int Folio = 0;

            string NombreGDB = "WFTRAMITES";
            try
            {
                String sqlFolLev = @"SELECT top 1 * FROM [" + NombreGDB + "].[dbo].[SIS_TRACAT_LEVANTAMIENTOS] order by OBJECTID desc";
                SqlCommand cmdFolioLev = new SqlCommand(sqlFolLev, cnn);
                SqlDataReader readerLev = cmdFolioLev.ExecuteReader();

                while (readerLev.Read())
                {
                    int ficbd = readerLev.GetInt32(3);
                    int an = readerLev.GetInt32(4);
                    if (anio != an)
                    {
                        Folio = 1;

                    }
                    else
                    {
                        Folio = ficbd + 1;

                    }
                }
                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error select: " + ex.ToString());
            }
            return Folio;
        }

        public string obtenerClaveGeneral(string clave)
        {
            string cve_std = string.Empty;
            string cve_ori = string.Empty;
            string cve = string.Empty;
            try
            {
                string muni = "GDB01";
                string NombreGDBCG = "";
                if (clave.Length == 31)
                {
                    NombreGDBCG = muni + clave.Substring(5, 3);
                    string conexionGDBCG = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDBCG + "ConnectionString"].ConnectionString;
                    SqlConnection cnncg;
                    cnncg = new SqlConnection(conexionGDBCG);
                    cnncg.Open();
                    String sqlCG = @"SELECT * FROM [" + NombreGDBCG + "].[sde].[SIS_PC_CLAVE_CATASTRAL] WHERE CVE_CAT_EST='" + clave + "' and STATUSREGISTROTABLA='ACTIVO' order by OBJECTID desc";
                    SqlCommand cmdCG = new SqlCommand(sqlCG, cnncg);
                    SqlDataReader readerCG = cmdCG.ExecuteReader();
                    if (readerCG.HasRows)
                    {
                        while (readerCG.Read())
                        {
                            if (!readerCG.IsDBNull(12))
                            {
                                cve = readerCG.GetString(12);
                            }
                            else
                            {
                                cve = "";
                            }

                        }
                    }
                }
                else
                {
                    NombreGDBCG = muni + "0" + clave.Substring(0, 2);
                    string conexionGDBCG = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDBCG + "ConnectionString"].ConnectionString;
                    SqlConnection cnncg;
                    cnncg = new SqlConnection(conexionGDBCG);
                    cnncg.Open();
                    String sqlCG = @"SELECT * FROM [" + NombreGDBCG + "].[sde].[SIS_PC_CLAVE_CATASTRAL] WHERE CVE_CAT_ORI='" + clave + "' and STATUSREGISTROTABLA='ACTIVO' order by OBJECTID desc";
                    SqlCommand cmdCG = new SqlCommand(sqlCG, cnncg);
                    SqlDataReader readerCG = cmdCG.ExecuteReader();

                    if (readerCG.HasRows)
                    {
                        while (readerCG.Read())
                        {
                            if (!readerCG.IsDBNull(11))
                            {
                                cve = readerCG.GetString(11);
                            }
                            else
                            {
                                cve = "";
                            }
                        }
                    }
                    else
                    {
                        cve = "no existe";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error select: " + ex.ToString());

            }

            return cve;

        }

        public void InsertarLevantamientoSQLTOLINQ(string UsuarioAlta, int Ficha, string estandar, string original, string propietario, string ubicacion, string solicitante, string telpropietario, string telapoderado, string tipo, string controlfolio, string nombretramitador)
        {
            DateTime fechahoy = DateTime.Now;
            int anio = fechahoy.Year;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            SIS_TRACAT_LEVANTAMIENTOS SolicitudLevantamiento = new SIS_TRACAT_LEVANTAMIENTOS();
            SolicitudLevantamiento.ALTAREGISTROTABLA = fechahoy;
            SolicitudLevantamiento.USUARIOALTA = UsuarioAlta;
            SolicitudLevantamiento.FICHA = Ficha;
            SolicitudLevantamiento.ANO = anio;
            SolicitudLevantamiento.CVE_CAT_EST = estandar;
            SolicitudLevantamiento.CVE_CAT_ORI = original;
            SolicitudLevantamiento.PROPIETARIO = propietario;
            SolicitudLevantamiento.UBICACION = ubicacion;
            SolicitudLevantamiento.SOLICITANTE = solicitante;
            SolicitudLevantamiento.TEL = telpropietario;
            SolicitudLevantamiento.TEL2 = telapoderado;
            SolicitudLevantamiento.TIPO_SOLICITANTE = tipo;
            SolicitudLevantamiento.STATUSREGISTROTABLA = "ACTIVO";
            SolicitudLevantamiento.CONTROLFOLIO = controlfolio;
            SolicitudLevantamiento.TAREA = "SOLICITUD";
            SolicitudLevantamiento.TRAMITADOR = nombretramitador;
            contextLev.SIS_TRACAT_LEVANTAMIENTOS.InsertOnSubmit(SolicitudLevantamiento);
            contextLev.SubmitChanges();

        }

        public void actualizarPagoLevantamiento(string cuentacatastral, string respuesta)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE PAGOSLEVANTAMIENTOS SET ESTATUS_PAGO ='"+ respuesta + "'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void actualizarEliminarPago(string cuentacatastral)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE PAGOSLEVANTAMIENTOS SET ESTATUSREGISTROTABLA ='ELIMINADO' WHERE ESTATUSREGISTROTABLA = 'ACTIVO' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public PAGOSLEVANTAMIENTOS ObtenerPagoLevantamiento(string ClaveCatastral)
        {
            string Municipio = ClaveCatastral.Substring(0, 2);

            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();
            try
            {
                PAGOSLEVANTAMIENTOS Info = (from record in ContextoWftramites.PAGOSLEVANTAMIENTOS
                                            where record.CVE_CAT_ORI == ClaveCatastral && record.ESTATUSREGISTROTABLA == "ACTIVO"
                                            select record).FirstOrDefault();

                return Info;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GeneraReferenciaPago(string folio)
        {
           // Extraer las partes del folio
            string municipio = folio.Substring(3, 3);
            string ano = folio.Substring(6, 4);
            string consecutivoStr = folio.Substring(10, 6);

            // Convertir el consecutivo a un número entero
            int consecutivo = int.Parse(consecutivoStr);

            // Incrementar el consecutivo en uno
            consecutivo++;

            // Formatear el nuevo consecutivo a 6 dígitos con ceros a la izquierda
            string nuevoConsecutivoStr = consecutivo.ToString("D6");

            // Construir el nuevo folio
            string nuevoFolio = "LTC" + municipio + ano + nuevoConsecutivoStr;

            return nuevoFolio;
        }

        public void InsertarPagoLevantamientoNuevo(string CuentaOriginal, string UltimoFolio, string NombreConstribuyente, string TotalPago, string clavepago)
        {
            DateTime fechahoy = DateTime.Now;
            string anio = fechahoy.Year.ToString();
            string FolioPago = string.Empty;
            string Municipio = CuentaOriginal.Substring(0, 2);

            PAGOSLEVANTAMIENTOS PagoLevantamiento = new PAGOSLEVANTAMIENTOS();
            PagoLevantamiento.ESTATUSREGISTROTABLA = "ACTIVO";
            PagoLevantamiento.CVE_CAT_ORI = CuentaOriginal;
            PagoLevantamiento.FOLIO_PAGO = UltimoFolio;
            PagoLevantamiento.FECHA_ALTA = fechahoy;
            PagoLevantamiento.USUARIOALTA = "UsuarioExterno";
            PagoLevantamiento.SOLICITANTE = NombreConstribuyente;
            PagoLevantamiento.TOTALPAGO = TotalPago;
            PagoLevantamiento.CLAVE_PAGO = clavepago;
            PagoLevantamiento.ESTATUS_PAGO = "PENDIENTE DE RECIBIR PAGO";

            ContextoWftramites.PAGOSLEVANTAMIENTOS.InsertOnSubmit(PagoLevantamiento);
            ContextoWftramites.SubmitChanges();
        }

        public void ActualizarFicha(string cuentacatastral,string Ficha)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET FOLIO_CATASTRO ='"+ Ficha + "' WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND STATUSREGISTROTABLA = 'ACTIVO'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        //public void ActualizarEstatusExpediente(int tipo, string identidad,int tramite,string clavecatastral,string ficha)
        //{
        //    try
        //    {
        //        string token = ConfigurationManager.AppSettings["TokenManager"];
        //        ServiciosExpediente.WSExpedienteSoapClient ServicioExpediente = new ServiciosExpediente.WSExpedienteSoapClient();

        //        ServicioExpediente.WS_ExpedienteTramiteRespuesta(tipo, identidad,token, tramite, "El trámite de Levantamiento Topográfico Catastral con la clave"+ clavecatastral + " fue aceptado, se generó el número de Ficha: "+ ficha +", En breve el topógrafo se contactará por teléfono para agendar la cita de la inspección",1);
        //    }
        //    catch (Exception ex)
        //    {

        //    }
            

        //}

        public void InsertarSeguimientoLevantamiento(string Ficha, int tipoProceso, int coordinacion, int estatusTramite, string tarea, string tipoFlujo, string observaciones, int duracion, int orden, int opcionesSistema)
        {
            SeguimientoTramite Seguimiento_Levantamiento = new SeguimientoTramite();

            DateTime fecha = DateTime.Now;
            Seguimiento_Levantamiento.FK_NumeroTramite = Ficha;
            Seguimiento_Levantamiento.FK_Cat_TipoProcesoTramite = tipoProceso;
            Seguimiento_Levantamiento.FK_Cat_Coordinacion = coordinacion;
            Seguimiento_Levantamiento.FK_Cat_EstatusTramite = estatusTramite;
            Seguimiento_Levantamiento.Tarea = tarea;
            Seguimiento_Levantamiento.TipoFlujo = tipoFlujo;
            Seguimiento_Levantamiento.Observaciones = observaciones;
            Seguimiento_Levantamiento.Duracion = duracion;
            Seguimiento_Levantamiento.Orden = orden;
            Seguimiento_Levantamiento.FK_Cat_OpcionesSistema = opcionesSistema;

            ContextoWftramites.SeguimientoTramite.InsertOnSubmit(Seguimiento_Levantamiento);
            ContextoWftramites.SubmitChanges();

        }

        public FICHATEMPLEVANTAMIENTO ConsultarTablaFichaTemporal()
        {

            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();
            try
            {
                FICHATEMPLEVANTAMIENTO ultimoRegistro = (from record in ContextoWftramites.FICHATEMPLEVANTAMIENTO
                                                         orderby record.OBJECTID descending
                                                         select record).FirstOrDefault();

                return ultimoRegistro;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string IncremetarFicha(string FichaTemp)
        {
            // Dividir el folio en partes (por ejemplo, "T1" y "2023")
            string[] partes = FichaTemp.Split('/');
            string prefijo = partes[0];
            string anio = partes[1];

            int Convertanio = Convert.ToInt32(anio);

            // Obtener el año actual
            int anioActualCalculado = DateTime.Now.Year;
            // Verificar si el año del folio es el mismo que el año actual
            if (Convertanio != anioActualCalculado)
            {
                string Folio = "T1/" + anioActualCalculado.ToString();
                return Folio;
            }
            else
            {
                string number = prefijo.Substring(1);
                int convertnumber = Convert.ToInt32(number);
                int incrementar = convertnumber + 1;
                string Folio = "T" + incrementar.ToString() + "/" + anio;

                return Folio;
            }
        }
        /**/
        public void InsertarTramite(string CveCatastralOriginal,string CveCatastralEstandar,string Ficha )
        {
            Tramite ObjetoTramite = new Tramite();

            DateTime fecha = DateTime.Now;
            ObjetoTramite.ClaveCatastralOriginal = CveCatastralOriginal;
            ObjetoTramite.ClaveCatastralEstandar = CveCatastralEstandar;
            ObjetoTramite.FechaInicial = fecha;
            ObjetoTramite.FechaFinal = null;
            ObjetoTramite.FK_CatEstatus = 2;
            ObjetoTramite.Pagado = false;
            ObjetoTramite.Condonado = false;
            ObjetoTramite.FK_Cat_Notaria = 0;
            ObjetoTramite.Prioridad = "Alta";
            ObjetoTramite.Observaciones = null;
            ObjetoTramite.FK_Cat_TipodeProcesoTramite = 4026;
            ObjetoTramite.FK_NombreUsuario = "UsuarioExterno";
            ObjetoTramite.Region = null;
            ObjetoTramite.Manzana = null;
            ObjetoTramite.Lote = null;
            ObjetoTramite.Departamento = null;
            ObjetoTramite.FK_Cat_TipodePredio = 1;
            ObjetoTramite.NumeroCuenta = null;
            ObjetoTramite.Delegacion = 0;
            ObjetoTramite.NumeroTramite = Ficha;
            ObjetoTramite.FK_Cat_Solicitante =1;
            ObjetoTramite.NombrePersonalSolicitante = null;
            ObjetoTramite.ObservacionAclaracion = null;
            ObjetoTramite.Procede = null;
            ObjetoTramite.Entidad = null;
            ObjetoTramite.Tipo = "LEVANTAMIENTO TOPOGRAFICO";
            ObjetoTramite.Año = null;
            ObjetoTramite.Consecutivo = null;
            ObjetoTramite.Derivada = null;
            ObjetoTramite.TipoBusqueda = null;
            ObjetoTramite.Bloqueado = null;
            ObjetoTramite.Reserva = null;
            ObjetoTramite.Rechazado = false;
            ObjetoTramite.NumeroClave = null;
            ObjetoTramite.NumeroCuentas = null;
            ObjetoTramite.Excentopago = null;
            ObjetoTramite.FK_Cat_TipoClaveCatastralGenerada = null;
            ObjetoTramite.FK_Cat_TipoInspeccion = null;
            ObjetoTramite.PagarReingreso = null;
            ObjetoTramite.NumeroTramiteSIC = null;
            ObjetoTramite.NumeroTramiteValuacion = null;
            ObjetoTramite.ProntoPago = null;
            ObjetoTramite.Sector = null;
            ObjetoTramite.Localidad = null;
            ObjetoTramite.Predio = null;
            ObjetoTramite.Edificio = null;
            ObjetoTramite.Unidad = null;
            ObjetoTramite.Zona = null;
            ObjetoTramite.FK_Cat_Municipio = 1;
            ObjetoTramite.RequiereCartografia = false;
            ObjetoTramite.ObjectId_Cartografico = null;
            ObjetoTramite.Condominio = null;
            ObjetoTramite.OtroEstado = null;
            ObjetoTramite.Folio = "0";
            ObjetoTramite.Corett = null;
            ObjetoTramite.FK_Cat_Dependencia = null;
            ObjetoTramite.Habilitado = true;
            ObjetoTramite.SuperficieConstruccion = null;
            ObjetoTramite.SuperficieTerreno = null;
            ObjetoTramite.usuarioSolicitante = "UsuarioExterno";
            ObjetoTramite.Observaciones_Rechazo_Direccion = null;
            ObjetoTramite.FK_CatCoordinacion = "1";
            ObjetoTramite.USUARIOCANCELA = null;

            ContextoWftramites.Tramite.InsertOnSubmit(ObjetoTramite);
            ContextoWftramites.SubmitChanges();

        }

        public void InsertarFichaTemporal(string CVE_CAT_ORI, string Ficha)
        {
            FICHATEMPLEVANTAMIENTO ObjetoFichaTemporal = new FICHATEMPLEVANTAMIENTO();

            DateTime fecha = DateTime.Now;
            ObjetoFichaTemporal.CVE_CAT_ORI = CVE_CAT_ORI;
            ObjetoFichaTemporal.FECHAALTA = fecha;
            ObjetoFichaTemporal.STATUSREGISTROTABLA = "ACTIVO";
            ObjetoFichaTemporal.FICHA = Ficha;
            ObjetoFichaTemporal.FECHABAJA = null;

            ContextoWftramites.FICHATEMPLEVANTAMIENTO.InsertOnSubmit(ObjetoFichaTemporal);
            ContextoWftramites.SubmitChanges();

        }

        public FICHATEMPLEVANTAMIENTO BuscarFichaTemporal(string ClaveCatastral)
        {
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;

            using (WFTramitesDataContext ContextoGDB = new WFTramitesDataContext(conexionGDB))
            {
                try
                {
                    FICHATEMPLEVANTAMIENTO InfoTramite = (from record in ContextoGDB.FICHATEMPLEVANTAMIENTO
                                                          where record.CVE_CAT_ORI == ClaveCatastral && record.STATUSREGISTROTABLA == "ACTIVO"
                                                          select record).FirstOrDefault();

                    return InfoTramite;
                }
                catch (Exception ex)
                {
                    // Manejo de excepciones (puedes imprimir el mensaje de error, hacer un registro, etc.)
                    return null;
                }
            }
        }

        public void ActualizarFichaSeguimiento(string FichaTemp, string FichaDefinitiva )
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.SeguimientoTramite SET Fk_NumeroTramite ='" + FichaDefinitiva + "' WHERE Fk_NumeroTramite = '" + FichaTemp + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void ActualizarSeguimientoTramiteFichayPago(string Ficha)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.SeguimientoTramite SET Fk_Cat_EstatusTramite =5 WHERE Fk_NumeroTramite = '" + Ficha + "' AND Fk_Cat_OpcionesSistema = 5305 OR Fk_Cat_OpcionesSistema =5304";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void ActualizarFichaenTramite(string ClaveCatastralOriginal, string FichaTemporal, string FichaDefinitiva)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.Tramite SET NumeroTramite ='"+ FichaDefinitiva + "' WHERE NumeroTramite = '" + FichaTemporal+"' AND ClaveCatastralOriginal='"+ ClaveCatastralOriginal + "'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public Tramite ValidarTramitesTD(string claveoriginal)
        {
            try
            {

                string NombreGDB = "WFTRAMITES";
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
                WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();

                if (claveoriginal.Length == 17)
                {

                    Tramite Info = (from record in ContextoWftramites.Tramite
                                    where record.ClaveCatastralOriginal == claveoriginal && record.FK_CatEstatus == 2 && record.Tipo == "SOLICITUD DE TRASLADO DE DOMINIO"
                                    select record).FirstOrDefault();
                    return Info;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PAGOSLEVANTAMIENTOS ObtenerFolioPagoExcedente()
        {
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;
            WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext();
            try
            {
                PAGOSLEVANTAMIENTOS Info = (from record in ContextoWftramites.PAGOSLEVANTAMIENTOS
                                            orderby record.OBJECTID descending
                                            select record).FirstOrDefault();

                return Info;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void InsertarVigenciaCLG(string ClaveCatastral,DateTime Fecha, string volanterpp, string FolioReal, int dias)
        {
            DateTime fechahoy = DateTime.Now;
            WFTramitesDataContext contextLev = new WFTramitesDataContext();
            HISTORIAL_CLG InsertarCLG = new HISTORIAL_CLG();
            InsertarCLG.STATUSREGISTROTABLA = "ACTIVO";
            InsertarCLG.CVE_CAT_ORI = ClaveCatastral;
            InsertarCLG.FECHA_EXPEDICION = Fecha;
            InsertarCLG.VOLANTE = volanterpp;
            InsertarCLG.FOLIO_REAL = FolioReal;
            InsertarCLG.VIGENTE = "VIGENTE";
            InsertarCLG.DIASRESTANTES = dias;
            contextLev.HISTORIAL_CLG.InsertOnSubmit(InsertarCLG);
            contextLev.SubmitChanges();
        }

        public HISTORIAL_CLG ConsultarVigenciaCLG(string ClaveCatastral)
        {
            string NombreGDB = "WFTRAMITES";
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;

            try
            {
                using (WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext())
                {
                    HISTORIAL_CLG Info = (from record in ContextoWftramites.HISTORIAL_CLG
                                          where record.CVE_CAT_ORI == ClaveCatastral && record.STATUSREGISTROTABLA == "ACTIVO"
                                          orderby record.OBJECTID descending
                                          select record).FirstOrDefault();

                    return Info;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void ActualizarEstatusRechazo(string cuentacatastral, string documentorechazado)
        {
            string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
            cmd.CommandType = System.Data.CommandType.Text;

            cmd.CommandText = "UPDATE WFTRAMITES.dbo.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET ESTATUS_TRAMITE ='RECHAZADO',DOCUMENTOS_RECHAZADOS='"+ documentorechazado + "',NOTA='Se vencio el CLG antes del pago.',OBSERVACION_RECHAZO='Certificado de Libertad de Gravamen Vencido.'   WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND STATUSREGISTROTABLA = 'ACTIVO'";
            cmd.Connection = sqlConnection1;
            sqlConnection1.Open();
            cmd.ExecuteNonQuery();
            sqlConnection1.Close();
        }

        public void EliminarCLGVencido(string ClaveCatastral)
        {
            try
            {
                string RutaDocumento = @"\\" + ServidorIP + "\\irc\\Archivos\\LevantamientoTopograficoEnLinea\\" + ClaveCatastral + "\\CLG.pdf";
                if (File.Exists(RutaDocumento))
                {
                    File.Delete(RutaDocumento);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al intentar eliminar el archivo: {ex.Message}");
            }
        }

        public void ActualizarEstatusVigenciaCLG(string cuentacatastral)
        {
            try
            {
                string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
                System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.CommandType = System.Data.CommandType.Text;

                cmd.CommandText = "UPDATE WFTRAMITES.dbo.HISTORIAL_CLG SET STATUSREGISTROTABLA ='ELIMINADO' WHERE CVE_CAT_ORI = '" + cuentacatastral + "' AND STATUSREGISTROTABLA = 'ACTIVO'";
                cmd.Connection = sqlConnection1;
                sqlConnection1.Open();
                cmd.ExecuteNonQuery();
                sqlConnection1.Close();
            }
            catch (Exception ex)
            {

            }
            
        }

        public void ActualizarEstatusExpediente(string tipo, string identidad, string tramite, string clavecatastral, Page page)
        {
            // Crear un cliente HTTP
            string UrlExpVal = ConfigurationManager.AppSettings["UrlWebServiceRespuesta"];
            var request = (HttpWebRequest)WebRequest.Create(UrlExpVal);
            string TokenExp = ConfigurationManager.AppSettings["TokenManager"];

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            //Configurar los datos de la peticion
            var postData = new StringBuilder();
            postData.Append("Tipopersona=" + tipo);
            postData.Append("&Identidad=" + identidad);
            postData.Append("&token=" + TokenExp);
            postData.Append("&Tramite=" + tramite);
            postData.Append("&Respuesta=" + "Espera a la revision de documentos por parte del Instituto Registral y Catastral: Direccion General de Catastro.");
            postData.Append("&Estatus=" + "0");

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
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "warningsalert('Error en el Expediente Digital, contacte con soporte.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(page, GetType(), "Popup", "sussessalert('El Estatus del Expediente Digital Cambio.');", true);
                }
            }
            catch (Exception Exv)
            {

            }
        }

        public void ActualizarControldeFolios(string cuentacatastral,string ControlFolio)
        {
            try
            {


                string conexion = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
                System.Data.SqlClient.SqlConnection sqlConnection1 = new System.Data.SqlClient.SqlConnection(conexion);
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand();
                cmd.CommandType = System.Data.CommandType.Text;

                cmd.CommandText = "UPDATE WFTRAMITES.dbo.SIS_TRACAT_SOLICITUD_LEVANTAMIENTO SET CONTROLFOLIO ='" + ControlFolio + "'   WHERE STATUSREGISTROTABLA = 'ACTIVO' AND USUARIOALTA='UsuarioExterno' AND CVE_CAT_ORI = '" + cuentacatastral + "'";
                cmd.Connection = sqlConnection1;
                sqlConnection1.Open();
                cmd.ExecuteNonQuery();
                sqlConnection1.Close();
            }
            catch (Exception ex)
            {

            }
        }

        public IEnumerable<PAGOSLEVANTAMIENTOS> DatosParaGridPago(string ClaveCatastral)
        {
            try
            {
                string NombreGDB = "WFTRAMITES";
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;

                using (WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext(conexionGDB))
                {
                    // Consulta que devuelve los registros filtrados por ClaveCatastral y que están activos
                    var Info = from record in ContextoWftramites.PAGOSLEVANTAMIENTOS
                               where record.ESTATUSREGISTROTABLA.Equals("ACTIVO")
                                     && record.CVE_CAT_ORI.Equals(ClaveCatastral)
                               select record;

                    return Info.ToList(); // Convierte la consulta a una lista y la devuelve
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PAGOSLEVANTAMIENTOS DatosPago(string ClaveCatastral)
        {
            try
            {
                string NombreGDB = "WFTRAMITES";
                string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings[NombreGDB + "ConnectionString"].ConnectionString;

                using (WFTramitesDataContext ContextoWftramites = new WFTramitesDataContext(conexionGDB))
                {
                    // Consulta que devuelve el registro filtrado por ClaveCatastral y que está activo
                    var pagoLevantamiento = (from record in ContextoWftramites.PAGOSLEVANTAMIENTOS
                                             where record.ESTATUSREGISTROTABLA.Equals("ACTIVO")
                                                   && record.CVE_CAT_ORI.Equals(ClaveCatastral)
                                             select record).FirstOrDefault(); // Devuelve el primer registro o null si no hay coincidencias

                    return pagoLevantamiento; // Devuelve el objeto PAGOSLEVANTAMIENTOS o null
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Error al obtener los datos de pago", ex);
            }
        }

        public List<TRAMITADORES> ObtenerDatosTramitadores(string Tramite)
        {
            List<TRAMITADORES> tramitadores = new List<TRAMITADORES>();
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            // Usar using para garantizar que la conexión se cierre automáticamente
            using (SqlConnection connection = new SqlConnection(conexionGDB))
            {
                string query = @"
                SELECT * 
                FROM WFTRAMITES.dbo.TRAMITADORES 
                WHERE TRAMITE = @Tramite 
                AND (TAREA = 'AUTORIZO' OR TAREA = 'REVISO Y VALIDO')";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Tramite", Tramite);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TRAMITADORES tramitador = new TRAMITADORES
                                {
                                    CORREOELECTRONICO = reader["CORREOELECTRONICO"].ToString(),

                                };
                                tramitadores.Add(tramitador);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Maneja la excepción
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }

            return tramitadores;
        }

        public SOLICITUDES_EXPEDIENTE BuscarSolicitudExpediente(int idtramite)
        {
            try
            {
                SOLICITUDES_EXPEDIENTE Info = (from record in ContextoWftramites.SOLICITUDES_EXPEDIENTE
                                               where record.IDTRAMITE == idtramite && record.STATUSREGISTROTABLA == "ACTIVO"
                                               select record).FirstOrDefault();
                return Info;



            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int InsertarBitacoraSolicitudExpediente(SolicitudExpediente dto)
        {
            string conexionGDB = System.Configuration.ConfigurationManager.ConnectionStrings["WFTRAMITESConnectionString"].ConnectionString;
            if (dto == null) throw new ArgumentNullException("dto");

            const string sql = @"
                                    INSERT INTO dbo.SOLICITUDES_EXPEDIENTE
                                    (STATUSREGISTROTABLA, ALTAREGISTROTABLA, CVE_CAT_ORI, TRAMITE, TIPO, IDENTIDAD, IDTRAMITE, ESTATUS, FECHA_CAMBIO)
                                    OUTPUT INSERTED.ID
                                    VALUES
                                    (@STATUSREGISTROTABLA, @ALTAREGISTROTABLA, @CVE_CAT_ORI, @TRAMITE, @TIPO, @IDENTIDAD, @IDTRAMITE, @ESTATUS, @FECHA_CAMBIO);";

            using (var conn = new SqlConnection(conexionGDB))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@STATUSREGISTROTABLA", SqlDbType.NVarChar, 10).Value = (object)dto.StatusRegistroTabla ?? DBNull.Value;
                cmd.Parameters.Add("@ALTAREGISTROTABLA", SqlDbType.DateTime2).Value = (object)dto.AltaRegistroTabla ?? DBNull.Value;
                cmd.Parameters.Add("@CVE_CAT_ORI", SqlDbType.NVarChar, 17).Value = (object)dto.CveCatOri ?? DBNull.Value;
                // NVARCHAR(MAX) = -1 en tamaño de parámetro
                var pTramite = cmd.Parameters.Add("@TRAMITE", SqlDbType.NVarChar, -1);
                pTramite.Value = (object)dto.Tramite ?? DBNull.Value;

                cmd.Parameters.Add("@TIPO", SqlDbType.Int).Value = (object)dto.Tipo ?? DBNull.Value;
                cmd.Parameters.Add("@IDENTIDAD", SqlDbType.NVarChar, 30).Value = (object)dto.Identidad ?? DBNull.Value;
                cmd.Parameters.Add("@IDTRAMITE", SqlDbType.Int).Value = (object)dto.IdTramite ?? DBNull.Value;
                cmd.Parameters.Add("@ESTATUS", SqlDbType.Int).Value = (object)dto.Estatus ?? DBNull.Value;
                cmd.Parameters.Add("@FECHA_CAMBIO", SqlDbType.DateTime2).Value = (object)dto.FechaCambio ?? DBNull.Value;

                conn.Open();
                object scalar = cmd.ExecuteScalar();
                return (scalar != null && scalar != DBNull.Value) ? Convert.ToInt32(scalar) : 0;
            }
        }


    }
}