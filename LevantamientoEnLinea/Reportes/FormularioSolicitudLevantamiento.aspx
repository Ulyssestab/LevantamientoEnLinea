<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FormularioSolicitudLevantamiento.aspx.cs" Inherits="LevantamientoEnLinea.Reportes.FormularioSolicitudLevantamiento" %>
<%@ Register TagPrefix="CR" Namespace="CrystalDecisions.Web" Assembly="CrystalDecisions.Web" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <CR:CrystalReportViewer ID="CrystalReportViewerReporteLevantamiento" runat="server" AutoDataBind="true" ReportSourceID="CrystalReportSourceSolicitudLevantamiento" />
            <CR:CrystalReportSource ID="CrystalReportSourceSolicitudLevantamiento" runat="server">
                <Report FileName="SolicitudLevantamiento.rpt">

                </Report>
            </CR:CrystalReportSource>
        </div>
    </form>
</body>
</html>
