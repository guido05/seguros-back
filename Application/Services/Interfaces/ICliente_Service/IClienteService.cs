using Application.Dtos.Cliente;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.ICliente_Interface
{
    public interface IClienteService: IGenericService<ClienteDto, CreateClienteDto, UpdateClienteDto>
    {
    }
}
