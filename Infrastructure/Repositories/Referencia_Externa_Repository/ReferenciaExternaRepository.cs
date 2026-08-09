using Domain.Entities.Referencia_externa;
using Domain.Interfaces.Interface_Referencia_Externa;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Referencia_Externa_Repository
{
    public class ReferenciaExternaRepository : GenericRepository<ReferenciaExterna>, IReferenciaExternaRepository
    {
        public ReferenciaExternaRepository(AppDbContext context) : base(context) { }

        public async Task<ReferenciaExterna?> BuscarAsync(string origen, string tipoEntidad, string externalId)
            => await _dbSet.FirstOrDefaultAsync(r =>
                r.Origen == origen &&
                r.TipoEntidad == tipoEntidad &&
                r.ExternalId == externalId);
    }
}
