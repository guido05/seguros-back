// Application/Services/Marca_Service/MarcaService.cs
using Application.Dtos.Generic;
using Application.Dtos.Marca;
using Application.Services.Interfaces.IMarca_Service;
using Domain.Interfaces.Interface_Marca;
using Domain.Entities.Marca;

namespace Application.Services.Marca_Service
{
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository _marcaRepository;

        public MarcaService(IMarcaRepository marcaRepository)
        {
            _marcaRepository = marcaRepository;
        }

        public async Task<ApiResponse<IEnumerable<MarcaDto>>> GetAllAsync()
        {
            var marcas = await _marcaRepository.GetAllAsync();
            var dtos = marcas.Select(MapToDto);
            return ApiResponse<IEnumerable<MarcaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<MarcaDto>> GetByIdAsync(int id)
        {
            var marca = await _marcaRepository.GetByIdAsync(id);
            if (marca is null)
                return ApiResponse<MarcaDto>.Fail($"No existe una marca con id {id}.", 404);

            return ApiResponse<MarcaDto>.Ok(MapToDto(marca));
        }

        public async Task<ApiResponse<MarcaDto>> CreateAsync(CreateMarcaDto dto)
        {
            if (await _marcaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<MarcaDto>.Fail($"Ya existe una marca llamada '{dto.Nombre}'.", 400);

            var marca = new MarcaEntity { Nombre = dto.Nombre };

            await _marcaRepository.AddAsync(marca);
            await _marcaRepository.SaveChangesAsync();

            return ApiResponse<MarcaDto>.Ok(MapToDto(marca), "Marca creada correctamente", 201);
        }

        public async Task<ApiResponse<MarcaDto>> UpdateAsync(UpdateMarcaDto dto)
        {
            var marca = await _marcaRepository.GetByIdAsync(dto.Id);
            if (marca is null)
                return ApiResponse<MarcaDto>.Fail($"No existe una marca con id {dto.Id}.", 404);

            if (!string.Equals(marca.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _marcaRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<MarcaDto>.Fail($"Ya existe una marca llamada '{dto.Nombre}'.", 400);

            marca.Nombre = dto.Nombre;

            _marcaRepository.Update(marca);
            await _marcaRepository.SaveChangesAsync();

            return ApiResponse<MarcaDto>.Ok(MapToDto(marca), "Marca actualizada correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var marca = await _marcaRepository.GetByIdAsync(id);
            if (marca is null)
                return ApiResponse<bool>.Fail($"No existe una marca con id {id}.", 404);

            _marcaRepository.Delete(marca);
            await _marcaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Marca eliminada correctamente");
        }

        private static MarcaDto MapToDto(MarcaEntity marca) => new()
        {
            Id = marca.Id,
            Nombre = marca.Nombre
        };
    }
}