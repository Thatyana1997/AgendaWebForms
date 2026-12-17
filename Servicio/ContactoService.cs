using AgendaWebForms.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace AgendaWebForms.Servicio
{
    public class ContactoService : IContactoService
    {
        private readonly HttpClient _httpClient;

        public ContactoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Contacto>> ObtenerContactosAsync()
        {
            var response = await _httpClient.GetStringAsync("api/contacto");
            return JsonConvert.DeserializeObject<List<Contacto>>(response);
        }

        public async Task<Contacto> ObtenerContactoPorIdAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"api/contacto/id/{id}");
            return JsonConvert.DeserializeObject<Contacto>(response);
        }

        public async Task CrearContactoAsync(Contacto contacto)
        {
            var json = JsonConvert.SerializeObject(contacto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/contacto", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task ModificarContactoAsync(Contacto contacto)
        {
            var json = JsonConvert.SerializeObject(contacto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/contacto/{contacto.Id}", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task EliminarContactoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/contacto/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}

