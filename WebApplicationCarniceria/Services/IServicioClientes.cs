
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    // Define las operaciones disponibles para administrar clientes.
    public interface IServicioClientes
    {
        // Obtiene todos los clientes.
        Task<IReadOnlyCollection<Cliente>> ObtenerTodoAsync();

        // Busca un cliente por su identificador.
        Task<Cliente?> ObtenerIdAsync(Guid id);

        // Busca clientes utilizando un término de búsqueda.
        Task<IReadOnlyCollection<Cliente>> BuscarAsync(string? termino);

        // Registra un nuevo cliente.
        Task<Cliente> CrearAsync(Cliente cliente);

        // Actualiza los datos de un cliente.
        Task<bool> ActualizarAsync(Cliente cliente);

        // Elimina un cliente mediante su identificador.
        Task<bool> EliminarAsync(Guid id);
    }
}
