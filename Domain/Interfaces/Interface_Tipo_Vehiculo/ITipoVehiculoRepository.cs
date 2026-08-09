using Domain.Entities.Tipo_vehiculo;
using Domain.Interfaces.Generic;

namespace Domain.Interfaces.Interface_Tipo_Vehiculo
{
    public interface ITipoVehiculoRepository: IGenericRepository<TipoVehiculoEntity>
    {
        Task<bool> ExisteNombreAsync(string nombre);
    }
}
