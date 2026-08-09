using Application.Dtos.Vehiculo;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IVehiculo_Service
{
    public interface IVehiculoService : IGenericService<VehiculoDto, VehiculoCreateDto, VehiculoUpdateDto>
    {
    }
}