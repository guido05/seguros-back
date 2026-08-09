using Domain.Entities.Cuota_poliza;
using Domain.Interfaces.Interface_Cuota_Poliza;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Cuota_Poliza_Repository
{
    public class CuotaPolizaRepository : GenericRepository<CuotaPolizaEntity>, ICuotaPolizaRepository
    {
        public CuotaPolizaRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExisteNroCuotaAsync(int polizaId, int nroCuota, int? idExcluir = null)
        {
            var query = _dbSet.Where(c => c.PolizaId == polizaId && c.NroCuota == nroCuota);
            if (idExcluir.HasValue)
                query = query.Where(c => c.Id != idExcluir.Value);
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<CuotaPolizaEntity>> GetAllConDetalleAsync()
        {
            return await _dbSet
                .Include(c => c.Poliza)
                .Include(c => c.EstadoCuota)
                .ToListAsync();
        }

        public async Task<CuotaPolizaEntity?> GetByIdConDetalleAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Poliza)
                .Include(c => c.EstadoCuota)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<CuotaPolizaEntity>> GetByPolizaIdAsync(int polizaId)
        {
            return await _dbSet
                .Include(c => c.EstadoCuota)
                .Where(c => c.PolizaId == polizaId)
                .OrderBy(c => c.NroCuota)
                .ToListAsync();
        }
    }
}