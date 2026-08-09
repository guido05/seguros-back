using Application.Dtos.Generic;
using Application.Dtos.Siniestro;
using Application.Services.Interfaces.ISiniestro_Service;
using Domain.Entities.Siniestro;
using Domain.Interfaces.Interface_Poliza;
using Domain.Interfaces.Interface_Siniestro;

namespace Application.Services.Siniestro_Service
{
    public class SiniestroService : ISiniestroService
    {
        private readonly ISiniestroRepository _siniestroRepository;
        private readonly IPolizaRepository _polizaRepository;

        public SiniestroService(ISiniestroRepository siniestroRepository, IPolizaRepository polizaRepository)
        {
            _siniestroRepository = siniestroRepository;
            _polizaRepository = polizaRepository;
        }

        public async Task<ApiResponse<IEnumerable<SiniestroDto>>> GetAllAsync()
        {
            var siniestros = await _siniestroRepository.GetAllConDetalleAsync();
            var dtos = siniestros.Select(MapToDto);
            return ApiResponse<IEnumerable<SiniestroDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<SiniestroDto>> GetByIdAsync(int id)
        {
            var siniestro = await _siniestroRepository.GetByIdConDetalleAsync(id);
            if (siniestro is null)
                return ApiResponse<SiniestroDto>.Fail($"No existe un siniestro con id {id}.", 404);

            return ApiResponse<SiniestroDto>.Ok(MapToDto(siniestro));
        }

        public async Task<ApiResponse<SiniestroDto>> CreateAsync(CreateSiniestroDto dto)
        {
            var errorValidacion = await ValidarNegocioAsync(dto.PolizaId, dto.FechaDenuncia,
                dto.NroExpediente, dto.MontoLiquidado, idExcluir: null);
            if (errorValidacion is not null)
                return ApiResponse<SiniestroDto>.Fail(errorValidacion.Message, errorValidacion.Code);

            var siniestro = new SiniestroEntity
            {
                PolizaId = dto.PolizaId,
                TipoSiniestroId = dto.TipoSiniestroId,
                EstadoSiniestroId = dto.EstadoSiniestroId,
                Descripcion = dto.Descripcion,
                FechaDenuncia = dto.FechaDenuncia,
                NroExpediente = dto.NroExpediente,
                MontoLiquidado = dto.MontoLiquidado
            };

            await _siniestroRepository.AddAsync(siniestro);
            await _siniestroRepository.SaveChangesAsync();

            var creado = await _siniestroRepository.GetByIdConDetalleAsync(siniestro.Id);
            return ApiResponse<SiniestroDto>.Ok(MapToDto(creado!), "Siniestro creado correctamente", 201);
        }

        public async Task<ApiResponse<SiniestroDto>> UpdateAsync(UpdateSiniestroDto dto)
        {
            var siniestro = await _siniestroRepository.GetByIdAsync(dto.Id);
            if (siniestro is null)
                return ApiResponse<SiniestroDto>.Fail($"No existe un siniestro con id {dto.Id}.", 404);

            var errorValidacion = await ValidarNegocioAsync(dto.PolizaId, dto.FechaDenuncia,
                dto.NroExpediente, dto.MontoLiquidado, idExcluir: dto.Id);
            if (errorValidacion is not null)
                return ApiResponse<SiniestroDto>.Fail(errorValidacion.Message, errorValidacion.Code);

            siniestro.PolizaId = dto.PolizaId;
            siniestro.TipoSiniestroId = dto.TipoSiniestroId;
            siniestro.EstadoSiniestroId = dto.EstadoSiniestroId;
            siniestro.Descripcion = dto.Descripcion;
            siniestro.FechaDenuncia = dto.FechaDenuncia;
            siniestro.NroExpediente = dto.NroExpediente;
            siniestro.MontoLiquidado = dto.MontoLiquidado;

            _siniestroRepository.Update(siniestro);
            await _siniestroRepository.SaveChangesAsync();

            var actualizado = await _siniestroRepository.GetByIdConDetalleAsync(dto.Id);
            return ApiResponse<SiniestroDto>.Ok(MapToDto(actualizado!), "Siniestro actualizado correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var siniestro = await _siniestroRepository.GetByIdAsync(id);
            if (siniestro is null)
                return ApiResponse<bool>.Fail($"No existe un siniestro con id {id}.", 404);

            _siniestroRepository.Delete(siniestro);
            await _siniestroRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Siniestro eliminado correctamente");
        }

        // Reglas de negocio compartidas por Create y Update.
        // Devuelve null si todo está OK, o un ApiResponse<object> con el motivo del rechazo.
        private async Task<ApiResponse<object>?> ValidarNegocioAsync(
            int polizaId, DateTime fechaDenuncia, string? nroExpediente, decimal? montoLiquidado, int? idExcluir)
        {
            var poliza = await _polizaRepository.GetByIdAsync(polizaId);
            if (poliza is null)
                return ApiResponse<object>.Fail($"No existe una póliza con id {polizaId}.", 404);

            if (fechaDenuncia.Date > DateTime.Today)
                return ApiResponse<object>.Fail("La fecha de denuncia no puede ser futura.", 400);

            if (!string.IsNullOrWhiteSpace(nroExpediente)
                && await _siniestroRepository.ExisteNroExpedienteAsync(nroExpediente, idExcluir))
                return ApiResponse<object>.Fail($"Ya existe un siniestro con el número de expediente '{nroExpediente}'.", 400);

            if (montoLiquidado.HasValue && montoLiquidado.Value < 0)
                return ApiResponse<object>.Fail("El monto liquidado no puede ser negativo.", 400);

            return null;
        }

        private static SiniestroDto MapToDto(SiniestroEntity s) => new()
        {
            Id = s.Id,
            PolizaId = s.PolizaId,
            PolizaNroPoliza = s.Poliza?.NroPoliza ?? string.Empty,
            TipoSiniestroId = s.TipoSiniestroId,
            TipoSiniestroNombre = s.TipoSiniestro?.Nombre ?? string.Empty,
            EstadoSiniestroId = s.EstadoSiniestroId,
            EstadoSiniestroNombre = s.EstadoSiniestro?.Nombre ?? string.Empty,
            Descripcion = s.Descripcion,
            FechaDenuncia = s.FechaDenuncia,
            NroExpediente = s.NroExpediente,
            MontoLiquidado = s.MontoLiquidado
        };
    }
}