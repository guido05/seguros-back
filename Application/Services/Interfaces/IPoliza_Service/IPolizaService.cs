using Application.Dtos.Poliza;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IPoliza_Service
{
    public interface IPolizaService : IGenericService<PolizaDto, CreatePolizaDto, UpdatePolizaDto>
    {
    }
}