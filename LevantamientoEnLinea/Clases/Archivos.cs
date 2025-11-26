using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LevantamientoEnLinea.Clases
{
    public class Archivos
    {
        public int idarchivo { get; set; }
        public int iddocumento { get; set; }

        public string ddocumento { get; set; }

        public string urldocumento { get; set; }

        public string expedicion { get; set; }

        public string vigencia { get; set; }

        public bool validado { get; set; }

        public string folio { get; set; }
    }
}