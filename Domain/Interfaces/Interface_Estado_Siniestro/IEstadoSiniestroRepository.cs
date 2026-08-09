using Domain.Entities.Estado_siniestro;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Estado_Siniestro
{
    public interface IEstadoSiniestroRepository : IGenericRepository<EstadoSiniestroEntity>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}