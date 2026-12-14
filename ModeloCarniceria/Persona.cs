
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModeloCarniceria
{
    
    // Clase base que comparte propiedades y validaciones.
    // No se crean objetos directamente de esta clase.
    public abstract class Persona : IValidatableObject
    {
        // Se declara el ID de la persona.
        public Guid Id { get; set; }

        // Se declara el tipo de identificación y se establece como obligatorio.
        [Required(ErrorMessage = "El tipo de identificación es obligatorio.")]
        [RegularExpression(
            "^(Cédula|DIMEX|Pasaporte)$",
            ErrorMessage = "Seleccione un tipo de identificación válido.")]
        public string TipoIdentificacion { get; set; } = string.Empty;

        // Se declara la identificación y se establece como obligatoria.
        [Required(ErrorMessage = "La identificación es obligatoria.")]
        public string Identificacion { get; set; } = string.Empty;

        // Se declara el nombre y se establece como obligatorio.
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        // Se declara el primer apellido y se establece como obligatorio.
        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        public string PrimerApellido { get; set; } = string.Empty;

        // Se declara el segundo apellido como obligatorio.
        [Required(ErrorMessage = "El segundo apellido es obligatorio.")]
        public string SegundoApellido { get; set; } = string.Empty;

        // Se declara la fecha de nacimiento y se indica que es un campo de fecha.
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        // Se valida el formato según el tipo de identificación seleccionado.
        public virtual IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(TipoIdentificacion) ||
                string.IsNullOrWhiteSpace(Identificacion))
            {
                yield break;
            }

            bool formatoValido = TipoIdentificacion switch
            {
                "Cédula" => Regex.IsMatch(
                    Identificacion, @"^\d-\d{4}-\d{4}$"),

                "DIMEX" => Regex.IsMatch(
                    Identificacion, @"^\d{12}$"),

                "Pasaporte" => Regex.IsMatch(
                    Identificacion, @"^[a-zA-Z0-9]{1,50}$"),

                _ => false
            };

            if (!formatoValido)
            {
                yield return new ValidationResult(
                    "El formato no corresponde al tipo de identificación seleccionado.",
                    new[] { nameof(Identificacion) });
            }
        }
    }
}
