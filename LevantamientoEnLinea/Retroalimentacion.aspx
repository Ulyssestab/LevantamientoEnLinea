<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Retroalimentacion.aspx.cs" Inherits="LevantamientoEnLinea.Retroalimentacion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Instituto Registral y Catastral</title>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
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

    <script>
        function PagarLevantamiento() {
            $(document).ready(function () {
                window.open('FormularioPago.aspx', '_newtab');
            });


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
    <%--<div id="hgea"></div><br /><br /><br /><br /><br />--%>
    <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width:100%;height:auto;position: fixed; top: 0; right: 0; left: 0;z-index: 1030;"></object><br /><br /><br /><br /><br /> <br /><br /><br />
    <form id="form1" runat="server">
        <main>
            <div class="container">
                <div class="row">
                    <div class="col-lg-8">
                        <div class="pagoAprobado bg_rosa rounded p-4 ">
                            <div class="d-flex flex-wrap flex-md-row flex-column mb-3 align-items-center">
                                <div class="p-2">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="70" height="70" viewBox="0 0 24 24"><path fill="#df1683" d="m10.6 13.8l-2.15-2.15q-.275-.275-.7-.275t-.7.275q-.275.275-.275.7t.275.7L9.9 15.9q.3.3.7.3t.7-.3l5.65-5.65q.275-.275.275-.7t-.275-.7q-.275-.275-.7-.275t-.7.275L10.6 13.8ZM12 22q-2.075 0-3.9-.788t-3.175-2.137q-1.35-1.35-2.137-3.175T2 12q0-2.075.788-3.9t2.137-3.175q1.35-1.35 3.175-2.137T12 2q2.075 0 3.9.788t3.175 2.137q1.35 1.35 2.138 3.175T22 12q0 2.075-.788 3.9t-2.137 3.175q-1.35 1.35-3.175 2.138T12 22Z"/></svg>

                                </div>
                                <div class="textPago">
                                    <h2 class="subtitulo c_2 text-center text-md-start">¡Gracias!</h2>
                                    <h1 class="titulo c_2 my-0 text-center text-md-start">Pago aprobado</h1>
                                </div>
                            </div>
                            <p style="font-size: 18px;">Estimado contribuyente, su pago ha sido registrado con fecha <asp:Label ID="lblfecha" runat="server" CssClass="fw-bold" ></asp:Label></p>
                            <p style="font-size: 18px;">Su número de autorización bancaria es <asp:Label runat="server" ID="lblautorizacion" CssClass="fw-bold" ></asp:Label></p>
                            <p style="font-size: 18px;">Se le ha cargado a su tarjeta bancaria proporcionada, por un monto de <asp:Label runat="server" ID="lblmonto" CssClass="fw-bold"></asp:Label></p>
                            <div class="text-md-end text-center mt-5">
                                <%--<a href="https://desarrolloweb.aguascalientes.gob.mx/Expediente/UI/Ciudadano/" class="btn btn-principal">Continuar</a>--%>
                                <a href="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/Inicio.aspx" class="btn btn-principal">Continuar</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container">
                <a runat="server" id="LigaDescarga">Consulta tu Recibo CFDI</a>
            </div>
        </main>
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
