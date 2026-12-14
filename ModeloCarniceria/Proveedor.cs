
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ModeloCarniceria
{
    // Representa un proveedor de la carnicería y valida sus datos.
    public class Proveedor : IValidatableObject
    {
        // Identificador único generado automáticamente por el sistema.
        public Guid Id { get; set; }

        // Tipo de identificación seleccionado por la persona usuaria.
        [Required(ErrorMessage = "Debe seleccionar el tipo de identificación.")]
        [RegularExpression(
            "^(Cédula nacional|Cédula jurídica|DIMEX)$",
            ErrorMessage = "Seleccione un tipo de identificación válido.")]
        public string TipoIdentificacion { get; set; } = string.Empty;

        // Identificación obligatoria y única del proveedor.
        [Required(ErrorMessage = "La identificación es obligatoria.")]
        public string Identificacion { get; set; } = string.Empty;

        // Razón social o nombre comercial del proveedor.
        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "La razón social debe tener entre 3 y 100 caracteres.")]
        [RegularExpression(
            "^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ0-9 ]+$",
            ErrorMessage = "La razón social solo puede contener letras, números y espacios.")]
        public string RazonSocial { get; set; } = string.Empty;

        // Nombre de la persona de contacto del proveedor.
        [Required(ErrorMessage = "El nombre de la persona de contacto es obligatorio.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "El nombre de contacto debe tener entre 3 y 100 caracteres.")]
        public string NombrePersonaContacto { get; set; } = string.Empty;

        // Teléfono de contacto compuesto por exactamente ocho dígitos.
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(
            @"^\d{8}$",
            ErrorMessage = "El teléfono debe contener exactamente ocho dígitos numéricos.")]
        public string Telefono { get; set; } = string.Empty;

        // Correo electrónico válido del proveedor.
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        public string Email { get; set; } = string.Empty;

        // Tipo de suministro seleccionado de las opciones del proyecto.
        [EnumDataType(typeof(TipoSuministro),
            ErrorMessage = "Seleccione un tipo de suministro válido.")]
        public TipoSuministro TipoSuministro { get; set; }

        // Frecuencia de entrega seleccionada de las opciones del proyecto.
        [EnumDataType(typeof(FrecuenciaEntrega),
            ErrorMessage = "Seleccione una frecuencia de entrega válida.")]
        public FrecuenciaEntrega FrecuenciaEntrega { get; set; }

        // Comprueba que la identificación corresponda al tipo seleccionado.
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            // Evita validar si faltan datos obligatorios.
            if (string.IsNullOrWhiteSpace(TipoIdentificacion) ||
                string.IsNullOrWhiteSpace(Identificacion))
            {
                yield break;
            }

            // Verifica el formato específico de cada identificación.
            bool formatoValido = TipoIdentificacion switch
            {
                "Cédula nacional" =>
                    Regex.IsMatch(Identificacion, @"^\d-\d{4}-\d{4}$"),

                "Cédula jurídica" =>
                    Regex.IsMatch(Identificacion, @"^3-\d{3}-\d{6}$"),

                "DIMEX" =>
                    Regex.IsMatch(Identificacion, @"^\d{12}$"),

                _ => false
            };

            // Informa si la identificación no cumple el formato requerido.
            if (!formatoValido)
            {
                yield return new ValidationResult(
                    "El formato de identificación no corresponde al tipo seleccionado.",
                    new[] { nameof(Identificacion) });
            }
        }
    }
}
