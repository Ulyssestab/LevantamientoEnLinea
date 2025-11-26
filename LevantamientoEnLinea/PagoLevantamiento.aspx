<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PagoLevantamiento.aspx.cs" Inherits="LevantamientoEnLinea.PagoLevantamiento" Culture="en-US" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Instituto Registral y Catastral</title>
    <style>
        #formPago {
            margin-top: 5%;
            margin-left: 5%;
        }

        .hidden {
            display: none;
        }
    </style>
    <link rel="Shortcut Icon" type="image/ico" href="https://eservicios2.aguascalientes.gob.mx/portalgea/images/Favicon.ico" />
    <link href="../Content/style.css" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="https://eservicios2.aguascalientes.gob.mx/portalgea/css/tema-sae.css" />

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

        function soloNumeros(e) {
            var key = window.Event ? e.which : e.keyCode;
            if (key === 110) {
                return null;
            }
            else {
                return (key <= 13 || (key >= 48 && key <= 57));
            }
        }

        function mayus(e) {
            //Eliminar los numeros 
            e.value = e.value.toUpperCase();


        }

    </script>
</head>
<body>

    <%--<div id="hgea"></div>--%>
    <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width: 100%; height: auto; position: fixed; top: 0; right: 0; left: 0; z-index: 1030;"></object>
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <form id="formPago" runat="server">
        <div class="container">
            <div class="row">
                <div class="row">
                    <h3 class="titulo">DATOS PARA EL PAGO DEL LEVANTAMIENTO TOPOGRÁFICO</h3>
                </div>
                <div class="row">
                    <h5 class="subtitulo">Datos Solicitante</h5>
                    <div class="col-md-4">
                        <b>Nombre</b><br />
                        <asp:TextBox runat="server" ID="Txt_NombreFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                    <%--<div class="col-md-4">
                        <b>Apellido Paterno</b>
                        <asp:TextBox runat="server" ID="Txt_ApellidoPaternoFormularioPago" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-4">
                        <b>Apellido Materno</b>
                        <asp:TextBox runat="server" ID="Txt_ApellidoMaternoFormularioPago" CssClass="form-control"></asp:TextBox>
                    </div>--%>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-3">
                        <b>CURP</b>
                        <asp:TextBox runat="server" ID="Txt_CURPFormularioPago" CssClass="form-control" MaxLength="18" onKeyUp="mayus(this)"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <b>RFC</b>
                        <asp:TextBox runat="server" ID="Txt_RFCFormularioPago" CssClass="form-control" MaxLength="13" onKeyUp="mayus(this)"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <b>Calle</b>
                        <asp:TextBox runat="server" ID="Txt_CalleSolicitanteFormuarioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <b>Número Exterior</b>
                        <asp:TextBox runat="server" ID="Txt_NumeroExtFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <b>Número Interior</b>
                        <asp:TextBox runat="server" ID="Txt_NumeroIntFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <b>Colonia</b>
                        <asp:TextBox runat="server" ID="Txt_ColoniaFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                    <div class="col-md-4">
                        <b>Código Postal</b>
                        <asp:TextBox runat="server" ID="Txt_CodigoPostalFormularioPago" CssClass="form-control" onkeypress="return soloNumeros(event);"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <b>Teléfono</b>
                        <asp:TextBox runat="server" ID="Txt_TelefonoFormularioPago" CssClass="form-control" onkeypress="return soloNumeros(event);"></asp:TextBox>
                    </div>
                    <div class="col-md-6">
                        <b>Correo Electrónico</b>
                        <asp:TextBox runat="server" ID="Txt_CorreoElectronico" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>

                <div class="row">
                    <h5 class="subtitulo">Datos del predio a medir</h5>
                    <div class="col-md-4">
                        <b>Clave Catastral</b><br />
                        <asp:TextBox runat="server" ID="Txt_CuentaCatFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-4">
                        <b>Propietario</b>
                        <asp:TextBox runat="server" ID="Txt_PropietarioFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-6">
                        <b>Ubicación del predio</b>
                        <asp:TextBox runat="server" ID="Txt_UbicacionFormularioPago" CssClass="form-control" ReadOnly="true" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <h5 class="subtitulo">DATOS DEL PAGO</h5>
                    <div class="col-md-4">
                        <b>Clave de pago</b><br />
                        <asp:TextBox runat="server" ID="Txt_ClavePagoFormularioPago" CssClass="form-control" ReadOnly="true"></asp:TextBox><br />
                    </div>
                    <div class="col-md-4" id="Div_ClaveDescuento" runat="server" visible="false">
                        <b>Clave de Descuento</b><br />
                        <asp:TextBox runat="server" ID="Txt_ClaveDescuento" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <b>Forma de pago</b>
                    <div class="col-md-4">
                        <asp:DropDownList runat="server" CssClass="form-control" ID="Ddl_FormadePago">
                            <%--<asp:ListItem Value="0">Seleccione...</asp:ListItem>--%>
                            <asp:ListItem Value="TDX">Tarjeta de Credito/Debito</asp:ListItem>
                            <%-- <asp:ListItem Value="CIE">Transferencia</asp:ListItem>--%>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <b>Referencia</b>
                        <asp:TextBox runat="server" ID="Txt_ReferenciaCatastro" CssClass="form-control" ReadOnly="true"> </asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-6">
                        <b>Observacion del Pago</b>
                        <asp:TextBox runat="server" ID="Txt_ObservacionesFormularioPago" TextMode="MultiLine" CssClass="form-control" ReadOnly="true" Style="height: 150px;"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <asp:GridView ID="GridPagoLevantamiento" AutoGenerateColumns="false" AllowPaging="false" runat="server" CssClass="table table-bordered table-condensed table-responsive table-hover" OnRowDataBound="GridPagoLevantamiento_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="CLAVE_PAGO" HeaderText="CONCEPTO" ReadOnly="true" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                            <asp:TemplateField HeaderText="DESCRIPCION" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <asp:Label ID="LblDescripcion" runat="server" CssClass="text-center"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="text-center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="IMPORTE" HeaderText="IMPORTE" ReadOnly="true" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                            <asp:BoundField DataField="DESCUENTO" HeaderText="DESCUENTO" ReadOnly="true" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" Visible="false" />
                            <asp:BoundField DataField="TOTALPAGO" HeaderText="SUBTOTAL" ReadOnly="true" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="row" style="text-align: left !important;">
                    <asp:Label runat="server" ID="Lbl_Total" CssClass="infoTitle" Font-Size="23" Font-Bold="true"></asp:Label>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-4">
                        <input type="text" id="txtjson" class="hidden" />
                        <%--<input type="button" onclick="llamarServicio()" value="Realizar Pago" />--%>
                        <asp:Button runat="server" ID="Btn_PagarLevantamiento" OnClick="Btn_PagarLevantamiento_Click" Text="Realizar Pago" CssClass="btn btn-primary" />
                    </div>
                </div>
                <br />
            </div>
            <%--            <div class="col-md-6 " id="Instrucciones">
                <label>Instrucciones</label><br />
                <p> 1. Ingresar nombre de solicitante. </p> 
                <p> 2. Dar clic en realizar pago </p>
                <p> 3. Al finalizar el pago tomar captura del pago o comprobante.</p>
                <p> 4. En el apartado numero 2) Seleccionar Archivo digitalizado del comprobante </p>
                <p> 5. Dar clic en el boton Subir Comprobante</p>
            </div>--%>
        </div>
        </div>
    </form>
    <br />
    <br />
    <br />
    <div id="fgea"></div>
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
