using Application.Dtos.Estado_poliza;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IEstado_Poliza
{
    public interface IEstadoPolizaService: IGenericService<ListEstadoPolizaDto, CreateEstadoPolizaDto, UpdateEstadoPolizaDto>
    {
    }
}
