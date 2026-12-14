
using System;
using System.ComponentModel.DataAnnotations;

namespace ModeloCarniceria
{
    // Representa un producto que se administra en el inventario
    // de la carnicería.
    public class Producto
    {
        // Identificador único del producto.
        public Guid Id { get; set; }

        // Identificador del proveedor principal asociado al producto.
        [Required(ErrorMessage = "Debe seleccionar un proveedor.")]
        public Guid ProveedorId { get; set; }

        // Código obligatorio que identifica al producto.
        [Required(ErrorMessage = "El código del producto es obligatorio.")]
        [StringLength(30, ErrorMessage = "El código no puede superar los 20 caracteres.")]
        public string CodigoProducto { get; set; } = string.Empty;

        // Nombre obligatorio del producto.
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string NombreProducto { get; set; } = string.Empty;

        // Categoría a la que pertenece el producto.
        [EnumDataType(typeof(CategoriaProducto),
            ErrorMessage = "Seleccione una categoría válida.")]
        public CategoriaProducto CategoriaProducto { get; set; }

        // Unidad de medida utilizada para controlar o vender el producto.
        [EnumDataType(typeof(UnidadMedida),
            ErrorMessage = "Seleccione una unidad de medida válida.")]
        public UnidadMedida UnidadMedida { get; set; }

        // Precio de venta por unidad de medida.
        [Range(0.01, 100000000,
            ErrorMessage = "El precio debe ser mayor que cero y no superar ₡100 000 000.")]
        public decimal PrecioUnidad { get; set; }

        // Cantidad disponible actualmente en el inventario.
        [Range(typeof(decimal), "0", "1000000",
            ErrorMessage = "La existencia actual debe estar entre 0 y 1 000 000.")]
        public decimal ExistenciaActual { get; set; }

        // Cantidad mínima que se desea mantener en el inventario.
        [Range(typeof(decimal), "0", "1000000",
            ErrorMessage = "La existencia mínima debe estar entre 0 y 1 000 000.")]
        public decimal ExistenciaMinima { get; set; }
    }


}
