using Domain.Validations.Generic;

namespace Application.Dtos.Tipo_siniestro
{
    public class CreateTipoSiniestroDto
    {
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}