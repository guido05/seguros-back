using Domain.Entities.Tipo_cobertura;
using Domain.Interfaces.Interface_Tipo_Cobertura;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Tipo_Cobertura_Repository
{
    public class TipoCoberturaRepository : GenericRepository<TipoCobertura>, ITipoCoberturaRepository
    {
        public TipoCoberturaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
          => await _dbSet.AnyAsync(t => t.Nombre == nombre);
    }
}
