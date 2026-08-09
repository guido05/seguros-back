using Application.Dtos.Cliente;
using Application.Dtos.Generic;
using Application.Services.Interfaces.ICliente_Interface;
using Domain.Entities.Cliente;
using Domain.Interfaces.Interface_Cliente;

namespace Application.Services.Cliente_Service
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<ApiResponse<IEnumerable<ClienteDto>>> GetAllAsync()
        {
            var clientes = await _clienteRepository.GetAllAsync();
            var dtos = clientes.Select(MapToDto);
            return ApiResponse<IEnumerable<ClienteDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ClienteDto>> GetByIdAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente is null)
                return ApiResponse<ClienteDto>.Fail($"No existe un cliente con id {id}.", 404);

            return ApiResponse<ClienteDto>.Ok(MapToDto(cliente));
        }

        public async Task<ApiResponse<ClienteDto>> CreateAsync(CreateClienteDto dto)
        {
            if (await _clienteRepository.ExisteDocumentoAsync(dto.Documento))
                return ApiResponse<ClienteDto>.Fail($"Ya existe un cliente con el documento {dto.Documento}.", 400);

            var cliente = new ClienteEntity
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Documento = dto.Documento,
                Telefono = dto.Telefono,
                Email = dto.Email,
                Domicilio = dto.Domicilio,
                FechaNacimiento = dto.FechaNacimiento,
                FechaAlta = DateTime.Now
            };

            await _clienteRepository.AddAsync(cliente);
            await _clienteRepository.SaveChangesAsync();

            return ApiResponse<ClienteDto>.Ok(MapToDto(cliente), "Cliente creado correctamente", 201);
        }

        public async Task<ApiResponse<ClienteDto>> UpdateAsync(UpdateClienteDto dto)
        {
            var cliente = await _clienteRepository.GetByIdAsync(dto.Id);
            if (cliente is null)
                return ApiResponse<ClienteDto>.Fail($"No existe un cliente con id {dto.Id}.", 404);

            // Si cambió el documento, hay que revalidar que no choque con otro cliente
            if (!string.Equals(cliente.Documento, dto.Documento, StringComparison.Ordinal))
            {
                var existente = await _clienteRepository.GetByDocumentoAsync(dto.Documento);
                if (existente is not null && existente.Id != dto.Id)
                    return ApiResponse<ClienteDto>.Fail($"Ya existe un cliente con el documento {dto.Documento}.", 400);
            }

            cliente.Nombre = dto.Nombre;
            cliente.Apellido = dto.Apellido;
            cliente.Documento = dto.Documento;
            cliente.Telefono = dto.Telefono;
            cliente.Email = dto.Email;
            cliente.Domicilio = dto.Domicilio;
            cliente.FechaNacimiento = dto.FechaNacimiento;

            _clienteRepository.Update(cliente);
            await _clienteRepository.SaveChangesAsync();

            return ApiResponse<ClienteDto>.Ok(MapToDto(cliente), "Cliente actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente is null)
                return ApiResponse<bool>.Fail($"No existe un cliente con id {id}.", 404);

            _clienteRepository.Delete(cliente);
            await _clienteRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Cliente eliminado correctamente");
        }

        private static ClienteDto MapToDto(ClienteEntity cliente) => new()
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Apellido = cliente.Apellido,
            Documento = cliente.Documento,
            Telefono = cliente.Telefono,
            Email = cliente.Email,
            Domicilio = cliente.Domicilio,
            FechaNacimiento = cliente.FechaNacimiento,
            FechaAlta = cliente.FechaAlta
        };
    }
}