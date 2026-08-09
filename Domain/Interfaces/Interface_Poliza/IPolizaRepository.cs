using Domain.Entities.Poliza;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Poliza
{
    public interface IPolizaRepository : IGenericRepository<PolizaEntity>
    {
        Task<bool> ExisteNroPolizaAsync(string nroPoliza, int? idExcluir = null);
        Task<IEnumerable<PolizaEntity>> GetAllConDetalleAsync();
        Task<PolizaEntity?> GetByIdConDetalleAsync(int id);
    }
}