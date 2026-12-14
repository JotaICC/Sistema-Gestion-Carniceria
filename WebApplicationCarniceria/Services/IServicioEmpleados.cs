using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    // Define las operaciones disponibles para administrar empleados.
    public interface IServicioEmpleados
    {
        // Obtiene todos los empleados.
        Task<IReadOnlyCollection<Empleado>> ObtenerTodoAsync();

        // Busca un empleado por su identificador.
        Task<Empleado?> ObtenerIdAsync(Guid id);

        // Busca empleados utilizando un término de búsqueda.
        Task<IReadOnlyCollection<Empleado>> BuscarAsync(string? termino);

        // Registra un nuevo empleado.
        Task<Empleado> CrearAsync(Empleado empleado);

        // Actualiza los datos de un empleado.
        Task<bool> ActualizarAsync(Empleado empleado);

        // Elimina un empleado mediante su identificador.
        Task<bool> EliminarAsync(Guid id);
    }
}