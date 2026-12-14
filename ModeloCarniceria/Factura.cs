
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ModeloCarniceria
{
    // Representa la factura principal de una venta.
    public class Factura
    {
        public Guid Id { get; set; }

      
        public string NumeroFactura { get; set; } = string.Empty;

        public DateTime FechaHora { get; set; }

        public Guid ClienteId { get; set; }

        public Guid EmpleadoId { get; set; }

        [EnumDataType(typeof(MetodoPago),
            ErrorMessage = "Seleccione un método de pago válido.")]
        public MetodoPago MetodoPago { get; set; }

        [Range(0, 25,
            ErrorMessage = "El descuento debe estar entre 0 % y 25 %.")]
        public decimal PorcentajeDescuento { get; set; }

        [EnumDataType(typeof(EstadoFactura),
            ErrorMessage = "Seleccione un estado de factura válido.")]
        public EstadoFactura Estado { get; set; } = EstadoFactura.Pendiente;

        [MinLength(1,
            ErrorMessage = "La factura debe contener al menos un producto.")]
        public List<DetalleFactura> Detalles { get; set; } = new();

        // Estos valores se calculan antes de guardar la factura.
        public decimal Subtotal { get; set; }
        public decimal MontoDescuento { get; set; }
        public decimal BaseGravable { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }

        // Calcula los importes de la factura.
        public void CalcularTotales()
        {
            Subtotal = Math.Round(Detalles.Sum(d => d.Subtotal), 2);
            MontoDescuento = Math.Round(
                Subtotal * PorcentajeDescuento / 100, 2);
            BaseGravable = Math.Round(Subtotal - MontoDescuento, 2);
            IVA = Math.Round(BaseGravable * 0.13m, 2);
            Total = Math.Round(BaseGravable + IVA, 2);
        }
    }
}
