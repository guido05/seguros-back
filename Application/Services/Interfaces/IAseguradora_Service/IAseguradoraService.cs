// Application/Services/Interfaces/IAseguradora_Service/IAseguradoraService.cs
using Application.Dtos.Aseguradora;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.IAseguradora_Service
{
    public interface IAseguradoraService : IGenericService<ListAseguradoraDto, CreateAseguradoraDto, UpdateAseguradoraDto>
    {
    }
}