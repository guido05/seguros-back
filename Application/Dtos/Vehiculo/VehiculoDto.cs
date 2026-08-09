// VehiculoDto.cs
namespace Application.Dtos.Vehiculo
{
    public class VehiculoDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int MarcaId { get; set; }
        public string MarcaNombre { get; set; } = string.Empty;
        public int ModeloId { get; set; }
        public string ModeloNombre { get; set; } = string.Empty;
        public int TipoVehiculoId { get; set; }
        public string TipoVehiculoNombre { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string? Version { get; set; }
        public string Patente { get; set; } = string.Empty;
        public string? Color { get; set; }
        public string? NroChasis { get; set; }
        public string? NroMotor { get; set; }
        public decimal? ValorAsegurado { get; set; }
    }

}