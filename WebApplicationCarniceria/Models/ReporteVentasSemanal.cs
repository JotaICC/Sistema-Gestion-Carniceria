
namespace WebApplicationCarniceria.Models
{
    public class ReporteVentasSemanal
    {
        public DateTime FechaConsulta { get; set; }

        public int TotalFacturas { get; set; }

        public decimal TotalSemanal { get; set; }

        public List<FacturaReporteSemanal> Facturas { get; set; }
            = new List<FacturaReporteSemanal>();
    }

    public class FacturaReporteSemanal
    {
        public string NumeroFactura { get; set; } = string.Empty;

        public DateTime FechaHora { get; set; }

        public string Cliente { get; set; } = string.Empty;

        public string Empleado { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }

        public decimal PorcentajeDescuento { get; set; }

        public decimal MontoDescuento { get; set; }

        public decimal BaseGravable { get; set; }

        public decimal IVA { get; set; }

        public decimal Total { get; set; }
    }
}
