using Application.Dtos.Generic;
using Application.Dtos.Vehiculo;
using Application.Services.Interfaces.IVehiculo_Service;
using Domain.Entities;
using Domain.Interfaces.Interface_Vehiculo;

namespace Application.Services.Vehiculo_Service
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoRepository _vehiculoRepository;

        public VehiculoService(IVehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        public async Task<ApiResponse<IEnumerable<VehiculoDto>>> GetAllAsync()
        {
            var vehiculos = await _vehiculoRepository.GetAllConDetalleAsync();
            var dtos = vehiculos.Select(MapToDto);
            return ApiResponse<IEnumerable<VehiculoDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<VehiculoDto>> GetByIdAsync(int id)
        {
            var vehiculo = await _vehiculoRepository.GetByIdConDetalleAsync(id);
            if (vehiculo is null)
                return ApiResponse<VehiculoDto>.Fail($"No existe un vehículo con id {id}.", 404);

            return ApiResponse<VehiculoDto>.Ok(MapToDto(vehiculo));
        }

        public async Task<ApiResponse<VehiculoDto>> CreateAsync(VehiculoCreateDto dto)
        {
            if (await _vehiculoRepository.ExistePatenteAsync(dto.Patente))
                return ApiResponse<VehiculoDto>.Fail($"Ya existe un vehículo con la patente '{dto.Patente}'.", 400);

            var vehiculo = new VehiculoEntity
            {
                ClienteId = dto.ClienteId,
                MarcaId = dto.MarcaId,
                ModeloId = dto.ModeloId,
                TipoVehiculoId = dto.TipoVehiculoId,
                Anio = dto.Anio,
                Version = dto.Version,
                Patente = dto.Patente,
                Color = dto.Color,
                NroChasis = dto.NroChasis,
                NroMotor = dto.NroMotor,
                ValorAsegurado = dto.ValorAsegurado
            };

            await _vehiculoRepository.AddAsync(vehiculo);
            await _vehiculoRepository.SaveChangesAsync();

            var creado = await _vehiculoRepository.GetByIdConDetalleAsync(vehiculo.Id);
            return ApiResponse<VehiculoDto>.Ok(MapToDto(creado!), "Vehículo creado correctamente", 201);
        }

        public async Task<ApiResponse<VehiculoDto>> UpdateAsync(VehiculoUpdateDto dto)
        {
            var vehiculo = await _vehiculoRepository.GetByIdAsync(dto.Id);
            if (vehiculo is null)
                return ApiResponse<VehiculoDto>.Fail($"No existe un vehículo con id {dto.Id}.", 404);

            if (!string.Equals(vehiculo.Patente, dto.Patente, StringComparison.Ordinal)
                && await _vehiculoRepository.ExistePatenteAsync(dto.Patente, dto.Id))
                return ApiResponse<VehiculoDto>.Fail($"Ya existe otro vehículo con la patente '{dto.Patente}'.", 400);

            vehiculo.MarcaId = dto.MarcaId;
            vehiculo.ModeloId = dto.ModeloId;
            vehiculo.TipoVehiculoId = dto.TipoVehiculoId;
            vehiculo.Anio = dto.Anio;
            vehiculo.Version = dto.Version;
            vehiculo.Patente = dto.Patente;
            vehiculo.Color = dto.Color;
            vehiculo.NroChasis = dto.NroChasis;
            vehiculo.NroMotor = dto.NroMotor;
            vehiculo.ValorAsegurado = dto.ValorAsegurado;

            _vehiculoRepository.Update(vehiculo);
            await _vehiculoRepository.SaveChangesAsync();

            var actualizado = await _vehiculoRepository.GetByIdConDetalleAsync(dto.Id);
            return ApiResponse<VehiculoDto>.Ok(MapToDto(actualizado!), "Vehículo actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var vehiculo = await _vehiculoRepository.GetByIdAsync(id);
            if (vehiculo is null)
                return ApiResponse<bool>.Fail($"No existe un vehículo con id {id}.", 404);

            _vehiculoRepository.Delete(vehiculo);
            await _vehiculoRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Vehículo eliminado correctamente");
        }

        private static VehiculoDto MapToDto(VehiculoEntity v) => new()
        {
            Id = v.Id,
            ClienteId = v.ClienteId,
            ClienteNombre = v.Cliente is null ? string.Empty : $"{v.Cliente.Nombre} {v.Cliente.Apellido}".Trim(),
            MarcaId = v.MarcaId,
            MarcaNombre = v.Marca?.Nombre ?? string.Empty,
            ModeloId = v.ModeloId,
            ModeloNombre = v.Modelo?.Nombre ?? string.Empty,
            TipoVehiculoId = v.TipoVehiculoId,
            TipoVehiculoNombre = v.TipoVehiculo?.Nombre ?? string.Empty,
            Anio = v.Anio,
            Version = v.Version,
            Patente = v.Patente,
            Color = v.Color,
            NroChasis = v.NroChasis,
            NroMotor = v.NroMotor,
            ValorAsegurado = v.ValorAsegurado
        };
    }
}