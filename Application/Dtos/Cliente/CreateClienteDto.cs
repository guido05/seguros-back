using Domain.Validations.Cliente;
using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.Cliente
{
    public class CreateClienteDto
    {
        [EmpiezaConMayuscula]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        [EmpiezaConMayuscula]
        [Required(ErrorMessage = "El apellido es obligatorio.")]
        public string Apellido { get; set; } = string.Empty;

        [DocumentoValido]
        [Required(ErrorMessage = "El documento es obligatorio.")]
        public string Documento { get; set; } = string.Empty;

        [TelefonoValido]
        public string Telefono { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
        public string Email { get; set; } = string.Empty;

        public string Domicilio { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
    }
}
