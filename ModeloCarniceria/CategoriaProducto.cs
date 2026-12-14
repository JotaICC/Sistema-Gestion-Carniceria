
using System.ComponentModel.DataAnnotations;

namespace ModeloCarniceria
{
    // Define las categorías disponibles para clasificar los productos.
    public enum CategoriaProducto
    {
        // Categoría para carnes de res.
        [Display(Name = "Carne de Res")]
        CarneRes,

        // Categoría para carnes de cerdo.
        [Display(Name = "Carne de Cerdo")]
        CarneCerdo,

        // Categoría para productos de pollo.
        Pollo,

        // Categoría para embutidos.
        Embutidos,

        // Categoría para productos procesados.
        [Display(Name = "Productos Procesados")]
        ProductosProcesados,

        // Categoría para productos congelados.
        Congelados,

        // Categoría para otros productos.
        Otros
    }
}
