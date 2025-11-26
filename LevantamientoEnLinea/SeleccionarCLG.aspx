<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SeleccionarCLG.aspx.cs" Inherits="LevantamientoEnLinea.SeleccionarCLG" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
            <title>Instituto Catastral del Estado de Aguascalientes</title>
    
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


     </script>
</head>
<body>
    <%--<div id="hgea"></div> <br /><br /><br /><br /><br />--%>
    <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width:100%;height:auto;position: fixed; top: 0; right: 0; left: 0;z-index: 1030;"></object><br /><br /><br /><br /><br /> <br /><br /><br />
    <form id="form1" runat="server">
     <asp:ScriptManager ID="sm" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" EnablePageMethods="true" EnablePartialRendering="true"></asp:ScriptManager>
        
        <div class="container">
            <label>Se detectaron múltiples archivos de Certificado de Libertad de Gravamen, seleccionar el número de volante que corresponde al predio de la clave catastral ingresada.</label>
            <div class="row">
                <div class="col-md-6">
                    <label>Clave Catastral</label>
                    <asp:TextBox ID="Txt_ClaveCatastral" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <label>Folio Real</label>
                    <asp:TextBox ID="Txt_FolioReal" CssClass="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-8">
                    <label>Volantes Certificado de Libertad de Gravamen Registrados en el Expediente Digital</label>
                    <asp:DropDownList runat="server" ID="Ddl_SeleccionarCLG" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="Ddl_SeleccionarCLG_SelectedIndexChanged"></asp:DropDownList>
                    <asp:Button runat="server" ID="Btn_VerDocumento" OnClick="Btn_VerDocumento_Click" CssClass="btn btn-form" Text="Ver" />
                </div>
            </div>
            <div class="d-flex justify-content-center">
                <div class="col-md-6">
                    <asp:Button runat="server" ID="Btn_SeleccionCLG" CssClass="btn bg-4" Text="Seleccionar" OnClick="Btn_SeleccionCLG_Click" />

                </div>

            </div>
        
        <div class="d-flex justify-content-center">
            <div class="text-center">
               <iframe id="pdfIframe" runat="server" width="1200" height="700" ></iframe>
            </div>
        </div>

        </div>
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
