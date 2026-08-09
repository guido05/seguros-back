using Application.Dtos.Estado_siniestro;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IEstado_Siniestro_Service;
using Domain.Entities.Estado_siniestro;
using Domain.Interfaces.Interface_Estado_Siniestro;

namespace Application.Services.Estado_Siniestro_Service
{
    public class EstadoSiniestroService : IEstadoSiniestroService
    {
        private readonly IEstadoSiniestroRepository _estadoSiniestroRepository;

        public EstadoSiniestroService(IEstadoSiniestroRepository estadoSiniestroRepository)
        {
            _estadoSiniestroRepository = estadoSiniestroRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListEstadoSiniestroDto>>> GetAllAsync()
        {
            var estados = await _estadoSiniestroRepository.GetAllAsync();
            var dtos = estados.Select(MapToDto);
            return ApiResponse<IEnumerable<ListEstadoSiniestroDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListEstadoSiniestroDto>> GetByIdAsync(int id)
        {
            var estado = await _estadoSiniestroRepository.GetByIdAsync(id);
            if (estado is null)
                return ApiResponse<ListEstadoSiniestroDto>.Fail($"No existe un estado de siniestro con id {id}.", 404);

            return ApiResponse<ListEstadoSiniestroDto>.Ok(MapToDto(estado));
        }

        public async Task<ApiResponse<ListEstadoSiniestroDto>> CreateAsync(CreateEstadoSiniestroDto dto)
        {
            if (await _estadoSiniestroRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListEstadoSiniestroDto>.Fail($"Ya existe un estado de siniestro llamado '{dto.Nombre}'.", 400);

            var estado = new EstadoSiniestroEntity
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _estadoSiniestroRepository.AddAsync(estado);
            await _estadoSiniestroRepository.SaveChangesAsync();

            return ApiResponse<ListEstadoSiniestroDto>.Ok(MapToDto(estado), "Estado de siniestro creado correctamente", 201);
        }

        public async Task<ApiResponse<ListEstadoSiniestroDto>> UpdateAsync(UpdateEstadoSiniestroDto dto)
        {
            var estado = await _estadoSiniestroRepository.GetByIdAsync(dto.Id);
            if (estado is null)
                return ApiResponse<ListEstadoSiniestroDto>.Fail($"No existe un estado de siniestro con id {dto.Id}.", 404);

            if (!string.Equals(estado.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _estadoSiniestroRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListEstadoSiniestroDto>.Fail($"Ya existe un estado de siniestro llamado '{dto.Nombre}'.", 400);

            estado.Nombre = dto.Nombre;
            estado.Descripcion = dto.Descripcion;

            _estadoSiniestroRepository.Update(estado);
            await _estadoSiniestroRepository.SaveChangesAsync();

            return ApiResponse<ListEstadoSiniestroDto>.Ok(MapToDto(estado), "Estado de siniestro actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var estado = await _estadoSiniestroRepository.GetByIdAsync(id);
            if (estado is null)
                return ApiResponse<bool>.Fail($"No existe un estado de siniestro con id {id}.", 404);

            _estadoSiniestroRepository.Delete(estado);
            await _estadoSiniestroRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Estado de siniestro eliminado correctamente");
        }

        private static ListEstadoSiniestroDto MapToDto(EstadoSiniestroEntity estado) => new()
        {
            Id = estado.Id,
            Nombre = estado.Nombre,
            Descripcion = estado.Descripcion
        };
    }
}