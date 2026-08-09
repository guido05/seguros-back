using Application.Dtos.Estado_poliza;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IEstado_Poliza;
using Domain.Entities.Estado_poliza;
using Domain.Interfaces.Interface_Estado_Poliza;

namespace Application.Services.Estado_Poliza_Service
{
    public class EstadoPolizaService : IEstadoPolizaService
    {
        private readonly IEstadoPolizaRepository _estadoPolizaRepository;

        public EstadoPolizaService(IEstadoPolizaRepository estadoPolizaRepository)
        {
            _estadoPolizaRepository = estadoPolizaRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListEstadoPolizaDto>>> GetAllAsync()
        {
            var estados = await _estadoPolizaRepository.GetAllAsync();
            var dtos = estados.Select(MapToDto);
            return ApiResponse<IEnumerable<ListEstadoPolizaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListEstadoPolizaDto>> GetByIdAsync(int id)
        {
            var estado = await _estadoPolizaRepository.GetByIdAsync(id);
            if (estado is null)
                return ApiResponse<ListEstadoPolizaDto>.Fail($"No existe un estado de póliza con id {id}.", 404);

            return ApiResponse<ListEstadoPolizaDto>.Ok(MapToDto(estado));
        }

        public async Task<ApiResponse<ListEstadoPolizaDto>> CreateAsync(CreateEstadoPolizaDto dto)
        {
            if (await _estadoPolizaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListEstadoPolizaDto>.Fail($"Ya existe un estado de póliza llamado '{dto.Nombre}'.", 400);

            var estado = new EstadoPoliza
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _estadoPolizaRepository.AddAsync(estado);
            await _estadoPolizaRepository.SaveChangesAsync();

            return ApiResponse<ListEstadoPolizaDto>.Ok(MapToDto(estado), "Estado de póliza creado correctamente", 201);
        }

        public async Task<ApiResponse<ListEstadoPolizaDto>> UpdateAsync(UpdateEstadoPolizaDto dto)
        {
            var estado = await _estadoPolizaRepository.GetByIdAsync(dto.Id);
            if (estado is null)
                return ApiResponse<ListEstadoPolizaDto>.Fail($"No existe un estado de póliza con id {dto.Id}.", 404);

            if (!string.Equals(estado.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _estadoPolizaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListEstadoPolizaDto>.Fail($"Ya existe un estado de póliza llamado '{dto.Nombre}'.", 400);

            estado.Nombre = dto.Nombre;
            estado.Descripcion = dto.Descripcion;

            _estadoPolizaRepository.Update(estado);
            await _estadoPolizaRepository.SaveChangesAsync();

            return ApiResponse<ListEstadoPolizaDto>.Ok(MapToDto(estado), "Estado de póliza actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var estado = await _estadoPolizaRepository.GetByIdAsync(id);
            if (estado is null)
                return ApiResponse<bool>.Fail($"No existe un estado de póliza con id {id}.", 404);

            _estadoPolizaRepository.Delete(estado);
            await _estadoPolizaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Estado de póliza eliminado correctamente");
        }

        private static ListEstadoPolizaDto MapToDto(EstadoPoliza estado) => new()
        {
            Id = estado.Id,
            Nombre = estado.Nombre,
            Descripcion = estado.Descripcion
        };
    }
}