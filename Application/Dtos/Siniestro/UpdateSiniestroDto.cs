namespace Application.Dtos.Siniestro
{
    public class UpdateSiniestroDto
    {
        public int Id { get; set; }
        public int PolizaId { get; set; }
        public int TipoSiniestroId { get; set; }
        public int EstadoSiniestroId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaDenuncia { get; set; }
        public string? NroExpediente { get; set; }
        public decimal? MontoLiquidado { get; set; }
    }
}