using Domain.Entities.Tipo_seguro;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Tipo_Seguro
{
    public interface ITipoSeguroRepository : IGenericRepository<TipoSeguro>
    {
        Task<IEnumerable<TipoSeguro>> GetAllConDetalleAsync();
        Task<TipoSeguro?> GetByIdConDetalleAsync(int id);
        Task<bool> ExisteCombinacionAsync(int tipoVehiculoId, int tipoCoberturaId);
    }
}