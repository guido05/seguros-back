using Domain.Validations.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Modelo
{
    public class UpdateModeloDto
    {
        public int Id { get; set; }
        public int MarcaId { get; set; }

        [EmpiezaConMayuscula]
        public string Nombre { get; set; } = string.Empty;
    }
}
