
using System.ComponentModel.DataAnnotations;

namespace ModeloCarniceria
{
    // Define los tipos de suministro que puede ofrecer un proveedor.
    public enum TipoSuministro
    {
        // Suministro de carne de res.
        [Display(Name = "Carne de Res")]
        CarneRes,

        // Suministro de carne de cerdo.
        [Display(Name = "Carne de Cerdo")]
        CarneCerdo,

        // Suministro de pollo.
        Pollo,

        // Suministro de embutidos.
        Embutidos,

        // Suministro de productos procesados.
        [Display(Name = "Productos Procesados")]
        ProductosProcesados,

        // Suministro de materiales de empaque.
        Empaques,

        // Suministro de condimentos.
        Condimentos,

        // Otros tipos de suministro.
        Otros
    }
}
