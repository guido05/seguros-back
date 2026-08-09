using Domain.Validations.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.Tipo_siniestro
{
    public class UpdateTipoSiniestroDto
    {
        [Required]
        public int Id { get; set; }
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}