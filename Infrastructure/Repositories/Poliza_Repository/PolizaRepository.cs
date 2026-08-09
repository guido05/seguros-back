using Domain.Entities.Poliza;
using Domain.Interfaces.Interface_Poliza;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Poliza_Repository
{
    public class PolizaRepository : GenericRepository<PolizaEntity>, IPolizaRepository
    {
        public PolizaRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExisteNroPolizaAsync(string nroPoliza, int? idExcluir = null)
        {
            var query = _dbSet.Where(p => p.NroPoliza == nroPoliza);
            if (idExcluir.HasValue)
                query = query.Where(p => p.Id != idExcluir.Value);
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<PolizaEntity>> GetAllConDetalleAsync()
        {
            return await _dbSet
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                .Include(p => p.Aseguradora)
                .Include(p => p.TipoPoliza)
                .Include(p => p.TipoCobertura)
                .Include(p => p.EstadoPoliza)
                .ToListAsync();
        }

        public async Task<PolizaEntity?> GetByIdConDetalleAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                .Include(p => p.Aseguradora)
                .Include(p => p.TipoPoliza)
                .Include(p => p.TipoCobertura)
                .Include(p => p.EstadoPoliza)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}