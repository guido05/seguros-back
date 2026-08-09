using Domain.Interfaces.Generic;
using ModeloEntity = Domain.Entities.Modelo.ModeloEntity;

namespace Domain.Interfaces.Interface_Modelo
{
    public interface IModeloRepository : IGenericRepository<ModeloEntity>
    {
        Task<IEnumerable<ModeloEntity>> GetAllConMarcaAsync();
        Task<ModeloEntity?> GetByIdConMarcaAsync(int id);
        Task<bool> ExisteCombinacionAsync(int marcaId, string nombre);
    }
}