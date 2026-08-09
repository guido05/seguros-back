using Application.Dtos.Estado_cuota;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IEstado_Cuota;
using Domain.Entities.Estado_cuota;
using Domain.Interfaces.Interface_Estado_Cuota;

namespace Application.Services.Estado_Cuota_Service
{
    public class EstadoCuotaService : IEstadoCuotaService
    {
        private readonly IEstadoCuotaRepository _estadoCuotaRepository;

        public EstadoCuotaService(IEstadoCuotaRepository estadoCuotaRepository)
        {
            _estadoCuotaRepository = estadoCuotaRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListEstadoCuotaDto>>> GetAllAsync()
        {
            var estados = await _estadoCuotaRepository.GetAllAsync();
            var dtos = estados.Select(MapToDto);
            return ApiResponse<IEnumerable<ListEstadoCuotaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListEstadoCuotaDto>> GetByIdAsync(int id)
        {
            var estado = await _estadoCuotaRepository.GetByIdAsync(id);
            if (estado is null)
                return ApiResponse<ListEstadoCuotaDto>.Fail($"No existe un estado de cuota con id {id}.", 404);

            return ApiResponse<ListEstadoCuotaDto>.Ok(MapToDto(estado));
        }

        public async Task<ApiResponse<ListEstadoCuotaDto>> CreateAsync(CreateEstadoCuotaDto dto)
        {
            if (await _estadoCuotaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListEstadoCuotaDto>.Fail($"Ya existe un estado de cuota llamado '{dto.Nombre}'.", 400);

            var estado = new EstadoCuotaEntity
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _estadoCuotaRepository.AddAsync(estado);
            await _estadoCuotaRepository.SaveChangesAsync();

            return ApiResponse<ListEstadoCuotaDto>.Ok(MapToDto(estado), "Estado de cuota creado correctamente", 201);
        }

        public async Task<ApiResponse<ListEstadoCuotaDto>> UpdateAsync(UpdateEstadoCuotaDto dto)
        {
            var estado = await _estadoCuotaRepository.GetByIdAsync(dto.Id);
            if (estado is null)
                return ApiResponse<ListEstadoCuotaDto>.Fail($"No existe un estado de cuota con id {dto.Id}.", 404);

            if (!string.Equals(estado.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _estadoCuotaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListEstadoCuotaDto>.Fail($"Ya existe un estado de cuota llamado '{dto.Nombre}'.", 400);

            estado.Nombre = dto.Nombre;
            estado.Descripcion = dto.Descripcion;

            _estadoCuotaRepository.Update(estado);
            await _estadoCuotaRepository.SaveChangesAsync();

            return ApiResponse<ListEstadoCuotaDto>.Ok(MapToDto(estado), "Estado de cuota actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var estado = await _estadoCuotaRepository.GetByIdAsync(id);
            if (estado is null)
                return ApiResponse<bool>.Fail($"No existe un estado de cuota con id {id}.", 404);

            _estadoCuotaRepository.Delete(estado);
            await _estadoCuotaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Estado de cuota eliminado correctamente");
        }

        private static ListEstadoCuotaDto MapToDto(EstadoCuotaEntity estado) => new()
        {
            Id = estado.Id,
            Nombre = estado.Nombre,
            Descripcion = estado.Descripcion
        };
    }
}