// Application/Services/Modelo_Service/ModeloService.cs
using Application.Dtos.Generic;
using Application.Dtos.Marca;
using Application.Dtos.Modelo;
using Application.Services.Interfaces.IModelo_Service;
using Domain.Interfaces.Interface_Modelo;
using Domain.Entities.Modelo;

namespace Application.Services.Modelo_Service
{
    public class ModeloService : IModeloService
    {
        private readonly IModeloRepository _modeloRepository;

        public ModeloService(IModeloRepository modeloRepository)
        {
            _modeloRepository = modeloRepository;
        }

        public async Task<ApiResponse<IEnumerable<ModeloDto>>> GetAllAsync()
        {
            var modelos = await _modeloRepository.GetAllConMarcaAsync();
            var dtos = modelos.Select(MapToDto);
            return ApiResponse<IEnumerable<ModeloDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<ModeloDto>> GetByIdAsync(int id)
        {
            var modelo = await _modeloRepository.GetByIdConMarcaAsync(id);
            if (modelo is null)
                return ApiResponse<ModeloDto>.Fail($"No existe un modelo con id {id}.", 404);

            return ApiResponse<ModeloDto>.Ok(MapToDto(modelo));
        }

        public async Task<ApiResponse<ModeloDto>> CreateAsync(CreateModeloDto dto)
        {
            if (await _modeloRepository.ExisteCombinacionAsync(dto.MarcaId, dto.Nombre))
                return ApiResponse<ModeloDto>.Fail($"Ya existe un modelo llamado '{dto.Nombre}' para esta marca.", 400);

            var modelo = new ModeloEntity
            {
                MarcaId = dto.MarcaId,
                Nombre = dto.Nombre
            };

            await _modeloRepository.AddAsync(modelo);
            await _modeloRepository.SaveChangesAsync();

            var creado = await _modeloRepository.GetByIdConMarcaAsync(modelo.Id);
            return ApiResponse<ModeloDto>.Ok(MapToDto(creado!), "Modelo creado correctamente", 201);
        }

        public async Task<ApiResponse<ModeloDto>> UpdateAsync(UpdateModeloDto dto)
        {
            var modelo = await _modeloRepository.GetByIdAsync(dto.Id);
            if (modelo is null)
                return ApiResponse<ModeloDto>.Fail($"No existe un modelo con id {dto.Id}.", 404);

            if ((modelo.MarcaId != dto.MarcaId || !string.Equals(modelo.Nombre, dto.Nombre, StringComparison.Ordinal))
                && await _modeloRepository.ExisteCombinacionAsync(dto.MarcaId, dto.Nombre))
                return ApiResponse<ModeloDto>.Fail($"Ya existe un modelo llamado '{dto.Nombre}' para esta marca.", 400);

            modelo.MarcaId = dto.MarcaId;
            modelo.Nombre = dto.Nombre;

            _modeloRepository.Update(modelo);
            await _modeloRepository.SaveChangesAsync();

            var actualizado = await _modeloRepository.GetByIdConMarcaAsync(modelo.Id);
            return ApiResponse<ModeloDto>.Ok(MapToDto(actualizado!), "Modelo actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var modelo = await _modeloRepository.GetByIdAsync(id);
            if (modelo is null)
                return ApiResponse<bool>.Fail($"No existe un modelo con id {id}.", 404);

            _modeloRepository.Delete(modelo);
            await _modeloRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Modelo eliminado correctamente");
        }

        private static ModeloDto MapToDto(ModeloEntity modelo) => new()
        {
            Id = modelo.Id,
            Nombre = modelo.Nombre,
            Marca = modelo.Marca is null ? null : new MarcaDto
            {
                Id = modelo.Marca.Id,
                Nombre = modelo.Marca.Nombre
            }
        };
    }
}