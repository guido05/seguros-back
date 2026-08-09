using Application.Dtos.Tipo_cobertura;
using Application.Dtos.Tipo_vehiculo;


namespace Application.Dtos.Tipo_seguro
{
    public class ListTipoSeguroDto
    {
        public int Id { get; set; }
        public ListTipoVehiculoDto? TipoVehiculo { get; set; }
        public ListTipoCoberturaDto? TipoCobertura { get; set; }
    }
}
