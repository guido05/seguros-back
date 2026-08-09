using Domain.Entities.Tipo_siniestro;
using Domain.Interfaces.Interface_Tipo_Siniestro;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Tipo_Siniestro_Repository
{
    public class TipoSiniestroRepository : GenericRepository<TipoSiniestroEntity>, ITipoSiniestroRepository
    {
        public TipoSiniestroRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
            => await _dbSet.AnyAsync(t => t.Nombre == nombre);
    }
}