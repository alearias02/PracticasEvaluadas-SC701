using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Web.Pages.Vehiculos
{
    [Authorize(Roles = "1")]
    public class EditarModel : PageModel
    {
        private IConfiguracion _configuracion;
        [BindProperty]
        public VehiculoRequest vehiculo { get; set; } = default!;
        [BindProperty]
        public Guid marcaSeleccionada { get; set; }
        public List<SelectListItem> marcas { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> modelos { get; set; } = new List<SelectListItem>();

        public EditarModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public async Task<IActionResult> OnGet(Guid? id)
        {
            if (id == null)
                return NotFound();

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerVehiculo");
            var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.User.Claims.Where(c => c.Type == "Token").FirstOrDefault().Value);
            var solicitud = new HttpRequestMessage(HttpMethod.Get, string.Format(endpoint, id));
            var respuesta = await cliente.SendAsync(solicitud);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            respuesta.EnsureSuccessStatusCode();

            var resultado = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var vehiculoActual = JsonSerializer.Deserialize<VehiculoResponse>(resultado, opciones);
            vehiculo = new VehiculoRequest
            {
                IdModelo = vehiculoActual.IdModelo,
                Placa = vehiculoActual.Placa,
                Color = vehiculoActual.Color,
                Anio = vehiculoActual.Anio,
                Precio = vehiculoActual.Precio,
                CorreoPropietario = vehiculoActual.CorreoPropietario,
                TelefonoPropietario = vehiculoActual.TelefonoPropietario
            };
            marcaSeleccionada = vehiculoActual.IdMarca;

            await ObtenerMarcas();
            await CargarModelos(marcaSeleccionada);
            return Page();
        }

        public async Task<IActionResult> OnPost(Guid? id)
        {
            if (id == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await ObtenerMarcas();
                await CargarModelos(marcaSeleccionada);
                return Page();
            }

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "EditarVehiculo");
            var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.User.Claims.Where(c => c.Type == "Token").FirstOrDefault().Value);
            var respuesta = await cliente.PutAsJsonAsync<VehiculoRequest>(string.Format(endpoint, id), vehiculo);
            respuesta.EnsureSuccessStatusCode();
            return RedirectToPage("./Index");
        }

        public async Task<JsonResult> OnGetObtenerModelos(Guid marcaId)
        {
            var resultado = await ObtenerModelos(marcaId);
            return new JsonResult(resultado);
        }

        private async Task ObtenerMarcas()
        {
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerMarcas");
            var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.User.Claims.Where(c => c.Type == "Token").FirstOrDefault().Value);
            var solicitud = new HttpRequestMessage(HttpMethod.Get, endpoint);
            var respuesta = await cliente.SendAsync(solicitud);
            respuesta.EnsureSuccessStatusCode();
            if (respuesta.StatusCode == HttpStatusCode.OK)
            {
                var resultado = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var resultadoDeserializado = JsonSerializer.Deserialize<List<Marca>>(resultado, opciones);
                marcas = resultadoDeserializado.Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nombre }).ToList();
            }
        }

        private async Task CargarModelos(Guid marcaId)
        {
            if (marcaId == Guid.Empty)
                return;
            var resultado = await ObtenerModelos(marcaId);
            modelos = resultado.Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nombre }).ToList();
        }

        private async Task<List<Modelo>> ObtenerModelos(Guid marcaId)
        {
            string endpoint = _configuracion.ObtenerMetodo("ApiEndPoints", "ObtenerModelos");
            var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.User.Claims.Where(c => c.Type == "Token").FirstOrDefault().Value);
            var solicitud = new HttpRequestMessage(HttpMethod.Get, string.Format(endpoint, marcaId));
            var respuesta = await cliente.SendAsync(solicitud);
            respuesta.EnsureSuccessStatusCode();
            if (respuesta.StatusCode != HttpStatusCode.OK)
                return new List<Modelo>();
            var resultado = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<Modelo>>(resultado, opciones);
        }
    }
}
