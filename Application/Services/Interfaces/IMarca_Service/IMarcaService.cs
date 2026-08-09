// Application/Services/Interfaces/IMarca_Service/IMarcaService.cs
using Application.Dtos.Marca;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IMarca_Service
{
    public interface IMarcaService : IGenericService<MarcaDto, CreateMarcaDto, UpdateMarcaDto>
    {
    }
}