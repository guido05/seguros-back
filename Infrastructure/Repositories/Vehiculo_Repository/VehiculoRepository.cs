using Domain.Entities;
using Domain.Interfaces.Interface_Vehiculo;
using Infrastructure.Data.Context;
using Infrastructure.Repositories.Generic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Vehiculo_Repository
{
    public class VehiculoRepository : GenericRepository<VehiculoEntity>, IVehiculoRepository
    {
        public VehiculoRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistePatenteAsync(string patente, int? idExcluir = null)
        {
            var query = _context.Vehiculos.Where(v => v.Patente == patente);
            if (idExcluir.HasValue)
                query = query.Where(v => v.Id != idExcluir.Value);
            return await query.AnyAsync();
        }

        public async Task<List<VehiculoEntity>> GetAllConDetalleAsync()
        {
            return await _context.Vehiculos
                .Include(v => v.Cliente)
                .Include(v => v.Marca)
                .Include(v => v.Modelo)
                .Include(v => v.TipoVehiculo)
                .ToListAsync();
        }

        public async Task<VehiculoEntity?> GetByIdConDetalleAsync(int id)
        {
            return await _context.Vehiculos
                .Include(v => v.Cliente)
                .Include(v => v.Marca)
                .Include(v => v.Modelo)
                .Include(v => v.TipoVehiculo)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<List<VehiculoEntity>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Vehiculos
                .Include(v => v.Marca)
                .Include(v => v.Modelo)
                .Include(v => v.TipoVehiculo)
                .Where(v => v.ClienteId == clienteId)
                .ToListAsync();
        }
    }
}
