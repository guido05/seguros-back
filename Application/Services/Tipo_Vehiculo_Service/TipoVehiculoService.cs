using Application.Dtos.Generic;
using Application.Dtos.Tipo_vehiculo;
using Application.Services.Interfaces.ITipo_Vehiculo_Service;
using Domain.Entities.Tipo_vehiculo;
using Domain.Interfaces.Interface_Tipo_Vehiculo;

namespace Application.Services.Tipo_Vehiculo_Service
{
    public class TipoVehiculoService : ITipoVehiculoService
    {
        private readonly ITipoVehiculoRepository _tipoVehiculoRepository;

        public TipoVehiculoService(ITipoVehiculoRepository tipoVehiculoRepository)
        {
            _tipoVehiculoRepository = tipoVehiculoRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListTipoVehiculoDto>>> GetAllAsync()
        {
            var tipos = await _tipoVehiculoRepository.GetAllAsync();
            var dtos = tipos.Select(MapToDto);
            return ApiResponse<IEnumerable<ListTipoVehiculoDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListTipoVehiculoDto>> GetByIdAsync(int id)
        {
            var tipo = await _tipoVehiculoRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<ListTipoVehiculoDto>.Fail($"No existe un tipo de vehículo con id {id}.", 404);

            return ApiResponse<ListTipoVehiculoDto>.Ok(MapToDto(tipo));
        }

        public async Task<ApiResponse<ListTipoVehiculoDto>> CreateAsync(CreateTipoVehiculoDto dto)
        {
            if (await _tipoVehiculoRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoVehiculoDto>.Fail($"Ya existe un tipo de vehículo llamado '{dto.Nombre}'.", 400);

            var tipo = new TipoVehiculoEntity { Nombre = dto.Nombre };

            await _tipoVehiculoRepository.AddAsync(tipo);
            await _tipoVehiculoRepository.SaveChangesAsync();

            return ApiResponse<ListTipoVehiculoDto>.Ok(MapToDto(tipo), "Tipo de vehículo creado correctamente", 201);
        }

        public async Task<ApiResponse<ListTipoVehiculoDto>> UpdateAsync(UpdateTipoVehiculoDto dto)
        {
            var tipo = await _tipoVehiculoRepository.GetByIdAsync(dto.Id);
            if (tipo is null)
                return ApiResponse<ListTipoVehiculoDto>.Fail($"No existe un tipo de vehículo con id {dto.Id}.", 404);

            if (!string.Equals(tipo.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _tipoVehiculoRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoVehiculoDto>.Fail($"Ya existe un tipo de vehículo llamado '{dto.Nombre}'.", 400);

            tipo.Nombre = dto.Nombre;

            _tipoVehiculoRepository.Update(tipo);
            await _tipoVehiculoRepository.SaveChangesAsync();

            return ApiResponse<ListTipoVehiculoDto>.Ok(MapToDto(tipo), "Tipo de vehículo actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var tipo = await _tipoVehiculoRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<bool>.Fail($"No existe un tipo de vehículo con id {id}.", 404);

            _tipoVehiculoRepository.Delete(tipo);
            await _tipoVehiculoRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Tipo de vehículo eliminado correctamente");
        }

        private static ListTipoVehiculoDto MapToDto(TipoVehiculoEntity tipo) => new()
        {
            Id = tipo.Id,
            Nombre = tipo.Nombre
        };
    }
}