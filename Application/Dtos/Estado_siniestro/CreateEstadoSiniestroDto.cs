using Domain.Validations.Generic;

namespace Application.Dtos.Estado_siniestro
{
    public class CreateEstadoSiniestroDto
    {
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}