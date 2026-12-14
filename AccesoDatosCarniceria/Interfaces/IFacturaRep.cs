
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Interfaces
{
    // Define las operaciones disponibles para gestionar las facturas.
    public interface IFacturaRep
    {
        Task<List<Factura>> ObtenerTodasAsync();

        Task<Factura?> ObtenerPorIdAsync(Guid id);

        Task<Factura?> ObtenerPorNumeroAsync(string numeroFactura);

        // Registra una factura pendiente con sus detalles.
        Task AgregarAsync(Factura factura);

        // Actualiza la factura y ajusta el inventario si ya está pagada.
        Task ActualizarAsync(Factura factura);

        // Marca una factura como pagada y descuenta las existencias.
        Task PagarAsync(Guid id);

        // Anula una factura pagada y devuelve las existencias.
        Task AnularAsync(Guid id);

        // Obtiene las facturas pagadas correspondientes a una semana.
        Task<List<Factura>> ObtenerReporteSemanalAsync(DateTime fecha);

        // Elimina una factura pendiente.
        Task EliminarAsync(Guid id);
    }
}
