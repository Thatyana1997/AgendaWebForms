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
    public partial class Index : System.Web.UI.Page
    {
        private IContactoService _contactoService;

        // Método para inicializar el servicio de forma segura
        private void InicializarServicio()
        {
            try
            {
                if (_contactoService == null)
                {
                    _contactoService = new ContactoService(new HttpClient
                    {
                        BaseAddress = new Uri("https://localhost:7048/"),
                        Timeout = TimeSpan.FromSeconds(5) // Timeout corto para no bloquear la UI
                    });
                }
            }
            catch (Exception ex)
            {
                lblMensaje.InnerText = "Error de configuración: " + ex.Message;
                lblMensaje.Visible = true;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            InicializarServicio();
            if (!IsPostBack)
            {
                CargarContactos();
            }
        }

        private void CargarContactos()
        {
            try
            {
                lblMensaje.InnerText = ""; // Limpiar mensajes previos

                // Task.Run(...).Result puede envolver la excepción real en una AggregateException
                List<Contacto> contactos = Task.Run(async () => await _contactoService.ObtenerContactosAsync()).Result;

                if (contactos == null)
                {
                    lblMensaje.InnerText = "No se recibió respuesta del servidor.";
                    return;
                }

                GridViewContactos.DataSource = contactos;
                GridViewContactos.DataBind();
            }
            catch (AggregateException aggEx)
            {
                // Extraemos la excepción interna que es la que contiene el error real de HTTP/Red
                var innerEx = aggEx.Flatten().InnerExceptions.FirstOrDefault();
                ManejarErrorConexion(innerEx ?? aggEx);
            }
            catch (Exception ex)
            {
                ManejarErrorConexion(ex);
            }
        }

        private void ManejarErrorConexion(Exception ex)
        {
            // Verificamos si es un error común de conexión
            if (ex is HttpRequestException || ex.InnerException is System.Net.Sockets.SocketException)
            {
                lblMensaje.InnerText = "No se pudo establecer conexión con el API. Verifique que el servicio esté activo.";
            }
            else
            {
                lblMensaje.InnerText = "Error inesperado: " + ex.Message;
            }
            lblMensaje.Visible = true;

            // Opcional: Limpiar el grid si hay error
            GridViewContactos.DataSource = null;
            GridViewContactos.DataBind();
        }

        protected void GridViewContactos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                try
                {
                    Task.Run(async () => await _contactoService.EliminarContactoAsync(id)).Wait();
                    Response.Redirect(Request.RawUrl);
                }
                catch (Exception ex)
                {
                    string msg = "Error al intentar eliminar. Es posible que el API no esté disponible.";
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{msg}');", true);
                }
            }
            else if (e.CommandName == "Edit")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"Edit.aspx?id={id}");
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("Create.aspx");
        }
    }
}