using Application.Dtos.Generic;
using Application.Dtos.Tipo_cobertura;
using Application.Services.Interfaces.ITipo_Cobertura_Service;
using Domain.Entities.Tipo_cobertura;
using Domain.Interfaces.Interface_Tipo_Cobertura;

namespace Application.Services.Tipo_Cobertura_Service
{
    public class TipoCoberturaService : ITipoCoberturaService
    {
        private readonly ITipoCoberturaRepository _tipoCoberturaRepository;

        public TipoCoberturaService(ITipoCoberturaRepository tipoCoberturaRepository)
        {
            _tipoCoberturaRepository = tipoCoberturaRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListTipoCoberturaDto>>> GetAllAsync()
        {
            var tipos = await _tipoCoberturaRepository.GetAllAsync();
            var dtos = tipos.Select(MapToDto);
            return ApiResponse<IEnumerable<ListTipoCoberturaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListTipoCoberturaDto>> GetByIdAsync(int id)
        {
            var tipo = await _tipoCoberturaRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<ListTipoCoberturaDto>.Fail($"No existe un tipo de cobertura con id {id}.", 404);

            return ApiResponse<ListTipoCoberturaDto>.Ok(MapToDto(tipo));
        }

        public async Task<ApiResponse<ListTipoCoberturaDto>> CreateAsync(CreateTipoCoberturaDto dto)
        {
            if (await _tipoCoberturaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoCoberturaDto>.Fail($"Ya existe un tipo de cobertura llamado '{dto.Nombre}'.", 400);

            var tipo = new TipoCobertura
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _tipoCoberturaRepository.AddAsync(tipo);
            await _tipoCoberturaRepository.SaveChangesAsync();

            return ApiResponse<ListTipoCoberturaDto>.Ok(MapToDto(tipo), "Tipo de cobertura creado correctamente", 201);
        }

        public async Task<ApiResponse<ListTipoCoberturaDto>> UpdateAsync(UpdateTipoCoberturaDto dto)
        {
            var tipo = await _tipoCoberturaRepository.GetByIdAsync(dto.Id);
            if (tipo is null)
                return ApiResponse<ListTipoCoberturaDto>.Fail($"No existe un tipo de cobertura con id {dto.Id}.", 404);

            if (!string.Equals(tipo.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _tipoCoberturaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListTipoCoberturaDto>.Fail($"Ya existe un tipo de cobertura llamado '{dto.Nombre}'.", 400);

            tipo.Nombre = dto.Nombre;
            tipo.Descripcion = dto.Descripcion;

            _tipoCoberturaRepository.Update(tipo);
            await _tipoCoberturaRepository.SaveChangesAsync();

            return ApiResponse<ListTipoCoberturaDto>.Ok(MapToDto(tipo), "Tipo de cobertura actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var tipo = await _tipoCoberturaRepository.GetByIdAsync(id);
            if (tipo is null)
                return ApiResponse<bool>.Fail($"No existe un tipo de cobertura con id {id}.", 404);

            _tipoCoberturaRepository.Delete(tipo);
            await _tipoCoberturaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Tipo de cobertura eliminado correctamente");
        }

        private static ListTipoCoberturaDto MapToDto(TipoCobertura tipo) => new()
        {
            Id = tipo.Id,
            Nombre = tipo.Nombre,
            Descripcion = tipo.Descripcion
        };
    }
}