using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AgendaWebForms.Modelo
{
    public class Contacto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public DateTime Fecha_Adicion { get; set; }
        public string Creado_Por { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public string Modificado_Por { get; set; }
    }
}