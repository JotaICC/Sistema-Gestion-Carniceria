
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    // Define las operaciones disponibles para gestionar proveedores.
    public interface IServicioProveedores
    {
        // Obtiene todos los proveedores.
        Task<IReadOnlyCollection<Proveedor>> ObtenerTodoAsync();

        // Busca un proveedor por su identificador.
        Task<Proveedor?> ObtenerIdAsync(Guid id);

        // Busca proveedores utilizando un término de búsqueda.
        Task<IReadOnlyCollection<Proveedor>> BuscarAsync(string? termino);

        // Registra un nuevo proveedor.
        Task<Proveedor> CrearAsync(Proveedor proveedor);

        // Actualiza los datos de un proveedor.
        Task<bool> ActualizarAsync(Proveedor proveedor);

        // Elimina un proveedor mediante su identificador.
        Task<bool> EliminarAsync(Guid id);
    }
}
