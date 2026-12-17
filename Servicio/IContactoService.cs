using AgendaWebForms.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AgendaWebForms.Servicio
{
    public interface IContactoService
    {
        Task<List<Contacto>> ObtenerContactosAsync();
        Task<Contacto> ObtenerContactoPorIdAsync(int id);
        Task CrearContactoAsync(Contacto contacto);
        Task ModificarContactoAsync(Contacto contacto);
        Task EliminarContactoAsync(int id);
    }
}

