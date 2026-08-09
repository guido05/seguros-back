using Domain.Entities.Estado_cuota;
using Domain.Interfaces.Interface_Estado_Cuota;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Estado_Cuota_Repository
{
    public class EstadoCuotaRepository : GenericRepository<EstadoCuotaEntity>, IEstadoCuotaRepository
    {
        public EstadoCuotaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
            => await _dbSet.AnyAsync(e => e.Nombre == nombre);
    }
}