using Domain.Entities.Estado_poliza;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Estado_Poliza
{
    public interface IEstadoPolizaRepository : IGenericRepository<EstadoPoliza>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}
