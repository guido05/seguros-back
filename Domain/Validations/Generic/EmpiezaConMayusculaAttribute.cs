using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Validations.Generic
{
    public class EmpiezaConMayusculaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is string texto)
            {
                if (string.IsNullOrWhiteSpace(texto))
                    return new ValidationResult(
                        $"El campo {context.DisplayName} no puede estar vacío.");

                if (!char.IsUpper(texto[0]))
                    return new ValidationResult(
                        $"El campo {context.DisplayName} debe comenzar con mayúscula.");
            }

            return ValidationResult.Success;
        }
    }
}
