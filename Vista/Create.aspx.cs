using AgendaWebForms.Modelo;
using AgendaWebForms.Servicio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgendaWebForms.Vista
{
    public partial class Create : System.Web.UI.Page
    {
        private IContactoService _contactoService;

        // Inicialización segura del servicio
        private void InicializarServicio()
        {
            if (_contactoService == null)
            {
                _contactoService = new ContactoService(new HttpClient
                {
                    BaseAddress = new Uri("https://localhost:7048/"),
                    Timeout = TimeSpan.FromSeconds(10) // Tiempo de espera razonable
                });
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            InicializarServicio();
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que el servicio esté listo
                InicializarServicio();

                var contacto = new Contacto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Fecha_Adicion = DateTime.Now,
                    Creado_Por = "Admin"
                };

                // Intentar guardar el contacto
                await _contactoService.CrearContactoAsync(contacto);

                // Si tiene éxito, redirigir
                Response.Redirect("Index.aspx");
            }
            catch (HttpRequestException)
            {
                // Error específico de conexión (API apagado o red caída)
                lblMensaje.InnerText = "No se pudo conectar con el servidor. Por favor, intente más tarde.";
                lblMensaje.Visible = true;
            }
            catch (Exception ex)
            {
                // Otros errores (validación, base de datos, etc.)
                lblMensaje.InnerText = "Ocurrió un error al guardar: " + ex.Message;
                lblMensaje.Visible = true;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx");
        }
    }
}
