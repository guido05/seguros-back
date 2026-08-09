using Domain.Validations.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Tipo_cobertura
{
    public class CreateTipoCoberturaDto
    {
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
        [EmpiezaConMayusculaAttribute]
        public string Descripcion { get; set; } = string.Empty;
    }
}
