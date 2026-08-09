using Application.Dtos.Siniestro;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.ISiniestro_Service
{
    public interface ISiniestroService : IGenericService<SiniestroDto, CreateSiniestroDto, UpdateSiniestroDto>
    {
    }
}