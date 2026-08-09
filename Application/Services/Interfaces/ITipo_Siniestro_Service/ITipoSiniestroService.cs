using Application.Dtos.Tipo_siniestro;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.ITipo_Siniestro_Service
{
    public interface ITipoSiniestroService : IGenericService<ListTipoSiniestroDto, CreateTipoSiniestroDto, UpdateTipoSiniestroDto>
    {
    }
}