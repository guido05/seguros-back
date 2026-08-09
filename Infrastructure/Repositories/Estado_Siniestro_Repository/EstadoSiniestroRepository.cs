using Domain.Entities.Estado_siniestro;
using Domain.Interfaces.Interface_Estado_Siniestro;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Estado_Siniestro_Repository
{
    public class EstadoSiniestroRepository : GenericRepository<EstadoSiniestroEntity>, IEstadoSiniestroRepository
    {
        public EstadoSiniestroRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
            => await _dbSet.AnyAsync(e => e.Nombre == nombre);
    }
}