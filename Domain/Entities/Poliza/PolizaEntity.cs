using Domain.Entities.Aseguradora;
using Domain.Entities.Cliente;
using Domain.Entities.Estado_poliza;
using Domain.Entities.Tipo_cobertura;
using Domain.Entities.Tipo_poliza;

namespace Domain.Entities.Poliza
{
    public class PolizaEntity
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int VehiculoId { get; set; }
        public int AseguradoraId { get; set; }
        public int TipoPolizaId { get; set; }
        public int TipoCoberturaId { get; set; }
        public int EstadoPolizaId { get; set; }

        public string NroPoliza { get; set; } = string.Empty;
        public decimal Prima { get; set; }
        public decimal SumaAsegurada { get; set; }
        public decimal? Franquicia { get; set; }
        public decimal? ComisionAgente { get; set; }
        public DateTime VigenciaDesde { get; set; }
        public DateTime VigenciaHasta { get; set; }

        // Navegaciones
        public ClienteEntity Cliente { get; set; } = null!;
        public VehiculoEntity Vehiculo { get; set; } = null!;
        public AseguradoraEntity Aseguradora { get; set; } = null!;
        public TipoPoliza TipoPoliza { get; set; } = null!;
        public TipoCobertura TipoCobertura { get; set; } = null!;
        public EstadoPoliza EstadoPoliza { get; set; } = null!;
    }
}