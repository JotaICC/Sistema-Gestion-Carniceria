
using AccesoDatosCarniceria.Contexto;
using AccesoDatosCarniceria.Interfaces;
using Microsoft.EntityFrameworkCore;
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Repositorios
{
    // Implementa las operaciones de acceso a datos para las facturas.
    public class FacturaRep : IFacturaRep
    {
        private readonly CarniceriaDbContext _contexto;

        public FacturaRep(CarniceriaDbContext contexto)
        {
            _contexto = contexto;
        }

        // Obtiene todas las facturas con sus detalles.
        public async Task<List<Factura>> ObtenerTodasAsync()
        {
            return await _contexto.Facturas
                .Include(f => f.Detalles)
                .AsNoTracking()
                .ToListAsync();
        }

        // Busca una factura por su identificador.
        public async Task<Factura?> ObtenerPorIdAsync(Guid id)
        {
            return await _contexto.Facturas
                .Include(f => f.Detalles)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // Busca una factura por su número.
        public async Task<Factura?> ObtenerPorNumeroAsync(string numeroFactura)
        {
            return await _contexto.Facturas
                .Include(f => f.Detalles)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.NumeroFactura == numeroFactura);
        }

        // Registra una factura pendiente sin modificar el inventario.
        public async Task AgregarAsync(Factura factura)
        {
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync();

            try
            {
                bool clienteExiste = await _contexto.Clientes
                    .AnyAsync(c => c.Id == factura.ClienteId);

                if (!clienteExiste)
                    throw new InvalidOperationException(
                        "El cliente seleccionado no existe.");

                bool empleadoExiste = await _contexto.Empleados
                    .AnyAsync(e => e.Id == factura.EmpleadoId);

                if (!empleadoExiste)
                    throw new InvalidOperationException(
                        "El empleado seleccionado no existe.");

                bool numeroExiste = await _contexto.Facturas
                    .AnyAsync(f => f.NumeroFactura == factura.NumeroFactura);

                if (numeroExiste)
                    throw new InvalidOperationException(
                        "El número de factura ya está registrado.");

                if (factura.Detalles == null || !factura.Detalles.Any())
                    throw new InvalidOperationException(
                        "La factura debe contener al menos un producto.");

                factura.Id = Guid.NewGuid();
                factura.FechaHora = DateTime.Now;
                factura.Estado = EstadoFactura.Pendiente;

                foreach (var detalle in factura.Detalles)
                {
                    if (detalle.Cantidad <= 0)
                        throw new InvalidOperationException(
                            "La cantidad de cada producto debe ser mayor que cero.");

                    var producto = await _contexto.Productos
                        .FirstOrDefaultAsync(p => p.Id == detalle.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException(
                            "Uno de los productos seleccionados no existe.");

                    if (producto.ExistenciaActual < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"Existencias insuficientes para {producto.NombreProducto}.");

                    detalle.Id = Guid.NewGuid();
                    detalle.FacturaId = factura.Id;
                    detalle.PrecioUnitario = producto.PrecioUnidad;
                    detalle.UnidadMedida = producto.UnidadMedida;
                }

                factura.CalcularTotales();

                await _contexto.Facturas.AddAsync(factura);
                await _contexto.SaveChangesAsync();

                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // Actualiza la factura y ajusta el inventario cuando está pagada.
        public async Task ActualizarAsync(Factura factura)
        {
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync();

            try
            {
                var existente = await _contexto.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefaultAsync(f => f.Id == factura.Id);

                if (existente == null)
                    throw new InvalidOperationException(
                        "No se encontró la factura.");

                if (existente.Estado == EstadoFactura.Anulada)
                    throw new InvalidOperationException(
                        "No se puede modificar una factura anulada.");

                if (factura.Detalles == null || !factura.Detalles.Any())
                    throw new InvalidOperationException(
                        "La factura debe contener al menos un producto.");

                if (factura.Detalles.Any(d => d.Cantidad <= 0))
                    throw new InvalidOperationException(
                        "Todas las cantidades deben ser mayores que cero.");

                if (factura.Detalles
                    .GroupBy(d => d.ProductoId).Any(g => g.Count() > 1))
                    throw new InvalidOperationException(
                        "No se permite repetir un producto en los detalles de la factura.");

                bool clienteExiste = await _contexto.Clientes
                    .AnyAsync(c => c.Id == factura.ClienteId);

                if (!clienteExiste)
                    throw new InvalidOperationException(
                        "El cliente seleccionado no existe.");

                bool empleadoExiste = await _contexto.Empleados
                    .AnyAsync(e => e.Id == factura.EmpleadoId);

                if (!empleadoExiste)
                    throw new InvalidOperationException(
                        "El empleado seleccionado no existe.");

                if (factura.PorcentajeDescuento < 0 ||
                    factura.PorcentajeDescuento > 25)
                    throw new InvalidOperationException(
                        "El descuento debe estar entre 0 % y 25 %.");

                var cantidadesAnteriores = existente.Detalles
                    .GroupBy(d => d.ProductoId)
                    .ToDictionary(g => g.Key, g => g.Sum(d => d.Cantidad));

                var cantidadesNuevas = factura.Detalles
                    .GroupBy(d => d.ProductoId)
                    .ToDictionary(g => g.Key, g => g.Sum(d => d.Cantidad));

                var productosAfectados = cantidadesAnteriores.Keys
                    .Union(cantidadesNuevas.Keys)
                    .ToList();

                var productos = await _contexto.Productos
                    .Where(p => productosAfectados.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                if (productos.Count != productosAfectados.Count)
                    throw new InvalidOperationException(
                        "Uno de los productos seleccionados no existe.");

                // Comprueba y ajusta las existencias según el estado.
                foreach (var productoId in productosAfectados)
                {
                    var producto = productos[productoId];

                    decimal cantidadAnterior =
                        cantidadesAnteriores.GetValueOrDefault(productoId, 0);

                    decimal cantidadNueva =
                        cantidadesNuevas.GetValueOrDefault(productoId, 0);

                    if (existente.Estado == EstadoFactura.Pagada)
                    {
                        decimal existenciaDisponible =
                            producto.ExistenciaActual + cantidadAnterior;

                        if (cantidadNueva > existenciaDisponible)
                            throw new InvalidOperationException(
                                $"Existencias insuficientes para {producto.NombreProducto}. " +
                                $"Disponibles: {existenciaDisponible}.");

                        producto.ExistenciaActual =
                            existenciaDisponible - cantidadNueva;
                    }
                    else
                    {
                        if (cantidadNueva > producto.ExistenciaActual)
                            throw new InvalidOperationException(
                                $"Existencias insuficientes para {producto.NombreProducto}.");
                    }
                }

                // Sustituye los detalles anteriores.
                _contexto.DetallesFactura.RemoveRange(existente.Detalles);

                existente.Detalles = new List<DetalleFactura>();

                foreach (var detalle in factura.Detalles)
                {
                    var producto = productos[detalle.ProductoId];

                    existente.Detalles.Add(new DetalleFactura
                    {
                        Id = Guid.NewGuid(),
                        FacturaId = existente.Id,
                        ProductoId = producto.Id,
                        UnidadMedida = producto.UnidadMedida,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = producto.PrecioUnidad
                    });
                }

                existente.ClienteId = factura.ClienteId;
                existente.EmpleadoId = factura.EmpleadoId;
                existente.MetodoPago = factura.MetodoPago;
                existente.PorcentajeDescuento = factura.PorcentajeDescuento;

                existente.CalcularTotales();

                await _contexto.SaveChangesAsync();
                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // Paga una factura y descuenta las existencias.
        public async Task PagarAsync(Guid id)
        {
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync();

            try
            {
                var factura = await _contexto.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (factura == null)
                    throw new InvalidOperationException(
                        "No se encontró la factura.");

                if (factura.Estado == EstadoFactura.Pagada)
                    throw new InvalidOperationException(
                        "La factura ya se encuentra pagada.");

                if (factura.Estado == EstadoFactura.Anulada)
                    throw new InvalidOperationException(
                        "No se puede pagar una factura anulada.");

                foreach (var detalle in factura.Detalles)
                {
                    var producto = await _contexto.Productos
                        .FirstOrDefaultAsync(p => p.Id == detalle.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException(
                            "No se encontró uno de los productos de la factura.");

                    if (detalle.Cantidad > producto.ExistenciaActual)
                        throw new InvalidOperationException(
                            $"Existencias insuficientes para {producto.NombreProducto}.");
                }

                foreach (var detalle in factura.Detalles)
                {
                    var producto = await _contexto.Productos
                        .FirstAsync(p => p.Id == detalle.ProductoId);

                    producto.ExistenciaActual -= detalle.Cantidad;
                }

                factura.Estado = EstadoFactura.Pagada;

                await _contexto.SaveChangesAsync();
                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // Anula una factura pagada y devuelve las existencias.
        public async Task AnularAsync(Guid id)
        {
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync();

            try
            {
                var factura = await _contexto.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (factura == null)
                    throw new InvalidOperationException(
                        "No se encontró la factura.");

                if (factura.Estado == EstadoFactura.Anulada)
                    throw new InvalidOperationException(
                        "La factura ya se encuentra anulada.");

                if (factura.Estado == EstadoFactura.Pendiente)
                    throw new InvalidOperationException(
                        "Solo se pueden anular facturas que hayan sido pagadas.");

                foreach (var detalle in factura.Detalles)
                {
                    var producto = await _contexto.Productos
                        .FirstOrDefaultAsync(p => p.Id == detalle.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException(
                            "No se encontró uno de los productos de la factura.");

                    producto.ExistenciaActual += detalle.Cantidad;
                }

                factura.Estado = EstadoFactura.Anulada;

                await _contexto.SaveChangesAsync();
                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // Obtiene las facturas pagadas de lunes a domingo.
        public async Task<List<Factura>> ObtenerReporteSemanalAsync(DateTime fecha)
        {
            int diferencia = ((int)fecha.DayOfWeek + 6) % 7;

            DateTime lunes = fecha.Date.AddDays(-diferencia);
            DateTime siguienteLunes = lunes.AddDays(7);

            return await _contexto.Facturas
                .Include(f => f.Detalles)
                .Where(f =>
                    f.Estado == EstadoFactura.Pagada &&
                    f.FechaHora >= lunes &&
                    f.FechaHora < siguienteLunes)
                .OrderByDescending(f => f.Total)
                .AsNoTracking()
                .ToListAsync();
        }


        // Elimina únicamente facturas pendientes.
        public async Task EliminarAsync(Guid id)
        {
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync();

            try
            {
                var factura = await _contexto.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (factura == null)
                    throw new InvalidOperationException(
                        "No se encontró la factura.");

                if (factura.Estado != EstadoFactura.Pendiente)
                    throw new InvalidOperationException(
                        "Solo se pueden eliminar facturas pendientes.");

                // Eliminar primero los detalles asociados.
                _contexto.DetallesFactura.RemoveRange(factura.Detalles);

                // Eliminar la factura principal.
                _contexto.Facturas.Remove(factura);

                await _contexto.SaveChangesAsync();
                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

    }
}
