using Application.Dtos.Tipo_vehiculo;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.ITipo_Vehiculo_Service
{
    public interface ITipoVehiculoService : IGenericService<ListTipoVehiculoDto, CreateTipoVehiculoDto, UpdateTipoVehiculoDto>
    {
        
    }
}
