using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.Estado_cuota
{
    public class UpdateEstadoCuotaDto
    {
        [Required]
        public int Id { get; set; }
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}