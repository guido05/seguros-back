using Domain.Entities.Tipo_cobertura;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Tipo_Cobertura
{
    public interface ITipoCoberturaRepository: IGenericRepository<TipoCobertura>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}
