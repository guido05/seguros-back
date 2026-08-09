using Domain.Entities.Siniestro;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Siniestro
{
    public interface ISiniestroRepository : IGenericRepository<SiniestroEntity>
    {
        Task<bool> ExisteNroExpedienteAsync(string nroExpediente, int? idExcluir = null);
        Task<IEnumerable<SiniestroEntity>> GetAllConDetalleAsync();
        Task<SiniestroEntity?> GetByIdConDetalleAsync(int id);
        Task<IEnumerable<SiniestroEntity>> GetByPolizaIdAsync(int polizaId);
    }
}