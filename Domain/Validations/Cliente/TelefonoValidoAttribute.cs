using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.Validations.Cliente
{
    public class TelefonoValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is string telefono)
            {
                if (!Regex.IsMatch(telefono, @"^\d{10}$"))
                    return new ValidationResult(
                        "El número de teléfono debe tener 10 dígitos.");
            }

            return ValidationResult.Success;
        }
    }
}