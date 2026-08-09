// Domain/Entities/Aseguradora/AseguradoraEntity.cs
using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Aseguradora
{
    public class AseguradoraEntity
    {
        [Key]
        public int Id { get; set; }
        [EmpiezaConMayuscula(ErrorMessage = "El nombre de la aseguradora debe empezar con mayúscula.")]
        public string Nombre { get; set; } = string.Empty;
        public string? ContactoComercial { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
    }
}