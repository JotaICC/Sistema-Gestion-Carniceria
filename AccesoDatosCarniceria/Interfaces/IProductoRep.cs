
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Interfaces
{
    // Define las operaciones disponibles para gestionar los productos.
    
    public interface IProductoRep
    {
        // Obtiene la lista de todos los productos registrados.
        Task<List<Producto>> ObtenerTodosAsync();

        // Busca un producto mediante su identificador único.
        
        Task<Producto?> ObtenerPorIdAsync(Guid id);

        // Busca un producto mediante su código.
       
        Task<Producto?> ObtenerPorCodigoAsync(string codigo);

        // Registra un nuevo producto en la base de datos.
        Task AgregarAsync(Producto producto);

        // Actualiza la información de un producto existente.
        Task ActualizarAsync(Producto producto);

        // Elimina un producto utilizando su identificador único.
        Task EliminarAsync(Guid id);

        // Comprueba si el producto aparece en alguna factura.
        Task<bool> TieneFacturasAsociadasAsync(Guid id);
    }
    
    }
