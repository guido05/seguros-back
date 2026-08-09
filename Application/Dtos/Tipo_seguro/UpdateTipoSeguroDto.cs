using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Tipo_seguro
{
    public class UpdateTipoSeguroDto
    {
        [Required]
        public int Id { get; set; }
        public int TipoVehiculoId { get; set; }
        public int TipoCoberturaId { get; set; }
    }
}
