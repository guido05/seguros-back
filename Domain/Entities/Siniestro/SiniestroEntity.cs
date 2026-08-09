using Domain.Entities.Estado_siniestro;
using Domain.Entities.Poliza;
using Domain.Entities.Tipo_siniestro;

namespace Domain.Entities.Siniestro
{
    public class SiniestroEntity
    {
        public int Id { get; set; }
        public int PolizaId { get; set; }
        public int TipoSiniestroId { get; set; }
        public int EstadoSiniestroId { get; set; }

        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaDenuncia { get; set; }
        public string? NroExpediente { get; set; }
        public decimal? MontoLiquidado { get; set; }

        // Navegaciones
        public PolizaEntity Poliza { get; set; } = null!;
        public TipoSiniestroEntity TipoSiniestro { get; set; } = null!;
        public EstadoSiniestroEntity EstadoSiniestro { get; set; } = null!;
    }
}