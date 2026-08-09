using Domain.Entities.Tipo_vehiculo;
using Domain.Interfaces.Interface_Tipo_Vehiculo;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Tipo_Vehiculo_Repository
{
    public class TipoVehiculoRepository : GenericRepository<TipoVehiculoEntity>, ITipoVehiculoRepository
    {
        public TipoVehiculoRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
          => await _dbSet.AnyAsync(t => t.Nombre == nombre);
    }
}
