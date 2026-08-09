using Application.Dtos.Generic;
using Application.Dtos.Tipo_poliza;
using Application.Services.Interfaces.ITipo_Poliza_Service;
using Domain.Entities.Tipo_poliza;
using Domain.Interfaces.Interface_Tipo_Poliza;

namespace Application.Services.Tipo_Poliza_Service
{
    public class TipoPolizaService : ITipoPolizaService
    {
        private readonly ITipoPolizaRepository _tipoPolizaRepository;

        public TipoPolizaService(ITipoPolizaRepository tipoPolizaRepository)
        {
            _tipoPolizaRepository = tipoPolizaRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListTipoPolizaDto>>> GetAllAsync()
        {
            var tipos = await _tipoPolizaRepository.GetAllAsync();
            var dtos = tipos.Select(MapToDto);
            return ApiResponse<IEnumerable<ListTipoPolizaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListTipoPolizaDto>> GetByIdAsync(int id)
        {
            var tipo = await _tipoPolizaRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<ListTipoPolizaDto>.Fail($"No existe un tipo de póliza con id {id}.", 404);

            return ApiResponse<ListTipoPolizaDto>.Ok(MapToDto(tipo));
        }

        public async Task<ApiResponse<ListTipoPolizaDto>> CreateAsync(CreateTipoPolizaDto dto)
        {
            if (await _tipoPolizaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoPolizaDto>.Fail($"Ya existe un tipo de póliza llamado '{dto.Nombre}'.", 400);

            var tipo = new TipoPoliza
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _tipoPolizaRepository.AddAsync(tipo);
            await _tipoPolizaRepository.SaveChangesAsync();

            return ApiResponse<ListTipoPolizaDto>.Ok(MapToDto(tipo), "Tipo de póliza creado correctamente", 201);
        }

        public async Task<ApiResponse<ListTipoPolizaDto>> UpdateAsync(UpdateTipoPolizaDto dto)
        {
            var tipo = await _tipoPolizaRepository.GetByIdAsync(dto.Id);
            if (tipo is null)
                return ApiResponse<ListTipoPolizaDto>.Fail($"No existe un tipo de póliza con id {dto.Id}.", 404);

            if (!string.Equals(tipo.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _tipoPolizaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoPolizaDto>.Fail($"Ya existe un tipo de póliza llamado '{dto.Nombre}'.", 400);

            tipo.Nombre = dto.Nombre;
            tipo.Descripcion = dto.Descripcion;

            _tipoPolizaRepository.Update(tipo);
            await _tipoPolizaRepository.SaveChangesAsync();

            return ApiResponse<ListTipoPolizaDto>.Ok(MapToDto(tipo), "Tipo de póliza actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var tipo = await _tipoPolizaRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<bool>.Fail($"No existe un tipo de póliza con id {id}.", 404);

            _tipoPolizaRepository.Delete(tipo);
            await _tipoPolizaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Tipo de póliza eliminado correctamente");
        }

        private static ListTipoPolizaDto MapToDto(TipoPoliza tipo) => new()
        {
            Id = tipo.Id,
            Nombre = tipo.Nombre,
            Descripcion = tipo.Descripcion
        };
    }
}