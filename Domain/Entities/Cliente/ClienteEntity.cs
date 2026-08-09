using Domain.Validations.Cliente;
using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Cliente
{
    public class ClienteEntity
    {
        [Key]
        public int Id { get; set; }
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Apellido { get; set; } = string.Empty;
       [DocumentoValidoAttribute]
        public string Documento { get; set; } = string.Empty;
        [TelefonoValidoAttribute]
        public string Telefono { get; set; } = string.Empty;
        [EmailAddressAttribute]
        public string Email { get; set; } = string.Empty;
        public string Domicilio { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaAlta { get; set; } = DateTime.Now;
    }
}