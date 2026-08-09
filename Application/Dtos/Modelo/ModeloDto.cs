using Application.Dtos.Marca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Modelo
{
    public class ModeloDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public MarcaDto? Marca { get; set; }
    }
}
