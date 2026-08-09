namespace Application.Dtos.Poliza
{
    public class PolizaDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int VehiculoId { get; set; }
        public string VehiculoPatente { get; set; } = string.Empty;
        public int AseguradoraId { get; set; }
        public string AseguradoraNombre { get; set; } = string.Empty;
        public int TipoPolizaId { get; set; }
        public string TipoPolizaNombre { get; set; } = string.Empty;
        public int TipoCoberturaId { get; set; }
        public string TipoCoberturaNombre { get; set; } = string.Empty;
        public int EstadoPolizaId { get; set; }
        public string EstadoPolizaNombre { get; set; } = string.Empty;
        public string NroPoliza { get; set; } = string.Empty;
        public decimal Prima { get; set; }
        public decimal SumaAsegurada { get; set; }
        public decimal? Franquicia { get; set; }
        public decimal? ComisionAgente { get; set; }
        public DateTime VigenciaDesde { get; set; }
        public DateTime VigenciaHasta { get; set; }
    }
}