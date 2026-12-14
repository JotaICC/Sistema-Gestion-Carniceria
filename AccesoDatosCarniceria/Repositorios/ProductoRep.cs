
using AccesoDatosCarniceria.Contexto;
using AccesoDatosCarniceria.Interfaces;
using Microsoft.EntityFrameworkCore;
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Repositorios
{
    // Implementa las operaciones de acceso a datos para los productos.
    public class ProductoRep : IProductoRep
    {
        // Almacena el contexto que permite comunicarse con SQL Server.
        private readonly CarniceriaDbContext _contexto;

        // Recibe el contexto mediante inyección de dependencias.
        public ProductoRep(CarniceriaDbContext contexto)
        {
            _contexto = contexto;
        }

        // Obtiene todos los productos registrados.
        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _contexto.Productos
                .AsNoTracking()
                .ToListAsync();
        }

        // Busca un producto mediante su identificador único.
        public async Task<Producto?> ObtenerPorIdAsync(Guid id)
        {
            return await _contexto.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Busca un producto mediante su código.
        public async Task<Producto?> ObtenerPorCodigoAsync(string codigo)
        {
            return await _contexto.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.CodigoProducto == codigo);
        }

        // Registra un nuevo producto en la base de datos.
        public async Task AgregarAsync(Producto producto)
        {
            await _contexto.Productos.AddAsync(producto);
            await _contexto.SaveChangesAsync();
        }

        // Actualiza la información de un producto existente.
        public async Task ActualizarAsync(Producto producto)
        {
            _contexto.Productos.Update(producto);
            await _contexto.SaveChangesAsync();
        }

        // Busca y elimina un producto mediante su identificador.
        public async Task EliminarAsync(Guid id)
        {
            var producto = await _contexto.Productos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto != null)
            {
                _contexto.Productos.Remove(producto);
                await _contexto.SaveChangesAsync();
            }
        }

        // Verifica si existen detalles de factura asociados al producto.
        public async Task<bool> TieneFacturasAsociadasAsync(Guid id)
        {
            return await _contexto.DetallesFactura
                .AnyAsync(d => d.ProductoId == id);
        }
    }
}
