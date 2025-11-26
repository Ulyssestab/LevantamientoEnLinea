<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FormularioLevantamiento.aspx.cs" Inherits="LevantamientoEnLinea.FormularioLevantamiento" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Solicitud de Levantamiento Topografico Catastral</title>
    <style>
    #map {
      height: 400px;
    }
    
    .radio-inline-list{
        display: inline-block;
        margin-right: 10px; /* Espacio entre los elementos */
    }

    .modal-body-custom{
        max-width:100%;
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
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.7.1/leaflet.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script type="text/javascript" src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
    <script src='https://www.google.com/recaptcha/api.js'></script>

  <%--  <script>
        // Esperar a que el documento esté listo
        document.addEventListener("DOMContentLoaded", function () {
            // Mostrar el alert al inicio
            mostrarAlert();
        });

        // Función para mostrar el alert
        function mostrarAlert() {
            // Crear un elemento de alerta de Bootstrap
            var alerta = document.createElement("div");
            alerta.className = "text-center alert alert-primary alert-dismissible fade show";
            alerta.role = "alert";
            alerta.innerHTML = "Ingrese los datos faltantes al formulario, si nececita modificar los datos de solicitante debera modificarlos en el perfil del Expediente Digital";

            // Agregar el botón para cerrar la alerta
            var botonCerrar = document.createElement("button");
            botonCerrar.type = "button";
            botonCerrar.className = "btn-close";
            botonCerrar.setAttribute("data-bs-dismiss", "alert");
            botonCerrar.setAttribute("aria-label", "Cerrar");
            alerta.appendChild(botonCerrar);

            // Agregar la alerta al inicio del cuerpo de la página
            document.body.insertBefore(alerta, document.body.firstChild);
        }

    </script>    --%>

    <script>
        function CheckBoxCondiciones() {
            var valorCheckBox = document.getElementById("Chk_Condiciones");
            if (valorCheckBox.checked) {
                
                document.getElementById("BotonFormulario").disabled = false;
                <%--document.getElementById("<%= FileUploadCer.ClientID %>").disabled = false;
                document.getElementById("<%= FileUploadKey.ClientID %>").disabled = false;
                document.getElementById("<%= TxtContrasena.ClientID %>").disabled = false;--%>

            } else {
                document.getElementById("BotonFormulario").disabled = true;
            }
        }

<%--        function handleCheckboxChange(checkbox) {
            const checkboxsi = document.getElementById('Chk_FirmaElectronica');
            const checkboxno = document.getElementById('Chk_SinFirmaElectronica');

            var HiddenFieldFirma = document.getElementById("<%=Llevafirma.ClientID %>");

            if (checkboxsi.checked) {
                document.getElementById("SeccionFirma").style.display = "block";
                checkboxno.checked = false;
                HiddenFieldFirma.value = "Con_Firma";
            }
            else
            {
                if (checkboxno.checked) {
                    document.getElementById("SeccionFirma").style.display = "none";
                    checkboxsi.checked = false;
                    HiddenFieldFirma.value = "Sin_Firma";
                }
                else
                {
                    
                    document.getElementById("SeccionFirma").style.display = "none";
                }
            }
                

        }--%>
        <%--function DeshabilitarFirma() {
            var valorCheckBoxFirma = document.getElementById("Chk_Firma");
            if (valorCheckBoxFirma.checked) {
                var HiddenFieldFirma =document.getElementById("<%= Llevafirma.ClientID %>");

                HiddenFieldFirma.value = "Sin_Firma";

                

            } else {
                document.getElementById("<%= FileUpload_Certificado.ClientID %>").disabled = false;
                document.getElementById("<%= FileUpload_Key.ClientID %>").disabled = false;
                document.getElementById("<%= Txt_password.ClientID %>").disabled = false;
            }
        }--%>

        function mayus(e) {
            //Eliminar los numeros 
            e.value = e.value.toUpperCase();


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

        function soloNumerosDecimales(e) {
            var key = window.Event ? e.which : e.keyCode;
            var char = String.fromCharCode(key);

            // Verificar si el carácter ingresado es un número o un punto decimal
            if (/[\d.]/.test(char)) {
                // Verificar si ya hay un punto decimal en el campo
                if (char === '.' && e.target.value.indexOf('.') !== -1) {
                    return false;
                }
                return true;
            } else {
                // Permitir teclas de control como Enter y Backspace (key <= 13)
                return key <= 13;
            }
        }


    </script>
    <script type="text/javascript">
        function mostrarOtroSolicitante() {
            var ddl = document.getElementById("<%= Ddl_TipoSolicitante.ClientID %>");
            var txtOtro = document.getElementById("Div_OtroSolicitante");
            
            if (ddl.value === "OTRO") {
                txtOtro.style.display = "block";
            } else {
                txtOtro.style.display = "none";
            }
        }
        function mostrarOtroMotivo() {
            var ddlMotivo = document.getElementById("<%= Ddl_Motivo.ClientID %>");
            var DivOtro = document.getElementById("Div_OtroMotivo");

            if (ddlMotivo.value === "OTRO") {
                DivOtro.style.display = "block";
            } else {
                DivOtro.style.display = "none";
            }
        }
    </script>
    <script>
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
        </script>
        
</head>
<body>
    <%--<div id="hgea"></div><br /><br /><br />--%>
    <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width:100%;height:auto;position: fixed; top: 0; right: 0; left: 0;z-index: 1030;"></object><br /><br /><br /><br /><br /> <br /><br /><br />
    <form id="Frm_SolicitudLevantamiento" runat="server">
        <asp:ScriptManager ID="sm" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" EnablePageMethods="true" EnablePartialRendering="true"></asp:ScriptManager>
        
        <div class="container">
            <div style="text-align:center">
                <h2 class="titulo">Solicitud de Levantamiento</h2>

            </div>
            <div class="row">
                <h4 class="subtitulo">Datos Solicitante</h4>
            </div>
            <div class="row">
                <div class="col-md-4">  
                    <b>Nombre o Razón Social</b><br />             
                    <asp:TextBox ID="Txt_NombreSolicitante" runat="server" CssClass="form-control" placeholder="Nombre" required="required" onKeyUp="mayus(this)" ReadOnly="true"></asp:TextBox>
                </div>
               <div class="col-md-4">  
                    <b>Apellido Paterno</b><br />             
                    <asp:TextBox ID="Txt_ApellidoPaternoSolicitante" runat="server" CssClass="form-control" placeholder="Apellido Paterno" onKeyUp="mayus(this)" ReadOnly="true"></asp:TextBox>
                </div>
                <div class="col-md-4">  
                    <b>Apellido Materno</b><br />             
                    <asp:TextBox ID="Txt_ApellidoMaternoSolicitante" runat="server" CssClass="form-control" placeholder="Apellido Materno" onKeyUp="mayus(this)" ReadOnly="true" ></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <b>CURP</b><br />
                    <asp:TextBox ID="Txt_CURP" runat="server" CssClass="form-control" placeholder="CURP" onKeyUp="mayus(this)"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <b>RFC</b><br />
                    <asp:TextBox ID="Txt_RFC" runat="server" CssClass="form-control" placeholder="RFC" onKeyUp="mayus(this)"></asp:TextBox>
                </div>

            </div>
            <div class="row">
                <div class="col-md-4">
                    <b>Calle: </b> <br />
                    <asp:TextBox ID="Txt_CalleSolicitante" runat="server" CssClass="form-control" placeholder="Calle" onKeyUp="mayus(this)" required="required" ReadOnly="true"></asp:TextBox> 
                </div>
                <div class="col-md-2">
                    <b> Número Exterior: </b><br />
                    <asp:TextBox ID="Txt_NumeroExtSolicitante" runat="server" CssClass="form-control" placeholder="Número Exterior" onKeyUp="mayus(this)"  required="required" ReadOnly="true"></asp:TextBox> 
                </div>
                <div class="col-md-2">
                    <b>Número Interior:</b><br />
                    <asp:TextBox ID="Txt_NumeroIntSolicitante" runat="server" CssClass="form-control" placeholder="Número Interior" onKeyUp="mayus(this)"></asp:TextBox>
                </div> 
            </div>
            <div class="row">
                <div class="col-md-6">
                    <b>Colonia o Fraccionamiento:</b>
                    <asp:TextBox ID="Txt_AsentamientoSolicitante" runat="server" CssClass="form-control" placeholder="Colonia o Fraccionamiento" onKeyUp="mayus(this)"  required="required" ReadOnly="true"></asp:TextBox> 
                </div>
                <div class="col-md-2">
                    <b>Código Postal</b>
                    <asp:TextBox ID="Txt_CodigoPostalSolicitante" runat="server" CssClass="form-control" placeholder="Código Postal" onkeypress="return soloNumeros(event);" MaxLength="5"></asp:TextBox>
                </div>
                </div>
            <div class="row">
                <div class="col-md-4">
                    <b>Localidad:</b>
                    <asp:TextBox ID="Txt_LocalidadSolicitante" runat="server" CssClass="form-control" placeholder="Localidad" onKeyUp="mayus(this)"  required="required" ReadOnly="true"></asp:TextBox>  
                </div>
                <div class="col-md-4">
                    <b>Municipio:</b>
                    <asp:TextBox ID="Txt_MunicipioSolicitante" runat="server" CssClass="form-control" placeholder="Municipio" onKeyUp="mayus(this)"  required="required" ReadOnly="true"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">
                    <b>Teléfono 1 (Propietario) *:</b>
                    <asp:TextBox ID="Txt_TelefonoPropietario" runat="server" CssClass="form-control" placeholder="Teléfono Propietario" required="required" onKeyUp="mayus(this)"></asp:TextBox> <br />
                </div>
                <div class="col-md-3">
                    <b>Teléfono 2 (Apoderado):</b>
                    <asp:TextBox ID="Txt_TelefonoApoderado" runat="server" CssClass="form-control" placeholder="Telefono Apoderado" onKeyUp="mayus(this)"></asp:TextBox> <br />
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <b> Seleccionar Solicitante:</b>
                    <asp:DropDownList runat="server" ID="Ddl_TipoSolicitante" CssClass="form-control" onchange="mostrarOtroSolicitante()">
                        <asp:ListItem>SELECCIONAR...</asp:ListItem>
                        <asp:ListItem>PARTICULAR</asp:ListItem>
                        <asp:ListItem>DESARROLLADOR</asp:ListItem>
                        <asp:ListItem>NOTARIA</asp:ListItem>
                        <asp:ListItem>JUZGADO</asp:ListItem>
                        <asp:ListItem>OTRO</asp:ListItem>
                    </asp:DropDownList>
                    <div style="display:none" id="Div_OtroSolicitante">
                        <b>Ingresar solicitante</b>
                        <asp:TextBox runat="server" ID="Txt_OtroSolicitante" placeholder="Ingresar Solicitante" CssClass="form-control"></asp:TextBox>
                    </div>
                    
                </div>
                <div class="col-md-4">
                    <b>Seleccionar Motivo:</b>
                    <asp:DropDownList runat="server" ID="Ddl_Motivo" CssClass="form-control" onchange="mostrarOtroMotivo()">
                        <asp:ListItem>SELECCIONAR...</asp:ListItem>
                        <asp:ListItem>SUBDIVISIÓN O FUSIÓN</asp:ListItem>
                        <asp:ListItem>RECTIFICACIÓN DE MEDIDAS</asp:ListItem>
                        <asp:ListItem>PROYECTO HABITACIONAL O ESPECIAL</asp:ListItem>
                        <asp:ListItem>JUICIO</asp:ListItem>
                        <asp:ListItem>OTRO</asp:ListItem>
                    </asp:DropDownList>
                    <div style="display:none" id="Div_OtroMotivo">
                        <b>Ingresar Motivo:</b>
                        <asp:TextBox runat="server" ID="Txt_OtroMotivo" placeholder="Ingresar Motivo" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="row">
                <h4 class="subtitulo">Datos Predio</h4>
            </div>
            <div class="row">
                <div class="col-md-4">  
                    <b>Calle</b>
                    <asp:TextBox ID="Txt_CallePredio" runat="server" CssClass="form-control" placeholder="Calle" onKeyUp="mayus(this)"  required="required" autocomplete="off"></asp:TextBox> 
                </div>
                <div class="col-md-2">  
                    <b>Número Exterior</b>
                    <asp:TextBox ID="Txt_NumeroExteriorPredio" runat="server" CssClass="form-control" placeholder="Número Exterior" onKeyUp="mayus(this)"  required="required" autocomplete="off"></asp:TextBox>
                </div>
                <div class="col-md-2">  
                    <b>Número Interior</b>
                    <asp:TextBox ID="Txt_NumeroInteriorPredio" runat="server" CssClass="form-control" placeholder="Número Interior" onKeyUp="mayus(this)" autocomplete="off"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <b>Colonia o Fraccionamiento:</b>
                    <asp:TextBox ID="Txt_AsentamientoPredio" runat="server" CssClass="form-control" placeholder="Colonia o Fraccionamiento" onKeyUp="mayus(this)"  required="required" autocomplete="off"></asp:TextBox> 
                </div>
                <div class="col-md-2">
                    <b>Código Postal</b>
                    <asp:TextBox ID="Txt_CodigoPostalPredio" runat="server" CssClass="form-control" placeholder="Código Postal" autocomplete="off" onkeypress="return soloNumeros(event);" MaxLength="5"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <b>Localidad:</b>
                    <asp:TextBox ID="Txt_LocalidadPredio" runat="server" CssClass="form-control" placeholder="Localidad" required="required" onKeyUp="mayus(this)" autocomplete="off"></asp:TextBox>  
                </div>
                <div class="col-md-4">
                    <b>Municipio:</b>
                    <asp:TextBox ID="Txt_MunicipioPredio" runat="server" CssClass="form-control" placeholder="Municipio" required="required" onKeyUp="mayus(this)" autocomplete="off"></asp:TextBox>
                </div>
            </div> 
            <div class="row">
                <div class="col-md-2">
                    <b>Folio Real *</b>
                    <asp:TextBox ID="Txt_FolioRealPredio" runat="server" CssClass="form-control" placeholder="Folio Real" required="required" onkeypress="return soloNumeros(event);"></asp:TextBox> 
                </div>
                <b>Clave Catastral Original:</b>
                <div class="row">
                    <div class="col-md-1">
                        <asp:TextBox  runat="server" CssClass="form-control" placeholder="MUN" ID="Txt_FormMUN" ReadOnly="true"  required="required" autocomplete="off"></asp:TextBox>
                        <b>MUN</b>
                    </div>
                    <div class="col-md-1">
                        <asp:TextBox runat="server" CssClass="form-control" placeholder="LOC" ID="Txt_FormLOC" ReadOnly="true"  required="required" autocomplete="off"></asp:TextBox>
                        <b>LOC</b>
                    </div>
                    <div class="col-md-1">
                        <asp:TextBox runat="server" CssClass="form-control" placeholder="SECT" ID="Txt_FormSECT" ReadOnly="true"  required="required" autocomplete="off"></asp:TextBox>
                        <b>SECT</b>
                    </div>
                    <div class="col-md-1">
                        <asp:TextBox runat="server" CssClass="form-control" placeholder="MANZ" ID="Txt_FormMANZ" ReadOnly="true"  required="required" autocomplete="off"></asp:TextBox>
                        <b>MANZ</b>
                    </div>
                    <div class="col-md-1">
                        <asp:TextBox runat="server" CssClass="form-control" placeholder="LOTE" ID="Txt_FormLOTE" ReadOnly="true"  required="required" autocomplete="off"></asp:TextBox>
                        <b>LOTE</b>
                    </div>
                    <div class="col-md-1">
                        <asp:TextBox runat="server" CssClass="form-control" placeholder="COND" ID="Txt_FormCOND" ReadOnly="true"  required="required" autocomplete="off"></asp:TextBox>
                        <b>COND</b>
                    </div>
                </div>
            </div>
            <div class="row">
                <label>Coordenadas UTM</label> <br />
                <div class="col-md-2">
                    <b>X = </b>
                    <asp:TextBox ID="Txt_CoordenadasX" runat="server" CssClass="form-control" placeholder="Coordenada X" required="required" onkeypress="return soloNumerosDecimales(event);"></asp:TextBox> 
                </div><br />
                <div class="col-md-2">
                    <b>Y = </b>
                    <asp:TextBox ID="Txt_CoordenadasY" runat="server" CssClass="form-control" placeholder="Coordenada Y" required="required" onkeypress="return soloNumerosDecimales(event);"></asp:TextBox> 
                </div>
                <div class="col-md-2">
                    <b>Superficie Catastro:</b>
                    <asp:TextBox ID="Txt_SuperficiePredio" runat="server" CssClass="form-control" placeholder="Superficie Catastro" onkeypress="return soloNumerosDecimales(event);" ReadOnly="true"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <b>Superficie de la Escritura: *</b>
                    <asp:TextBox ID="Txt_SuperficieEscritura" runat="server" CssClass="form-control" placeholder="Superficie Escritura" required="required" onkeypress="return soloNumerosDecimales(event);"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <b>Ubica en el mapa el predio</b>
                <div id="map"></div>
                <script src="https://maps.googleapis.com/maps/api/js?key= AIzaSyCpjv33dzCsFd0llFZ9Zg11YQawUBFucLg&callback=initMap" async defer></script>
                <script src="https://cdnjs.cloudflare.com/ajax/libs/proj4js/2.6.1/proj4.js"></script>

                <script>

                    var map;
                    var marker;
                    var markers=[];
                    function initMap() {
                        proj4.defs("EPSG:32613", "+proj=utm +zone=13 +north +ellps=WGS84 +datum=WGS84 +units=m +no_defs");

                        var municipio = document.getElementById("<%= Txt_FormMUN.ClientID %>").value;
                        var coordenadaX = document.getElementById("<%= Txt_CoordenadasX.ClientID %>").value;
                        var coordenadaY = document.getElementById("<%= Txt_CoordenadasY.ClientID %>").value;
                        if (typeof (Storage) !== "undefined") {
                            // Guarda el estado inicial de los campos de texto al cargar la página
                            sessionStorage.setItem('campo1', document.getElementById("<%= Txt_CoordenadasX.ClientID %>").value);
                            sessionStorage.setItem('campo2', document.getElementById("<%= Txt_CoordenadasY.ClientID %>").value);
                        } else {
                            console.log("Tu navegador no soporta sessionStorage.");
                        }

                        var UTMCoord = [coordenadaX, coordenadaY];
                        /*Aguascalientes*/
                        if (municipio == 1) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 21.88234, lng: -102.28259 },
                                zoom: 13,
                            });

                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }

                            
                        }
                        /*Asientos*/
                        if (municipio == 2) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.23836, lng: -102.0894 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*Calvillo*/
                        if (municipio == 3) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 21.84583, lng: -102.71849 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*Cosio*/
                        if (municipio == 4) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.36625, lng: -102.30008 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*Jesus Maria*/
                        if (municipio == 5) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 21.96111, lng: -102.34333 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*Pabellon */
                        if (municipio == 6) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.14642, lng: -102.2769 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*Rincon de romos*/
                        if (municipio == 7) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.22819, lng: -102.32216 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*San jose de gracia*/
                        if (municipio == 8) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.148333, lng: -102.415833 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*Tepezala*/
                        if (municipio == 9) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.22393, lng: -102.1696 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*El llano*/
                        if (municipio == 10) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 21.94389, lng: -102.32278 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }
                        /*San Francisco de los Romo*/
                        if (municipio == 11) {
                            map = new google.maps.Map(document.getElementById('map'), {
                                center: { lat: 22.07748, lng: -102.2714 },
                                zoom: 13,
                            });
                            if (coordenadaX != "" && coordenadaY != "") {

                                var latlng = proj4('EPSG:32613', 'EPSG:4326', UTMCoord.map(Number));
                                console.log(latlng);
                                var latlongCorrect = [latlng[1], latlng[0]];
                                var latcorrecta = latlng[1];
                                var loncorrecta = latlng[0];
                                var ubicacionMarcador = new google.maps.LatLng(latcorrecta, loncorrecta);

                                marker = new google.maps.Marker({
                                    position: ubicacionMarcador,
                                    map: map,
                                    title: 'Ubicacion del Predio'
                                });

                                markers.push(marker);

                                map.setZoom(21); // Establece el nivel de zoom deseado
                                map.setCenter(marker.getPosition());
                            }
                        }

                        google.maps.event.addListener(map, "click", function (event) {

                            var estadoInicialCampo1 = sessionStorage.getItem('campo1');
                            var estadoInicialCampo2 = sessionStorage.getItem('campo2');
                            console.log("estado: "+estadoInicialCampo1);
                            console.log("estado: "+ estadoInicialCampo2);

                            if (markers.length === 0 ) {

                                // Obtiene las coordenadas del clic
                                var clickedLatLng = event.latLng;

                                var coordenadaY = parseFloat(event.latLng.lat().toFixed(6));
                                var coordenadaX = parseFloat(event.latLng.lng().toFixed(6));
                                console.log(coordenadaY);
                                console.log(coordenadaX);
                                var latlng = proj4('EPSG:4326', 'EPSG:32613', [coordenadaX, coordenadaY]);
                                var coordenadaUTMX = latlng[0].toFixed(2);
                                var coordenadaUTMY = latlng[1].toFixed(2);

                                document.getElementById("<%= Txt_CoordenadasX.ClientID %>").value = coordenadaUTMX;
                                document.getElementById("<%= Txt_CoordenadasY.ClientID %>").value = coordenadaUTMY;

                                // Crea un nuevo marcador en las coordenadas del clic
                                var markerUser = new google.maps.Marker({
                                    position: clickedLatLng,
                                    map: map,
                                    title: "Marcador personalizado",
                                });
                                markers.push(markerUser);

                                map.setZoom(21); // Establece el nivel de zoom deseado, por ejemplo, 16
                                map.setCenter(markerUser.getPosition());

                            }
                            if (markers.length > 0 && estadoInicialCampo1 === "" && estadoInicialCampo2 === "") {
                                alert("Cambio la coordenada seleccionada.")
                                borrarMarcadores();
                                // Obtiene las coordenadas del clic
                                var clickedLatLng = event.latLng;

                                var coordenadaY = parseFloat(event.latLng.lat().toFixed(6));
                                var coordenadaX = parseFloat(event.latLng.lng().toFixed(6));
                                console.log(coordenadaY);
                                console.log(coordenadaX);
                                var latlng = proj4('EPSG:4326', 'EPSG:32613', [coordenadaX, coordenadaY]);
                                var coordenadaUTMX = latlng[0].toFixed(2);
                                var coordenadaUTMY = latlng[1].toFixed(2);

                                document.getElementById("<%= Txt_CoordenadasX.ClientID %>").value = coordenadaUTMX;
                                document.getElementById("<%= Txt_CoordenadasY.ClientID %>").value = coordenadaUTMY;

                                // Crea un nuevo marcador en las coordenadas del clic
                                var markerUser = new google.maps.Marker({
                                    position: clickedLatLng,
                                    map: map,
                                    title: "Marcador personalizado",
                                });
                                markers.push(markerUser);

                                map.setZoom(21); // Establece el nivel de zoom deseado, por ejemplo, 16
                                map.setCenter(markerUser.getPosition());
                            }

                        });
                    }
                    function borrarMarcadores() {
                        for (var i = 0; i < markers.length; i++) {
                            markers[i].setMap(null);
                        }
                        markers = [];
                    }

                </script>

            </div><br />
            <div class="row">
                <b>No. de Ficha de Levantamiento anterior:</b><br />
                <b>(Solo en el caso de contar con el registro)</b>
                <div class="col-md-3">
                    <asp:TextBox ID="Txt_FichaAnterior" runat="server" CssClass="form-control" placeholder="Ficha Anterior" onKeyUp="mayus(this)"></asp:TextBox> <br />
                </div>
            </div>
            <div class="row" style="text-align:justify;">
                <h3>Así mismo hago de mi conocimiento y acepto las siguientes consideraciones:</h3>
                <p>1. El trámite de esta solicitud no modificará el nombre de los propietarios del inmueble hasta la presentación del traslado de dominio correspondiente a la protocolización de la operación respectiva; así mismo el documento <span style="text-decoration:underline; font-weight:bold;">resultado del Levantamiento Topográfico Catastral no acredita posesión, ni propiedad.</span> </p>
                <p>2. <span style="text-decoration:underline; font-weight:bold;">El desconocimiento de uno o más puntos físicos</span> por parte del propietario o su representante legal deslinda de responsabilidad a este Instituto Catastral en la posibilidad de errores en el resultado de Levantamiento. Así mismo ante la falta de elementos físicos y/o documentales que no permitan realizar los trabajos técnicos de Levantamiento Topográfico Catastral podrán dar paso a la <span style="text-decoration:underline; font-weight:bold;">cancelación de la ficha.</span> </p>
                <p>3. Los resultados del Levantamiento Topográfico Catastral son de carácter dictaminativo mas no resolutivo, por lo que las controversias derivadas de los trabajos técnicos deberán resolverse ante las autoridades correspondientes o bien podrán quedar sujetos hasta que los colindantes soliciten su propio levantamiento topográfico a fin de poder esclarecer alguna problemática.</p>
                <p>4. Queda por enterado que si los puntos entregados no son los correctos y hubiese necesidad de acudir nuevamente a levantar puntos diferentes <span style="text-decoration:underline; font-weight:bold">se cobrara como un nuevo Levantamiento</span> Topográfico tomando en cuenta la superficie del mismo.  </p>
                <p>5. El trabajo técnico de Levantamiento Topográfico Catastral queda sujeto al análisis por esta autoridad conforme a su escritura, titulo de propiedad o documento legal que lo ampare, por tal efecto se reservara su derecho de emisión en caso de que el bien inmueble a medir no corresponda al de su registro.  </p>
                <p>6. Se deberá de presentar <span style="text-decoration:underline; font-weight:bold;">copia fiel de la documentación original</span>, por lo que, en caso de presentar alteraciones, se realizaran las investigaciones correspondientes para deslindar responsabilidades, <span style="text-decoration:underline; font-weight:bold">cancelando inmediatamente el servicio.</span> </p>
            </div>
            <div class="row">
                <div class="col-auto">
                    <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="Chk_Condiciones" onclick="CheckBoxCondiciones()" />
                        <label class="form-check-label" for="checkbox">He leído y acepto las condiciones del servicio</label>
                        <asp:HiddenField runat="server" ID="HiddenField1" Value="Con_Firma"/>

                    </div>
                </div>
            </div>
<%--            <div class="row">
                <h4 >Firmar Solicitud</h4>
            </div>
            <div class=" row">
                <label>¿Cuento con firma electronica?</label>
            </div>
            <div class="form-check">
                
                <input class="form-check-input" type="checkbox" id="Chk_FirmaElectronica" onchange="handleCheckboxChange(this)"/>
                <label class="form-check-label" for="checkbox1">Si</label>
            </div>
            <div class="form-check">
                
                <input class="form-check-input" type="checkbox" id="Chk_SinFirmaElectronica" onchange="handleCheckboxChange(this)"/>
                <label class="form-check-label" for="checkbox2">No</label>
            </div>
            <div id="SeccionFirma" style="display:none">
                <asp:HiddenField runat="server" ID="Llevafirma" />
                <div class="row">
                    <label>Certificado Cer</label>
                    <asp:FileUpload ID="FileUpload_Certificado" runat="server" accept=".cer" onchange="validarArchivoCer()"  />
                    <asp:Label runat="server" ID="Lbl_ArchivoCer"></asp:Label>
                    <asp:Label runat="server" ID="Lbl_MensajeCer" style="color:red"></asp:Label>
                </div>
                <div class="row">
                    <label>Archivo Key</label>
                    <asp:FileUpload ID="FileUpload_Key" runat="server" accept=".key" onchange="validarArchivoKey()" />
                    <asp:Label runat="server" ID="Lbl_ArchivoKey"></asp:Label>
                    <asp:Label runat="server" ID="Lbl_MensajeKey" style="color:red"></asp:Label>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <label>Contraseña</label>
                        <asp:TextBox runat="server" ID="Txt_password" TextMode="Password" CssClass="form-control" ></asp:TextBox>
                    </div>
                </div>
            </div>--%>
            
            <div class="row">
                
                <%--<input type="button" id="ValidarFormulario" class="btn btn-primary" value="Enviar"/>--%>
                <div class="col-md-3">
                    <asp:Button runat="server" ID="BotonFormulario" Text="Siguiente" CssClass="btn btn-form" OnClientClick="" OnClick="BotonFormulario_Click" disabled="true"/>
                </div>
                <script>
                    function ValidacionSeleccion() {
                        var SeleccionSolicitante = document.getElementById("<%= Ddl_TipoSolicitante.ClientID %>");
                        var SeleccionMotivo = document.getElementById("<%= Ddl_Motivo.ClientID %>");
                        if (SeleccionMotivo.value === "SELECCIONAR..." || SeleccionSolicitante.value === "SELECCIONAR...") {
                            warningsalert('Hola');
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                        
                    }
                </script>

            </div>
        </div>

        <div class="modal fade" id="myModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered ">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="exampleModalLabel"> Aviso</h5>
        
      </div>
      <div class="modal-body modal-body-custom">
          <p>Se ha cargado su información, llene los datos faltantes, si su predio no tiene las coordenadas, favor de ubicarlo dando clic en el mapa. </p>
        <img src="Imagenes/Ubicar.png" alt="Imagen" class="img-fluid" />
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
    </script>
    </form>
      <div id="fgea" ></div>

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
