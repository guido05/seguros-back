using Domain.Entities.Estado_poliza;
using Domain.Interfaces.Interface_Estado_Poliza;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Estado_Poliza_Repository
{
    public class EstadoPolizaRepository : GenericRepository<EstadoPoliza>, IEstadoPolizaRepository
    {
        public EstadoPolizaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
          => await _dbSet.AnyAsync(t => t.Nombre == nombre);
    }
}
