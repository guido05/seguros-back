namespace Application.Dtos.Poliza
{
    public class UpdatePolizaDto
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
    }
}