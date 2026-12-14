
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    public interface IServicioProductos
    {
        // Consultar todos los productos.
        Task<IReadOnlyCollection<Producto>> ObtenerTodoAsync();

        // Consultar un producto por su identificador.
        Task<Producto?> ObtenerIdAsync(Guid id);

        // Buscar productos por código, nombre o categoría.
        Task<IReadOnlyCollection<Producto>> BuscarAsync(string? termino);

        // Registrar un nuevo producto.
        Task<Producto> CrearAsync(Producto producto);

        // Actualizar un producto existente.
        Task<bool> ActualizarAsync(Producto producto);

        // Eliminar un producto.
        Task<bool> EliminarAsync(Guid id);
    }
}
