namespace Application.Dtos.Cuota_poliza
{
    public class CuotaPolizaDto
    {
        public int Id { get; set; }
        public int PolizaId { get; set; }
        public string PolizaNroPoliza { get; set; } = string.Empty;
        public int EstadoCuotaId { get; set; }
        public string EstadoCuotaNombre { get; set; } = string.Empty;
        public int NroCuota { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPago { get; set; }
    }
}