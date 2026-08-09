using Domain.Entities.Tipo_cobertura;
using Domain.Entities.Tipo_vehiculo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Tipo_seguro
{
    public class TipoSeguro
    {
        [Key]
        public int Id { get; set; }
        public TipoVehiculoEntity TipoVehiculo { get; set; } = null!;
        public TipoCobertura TipoCobertura { get; set; } = null!;
        public int TipoVehiculoId { get; set; }
        public int TipoCoberturaId { get; set; }
    }
}
