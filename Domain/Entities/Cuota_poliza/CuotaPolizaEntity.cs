using Domain.Entities.Estado_cuota;
using Domain.Entities.Poliza;

namespace Domain.Entities.Cuota_poliza
{
    public class CuotaPolizaEntity
    {
        public int Id { get; set; }
        public int PolizaId { get; set; }
        public int EstadoCuotaId { get; set; }

        public int NroCuota { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPago { get; set; }

        // Navegaciones
        public PolizaEntity Poliza { get; set; } = null!;
        public EstadoCuotaEntity EstadoCuota { get; set; } = null!;
    }
}