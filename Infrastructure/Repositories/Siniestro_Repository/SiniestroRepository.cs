using Domain.Entities.Siniestro;
using Domain.Interfaces.Interface_Siniestro;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Siniestro_Repository
{
    public class SiniestroRepository : GenericRepository<SiniestroEntity>, ISiniestroRepository
    {
        public SiniestroRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExisteNroExpedienteAsync(string nroExpediente, int? idExcluir = null)
        {
            var query = _dbSet.Where(s => s.NroExpediente == nroExpediente);
            if (idExcluir.HasValue)
                query = query.Where(s => s.Id != idExcluir.Value);
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<SiniestroEntity>> GetAllConDetalleAsync()
        {
            return await _dbSet
                .Include(s => s.Poliza)
                .Include(s => s.TipoSiniestro)
                .Include(s => s.EstadoSiniestro)
                .ToListAsync();
        }

        public async Task<SiniestroEntity?> GetByIdConDetalleAsync(int id)
        {
            return await _dbSet
                .Include(s => s.Poliza)
                .Include(s => s.TipoSiniestro)
                .Include(s => s.EstadoSiniestro)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<SiniestroEntity>> GetByPolizaIdAsync(int polizaId)
        {
            return await _dbSet
                .Include(s => s.TipoSiniestro)
                .Include(s => s.EstadoSiniestro)
                .Where(s => s.PolizaId == polizaId)
                .OrderByDescending(s => s.FechaDenuncia)
                .ToListAsync();
        }
    }
}