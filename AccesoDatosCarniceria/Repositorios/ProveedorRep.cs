
using AccesoDatosCarniceria.Contexto;
using AccesoDatosCarniceria.Interfaces;
using Microsoft.EntityFrameworkCore;
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Repositorios
{
    // Implementa las operaciones de acceso a datos para los proveedores.
    public class ProveedorRep : IProveedorRep
    {
        // Almacena el contexto que permite comunicarse con SQL Server.
        private readonly CarniceriaDbContext _contexto;

        // Recibe el contexto mediante inyección de dependencias.
        public ProveedorRep(CarniceriaDbContext contexto)
        {
            _contexto = contexto;
        }

        // Obtiene todos los proveedores registrados.
        public async Task<List<Proveedor>> ObtenerTodosAsync()
        {
            return await _contexto.Proveedores
                .AsNoTracking()
                .ToListAsync();
        }

        // Busca un proveedor mediante su identificador único.
        public async Task<Proveedor?> ObtenerPorIdAsync(Guid id)
        {
            return await _contexto.Proveedores
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Busca un proveedor mediante su número de identificación.
        public async Task<Proveedor?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _contexto.Proveedores
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Identificacion == identificacion);
        }

        // Registra un nuevo proveedor en la base de datos.
        public async Task AgregarAsync(Proveedor proveedor)
        {
            await _contexto.Proveedores.AddAsync(proveedor);
            await _contexto.SaveChangesAsync();
        }

        // Actualiza la información de un proveedor existente.
        public async Task ActualizarAsync(Proveedor proveedor)
        {
            _contexto.Proveedores.Update(proveedor);
            await _contexto.SaveChangesAsync();
        }

        // Busca y elimina un proveedor mediante su identificador.
        public async Task EliminarAsync(Guid id)
        {
            var proveedor = await _contexto.Proveedores
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor != null)
            {
                _contexto.Proveedores.Remove(proveedor);
                await _contexto.SaveChangesAsync();
            }
        }

        // Verifica si existen productos asociados al proveedor.
        public async Task<bool> TieneProductosAsociadosAsync(Guid id)
        {
            return await _contexto.Productos
                .AnyAsync(p => p.ProveedorId == id);
        }
    }
}
