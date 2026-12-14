
using ModeloCarniceria;
using WebApplicationCarniceria.Models;

namespace WebApplicationCarniceria.Services
{
    // Define las operaciones disponibles para administrar las facturas.
    public interface IServicioFacturas
    {
        // Consultar todas las facturas.
        Task<List<Factura>> ObtenerTodasAsync();

        // Consultar una factura por su identificador.
        Task<Factura?> ObtenerPorIdAsync(Guid id);

        // Buscar una factura por su número.
        Task<Factura?> BuscarPorNumeroAsync(string numeroFactura);

        // Consultar las facturas asociadas a un cliente.
        Task<List<Factura>> ObtenerPorClienteAsync(Guid clienteId);

        // Registrar una factura.
        Task<Factura?> CrearAsync(Factura factura);

        // Actualizar una factura.
        Task<Factura?> ActualizarAsync(Guid id, Factura factura);

        // Pagar una factura.
        Task<Factura?> PagarAsync(Guid id);

        // Anular una factura.
        Task<Factura?> AnularAsync(Guid id);

        // Eliminar una factura pendiente.
        Task<bool> EliminarAsync(Guid id);

        // Consultar el reporte de ventas de una semana.
        Task<ReporteVentasSemanal?> ObtenerReporteSemanalAsync(DateTime? fecha);
    }

}
