using Application.Dtos.Modelo;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IModelo_Service
{
    public interface IModeloService : IGenericService<ModeloDto, CreateModeloDto, UpdateModeloDto>
    {
    }
}