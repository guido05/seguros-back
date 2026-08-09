using Domain.Entities.Tipo_poliza;
using Domain.Interfaces.Interface_Tipo_Poliza;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Tipo_Poliza_Repository
{
    public class TipoPolizaRepository : GenericRepository<TipoPoliza>, ITipoPolizaRepository
    {
        public TipoPolizaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
          => await _dbSet.AnyAsync(t => t.Nombre == nombre);
    }
}
