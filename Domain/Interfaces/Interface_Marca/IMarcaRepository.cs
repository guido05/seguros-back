// Domain/Interfaces/Interface_Marca/IMarcaRepository.cs
using Domain.Interfaces.Generic;
using Domain.Entities.Marca;

namespace Domain.Interfaces.Interface_Marca
{
    public interface IMarcaRepository : IGenericRepository<MarcaEntity>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}