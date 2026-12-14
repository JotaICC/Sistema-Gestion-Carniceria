using ModeloCarniceria;
using System.Net;
using System.Net.Http.Json;
using WebApplicationCarniceria.Models;

namespace WebApplicationCarniceria.Services
{
    public class ServicioFacturas : IServicioFacturas
    {
        private readonly HttpClient _httpClient;

        public ServicioFacturas(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obtiene todas las facturas.
        public async Task<List<Factura>> ObtenerTodasAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Factura>>(
                "api/facturas") ?? new List<Factura>();
        }

        // Obtiene una factura por su identificador.
        public async Task<Factura?> ObtenerPorIdAsync(Guid id)
        {
            return await ObtenerSiExisteAsync<Factura>(
                $"api/facturas/{id}");
        }

        // Busca una factura por su número.
        public async Task<Factura?> BuscarPorNumeroAsync(string numeroFactura)
        {
            string numero = Uri.EscapeDataString(numeroFactura);

            return await ObtenerSiExisteAsync<Factura>(
                $"api/facturas/numero/{numero}");
        }

        // Obtiene las facturas asociadas a un cliente.
        public async Task<List<Factura>> ObtenerPorClienteAsync(Guid clienteId)
        {
            return await _httpClient.GetFromJsonAsync<List<Factura>>(
                $"api/facturas/cliente/{clienteId}")
                ?? new List<Factura>();
        }

        // Registra una factura.
        public async Task<Factura?> CrearAsync(Factura factura)
        {
            var respuesta = await _httpClient.PostAsJsonAsync(
                "api/facturas", factura);

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content.ReadFromJsonAsync<Factura>();
        }

        // Actualiza una factura.
        public async Task<Factura?> ActualizarAsync(Guid id, Factura factura)
        {
            var respuesta = await _httpClient.PutAsJsonAsync(
                $"api/facturas/{id}", factura);

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content.ReadFromJsonAsync<Factura>();
        }

        // Registra el pago de una factura.
        public async Task<Factura?> PagarAsync(Guid id)
        {
            var respuesta = await _httpClient.PutAsync(
                $"api/facturas/{id}/pagar", null);

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content.ReadFromJsonAsync<Factura>();
        }

        // Anula una factura.
        public async Task<Factura?> AnularAsync(Guid id)
        {
            var respuesta = await _httpClient.PutAsync(
                $"api/facturas/{id}/anular", null);

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content.ReadFromJsonAsync<Factura>();
        }

        // Elimina una factura pendiente.
        public async Task<bool> EliminarAsync(Guid id)
        {
            var respuesta = await _httpClient.DeleteAsync(
                $"api/facturas/{id}");

            return respuesta.IsSuccessStatusCode;
        }

        // Obtiene el reporte de ventas semanales desde la API.
        public async Task<ReporteVentasSemanal?> ObtenerReporteSemanalAsync(
            DateTime? fecha)
        {
            string ruta = fecha.HasValue
                ? $"api/facturas/reporte-semanal?fecha={fecha.Value:yyyy-MM-dd}"
                : "api/facturas/reporte-semanal";

            return await _httpClient.GetFromJsonAsync<ReporteVentasSemanal>(ruta);
        }

        // Realiza consultas individuales y controla las respuestas 404.
        private async Task<T?> ObtenerSiExisteAsync<T>(string ruta)
        {
            using var respuesta = await _httpClient.GetAsync(ruta);

            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return default;
            }

            respuesta.EnsureSuccessStatusCode();

            return await respuesta.Content.ReadFromJsonAsync<T>();
        }
    }
}