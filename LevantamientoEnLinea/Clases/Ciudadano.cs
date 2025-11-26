using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LevantamientoEnLinea.Clases
{
    public class Ciudadano
    {
        public int id_ciudadano { get; set; }
        public string d_CURP { get; set; }
        public string d_RFC { get; set; }
        public string nombreCompleto { get; set; }
        public string nombre { get; set; }
        public string primerApellido { get; set; }
        public string segundoApellido { get; set; }
        public string Representante { get; set; }
        public int id_razonsocial { get; set; }
        public string RazonSocial { get; set; }
        public bool identidad { get; set; }

        public string Calle { get; set; }

        public string NoExt { get; set; }

        public string Colonia { get; set; }

        public string NoInt { get; set; }

        public string TelCelular { get; set; }

        public string TelCasa { get; set; }

        public string Correo { get; set; }

        public string Municipio { get; set; }

        public string Localidad { get; set; }
        public int porcentaje { get; set; }
        public List<Archivos> Documentos { get; set; }
    }
}