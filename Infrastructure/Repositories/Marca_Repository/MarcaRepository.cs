// Infrastructure/Repositories/Marca_Repository/MarcaRepository.cs
using Domain.Interfaces.Interface_Marca;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Marca;

namespace Infrastructure.Repositories.Marca_Repository
{
    public class MarcaRepository : GenericRepository<MarcaEntity>, IMarcaRepository
    {
        public MarcaRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExisteNombreAsync(string nombre)
            => await _dbSet.AnyAsync(m => m.Nombre == nombre);
    }
}