<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Documentoingresado.aspx.cs" Inherits="LevantamientoEnLinea.Documentoingresado" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
     <style>
        body{
            background-image: url(Imagenes/fondo.jpg);
        }
        #form1{
            margin-left:5%;
        }
        .headerCss{
            margin-bottom: 5%;
        }
        .footer{
            position:fixed;
            bottom:0;
            left:0;
            width:100%;
            height: 90px;
            background-color: #D0DAEE;
        }
    </style>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" integrity="sha384-BVYiiSIFeK1dGmJRAkycuHAHRg32OmUcww7on3RYdg4Va+PmSTsz/K68vbdEjh4u" crossorigin="anonymous">

    <!-- SWEETALERT -->
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.7/umd/popper.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script type="text/javascript" src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
</head>
<body>
    <header class="headerCss">
        <%--<div id="hgea"></div>--%>
        <object type="text/html" data="https://expedientedigital.aguascalientes.gob.mx/expediente/ui/ciudadano/menu.aspx" style="width:100%;height:auto;position: fixed; top: 0; right: 0; left: 0;z-index: 1030;"></object><br /><br /><br /><br /><br /> <br /><br /><br />
    </header>
    <br />
    <br />
    <form id="form1" runat="server">
        <div>
            <asp:label runat="server" ID="labelNuevoDoc"></asp:label>
        </div><br />
        <asp:Button runat="server" ID="RegresarPrincipal" CssClass="btn btn-danger" Text="Regresar Pagina Principal" OnClick="RegresarPrincipal_Click" />
    </form>
    <footer class="footer">
    <div id="fgea" ></div>
    </footer>
    <script type="text/javascript" src="https://eservicios2.aguascalientes.gob.mx/portalgea/js/main.js"></script>
</body>
</html>
