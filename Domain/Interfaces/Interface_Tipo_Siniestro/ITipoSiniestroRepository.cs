using Domain.Entities.Tipo_siniestro;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Tipo_Siniestro
{
    public interface ITipoSiniestroRepository : IGenericRepository<TipoSiniestroEntity>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}