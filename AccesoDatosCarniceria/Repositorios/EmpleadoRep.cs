
using AccesoDatosCarniceria.Contexto;
using AccesoDatosCarniceria.Interfaces;
using Microsoft.EntityFrameworkCore;
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Repositorios
{
    // Implementa las operaciones de acceso a datos para los empleados.
    public class EmpleadoRep : IEmpleadoRep
    {
        // Almacena el contexto que permite comunicarse con SQL Server.
        private readonly CarniceriaDbContext _contexto;

        // Recibe el contexto mediante inyección de dependencias.
        public EmpleadoRep(CarniceriaDbContext contexto)
        {
            _contexto = contexto;
        }

        // Obtiene todos los empleados registrados.
        public async Task<List<Empleado>> ObtenerTodosAsync()
        {
            return await _contexto.Empleados
                .AsNoTracking()
                .ToListAsync();
        }

        // Busca un empleado mediante su identificador único.
        public async Task<Empleado?> ObtenerPorIdAsync(Guid id)
        {
            return await _contexto.Empleados
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // Busca un empleado mediante su número de identificación.
        public async Task<Empleado?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _contexto.Empleados
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Identificacion == identificacion);
        }

        // Registra un nuevo empleado en la base de datos.
        public async Task AgregarAsync(Empleado empleado)
        {
            await _contexto.Empleados.AddAsync(empleado);
            await _contexto.SaveChangesAsync();
        }

        // Actualiza la información de un empleado existente.
        public async Task ActualizarAsync(Empleado empleado)
        {
            _contexto.Empleados.Update(empleado);
            await _contexto.SaveChangesAsync();
        }

        // Busca y elimina un empleado mediante su identificador.
        public async Task EliminarAsync(Guid id)
        {
            var empleado = await _contexto.Empleados
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empleado != null)
            {
                _contexto.Empleados.Remove(empleado);
                await _contexto.SaveChangesAsync();
            }
        }

        // Verifica si existen facturas registradas para el empleado.
        public async Task<bool> TieneFacturasAsociadasAsync(Guid id)
        {
            return await _contexto.Facturas
                .AnyAsync(f => f.EmpleadoId == id);
        }
    }
}
