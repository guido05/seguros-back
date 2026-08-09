using Domain.Entities.Cuota_poliza;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Cuota_Poliza
{
    public interface ICuotaPolizaRepository : IGenericRepository<CuotaPolizaEntity>
    {
        Task<bool> ExisteNroCuotaAsync(int polizaId, int nroCuota, int? idExcluir = null);
        Task<IEnumerable<CuotaPolizaEntity>> GetAllConDetalleAsync();
        Task<CuotaPolizaEntity?> GetByIdConDetalleAsync(int id);
        Task<IEnumerable<CuotaPolizaEntity>> GetByPolizaIdAsync(int polizaId);
    }
}