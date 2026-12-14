
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModeloCarniceria
{
    // Representa cada producto incluido en una factura.
    public class DetalleFactura
    {
        public Guid Id { get; set; }

        public Guid FacturaId { get; set; }

        public Guid ProductoId { get; set; }

        [EnumDataType(typeof(UnidadMedida),
            ErrorMessage = "Seleccione una unidad de medida válida.")]
        public UnidadMedida UnidadMedida { get; set; }

        [Range(typeof(decimal), "0.01", "1000000",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "La cantidad debe ser mayor que cero y no superar 1 000 000.")]
        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        // Se calcula en C# y no se almacena como columna en SQL Server.
        [NotMapped]
        public decimal Subtotal =>
            Math.Round(Cantidad * PrecioUnitario, 2);
    }
}
