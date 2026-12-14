
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ModeloCarniceria
{
    // Define las frecuencias de entrega disponibles para los proveedores.
    public enum FrecuenciaEntrega
    {
        // Entregas todos los días.
        Diaria,

        // Entregas dos veces por semana.
        [Display(Name = "Dos veces por semana")]
        DosVecesSemanal,

        // Entregas una vez por semana.
        Semanal,

        // Entregas cada quince días.
        Quincenal,

        // Entregas según las necesidades del proveedor.
        [Display(Name = "Contra pedido")]
        ContraPedido
    }
}