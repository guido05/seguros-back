using Application.Dtos.Generic;
using Application.Dtos.Poliza;
using Application.Services.Interfaces.IPoliza_Service;
using Domain.Entities.Poliza;
using Domain.Interfaces.Interface_Poliza;
using Domain.Interfaces.Interface_Vehiculo;

namespace Application.Services.Poliza_Service
{
    public class PolizaService : IPolizaService
    {
        private readonly IPolizaRepository _polizaRepository;
        private readonly IVehiculoRepository _vehiculoRepository;

        public PolizaService(IPolizaRepository polizaRepository, IVehiculoRepository vehiculoRepository)
        {
            _polizaRepository = polizaRepository;
            _vehiculoRepository = vehiculoRepository;
        }

        public async Task<ApiResponse<IEnumerable<PolizaDto>>> GetAllAsync()
        {
            var polizas = await _polizaRepository.GetAllConDetalleAsync();
            var dtos = polizas.Select(MapToDto);
            return ApiResponse<IEnumerable<PolizaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<PolizaDto>> GetByIdAsync(int id)
        {
            var poliza = await _polizaRepository.GetByIdConDetalleAsync(id);
            if (poliza is null)
                return ApiResponse<PolizaDto>.Fail($"No existe una póliza con id {id}.", 404);

            return ApiResponse<PolizaDto>.Ok(MapToDto(poliza));
        }

        public async Task<ApiResponse<PolizaDto>> CreateAsync(CreatePolizaDto dto)
        {
            var errorValidacion = await ValidarNegocioAsync(dto.VehiculoId, dto.ClienteId, dto.NroPoliza,
                dto.VigenciaDesde, dto.VigenciaHasta, idExcluir: null);
            if (errorValidacion is not null)
                return ApiResponse<PolizaDto>.Fail(errorValidacion.Message, errorValidacion.Code);

            var poliza = new PolizaEntity
            {
                ClienteId = dto.ClienteId,
                VehiculoId = dto.VehiculoId,
                AseguradoraId = dto.AseguradoraId,
                TipoPolizaId = dto.TipoPolizaId,
                TipoCoberturaId = dto.TipoCoberturaId,
                EstadoPolizaId = dto.EstadoPolizaId,
                NroPoliza = dto.NroPoliza,
                Prima = dto.Prima,
                SumaAsegurada = dto.SumaAsegurada,
                Franquicia = dto.Franquicia,
                ComisionAgente = dto.ComisionAgente,
                VigenciaDesde = dto.VigenciaDesde,
                VigenciaHasta = dto.VigenciaHasta
            };

            await _polizaRepository.AddAsync(poliza);
            await _polizaRepository.SaveChangesAsync();

            var creada = await _polizaRepository.GetByIdConDetalleAsync(poliza.Id);
            return ApiResponse<PolizaDto>.Ok(MapToDto(creada!), "Póliza creada correctamente", 201);
        }

        public async Task<ApiResponse<PolizaDto>> UpdateAsync(UpdatePolizaDto dto)
        {
            var poliza = await _polizaRepository.GetByIdAsync(dto.Id);
            if (poliza is null)
                return ApiResponse<PolizaDto>.Fail($"No existe una póliza con id {dto.Id}.", 404);

            var errorValidacion = await ValidarNegocioAsync(dto.VehiculoId, dto.ClienteId, dto.NroPoliza,
                dto.VigenciaDesde, dto.VigenciaHasta, idExcluir: dto.Id);
            if (errorValidacion is not null)
                return ApiResponse<PolizaDto>.Fail(errorValidacion.Message, errorValidacion.Code);

            poliza.ClienteId = dto.ClienteId;
            poliza.VehiculoId = dto.VehiculoId;
            poliza.AseguradoraId = dto.AseguradoraId;
            poliza.TipoPolizaId = dto.TipoPolizaId;
            poliza.TipoCoberturaId = dto.TipoCoberturaId;
            poliza.EstadoPolizaId = dto.EstadoPolizaId;
            poliza.NroPoliza = dto.NroPoliza;
            poliza.Prima = dto.Prima;
            poliza.SumaAsegurada = dto.SumaAsegurada;
            poliza.Franquicia = dto.Franquicia;
            poliza.ComisionAgente = dto.ComisionAgente;
            poliza.VigenciaDesde = dto.VigenciaDesde;
            poliza.VigenciaHasta = dto.VigenciaHasta;

            _polizaRepository.Update(poliza);
            await _polizaRepository.SaveChangesAsync();

            var actualizada = await _polizaRepository.GetByIdConDetalleAsync(dto.Id);
            return ApiResponse<PolizaDto>.Ok(MapToDto(actualizada!), "Póliza actualizada correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var poliza = await _polizaRepository.GetByIdAsync(id);
            if (poliza is null)
                return ApiResponse<bool>.Fail($"No existe una póliza con id {id}.", 404);

            _polizaRepository.Delete(poliza);
            await _polizaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Póliza eliminada correctamente");
        }

        // Reglas de negocio compartidas por Create y Update.
        // Devuelve null si todo está OK, o un ApiResponse<object> con el motivo del rechazo.
        private async Task<ApiResponse<object>?> ValidarNegocioAsync(
            int vehiculoId, int clienteId, string nroPoliza,
            DateTime vigenciaDesde, DateTime vigenciaHasta, int? idExcluir)
        {
            if (vigenciaHasta <= vigenciaDesde)
                return ApiResponse<object>.Fail("La vigencia hasta debe ser posterior a la vigencia desde.", 400);

            if (await _polizaRepository.ExisteNroPolizaAsync(nroPoliza, idExcluir))
                return ApiResponse<object>.Fail($"Ya existe una póliza con el número '{nroPoliza}'.", 400);

            var vehiculo = await _vehiculoRepository.GetByIdAsync(vehiculoId);
            if (vehiculo is null)
                return ApiResponse<object>.Fail($"No existe un vehículo con id {vehiculoId}.", 404);

            if (vehiculo.ClienteId != clienteId)
                return ApiResponse<object>.Fail("El vehículo indicado no pertenece al cliente seleccionado.", 400);

            return null;
        }

        private static PolizaDto MapToDto(PolizaEntity p) => new()
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            ClienteNombre = p.Cliente is null ? string.Empty : $"{p.Cliente.Nombre} {p.Cliente.Apellido}".Trim(),
            VehiculoId = p.VehiculoId,
            VehiculoPatente = p.Vehiculo?.Patente ?? string.Empty,
            AseguradoraId = p.AseguradoraId,
            AseguradoraNombre = p.Aseguradora?.Nombre ?? string.Empty,
            TipoPolizaId = p.TipoPolizaId,
            TipoPolizaNombre = p.TipoPoliza?.Nombre ?? string.Empty,
            TipoCoberturaId = p.TipoCoberturaId,
            TipoCoberturaNombre = p.TipoCobertura?.Nombre ?? string.Empty,
            EstadoPolizaId = p.EstadoPolizaId,
            EstadoPolizaNombre = p.EstadoPoliza?.Nombre ?? string.Empty,
            NroPoliza = p.NroPoliza,
            Prima = p.Prima,
            SumaAsegurada = p.SumaAsegurada,
            Franquicia = p.Franquicia,
            ComisionAgente = p.ComisionAgente,
            VigenciaDesde = p.VigenciaDesde,
            VigenciaHasta = p.VigenciaHasta
        };
    }
}