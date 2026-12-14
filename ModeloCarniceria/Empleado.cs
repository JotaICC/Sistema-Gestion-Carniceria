
using System;
using System.ComponentModel.DataAnnotations;

namespace ModeloCarniceria
{
    public class Empleado : Persona
    {
        // Se establece el salario mensual entre cero y cinco millones.
        [Required(ErrorMessage = "El salario mensual es obligatorio.")]
        [Range(typeof(decimal), "0", "5000000",
            ErrorMessage = "El salario debe estar entre ₡0 y ₡5 000 000.")]
        public decimal SalarioMensual { get; set; }

        // Se establece la fecha de ingreso como obligatoria.
        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; }

        // Se establece el área de trabajo como obligatoria.
        [Required(ErrorMessage = "Debe seleccionar un área de trabajo.")]
        [RegularExpression(
            "^(Administración|Ventas y Caja|Corte y Preparación|Bodega e Inventario|Distribución|Limpieza)$",
            ErrorMessage = "Seleccione un área de trabajo válida.")]
        public string AreaTrabajo { get; set; } = string.Empty;

        // Se establece el puesto como obligatorio.
        [Required(ErrorMessage = "Debe seleccionar un puesto.")]
        public string Puesto { get; set; } = string.Empty;

        // Se establece el turno como obligatorio.
        [Required(ErrorMessage = "Debe seleccionar un turno.")]
        [RegularExpression(
            "^(Mañana|Tarde|Mixto)$",
            ErrorMessage = "Seleccione Mañana, Tarde o Mixto.")]
        public string TipoJornada { get; set; } = string.Empty;


        public override IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            foreach (var resultado in base.Validate(validationContext))
            {
                yield return resultado;
            }

            if (!string.IsNullOrWhiteSpace(TipoIdentificacion) &&
                TipoIdentificacion != "Cédula" &&
                TipoIdentificacion != "DIMEX")
            {
                yield return new ValidationResult(
                    "seleccione un tipo de identificación.",
                    new[] { nameof(TipoIdentificacion) });
            }
        }

    }

}
