using Application.Dtos.Estado_cuota;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IEstado_Cuota
{
    public interface IEstadoCuotaService : IGenericService<ListEstadoCuotaDto, CreateEstadoCuotaDto, UpdateEstadoCuotaDto>
    {
    }
}