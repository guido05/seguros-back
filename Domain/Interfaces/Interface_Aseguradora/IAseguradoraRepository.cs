// Domain/Interfaces/Interface_Aseguradora/IAseguradoraRepository.cs
using Domain.Entities.Aseguradora;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Aseguradora
{
    public interface IAseguradoraRepository : IGenericRepository<AseguradoraEntity>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}