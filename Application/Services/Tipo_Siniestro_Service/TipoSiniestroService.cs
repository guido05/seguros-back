using Application.Dtos.Generic;
using Application.Dtos.Tipo_siniestro;
using Application.Services.Interfaces.ITipo_Siniestro_Service;
using Domain.Entities.Tipo_siniestro;
using Domain.Interfaces.Interface_Tipo_Siniestro;

namespace Application.Services.Tipo_Siniestro_Service
{
    public class TipoSiniestroService : ITipoSiniestroService
    {
        private readonly ITipoSiniestroRepository _tipoSiniestroRepository;

        public TipoSiniestroService(ITipoSiniestroRepository tipoSiniestroRepository)
        {
            _tipoSiniestroRepository = tipoSiniestroRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListTipoSiniestroDto>>> GetAllAsync()
        {
            var tipos = await _tipoSiniestroRepository.GetAllAsync();
            var dtos = tipos.Select(MapToDto);
            return ApiResponse<IEnumerable<ListTipoSiniestroDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListTipoSiniestroDto>> GetByIdAsync(int id)
        {
            var tipo = await _tipoSiniestroRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<ListTipoSiniestroDto>.Fail($"No existe un tipo de siniestro con id {id}.", 404);

            return ApiResponse<ListTipoSiniestroDto>.Ok(MapToDto(tipo));
        }

        public async Task<ApiResponse<ListTipoSiniestroDto>> CreateAsync(CreateTipoSiniestroDto dto)
        {
            if (await _tipoSiniestroRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoSiniestroDto>.Fail($"Ya existe un tipo de siniestro llamado '{dto.Nombre}'.", 400);

            var tipo = new TipoSiniestroEntity
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _tipoSiniestroRepository.AddAsync(tipo);
            await _tipoSiniestroRepository.SaveChangesAsync();

            return ApiResponse<ListTipoSiniestroDto>.Ok(MapToDto(tipo), "Tipo de siniestro creado correctamente", 201);
        }

        public async Task<ApiResponse<ListTipoSiniestroDto>> UpdateAsync(UpdateTipoSiniestroDto dto)
        {
            var tipo = await _tipoSiniestroRepository.GetByIdAsync(dto.Id);
            if (tipo is null)
                return ApiResponse<ListTipoSiniestroDto>.Fail($"No existe un tipo de siniestro con id {dto.Id}.", 404);

            if (!string.Equals(tipo.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _tipoSiniestroRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoSiniestroDto>.Fail($"Ya existe un tipo de siniestro llamado '{dto.Nombre}'.", 400);

            tipo.Nombre = dto.Nombre;
            tipo.Descripcion = dto.Descripcion;

            _tipoSiniestroRepository.Update(tipo);
            await _tipoSiniestroRepository.SaveChangesAsync();

            return ApiResponse<ListTipoSiniestroDto>.Ok(MapToDto(tipo), "Tipo de siniestro actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var tipo = await _tipoSiniestroRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<bool>.Fail($"No existe un tipo de siniestro con id {id}.", 404);

            _tipoSiniestroRepository.Delete(tipo);
            await _tipoSiniestroRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Tipo de siniestro eliminado correctamente");
        }

        private static ListTipoSiniestroDto MapToDto(TipoSiniestroEntity tipo) => new()
        {
            Id = tipo.Id,
            Nombre = tipo.Nombre,
            Descripcion = tipo.Descripcion
        };
    }
}