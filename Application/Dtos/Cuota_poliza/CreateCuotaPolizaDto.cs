namespace Application.Dtos.Cuota_poliza
{
    public class CreateCuotaPolizaDto
    {
        public int PolizaId { get; set; }
        public int EstadoCuotaId { get; set; }
        public int NroCuota { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPago { get; set; }
    }
}