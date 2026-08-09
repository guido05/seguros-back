using Domain.Validations.Generic;

namespace Application.Dtos.Estado_cuota
{
    public class CreateEstadoCuotaDto
    {
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}