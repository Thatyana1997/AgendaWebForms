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
    public partial class Edit : System.Web.UI.Page
    {
        private IContactoService _contactoService;

        // Inicialización segura
        private void InicializarServicio()
        {
            if (_contactoService == null)
            {
                _contactoService = new ContactoService(new HttpClient
                {
                    BaseAddress = new Uri("https://localhost:7048/"),
                    Timeout = TimeSpan.FromSeconds(10)
                });
            }
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            InicializarServicio();

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int id;
                    if (int.TryParse(Request.QueryString["id"], out id))
                    {
                        await CargarDatosContacto(id);
                    }
                    else
                    {
                        lblMensaje.InnerText = "ID de contacto no válido.";
                        lblMensaje.Visible = true;
                    }
                }
            }
        }

        private async Task CargarDatosContacto(int id)
        {
            try
            {
                Contacto contacto = await _contactoService.ObtenerContactoPorIdAsync(id);
                if (contacto != null)
                {
                    hdnId.Value = contacto.Id.ToString();
                    txtNombre.Text = contacto.Nombre;
                    txtEmail.Text = contacto.Email;
                    txtTelefono.Text = contacto.Telefono;
                    txtAdicionadoPor.Text = contacto.Creado_Por;
                    txtFechaAdicion.Text = contacto.Fecha_Adicion.ToString();
                    txtModificadoPor.Text = contacto.Modificado_Por;
                    txtFechaModificacion.Text = contacto.Fecha_Modificacion.ToString();
                }
                else
                {
                    lblMensaje.InnerText = "El contacto no existe.";
                    lblMensaje.Visible = true;
                    btnGuardar.Enabled = false;
                }
            }
            catch (HttpRequestException)
            {
                lblMensaje.InnerText = "Error de conexión: No se pudo obtener la información del contacto.";
                lblMensaje.Visible = true;
                btnGuardar.Enabled = false; // Deshabilitar guardar si no hay conexión
            }
            catch (Exception ex)
            {
                lblMensaje.InnerText = "Error al cargar datos: " + ex.Message;
                lblMensaje.Visible = true;
            }
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var contacto = new Contacto
                {
                    Id = int.Parse(hdnId.Value),
                    Nombre = txtNombre.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Fecha_Adicion = DateTime.Parse(txtFechaAdicion.Text),
                    Creado_Por = txtAdicionadoPor.Text,
                    Fecha_Modificacion = DateTime.Now,
                    Modificado_Por = "AdminEdit"
                };

                await _contactoService.ModificarContactoAsync(contacto);
                Response.Redirect("Index.aspx");
            }
            catch (HttpRequestException)
            {
                lblMensaje.InnerText = "No hay conexión con el servidor para guardar los cambios.";
                lblMensaje.Visible = true;
            }
            catch (Exception ex)
            {
                lblMensaje.InnerText = "Error al actualizar: " + ex.Message;
                lblMensaje.Visible = true;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx");
        }
    }
}