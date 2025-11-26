using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


namespace Utilerias
{
    /// <summary>
    /// A JavaScript alert
    /// </summary>
    public static class Alert
    {

        /// <summary>
        /// Shows a client-side JavaScript alert in the browser.
        /// </summary>
        /// <param name="message">The message to appear in the alert.</param>
        public static void Show(string message)
        {
            // Cleans the message to allow single quotation marks
            string cleanMessage = message.Replace("'", "\\'");
            string script = "<script type=\"text/javascript\">alert('" + cleanMessage + "');</script>";

            // Gets the executing web page
            Page page = HttpContext.Current.CurrentHandler as Page;

            // Checks if the handler is a Page and that the script isn't allready on the Page
            if (page != null && !page.ClientScript.IsClientScriptBlockRegistered("alert"))
            {
                page.ClientScript.RegisterClientScriptBlock(typeof(Alert), "alert", "");
                LiteralControl lit_Alert = new LiteralControl();
                lit_Alert.Text = script;
                page.Controls.Add(lit_Alert);
            }
        }

        /// <summary>
        /// Shows a client-side JavaScript alert in the browser.
        /// </summary>
        /// <param name="message">The message to appear in the alert.</param>
        public static void Show2(string message)
        {
            // Cleans the message to allow single quotation marks
            string cleanMessage = message.Replace("'", "\\'");
            string script = "alert('" + cleanMessage + "');";

            // Gets the executing web page
            Page page = HttpContext.Current.CurrentHandler as Page;

            // Checks if the handler is a Page and that the script isn't allready on the Page
            if (page != null && !page.ClientScript.IsClientScriptBlockRegistered("alert"))
            {
                //page.ClientScript.RegisterClientScriptBlock(typeof(Alert), "alert", script);
                ScriptManager.RegisterStartupScript(page, page.GetType(), "alert", script, true);

            }
        }
        
        public static void ShowBox(string message)
        {
            // Cleans the message to allow single quotation marks
            string cleanMessage = message.Replace("'", "\\'");
            cleanMessage = message.Replace("\\n", "<br/>");
            //string script = "bootbox.alert('" + cleanMessage + "');";
            string script = "$(function() {bootbox.alert({message: '" + cleanMessage + "', buttons: {ok: {label:' <i class=\\'fa fa-check\\'></i> Aceptar!'}}})});";
            // Gets the executing web page
            Page page = HttpContext.Current.CurrentHandler as Page;

            // Checks if the handler is a Page and that the script isn't allready on the Page
            if (page != null && !page.ClientScript.IsClientScriptBlockRegistered("alert"))
            {
                //page.ClientScript.RegisterClientScriptBlock(typeof(Alert), "alert", script);
                ScriptManager.RegisterStartupScript(page, page.GetType(), "alert", script, true);

            }
        }

        //Tipo de alertas: success, error, warning, info, question
        public static void ShowMessage(string titulo, string message, string tipoAlerta, string verBtnConfirm)
        {
            // Cleans the message to allow single quotation marks
            string cleanMessage = message.Replace("'", "\\'");
            cleanMessage = message.Replace("\\n", "<br>");
            string script = "$(function (){Swal.fire({ title:'<strong>" + titulo + "</strong>', html: '" + cleanMessage + "', icon:'" + tipoAlerta + "',showConfirmButton:" + verBtnConfirm + ",confirmButtonText: 'Aceptar'})});";
            // Gets the executing web page
            Page page = HttpContext.Current.CurrentHandler as Page;
            // Checks if the handler is a Page and that the script isn't allready on the Page
            if (page != null && !page.ClientScript.IsClientScriptBlockRegistered("alert"))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "alert", script, true);

            }
        }


        public static void mostrarMensajes(ref Panel Panel, string mensaje, string estilo)
        {
            
            Panel.CssClass = estilo;
            Panel.Visible = true;
            Label Lbl_Mensajes = (Label)Panel.FindControl("Lbl_Mensajes");
            Lbl_Mensajes.Text = mensaje.ToUpper();
            Panel.DataBind();
        }
    }
}