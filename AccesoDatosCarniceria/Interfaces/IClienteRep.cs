
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Interfaces
{
    // Define las operaciones disponibles para gestionar los clientes.
    // Esta interfaz establece los métodos que debe implementar ClienteRep.
    public interface IClienteRep
    {
        // Obtiene la lista de todos los clientes registrados.
        Task<List<Cliente>> ObtenerTodosAsync();

        // Busca un cliente mediante su identificador único.
        // Retorna null cuando el cliente no existe.
        Task<Cliente?> ObtenerPorIdAsync(Guid id);

        // Busca un cliente mediante su número de identificación.
        // Retorna null cuando no encuentra coincidencias.
        Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion);

        // Registra un nuevo cliente en la base de datos.
        Task AgregarAsync(Cliente cliente);

        // Actualiza la información de un cliente existente.
        Task ActualizarAsync(Cliente cliente);

        // Elimina un cliente utilizando su identificador único.
        Task EliminarAsync(Guid id);

        // Comprueba si el cliente tiene facturas asociadas.
        Task<bool> TieneFacturasAsociadasAsync(Guid id);
    }
    
    }
