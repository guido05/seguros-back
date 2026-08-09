using Domain.Entities.Cliente;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Cliente
{
    public interface IClienteRepository : IGenericRepository<ClienteEntity>
    {
        Task<ClienteEntity> GetByDocumentoAsync(string documento);
        Task<bool> ExisteDocumentoAsync(string documento);
    }
}