using Domain.Entities;
using Domain.Interfaces.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.Interface_Vehiculo
{
    public interface IVehiculoRepository : IGenericRepository<VehiculoEntity>
    {
        Task<bool> ExistePatenteAsync(string patente, int? idExcluir = null);
        Task<List<VehiculoEntity>> GetAllConDetalleAsync();
        Task<VehiculoEntity?> GetByIdConDetalleAsync(int id);
        Task<List<VehiculoEntity>> GetByClienteIdAsync(int clienteId);
    }
}
