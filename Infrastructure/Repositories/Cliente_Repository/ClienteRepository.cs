using Domain.Entities.Cliente;
using Domain.Interfaces.Interface_Cliente;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Cliente_Repository
{
    public class ClienteRepository : GenericRepository<ClienteEntity>, IClienteRepository
    {
        public ClienteRepository(AppDbContext context) : base(context) { }

        public async Task<ClienteEntity?> GetByDocumentoAsync(string documento)
            => await _dbSet.FirstOrDefaultAsync(c => c.Documento == documento);

        public async Task<bool> ExisteDocumentoAsync(string documento)
            => await _dbSet.AnyAsync(c => c.Documento == documento);
    }
}