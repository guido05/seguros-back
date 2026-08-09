using Domain.Validations.Cliente;
using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.Aseguradora
{
    public class UpdateAseguradoraDto
    {
        [Required]
        public int Id { get; set; }

        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;

        public string? ContactoComercial { get; set; }

        [TelefonoValidoAttribute]
        public string? Telefono { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }
}