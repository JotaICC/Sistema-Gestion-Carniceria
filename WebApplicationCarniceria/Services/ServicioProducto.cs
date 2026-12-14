
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    public class ServicioProductos : IServicioProductos
    {
        private readonly HttpClient _httpProducto;

        public ServicioProductos(HttpClient httpProducto)
        {
            _httpProducto = httpProducto;
        }

        // Consultar todos los productos.
        public async Task<IReadOnlyCollection<Producto>> ObtenerTodoAsync()
        {
            var productos = await _httpProducto
                .GetFromJsonAsync<List<Producto>>("api/productos");

            return productos ?? new List<Producto>();
        }

        // Consultar un producto por su identificador.
        public async Task<Producto?> ObtenerIdAsync(Guid id)
        {
            var producto = await _httpProducto
                .GetFromJsonAsync<Producto>($"api/productos/{id}");

            return producto;
        }

        // Buscar productos por código, nombre o categoría.
        public async Task<IReadOnlyCollection<Producto>> BuscarAsync(string? termino)
        {
            var texto = Uri.EscapeDataString(termino ?? string.Empty);

            var productos = await _httpProducto
                .GetFromJsonAsync<List<Producto>>(
                    $"api/productos/buscar?termino={texto}");

            return productos ?? new List<Producto>();
        }

        // Registrar un nuevo producto.
        public async Task<Producto> CrearAsync(Producto producto)
        {
            producto.CodigoProducto = producto.CodigoProducto.Trim();
            producto.NombreProducto = producto.NombreProducto.Trim();

            var respuesta = await _httpProducto
                .PostAsJsonAsync("api/productos", producto);

            respuesta.EnsureSuccessStatusCode();

            var productoCreado = await respuesta.Content
                .ReadFromJsonAsync<Producto>();

            return productoCreado ??
                throw new InvalidOperationException(
                    "La API no ha devuelto el producto creado.");
        }

        // Actualizar un producto existente.
        public async Task<bool> ActualizarAsync(Producto producto)
        {
            producto.CodigoProducto = producto.CodigoProducto.Trim();
            producto.NombreProducto = producto.NombreProducto.Trim();

            var respuesta = await _httpProducto
                .PutAsJsonAsync(
                    $"api/productos/{producto.Id}", producto);

            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                return false;

            respuesta.EnsureSuccessStatusCode();

            return true;
        }

        // Eliminar un producto.
        public async Task<bool> EliminarAsync(Guid id)
        {
            var respuesta = await _httpProducto
                .DeleteAsync($"api/productos/{id}");

            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                return false;

            respuesta.EnsureSuccessStatusCode();

            return true;
        }
    }
}
