using Application.Dtos.Generic;
using Application.Dtos.Tipo_cobertura;
using Application.Dtos.Tipo_seguro;
using Application.Dtos.Tipo_vehiculo;
using Application.Services.Interfaces.ITipo_Seguro_Service;
using Domain.Entities.Tipo_seguro;
using Domain.Interfaces.Interface_Tipo_Seguro;

namespace Application.Services.Tipo_Seguro_Service
{
    public class TipoSeguroService : ITipoSeguroService
    {
        private readonly ITipoSeguroRepository _tipoSeguroRepository;

        public TipoSeguroService(ITipoSeguroRepository tipoSeguroRepository)
        {
            _tipoSeguroRepository = tipoSeguroRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListTipoSeguroDto>>> GetAllAsync()
        {
            var tipos = await _tipoSeguroRepository.GetAllConDetalleAsync();
            var dtos = tipos.Select(MapToDto);
            return ApiResponse<IEnumerable<ListTipoSeguroDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListTipoSeguroDto>> GetByIdAsync(int id)
        {
            var tipo = await _tipoSeguroRepository.GetByIdConDetalleAsync(id);
            if (tipo is null)
                return ApiResponse<ListTipoSeguroDto>.Fail($"No existe un tipo de seguro con id {id}.", 404);

            return ApiResponse<ListTipoSeguroDto>.Ok(MapToDto(tipo));
        }

        public async Task<ApiResponse<ListTipoSeguroDto>> CreateAsync(CreateTipoSeguroDto dto)
        {
            if (await _tipoSeguroRepository.ExisteCombinacionAsync(dto.TipoVehiculoId, dto.TipoCoberturaId))
                return ApiResponse<ListTipoSeguroDto>.Fail("Ya existe un tipo de seguro con esa combinación de vehículo y cobertura.", 400);

            var tipo = new TipoSeguro
            {
                TipoVehiculoId = dto.TipoVehiculoId,
                TipoCoberturaId = dto.TipoCoberturaId
            };

            await _tipoSeguroRepository.AddAsync(tipo);
            await _tipoSeguroRepository.SaveChangesAsync();

            var creado = await _tipoSeguroRepository.GetByIdConDetalleAsync(tipo.Id);
            return ApiResponse<ListTipoSeguroDto>.Ok(MapToDto(creado!), "Tipo de seguro creado correctamente", 201);
        }

        public async Task<ApiResponse<ListTipoSeguroDto>> UpdateAsync(UpdateTipoSeguroDto dto)
        {
            var tipo = await _tipoSeguroRepository.GetByIdAsync(dto.Id);
            if (tipo is null)
                return ApiResponse<ListTipoSeguroDto>.Fail($"No existe un tipo de seguro con id {dto.Id}.", 404);

            if ((tipo.TipoVehiculoId != dto.TipoVehiculoId || tipo.TipoCoberturaId != dto.TipoCoberturaId)
                && await _tipoSeguroRepository.ExisteCombinacionAsync(dto.TipoVehiculoId, dto.TipoCoberturaId))
                return ApiResponse<ListTipoSeguroDto>.Fail("Ya existe un tipo de seguro con esa combinación de vehículo y cobertura.", 400);

            tipo.TipoVehiculoId = dto.TipoVehiculoId;
            tipo.TipoCoberturaId = dto.TipoCoberturaId;

            _tipoSeguroRepository.Update(tipo);
            await _tipoSeguroRepository.SaveChangesAsync();

            var actualizado = await _tipoSeguroRepository.GetByIdConDetalleAsync(tipo.Id);
            return ApiResponse<ListTipoSeguroDto>.Ok(MapToDto(actualizado!), "Tipo de seguro actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var tipo = await _tipoSeguroRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<bool>.Fail($"No existe un tipo de seguro con id {id}.", 404);

            _tipoSeguroRepository.Delete(tipo);
            await _tipoSeguroRepository.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Tipo de seguro eliminado correctamente");
        }

        private static ListTipoSeguroDto MapToDto(TipoSeguro tipo) => new()
        {
            Id = tipo.Id,
            TipoVehiculo = tipo.TipoVehiculo is null ? null : new ListTipoVehiculoDto
            {
                Id = tipo.TipoVehiculo.Id,
                Nombre = tipo.TipoVehiculo.Nombre
            },
            TipoCobertura = tipo.TipoCobertura is null ? null : new ListTipoCoberturaDto
            {
                Id = tipo.TipoCobertura.Id,
                Nombre = tipo.TipoCobertura.Nombre,
                Descripcion = tipo.TipoCobertura.Descripcion
            }
        };
    }
}