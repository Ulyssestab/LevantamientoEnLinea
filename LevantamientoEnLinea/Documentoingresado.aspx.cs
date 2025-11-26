using LevantamientoEnLinea.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LevantamientoEnLinea
{
    public partial class Documentoingresado : System.Web.UI.Page
    {
        EncriptadorSHA1 Decrypt = new EncriptadorSHA1();
        protected void Page_Load(object sender, EventArgs e)
        {
            string decryptbandera = Request.Cookies["SolLevantamientoPago"]["banderapago"];
            string banderapago = Decrypt.DecryptData(decryptbandera);


            if (banderapago == "PAGO" )
            {
                labelNuevoDoc.Text = "Esperar a que el departamento de topografía le llame, para hacer la cita de la inspeccion.";
            }
            else
            {
                labelNuevoDoc.Text = "Documento ingresado.";
            }
            
        }

        

        protected void RegresarPrincipal_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("index.aspx");
        }
    }
}