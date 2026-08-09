using Domain.Entities.Tipo_poliza;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Tipo_Poliza
{
    public interface ITipoPolizaRepository: IGenericRepository<TipoPoliza>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}
