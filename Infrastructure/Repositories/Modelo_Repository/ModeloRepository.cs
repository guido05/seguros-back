using Domain.Interfaces.Interface_Modelo;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using ModeloEntity = Domain.Entities.Modelo.ModeloEntity;

namespace Infrastructure.Repositories.Modelo_Repository
{
    public class ModeloRepository : GenericRepository<ModeloEntity>, IModeloRepository
    {
        public ModeloRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<ModeloEntity>> GetAllConMarcaAsync()
            => await _dbSet.Include(m => m.Marca).ToListAsync();

        public async Task<ModeloEntity?> GetByIdConMarcaAsync(int id)
            => await _dbSet.Include(m => m.Marca).FirstOrDefaultAsync(m => m.Id == id);

        public async Task<bool> ExisteCombinacionAsync(int marcaId, string nombre)
            => await _dbSet.AnyAsync(m => m.MarcaId == marcaId && m.Nombre == nombre);
    }
}