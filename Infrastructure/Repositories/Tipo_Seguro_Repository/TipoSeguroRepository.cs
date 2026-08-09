using Domain.Entities.Tipo_seguro;
using Domain.Interfaces.Interface_Tipo_Seguro;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Tipo_Seguro_Repository
{
    public class TipoSeguroRepository : GenericRepository<TipoSeguro>, ITipoSeguroRepository
    {
        public TipoSeguroRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<TipoSeguro>> GetAllConDetalleAsync()
            => await _dbSet
                .Include(t => t.TipoVehiculo)
                .Include(t => t.TipoCobertura)
                .ToListAsync();

        public async Task<TipoSeguro?> GetByIdConDetalleAsync(int id)
            => await _dbSet
                .Include(t => t.TipoVehiculo)
                .Include(t => t.TipoCobertura)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<bool> ExisteCombinacionAsync(int tipoVehiculoId, int tipoCoberturaId)
            => await _dbSet.AnyAsync(t => t.TipoVehiculoId == tipoVehiculoId && t.TipoCoberturaId == tipoCoberturaId);
    }
}