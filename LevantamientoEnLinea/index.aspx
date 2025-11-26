<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="LevantamientoEnLinea.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Instituto Catastral del Estado de Aguascalientes</title>
<%--    <style>
        body{
            background-image: url(Imagenes/fondo.jpg);
        }
        #form1{
            margin-left:5%;
        }
        .headerCss{
            margin-bottom: 5%;
        }--%>
    <style>
        .TamIconPdf {
             width: 50px;  
             height: 50px;  
             padding: 0;  
             border: none;  
             background: none;  
        }


    </style>
    <link rel="Shortcut Icon" type="image/ico" href="https://eservicios2.aguascalientes.gob.mx/portalgea/images/Favicon.ico" />
    <link href="../Content/style.css" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="https://eservicios2.aguascalientes.gob.mx/portalgea/css/tema-sae.css"/>

     <script src="https://eservicios2.aguascalientes.gob.mx/portalgea/js/geavue.js" type="text/javascript"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/mobile-detect@1.4.4/mobile-detect.min.js" type="text/javascript"></script>
    <script src="https://code.iconify.design/iconify-icon/1.0.0-beta.3/iconify-icon.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.11.5/dist/umd/popper.min.js" integrity="sha384-Xe+8cL9oJa6tN/veChSP7q+mnSPaj5Bcu9mPX5F5xIGE0DVittaqT5lorf0EI7Vk" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.2.0/dist/js/bootstrap.min.js" integrity="sha384-ODmDIVzN+pFdexxHEHFBQH3/9/vQ9uori45z4JjnFsRydbmQbmL5t1tQ0culUzyK" crossorigin="anonymous"></script>

    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.7/umd/popper.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script type="text/javascript" src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
    <script src='https://www.google.com/recaptcha/api.js'></script>

        <script type="text/javascript">
            function warningsalert(msg) {
                swal({
                    title: '¡Atención!',
                    icon: 'warning',
                    text: msg,
                    type: 'warning'
                })
            }
            function sussessalert(msg) {
                swal({
                    title: 'Exitoso',
                    icon: 'success',
                    text: msg,
                    type: 'success'
                })
            }

            function erroralert(msg) {
                swal({
                    title: 'Error',
                    icon: 'error',
                    text: msg,
                    type: 'error'
                })
            }

        </script>
    <script>
        function DetectMunicipio() {
            var seleccionado = document.getElementById('<%= MunicipiosList.ClientID %>').value;

            document.getElementById('<%= TxtMunicipioCve.ClientID %>').value = seleccionado;
            if (seleccionado === "01") {
                document.getElementById("AgsClave").style.display = 'block';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "02") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'block';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "03") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'block';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "04") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'block';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "05") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'block';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "06") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'block';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "07") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'block';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "08") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'block';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "09") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'block';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "10") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'block';
                document.getElementById("SanFranciscoClave").style.display = 'none';
            }
            if (seleccionado === "11") {
                document.getElementById("AgsClave").style.display = 'none';
                document.getElementById("AsientosClave").style.display = 'none';
                document.getElementById("CalvilloClave").style.display = 'none';
                document.getElementById("CosioClave").style.display = 'none';
                document.getElementById("JesusMariaClave").style.display = 'none';
                document.getElementById("PabellonClave").style.display = 'none';
                document.getElementById("RinconClave").style.display = 'none';
                document.getElementById("SanJoseClave").style.display = 'none';
                document.getElementById("TepezalaClave").style.display = 'none';
                document.getElementById("LlanoClave").style.display = 'none';
                document.getElementById("SanFranciscoClave").style.display = 'block';
            }

        }

        function soloNumeros(e) {
            var key = window.Event ? e.which : e.keyCode;
            if (key === 110) {
                return null;
            }
            else {
                return (key <= 13 || (key >= 48 && key <= 57));
            }
        }

    </script>
</head>
<body>
    <%--<div id="hgea"></div><br /><br /><br /><br /><br />--%>
    <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width:100%;height:auto;position: fixed; top: 0; right: 0; left: 0;z-index: 1030;"></object><br /><br /><br /><br /><br /> <br /><br /><br />
    
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sm" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" EnablePageMethods="true" EnablePartialRendering="true"></asp:ScriptManager>
        
        <div class="container">
            <h2 class="titulo">Solicitud de Levantamiento Topográfico Catastral en Línea</h2>
            <label>1.- Seleccionar el Municipio</label> <br />
            <asp:DropDownList style="width:auto;" CssClass="form-control" ID="MunicipiosList" runat="server" onchange="DetectMunicipio();">
                <asp:ListItem Selected="True" Value="00">SELECCIONA EL MUNICIPIO</asp:ListItem>
                <asp:ListItem Value="01">AGUASCALIENTES</asp:ListItem>
                <asp:ListItem Value="02">ASIENTOS</asp:ListItem>
                <asp:ListItem Value="03">CALVILLO</asp:ListItem>
                <asp:ListItem Value="04">COSÍO</asp:ListItem>
                <asp:ListItem Value="05">JESÚS MARÍA</asp:ListItem>
                <asp:ListItem Value="06">PABELLÓN DE ARTEAGA</asp:ListItem>
                <asp:ListItem Value="07">RINCÓN DE ROMOS</asp:ListItem>
                <asp:ListItem Value="08">SAN JOSÉ DE GRACIA</asp:ListItem>
                <asp:ListItem Value="09">TEPEZALÁ</asp:ListItem>
                <asp:ListItem Value="10">EL LLANO</asp:ListItem>
                <asp:ListItem Value="11">SAN FRANCISCO DE LOS ROMO</asp:ListItem>
            </asp:DropDownList> 
            <label>2.- Ingresar su Clave catastral</label><br />    
            <div class="container">
                <div class="row justify-content-center">
                    <div class="col-md-2">
                        <label>Municipio</label>
                        <asp:TextBox runat="server" ID="TxtMunicipioCve" CssClass="form-control" required="required" placeholder="Municipio" onkeypress="return soloNumeros(event);" MaxLength="2" Text="00"></asp:TextBox><br />              
                    </div>
                    <div class="col-md-2">
                        <label>Localidad</label>
                        <asp:TextBox runat="server" ID="TxtLocalidadCve" CssClass="form-control" required="required" placeholder="Localidad" onkeypress="return soloNumeros(event);" MaxLength="3"></asp:TextBox><br />               
                    </div>
                    <div class="col-md-2">
                        <label>Sector</label>
                        <asp:TextBox runat="server" ID="TxtSectorCve" CssClass="form-control" required="required" placeholder="Sector" onkeypress="return soloNumeros(event);" MaxLength="2"></asp:TextBox><br />
                    </div>
                    <div class="col-md-2">
                        <label>Manzana</label>
                        <asp:TextBox runat="server" ID="TxtManzanaCve" CssClass="form-control" required="required" placeholder="Manzana" onkeypress="return soloNumeros(event);" MaxLength="4"></asp:TextBox><br />
                    </div>
                    <div class="col-md-2">
                        <label>Predio</label>
                        <asp:TextBox runat="server" ID="TxtPredioCve" CssClass="form-control" required="required" placeholder="Predio" onkeypress="return soloNumeros(event);" MaxLength="3"></asp:TextBox><br />
                    </div>
                    <div class="col-md-2">
                        <label>Condominio</label>
                        <asp:TextBox runat="server" ID="TxtCondominioCve" CssClass="form-control" required="required" placeholder="Condominio" onkeypress="return soloNumeros(event);" MaxLength="3"></asp:TextBox>
                    </div>
                    
                </div>
                <div id="Div_Captcha" runat="server" class="row" style="display:none">
                    <div class="col-12">
                        <div id="grecaptcha" class="g-recaptcha my-3" data-sitekey="<%=ConfigurationManager.AppSettings["HtmlSecretKey"] %>"></div>
                    </div>
                </div>
                <div class="row justify-content-center">
                    <div class="col-md-6">
                        <asp:Button ID="EnviarArchivosLev" runat="server" OnClick="EnviarArchivosLev_Click" Text="Ingresar" CssClass="btn btn-form" Style="margin-top:0px; width: 100% !important"/>
                    </div>
                </div>
                
            </div> 
            <!--Acoordeon -->
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="accordion" id="accordionExample">
                            <div class="accordion-item">
                                <h2 class="accordion-header" id="headingOne">
                                    <button class="accordion-button subtitulo-sm mb-0 collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#accordion1" aria-expanded="false" aria-controls="accordion1">
                                        ¿Como se conforma la clave catastral?

                                    </button>
                                </h2>
                                <div id="accordion1" class="accordion-collapse collapse" aria-labelledby="headingOne" data-bs-parent="#accordionExample">
                                    <div class="accordion-body">
                                          <div class="row">
                                              <div class="col-md-6 img-lft" id="AgsClave">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveAgs" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/AGS_CLAVE.JPG" style="max-width:100%; max-height:100%"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="AsientosClave" style="display:none;" >
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveAsi" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/ASI_CLAVE.JPG" style="max-width:100%; max-height:100%;" />
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="CalvilloClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveCal" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/CAL_CLAVE.JPG" style="max-width:100%; max-height:100%;" />
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="CosioClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgCosio" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/COS_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="JesusMariaClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveJm" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/JES_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="PabellonClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClavePab" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/PAB_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="RinconClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveRin" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/RIN_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="SanJoseClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveSj" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/JOS_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="TepezalaClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveTep" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/TEP_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="LlanoClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveLla" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/LLA_CLAVE.JPG" style="max-width:100%; max-height:100%;"/>
                                                  </div>
                                              </div>
                                              <div class="col-md-6 img-lft" id="SanFranciscoClave" style="display:none;">
                                                  <div class="img-login-wrapper mt-4">
                                                      <asp:Image ID="imgClaveSf" runat="server" Cssclass="img-login" ImageUrl="~/Imagenes/SFC_CLAVE.JPG" style="max-width:100%; max-height:100%; margin:0px 0px 0px 0px"/>
                                                  </div>
                                              </div>
                                          </div>
                                    </div>
                                </div>
<%--                                <div class="accordion-item">
                                    <h2 class="accordion-header" id="headingTwo">
                                    <button class="accordion-button subtitulo-sm mb-0 collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#accordion2" aria-expanded="false" aria-controls="accordion2">
                                        Requisitos
                                    </button>

                                    </h2>
                                    <div id="accordion2" class="accordion-collapse collapse" aria-labelledby="headingTwo" data-bs-parent="#accordionExample">
                                        <div class="accordion-body">
                                            <h2> Levantamiento Topografico Catastral</h2>
                                            <h4>Costo: Segun superficie corresponda </h4>
                                            <p style="text-align:justify">Con fundamento en la Sección IV Artículo 7 fracción V, Inciso 1) el cual menciona Por medición de predio urbano, rústico y en transición de los municipios que conforman la zona metropolitana y conurbada de Aguascalientes-Jesús María-San Francisco de los Romo y expedición de plano a escala de la medición efectuada y Para el caso de los municipios de Asientos, Calvillo, Cosío, El Llano, Pabellón de Arteaga, Rincón de Romos, San José de Gracia y Tepezalá, el costo del servicio será el señalado en el inciso 2) de dicha fracción de la Ley de Ingresos del Estado de Aguascalientes para el Ejercicio Fiscal del Año 2024.</p><br />
                                            <h4><b>* Requisitos </b></h4>
                                            <h4><b>* SOLICITADO POR EL PROPIETARIO: </b></h4>
                                            <label>1. Llenar y firmar formato de solicitud.(clic en la imagen para descargar)</label><br />
                                            <asp:ImageButton ID="ImagenPdf" CssClass="TamIconPdf" runat="server" ImageUrl="~/Imagenes/icon-pdf.png" target="_blank" onClientClick="window.open('https://geaappsweb.aguascalientes.gob.mx/irc/Formatos/SolLevTop.pdf')"/> <br />
                                            <label>2. Copia de Escritura o Titulo de Propiedad Inscrito en el Registro Público de la propiedad</label><br />
                                            <span>a) En caso de predios derivados de subdivisión Presentar copia de Subdivisión Protocolizada</span><br/>
                                            <span>3. INTESTADOS presentar Sentencia de Adjudicación con nombramiento de Albacea</span><br />
                                            <label>4. Copia de Certificado de Libertad de Gravamen con fecha de expedición no mayor a tres meses.</label><br />
                                            <label>5. Copia de Recibo Predial.</label><br />
                                            <label>6. Copia de Identificacion de Propietario </label> <br />
                                            <label>7. PERSONA MORALES Acta constitutiva y Copia de Identificación del Representante Legal. </label><br />
                                            <label>8. Croquis de ubicación del Predio señalando coordenadas UTM</label><br />
                                            <label>9. Pago correspondiente</label>
                                            <h4><b>* SOLICITADO POR PERSONA DISTINTA EL PROPIETARIO: </b></h4>
                                            <span> Ademas de los requisitos anteriores, una de las siguientes opciones:</span><br />
                                            <label>-a) Copia Poder Notarial, acompañado de identificaciones del propietario y apoderado</label> <br />
                                            <label>-b) Original de Carta Poder Simple Certificada por Notario, con leyenda de cotejo al margen y entresello en caso de encontrarse en hoja separada, acompañada por copia de identificaciones vigentes del propietario, apoderado y dos testigos.</label><br />
                                            <h4><b>* SOLICITADO POR NOTARIA:</b></h4>
                                            <label> Escrito dirigido al Director General del Instituto Catastral, en el que indique el motivo de solicitud de Levantamiento Topográfico Catastral, así mismo deberá señalar el nombre de la persona que realizará el trámite y entregará los puntos físicos, de quien se anexara copia de identificación vigente.</label>
                                        </div>
                                    </div>
                                </div>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>


    <div id="fgea" ></div>

<!-- Modal -->
<%--<div class="modal fade" id="myModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="exampleModalLabel"> Aviso a Notarias</h5>
        
      </div>
      <div class="modal-body">
        <img src="Imagenes/AVISO.jpg" alt="Imagen" class="img-fluid"/>
      </div>
      <div class="modal-footer">
       
        <button type="button" class="btn btn-primary" data-bs-dismiss="modal" id="btnEntendido">ENTENDIDO</button>
      </div>
    </div>
  </div>
</div>
    <script type="text/javascript">
        $(window).on('load', function () {
            $('#myModal').modal('show');
        });
    </script>--%>

     <script src='<%=ResolveUrl("~/Scripts/sitc.js")%>' type="text/javascript"></script>
    <%--Para las validaceiones de login--%>
    <script src='<%=ResolveUrl("~/Scripts/aes.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Scripts/secure.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Scripts/jsValida.js")%>' type="text/javascript"></script>
    <%--Para Validaciones de control--%>
    <script src='<%=ResolveUrl("~/Scripts/Validaciones.js")%>' type="text/javascript"></script>
    <%--libreria para las alertas--%>
<%--    <script src='<%=ResolveUrl("~/Scripts/sweetalert2.all.min.js")%>' type="text/javascript"></script>
    <script src='<%=ResolveUrl("~/Scripts/chosen.jquery.js")%>' type="text/javascript"></script>--%>
    <%--para convertir XML--%>
    <script src='<%=ResolveUrl("~/Scripts/XMLtoJSON.js")%>' type="text/javascript"></script>
</body>
</html>
