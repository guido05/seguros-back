using Application.Dtos.Estado_siniestro;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IEstado_Siniestro_Service
{
    public interface IEstadoSiniestroService : IGenericService<ListEstadoSiniestroDto, CreateEstadoSiniestroDto, UpdateEstadoSiniestroDto>
    {
    }
}