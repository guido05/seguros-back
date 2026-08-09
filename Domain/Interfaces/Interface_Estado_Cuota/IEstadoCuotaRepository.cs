using Domain.Entities.Estado_cuota;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Estado_Cuota
{
    public interface IEstadoCuotaRepository : IGenericRepository<EstadoCuotaEntity>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}