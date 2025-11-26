using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LevantamientoEnLinea.Clases
{
    public class SolicitudExpediente
    {
        public string StatusRegistroTabla { get; set; }     // NVARCHAR(10)
        public DateTime? AltaRegistroTabla { get; set; }     // DATETIME2
        public string CveCatOri { get; set; }     // NVARCHAR(17)
        public string Tramite { get; set; }     // NVARCHAR(MAX)
        public int? Tipo { get; set; }     // INT
        public string Identidad { get; set; }     // NVARCHAR(30)
        public int? IdTramite { get; set; }     // INT
        public int? Estatus { get; set; }     // INT
        public DateTime? FechaCambio { get; set; }     // DATETIME2
    }
}