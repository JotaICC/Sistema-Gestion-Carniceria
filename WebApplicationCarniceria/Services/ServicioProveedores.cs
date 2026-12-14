
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    // Clase que se comunica con la API para gestionar los proveedores.
    public class ServicioProveedores : IServicioProveedores
    {
        // Objeto que permite enviar solicitudes HTTP a la API.
        private readonly HttpClient _httpProveedor;

        // Constructor: recibe el HttpClient y lo guarda para utilizarlo.
        public ServicioProveedores(HttpClient httpProveedor)
        {
            _httpProveedor = httpProveedor;
        }

        // Obtiene todos los proveedores registrados en la API.
        public async Task<IReadOnlyCollection<Proveedor>> ObtenerTodoAsync()
        {
            // Solicita la lista de proveedores mediante GET.
            var proveedores = await _httpProveedor.GetFromJsonAsync<List<Proveedor>>(
                "api/proveedores");

            // Si no se reciben proveedores, devuelve una lista vacía.
            return proveedores ?? new List<Proveedor>();
        }

        // Busca un proveedor por su identificador único.
        public async Task<Proveedor?> ObtenerIdAsync(Guid id)
        {
            // Solicita a la API el proveedor que tiene ese Id.
            var proveedor = await _httpProveedor.GetFromJsonAsync<Proveedor>(
                $"api/proveedores/{id}");

            // Devuelve el proveedor encontrado.
            return proveedor;
        }

        // Busca proveedores utilizando un texto como criterio.
        public async Task<IReadOnlyCollection<Proveedor>> BuscarAsync(string? searchText)
        {
            // Convierte el texto para que pueda enviarse correctamente en la URL.
            var termino = Uri.EscapeDataString(searchText ?? string.Empty);

            // Solicita a la API los proveedores que coinciden con la búsqueda.
            var proveedor = await _httpProveedor.GetFromJsonAsync<List<Proveedor>>(
                $"api/proveedores/buscar?termino={termino}");

            // Si no se reciben resultados, devuelve una lista vacía.
            return proveedor ?? new List<Proveedor>();
        }

        // Registra un proveedor nuevo mediante la API.
        public async Task<Proveedor> CrearAsync(Proveedor proveedor)
        {
            // Elimina espacios al inicio y al final de los textos.
            proveedor.TipoIdentificacion = proveedor.TipoIdentificacion.Trim();
            proveedor.Identificacion = proveedor.Identificacion.Trim();
            proveedor.RazonSocial = proveedor.RazonSocial.Trim();
            proveedor.NombrePersonaContacto = proveedor.NombrePersonaContacto.Trim();
            proveedor.Telefono = proveedor.Telefono.Trim();
            proveedor.Email = proveedor.Email.Trim();

            // Envía los datos del proveedor mediante una solicitud POST.
            var resp = await _httpProveedor.PostAsJsonAsync(
                "api/proveedores", proveedor);

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Lee el proveedor que devuelve la API.
            var proveedorCreado = await resp.Content.ReadFromJsonAsync<Proveedor>();

            // Devuelve el proveedor creado o genera un error si no hay respuesta.
            return proveedorCreado ?? throw new InvalidOperationException(
                "La API no ha devuelto el proveedor creado");
        }

        // Actualiza los datos de un proveedor existente.
        public async Task<bool> ActualizarAsync(Proveedor proveedor)
        {
            // Elimina espacios al inicio y al final de los textos.
            proveedor.TipoIdentificacion = proveedor.TipoIdentificacion.Trim();
            proveedor.Identificacion = proveedor.Identificacion.Trim();
            proveedor.RazonSocial = proveedor.RazonSocial.Trim();
            proveedor.NombrePersonaContacto = proveedor.NombrePersonaContacto.Trim();
            proveedor.Telefono = proveedor.Telefono.Trim();
            proveedor.Email = proveedor.Email.Trim();

            // Envía los datos modificados a la API mediante PUT.
            var resp = await _httpProveedor.PutAsJsonAsync(
                $"api/proveedores/{proveedor.Id}", proveedor);

            // Si el proveedor no existe, devuelve false.
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Indica que la actualización se realizó correctamente.
            return true;
        }

        // Elimina un proveedor utilizando su identificador.
        public async Task<bool> EliminarAsync(Guid id)
        {
            // Envía una solicitud DELETE a la API con el Id del proveedor.
            var resp = await _httpProveedor.DeleteAsync(
                $"api/proveedores/{id}");

            // Si el proveedor no existe, devuelve false.
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Devuelve true si la solicitud de eliminación se completó correctamente.
            return true;
        }
    }
}
