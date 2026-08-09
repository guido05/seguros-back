using Domain.Validations.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Marca
{
    public class UpdateMarcaDto
    {
        public int Id { get; set; }
        [EmpiezaConMayusculaAttribute]
        public string Nombre { get; set; } = string.Empty;
    }
}
