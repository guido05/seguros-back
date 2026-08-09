using Application.Dtos.Tipo_cobertura;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.ITipo_Cobertura_Service
{
    public interface ITipoCoberturaService: IGenericService<ListTipoCoberturaDto, CreateTipoCoberturaDto, UpdateTipoCoberturaDto>
    {
    }
}
