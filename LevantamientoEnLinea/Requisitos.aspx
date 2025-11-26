<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Requisitos.aspx.cs" Inherits="LevantamientoEnLinea.Requisitos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Requisitos</title>
    <style>
        .center-content {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100%;

        }
        .center-content-vertical {
            display: flex;
            align-items: center;

        }
        .center-text {
            text-align: center;

        }

        .TextoListadoDocumentos{
            font-size:16px;
        }
        .TextoListadoDocumentos2{
              font-size:16px;
              text-align: left;
              text-justify: inter-word; /* o 'distribute' dependiendo de tus necesidades */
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
    
<%--    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.7/umd/popper.min.js"></script>--%>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script type="text/javascript" src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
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
        function showModal(claveCatastral, nombreDocumento) {
            // Muestra el modal usando Bootstrap's modal.show()
            var Txt_ClaveCatastral = document.getElementById("<%= Txt_ClaveModal.ClientID %>");
            var Txt_Documento = document.getElementById("<%= Txt_Archivo.ClientID %>");
            var Var_Div_FechaExpedicion = document.getElementById("<%= Div_FechaExpedicion.ClientID %>")
            Txt_ClaveCatastral.value = claveCatastral;
            Txt_Documento.value = nombreDocumento;
            var myModal = new bootstrap.Modal(document.getElementById('myModal'));
            myModal.show();

        }

    </script>
    <script>
        function showModalCLG(claveCatastral, nombreDocumento) {
            // Muestra el modal usando Bootstrap's modal.show()
            var Txt_ClaveCatastral = document.getElementById("<%= Txt_ClaveModalCLG.ClientID %>");
            var Txt_Documento = document.getElementById("<%= Txt_ArchivoCLG.ClientID %>");
            Txt_ClaveCatastral.value = claveCatastral;
            Txt_Documento.value = nombreDocumento;

            var myModalCLG = new bootstrap.Modal(document.getElementById('myModalCLG'));
            myModalCLG.show();

        }

    </script>

    <script type="text/javascript">
        function DescargarArchivo(clave) {
            // Simula un clic en un enlace invisible para iniciar la descarga
            var link = document.createElement('a');
            //link.href = 'https://desarrolloweb.aguascalientes.gob.mx/irc/Archivos/LevantamientoTopograficoEnLinea/' + clave+'/SolicitudLevantamiento.pdf'; /*Desarrollo*/
            link.href = 'https://geaappsweb.aguascalientes.gob.mx/irc/Archivos/LevantamientoTopograficoEnLinea/' + clave + '/SolicitudLevantamiento.pdf';
            link.download = 'SolicitudLevantamiento.pdf'; // Reemplaza 'archivo.zip' con el nombre de tu archivo
            link.target = '_blank';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }
    </script>
</head>
<body>
    <%--<div id="hgea"></div>--%>
    <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width:100%;height:auto;position: fixed; top: 0; right: 0; left: 0;z-index: 1030;"></object><br /><br /><br /><br /><br /> <br /><br /><br />
    <form id="form1" runat="server" style="margin-top:120px;">
        <div class="container">
            <div style="text-align:center">
                <h2 class="titulo">Requisitos para realizar el trámite</h2>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <b>Clave Catastral</b> <br />
                    <asp:TextBox runat="server" ID="Txt_ClaveCatastral" placeholder="Clave Catastral" CssClass="form-control" ReadOnly="true" required="required"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <b>Nombre de solicitante.</b> <br />
                    <asp:TextBox runat="server" ID="Txt_NombreSolicitante" placeholder="Nombre completo" CssClass="form-control" ReadOnly="true" required="required"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <b>Correo Electrónico</b>
                    <asp:TextBox runat="server" ID="Txt_CorreoElectronico" CssClass="form-control" placeholder="Correo Electrónico" ReadOnly="true" required="required"></asp:TextBox>
                </div>
            </div>
            <div id="Div_TipoSolicitante" class="row" style="display:none" runat="server">
                <div class="col-md-6">
                    <b>Tipo de Solicitante</b>
                    <asp:TextBox runat="server" ID="Txt_RechazoTipo" CssClass="form-control" placeholder="Tipo de Solicitante" ReadOnly="true"></asp:TextBox>
                </div>
            </div>
            <div id="Div_NotaRechazo" class="row" style="display:none" runat="server">
                <div class="col-md-6">
                    <b>Nota del Tramitador</b>
                    <asp:TextBox ID="Txt_NotaRechazo" runat="server" CssClass="form-control" TextMode="MultiLine" ReadOnly="true"> </asp:TextBox>
                </div>
            </div>
            <div class="row" runat="server" id="Div_ReqSubdivision" visible="true" >
                <div class="col-md-6">
                    <b>¿Su predio derivo de alguna Subdivisión?</b>
                    <div class="form-check form-check-inline">
                        <asp:RadioButton runat="server" GroupName="radioSubdivision" ID="Rbt_Subdivision_Si" OnCheckedChanged="Rbt_Subdivision_Si_CheckedChanged" Text="Si" CssClass="form-control" AutoPostBack="true"/>
                    </div>
                    <div class="form-check form-check-inline">
                        <asp:RadioButton runat="server" GroupName="radioSubdivision" ID="Rbt_Subdivision_No" OnCheckedChanged="Rbt_Subdivision_No_CheckedChanged" Text="No" CssClass="form-control" Checked="true" AutoPostBack="true"/>

                    </div>
                </div>
            </div>
            <%--<div class="row" runat="server" id="Div_ReqImpresion" visible="true">
                <div class="col-md-6">
                    <b>¿Requiere de la impresión del Plano y Oficio?</b>
                    <div class="form-check form-check-inline">
                        <asp:RadioButton runat="server" GroupName="radioImpresion" ID="Rbt_Impresion_Si" Text="Si" CssClass="form-control" />
                    </div>
                    <div class="form-check form-check-inline">
                        <asp:RadioButton runat="server" GroupName="radioImpresion" ID="Rbt_Impresion_No" Text="No" CssClass="form-control" Checked="true"/>

                    </div>
                </div>
            </div>--%>
            <div class="row" id="Div_ReqTipoSolicitate" runat="server" visible="true">
                <div class="col-md-4">
                    <b>Seleccionar tipo de solicitante</b>
                    <asp:DropDownList ID="Cbo_ListaTipoSolicitante" runat="server" CssClass="form-control" OnSelectedIndexChanged="Cbo_ListaTipoSolicitante_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Text="SELECCIONE..." Value="0"></asp:ListItem>
                        <asp:ListItem Text="ALBACEA" Value="1"></asp:ListItem>
                        <asp:ListItem Text="APODERADO PERSONA FISICA" Value="2"></asp:ListItem>
                        <asp:ListItem Text="APODERADO PERSONA MORAL" Value="3"></asp:ListItem>
                        <asp:ListItem Text="APODERADO ALBACEA" Value="4"></asp:ListItem>
                        <asp:ListItem Text="DEPENDENCIAS" Value="8"></asp:ListItem>
                        <asp:ListItem Text="PROPIETARIO PERSONA FISICA" Value="5"></asp:ListItem>
                        <asp:ListItem Text="PROPIETARIO PERSONA MORAL" Value="6"></asp:ListItem>
                        <asp:ListItem Text="NOTARIA" Value="7"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <asp:GridView ID="GridRevision" AutoGenerateColumns="false" AllowPaging="false" runat="server" CssClass="table table-bordered table-condensed table-responsive table-hover" OnRowDataBound="GridRevision_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="#" ReadOnly="true" ItemStyle-CssClass="TextoListadoDocumentos text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="Documento" HeaderText="Documento" ReadOnly="true" ItemStyle-CssClass="TextoListadoDocumentos2" HeaderStyle-CssClass="text-center"  />
                        <asp:BoundField DataField="Estatus" HeaderText="Estatus" ReadOnly="true" ItemStyle-CssClass="TextoListadoDocumentos text-center" HeaderStyle-CssClass="text-center" />
                        <asp:TemplateField HeaderText="Ver Documento" ItemStyle-CssClass="TextoListadoDocumentos text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton ID="VerDocumentacion" runat="server" Text="Ver" CssClass="center-content" OnClick="VerDocumentacion_Click" CommandArgument='<%# Container.DataItemIndex %>'><span class="iconify" data-icon="bi:eye" style="font-size:40px;"></span></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Agregar Documento" ItemStyle-CssClass="TextoListadoDocumentos text-center" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <div class="center-text">
                                    <asp:LinkButton ID="SubirDocumentacion" runat="server" Text="+ Agregar" CssClass="btn btn-primary" OnClick="SubirDocumentacion_Click" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField HeaderText="Eliminar Documento" ItemStyle-CssClass="TextoListadoDocumentos text-center" HeaderStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <div class="center-text">
                                        <asp:LinkButton ID="EliminarDocumentacion" runat="server" Text="Eliminar" CssClass="btn btn-outline-danger" OnClick="EliminarDocumentacion_Click" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
            <div class="row">
                <div class="col-md-6">
                    <asp:Button ID="Btn_EnviarSolicitud" runat="server" CssClass="btn btn-form" Text="Enviar Solicitud" OnClick="Btn_EnviarSolicitud_Click" />
                </div>
            </div>
        </div>
                <!-- Modal para cargar documentos -->
        <div class="modal fade" id="myModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="exampleModalLabel">Agregar Documento</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <!-- Agrega tu asp:FileUpload y otros controles aquí -->
                        <b>Clave Catastral:</b>
                        <asp:TextBox ID="Txt_ClaveModal" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        <b>Nombre del Documento a subir:</b>
                        <asp:TextBox ID="Txt_Archivo" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        <asp:HiddenField runat="server" ID="Hf_NombreArchivo" />
                        <b>Seleccionar Archivo:</b>
                        <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control" onchange="validarArchivoPDF(this)" />
                        
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                        <!-- Botón para guardar el archivo -->
                        <%--<asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClientClick="return obtenerFecha();" OnClick="btnGuardar_Click" CssClass="btn btn-primary" />--%>
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="btn btn-primary" />
                    </div>
                </div>
            </div>
        </div>
        <!-- Modal para Cargar CLG -->
        <div class="modal fade" id="myModalCLG" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="exampleModalLabelCLG">Agregar Documento</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <!-- Agrega tu asp:FileUpload y otros controles aquí -->
                        <b>Clave Catastral:</b>
                        <asp:TextBox ID="Txt_ClaveModalCLG" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        <b>Nombre del Documento a subir:</b>
                        <asp:TextBox ID="Txt_ArchivoCLG" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        <asp:HiddenField runat="server" ID="HiddenField1" />
                        <b>Seleccionar Archivo:</b>
                        <asp:FileUpload ID="fileUploadCLG" runat="server" CssClass="form-control" onchange="validarArchivoPDF(this)" />
                        <div runat="server" id="Div_FechaExpedicion" >
                            <asp:Label runat="server" ID="Lbl_FechaExpedicion" Text="Fecha Expedición:" Font-Bold="true"></asp:Label>
                            <input type="date" id="expedicion" name="expedicion"/>
                            <asp:HiddenField runat="server" ID="Hf_FechaExpedicion" />
                        </div>
                        <div class="row">
                             <asp:Label runat="server" ID="Lbl_Fecha" Text="Numero de Volante:" Font-Bold="true"></asp:Label>
                            <asp:Textbox runat="server" ID="Txt_VolanteCLGModal" CssClass="form-control"></asp:Textbox>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                        <!-- Botón para guardar el archivo -->
                        <asp:Button ID="Btn_GuardarCLG" runat="server" Text="Guardar" OnClientClick="return obtenerFecha(this);" OnClick="Btn_GuardarCLG_Click" CssClass="btn btn-primary" />
                    </div>
                </div>
            </div>
        </div>
    </form>
        <div id="fgea" ></div>
    <script>
        function obtenerFecha() {
            var Documento = document.getElementById("<%= Txt_ArchivoCLG.ClientID %>").value;
            var fechaActual = new Date();

            // Obtener el elemento input por su id
            var inputFecha = document.getElementById("expedicion");

            // Obtener el valor de la fecha
            var valorFecha = inputFecha.value;
            console.log("Valor Fecha:" + valorFecha);
            if (valorFecha == "") {
                alert("Ingresar Fecha de Expedicion del Certificado de Libertad de Gravamen.");
                return false;
            }
            else
            {
                // Hacer algo con el valor de la fecha (por ejemplo, mostrarlo en la consola)
                 var FechaExpedicionCLG = document.getElementById("<%= Hf_FechaExpedicion.ClientID %>");
                 FechaExpedicionCLG.value = valorFecha

                 return true;
             }

         }
    </script>
    <script>
        function validarArchivoPDF(input) {
            var fileName = input.value;
            var extension = fileName.substring(fileName.lastIndexOf('.') + 1).toLowerCase();
            const file = input.files[0];
            const maxSize = 30 * 1024 * 1024; // 30MB
            if (extension !== "pdf") {
                alert("Por favor, seleccione un archivo PDF.");
                input.value = ''; // Limpiar el valor del input para deseleccionar el archivo no deseado
            }
            if (file && file.size > maxSize) {
                alert("El archivo supera los 30MB. Por favor, seleccione un archivo más pequeño.");
                input.value = ''; // Reset the input
            }
        }

    </script>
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
