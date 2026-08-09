// Infrastructure/Repositories/Aseguradora_Repository/AseguradoraRepository.cs
using Domain.Entities.Aseguradora;
using Domain.Interfaces.Interface_Aseguradora;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Aseguradora_Repository
{
    public class AseguradoraRepository : GenericRepository<AseguradoraEntity>, IAseguradoraRepository
    {
        public AseguradoraRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExisteNombreAsync(string nombre)
            => await _dbSet.AnyAsync(a => a.Nombre == nombre);
    }
}