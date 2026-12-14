
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Interfaces
{
    // Define las operaciones disponibles para gestionar los proveedores.

    public interface IProveedorRep
    {
        // Obtiene la lista de todos los proveedores registrados.
        Task<List<Proveedor>> ObtenerTodosAsync();

        // Busca un proveedor mediante su identificador único.

        Task<Proveedor?> ObtenerPorIdAsync(Guid id);

        // Busca un proveedor mediante su número de identificación.

        Task<Proveedor?> ObtenerPorIdentificacionAsync(string identificacion);

        // Registra un nuevo proveedor en la base de datos.
        Task AgregarAsync(Proveedor proveedor);

        // Actualiza la información de un proveedor existente.
        Task ActualizarAsync(Proveedor proveedor);

        // Elimina un proveedor utilizando su identificador único.
        Task EliminarAsync(Guid id);

        // Comprueba si el proveedor tiene productos asociados.
        Task<bool> TieneProductosAsociadosAsync(Guid id);

    }
}
