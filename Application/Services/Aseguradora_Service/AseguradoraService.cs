// Application/Services/Aseguradora_Service/AseguradoraService.cs
using Application.Dtos.Aseguradora;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IAseguradora_Service;
using Domain.Entities.Aseguradora;
using Domain.Interfaces.Interface_Aseguradora;

namespace Application.Services.Aseguradora_Service
{
    public class AseguradoraService : IAseguradoraService
    {
        private readonly IAseguradoraRepository _aseguradoraRepository;

        public AseguradoraService(IAseguradoraRepository aseguradoraRepository)
        {
            _aseguradoraRepository = aseguradoraRepository;
        }

        public async Task<ApiResponse<IEnumerable<ListAseguradoraDto>>> GetAllAsync()
        {
            var aseguradoras = await _aseguradoraRepository.GetAllAsync();
            var dtos = aseguradoras.Select(MapToDto);
            return ApiResponse<IEnumerable<ListAseguradoraDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ListAseguradoraDto>> GetByIdAsync(int id)
        {
            var aseguradora = await _aseguradoraRepository.GetByIdAsync(id);
            if (aseguradora is null)
                return ApiResponse<ListAseguradoraDto>.Fail($"No existe una aseguradora con id {id}.", 404);

            return ApiResponse<ListAseguradoraDto>.Ok(MapToDto(aseguradora));
        }

        public async Task<ApiResponse<ListAseguradoraDto>> CreateAsync(CreateAseguradoraDto dto)
        {
            if (await _aseguradoraRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListAseguradoraDto>.Fail($"Ya existe una aseguradora llamada '{dto.Nombre}'.", 400);

            var aseguradora = new AseguradoraEntity
            {
                Nombre = dto.Nombre,
                ContactoComercial = dto.ContactoComercial,
                Telefono = dto.Telefono,
                Email = dto.Email
            };

            await _aseguradoraRepository.AddAsync(aseguradora);
            await _aseguradoraRepository.SaveChangesAsync();

            return ApiResponse<ListAseguradoraDto>.Ok(MapToDto(aseguradora), "Aseguradora creada correctamente", 201);
        }

        public async Task<ApiResponse<ListAseguradoraDto>> UpdateAsync(UpdateAseguradoraDto dto)
        {
            var aseguradora = await _aseguradoraRepository.GetByIdAsync(dto.Id);
            if (aseguradora is null)
                return ApiResponse<ListAseguradoraDto>.Fail($"No existe una aseguradora con id {dto.Id}.", 404);

            if (!string.Equals(aseguradora.Nombre, dto.Nombre, StringComparison.Ordinal)
                && await _aseguradoraRepository.ExisteNombreAsync(dto.Nombre))
                return ApiResponse<ListAseguradoraDto>.Fail($"Ya existe una aseguradora llamada '{dto.Nombre}'.", 400);

            aseguradora.Nombre = dto.Nombre;
            aseguradora.ContactoComercial = dto.ContactoComercial;
            aseguradora.Telefono = dto.Telefono;
            aseguradora.Email = dto.Email;

            _aseguradoraRepository.Update(aseguradora);
            await _aseguradoraRepository.SaveChangesAsync();

            return ApiResponse<ListAseguradoraDto>.Ok(MapToDto(aseguradora), "Aseguradora actualizada correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var aseguradora = await _aseguradoraRepository.GetByIdAsync(id);
            if (aseguradora is null)
                return ApiResponse<bool>.Fail($"No existe una aseguradora con id {id}.", 404);

            _aseguradoraRepository.Delete(aseguradora);
            await _aseguradoraRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Aseguradora eliminada correctamente");
        }

        private static ListAseguradoraDto MapToDto(AseguradoraEntity aseguradora) => new()
        {
            Id = aseguradora.Id,
            Nombre = aseguradora.Nombre,
            ContactoComercial = aseguradora.ContactoComercial,
            Telefono = aseguradora.Telefono,
            Email = aseguradora.Email
        };
    }
}