
using ModeloCarniceria;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Net;
using System;

namespace WebApplicationCarniceria.Services
{
    // Clase que se comunica con la API para gestionar los clientes.
    public class ServicioClientes : IServicioClientes
    {
        // Objeto que permite enviar solicitudes HTTP a la API.
        private readonly HttpClient _httpClient;

        // Constructor: recibe el HttpClient y lo guarda para utilizarlo.
        public ServicioClientes(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obtiene todos los clientes registrados en la API.
        public async Task<IReadOnlyCollection<Cliente>> ObtenerTodoAsync()
        {
            // Solicita la lista de clientes mediante GET.
            var clientes = await _httpClient.GetFromJsonAsync<List<Cliente>>(
                "api/clientes");

            // Si no se reciben clientes, devuelve una lista vacía.
            return clientes ?? new List<Cliente>();
        }

        // Busca un cliente por su identificador único.
        public async Task<Cliente?> ObtenerIdAsync(Guid id)
        {
            // Solicita a la API el cliente que tiene ese Id.
            var cliente = await _httpClient.GetFromJsonAsync<Cliente>(
                $"api/clientes/{id}");

            // Devuelve el cliente encontrado.
            return cliente;
        }

        // Busca clientes utilizando un texto como criterio.
        public async Task<IReadOnlyCollection<Cliente>> BuscarAsync(string? searchText)
        {
            // Convierte el texto para que pueda enviarse correctamente en la URL.
            var termino = Uri.EscapeDataString(searchText ?? string.Empty);

            // Solicita a la API los clientes que coinciden con la búsqueda.
            var clientes = await _httpClient.GetFromJsonAsync<List<Cliente>>(
                $"api/clientes/buscar?termino={termino}");

            // Si no se reciben resultados, devuelve una lista vacía.
            return clientes ?? new List<Cliente>();
        }

        // Registra un cliente nuevo mediante la API.
        public async Task<Cliente> CrearAsync(Cliente cliente)
        {
            // Elimina espacios al inicio y al final de los textos.
            cliente.Nombre = cliente.Nombre.Trim();
            cliente.PrimerApellido = cliente.PrimerApellido.Trim();
            cliente.SegundoApellido = cliente.SegundoApellido.Trim();
            cliente.Identificacion = cliente.Identificacion.Trim();

            // Envía los datos del cliente mediante una solicitud POST.
            var resp = await _httpClient.PostAsJsonAsync(
                "api/clientes", cliente);

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Lee el cliente que devuelve la API.
            var clienteCreado = await resp.Content.ReadFromJsonAsync<Cliente>();

            // Devuelve el cliente creado o genera un error si no hay respuesta.
            return clienteCreado ?? throw new InvalidOperationException(
                "La API no ha devuelto el cliente creado");
        }

        // Actualiza los datos de un cliente existente.

        public async Task<bool> ActualizarAsync(Cliente cliente)
        {
            // Elimina espacios al inicio y al final de los textos.
            cliente.Nombre = cliente.Nombre.Trim();
            cliente.PrimerApellido = cliente.PrimerApellido.Trim();
            cliente.SegundoApellido = cliente.SegundoApellido.Trim();
            cliente.Identificacion = cliente.Identificacion.Trim();

            // Envía los datos modificados a la API mediante PUT.
            var resp = await _httpClient.PutAsJsonAsync(
                $"api/clientes/{cliente.Id}", cliente);

            // Si el cliente no existe, devuelve false.
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Indica que la actualización se realizó correctamente.
            return true;
        }


        // Elimina un cliente utilizando su identificador.
        public async Task<bool> EliminarAsync(Guid Id)
        {
            // Envía una solicitud DELETE a la API con el Id del cliente.
            var resp = await _httpClient.DeleteAsync(
                $"api/clientes/{Id}");

            // Si el cliente no existe, devuelve false.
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
