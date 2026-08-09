namespace Application.Dtos.Vehiculo
{
    public class VehiculoUpdateDto
    {
        public int Id { get; set; }
        public int MarcaId { get; set; }
        public int ModeloId { get; set; }
        public int TipoVehiculoId { get; set; }
        public int Anio { get; set; }
        public string? Version { get; set; }
        public string Patente { get; set; } = string.Empty;
        public string? Color { get; set; }
        public string? NroChasis { get; set; }
        public string? NroMotor { get; set; }
        public decimal? ValorAsegurado { get; set; }
    }
}