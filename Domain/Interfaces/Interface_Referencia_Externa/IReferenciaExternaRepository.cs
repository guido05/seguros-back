using Domain.Entities.Referencia_externa;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Referencia_Externa
{
    public interface IReferenciaExternaRepository : IGenericRepository<ReferenciaExterna>
    {
        Task<ReferenciaExterna?> BuscarAsync(string origen, string tipoEntidad, string externalId);
    }
}