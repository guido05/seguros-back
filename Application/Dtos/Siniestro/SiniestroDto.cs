namespace Application.Dtos.Siniestro
{
    public class SiniestroDto
    {
        public int Id { get; set; }
        public int PolizaId { get; set; }
        public string PolizaNroPoliza { get; set; } = string.Empty;
        public int TipoSiniestroId { get; set; }
        public string TipoSiniestroNombre { get; set; } = string.Empty;
        public int EstadoSiniestroId { get; set; }
        public string EstadoSiniestroNombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaDenuncia { get; set; }
        public string? NroExpediente { get; set; }
        public decimal? MontoLiquidado { get; set; }
    }
}