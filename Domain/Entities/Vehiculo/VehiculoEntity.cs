using Domain.Entities.Cliente;
using Domain.Entities.Marca;
using Domain.Entities.Modelo;
using Domain.Entities.Tipo_vehiculo;

namespace Domain.Entities
{
    public class VehiculoEntity
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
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

        // Navegaciones
        public ClienteEntity Cliente { get; set; } = null!;
        public MarcaEntity Marca { get; set; } = null!;
        public ModeloEntity Modelo { get; set; } = null!;
        public TipoVehiculoEntity TipoVehiculo { get; set; } = null!;
    }
}