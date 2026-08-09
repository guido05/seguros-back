// Domain/Interfaces/Interface_ArgAutos/IArgAutosApiClient.cs
namespace Domain.Interfaces.Interface_ArgAutos
{
    public record MarcaExterna(string ExternalId, string Nombre);
    public record ModeloExterna(string ExternalId, string Nombre);

    public interface IArgAutosApiClient
    {
        Task<IEnumerable<MarcaExterna>> GetMarcasAsync();
        Task<IEnumerable<ModeloExterna>> GetModelosAsync(string marcaExternalId);
    }
}