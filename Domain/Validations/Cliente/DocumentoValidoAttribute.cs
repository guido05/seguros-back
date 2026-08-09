using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Domain.Validations.Cliente
{
    public class DocumentoValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is string documento)
            {
                if (!Regex.IsMatch(documento, @"^\d+$"))
                    return new ValidationResult("El documento debe contener solo números.");

                if (documento.Length < 8 || documento.Length > 10)
                    return new ValidationResult("El documento debe tener entre 8 y 10 dígitos.");
            }

            return ValidationResult.Success;
        }
    }
}
