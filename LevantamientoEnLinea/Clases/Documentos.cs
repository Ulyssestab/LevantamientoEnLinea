using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LevantamientoEnLinea.Clases
{
    public class Documentos
    {
        public int IdArchivo { get; set; }
        public int IdDocumento { get; set; }
        public string Documento { get; set; }
        public string URLDocumento { get; set; }
        public string expedicion { get; set; }
        public string vigencia { get; set; }
        public bool validado { get; set; }
    }
}