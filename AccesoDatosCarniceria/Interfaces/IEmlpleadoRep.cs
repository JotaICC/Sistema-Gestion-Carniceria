
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Interfaces
{
    // Define las operaciones disponibles para gestionar los empleados.
    // Esta interfaz establece los métodos que debe implementar EmpleadoRep.
    public interface IEmpleadoRep
    {
        // Obtiene la lista de todos los empleados registrados.
        Task<List<Empleado>> ObtenerTodosAsync();

        // Busca un empleado mediante su identificador único.
        // Retorna null cuando el empleado no existe.
        Task<Empleado?> ObtenerPorIdAsync(Guid id);

        // Busca un empleado mediante su número de identificación.
        // Retorna null cuando no encuentra coincidencias.
        Task<Empleado?> ObtenerPorIdentificacionAsync(string identificacion);

        // Registra un nuevo empleado en la base de datos.
        Task AgregarAsync(Empleado empleado);

        // Actualiza la información de un empleado existente.
        Task ActualizarAsync(Empleado empleado);

        // Elimina un empleado utilizando su identificador único.
        Task EliminarAsync(Guid id);

        // Comprueba si el empleado tiene facturas asociadas.
        Task<bool> TieneFacturasAsociadasAsync(Guid id);
    }
   
    }
