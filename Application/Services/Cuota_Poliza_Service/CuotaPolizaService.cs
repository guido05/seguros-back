using Application.Dtos.Cuota_poliza;
using Application.Dtos.Generic;
using Application.Services.Interfaces.ICuota_Poliza_Service;
using Domain.Entities.Cuota_poliza;
using Domain.Interfaces.Interface_Cuota_Poliza;
using Domain.Interfaces.Interface_Poliza;

namespace Application.Services.Cuota_Poliza_Service
{
    public class CuotaPolizaService : ICuotaPolizaService
    {
        private readonly ICuotaPolizaRepository _cuotaPolizaRepository;
        private readonly IPolizaRepository _polizaRepository;

        public CuotaPolizaService(ICuotaPolizaRepository cuotaPolizaRepository, IPolizaRepository polizaRepository)
        {
            _cuotaPolizaRepository = cuotaPolizaRepository;
            _polizaRepository = polizaRepository;
        }

        public async Task<ApiResponse<IEnumerable<CuotaPolizaDto>>> GetAllAsync()
        {
            var cuotas = await _cuotaPolizaRepository.GetAllConDetalleAsync();
            var dtos = cuotas.Select(MapToDto);
            return ApiResponse<IEnumerable<CuotaPolizaDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<CuotaPolizaDto>> GetByIdAsync(int id)
        {
            var cuota = await _cuotaPolizaRepository.GetByIdConDetalleAsync(id);
            if (cuota is null)
                return ApiResponse<CuotaPolizaDto>.Fail($"No existe una cuota con id {id}.", 404);

            return ApiResponse<CuotaPolizaDto>.Ok(MapToDto(cuota));
        }

        public async Task<ApiResponse<CuotaPolizaDto>> CreateAsync(CreateCuotaPolizaDto dto)
        {
            if (dto.Monto <= 0)
                return ApiResponse<CuotaPolizaDto>.Fail("El monto de la cuota debe ser mayor a cero.", 400);

            var poliza = await _polizaRepository.GetByIdAsync(dto.PolizaId);
            if (poliza is null)
                return ApiResponse<CuotaPolizaDto>.Fail($"No existe una póliza con id {dto.PolizaId}.", 404);

            if (await _cuotaPolizaRepository.ExisteNroCuotaAsync(dto.PolizaId, dto.NroCuota))
                return ApiResponse<CuotaPolizaDto>.Fail($"Ya existe la cuota número {dto.NroCuota} para esta póliza.", 400);

            var cuota = new CuotaPolizaEntity
            {
                PolizaId = dto.PolizaId,
                EstadoCuotaId = dto.EstadoCuotaId,
                NroCuota = dto.NroCuota,
                Monto = dto.Monto,
                FechaVencimiento = dto.FechaVencimiento,
                FechaPago = dto.FechaPago
            };

            await _cuotaPolizaRepository.AddAsync(cuota);
            await _cuotaPolizaRepository.SaveChangesAsync();

            var creada = await _cuotaPolizaRepository.GetByIdConDetalleAsync(cuota.Id);
            return ApiResponse<CuotaPolizaDto>.Ok(MapToDto(creada!), "Cuota creada correctamente", 201);
        }

        public async Task<ApiResponse<CuotaPolizaDto>> UpdateAsync(UpdateCuotaPolizaDto dto)
        {
            var cuota = await _cuotaPolizaRepository.GetByIdAsync(dto.Id);
            if (cuota is null)
                return ApiResponse<CuotaPolizaDto>.Fail($"No existe una cuota con id {dto.Id}.", 404);

            if (dto.Monto <= 0)
                return ApiResponse<CuotaPolizaDto>.Fail("El monto de la cuota debe ser mayor a cero.", 400);

            var poliza = await _polizaRepository.GetByIdAsync(dto.PolizaId);
            if (poliza is null)
                return ApiResponse<CuotaPolizaDto>.Fail($"No existe una póliza con id {dto.PolizaId}.", 404);

            if (await _cuotaPolizaRepository.ExisteNroCuotaAsync(dto.PolizaId, dto.NroCuota, dto.Id))
                return ApiResponse<CuotaPolizaDto>.Fail($"Ya existe la cuota número {dto.NroCuota} para esta póliza.", 400);

            cuota.PolizaId = dto.PolizaId;
            cuota.EstadoCuotaId = dto.EstadoCuotaId;
            cuota.NroCuota = dto.NroCuota;
            cuota.Monto = dto.Monto;
            cuota.FechaVencimiento = dto.FechaVencimiento;
            cuota.FechaPago = dto.FechaPago;

            _cuotaPolizaRepository.Update(cuota);
            await _cuotaPolizaRepository.SaveChangesAsync();

            var actualizada = await _cuotaPolizaRepository.GetByIdConDetalleAsync(dto.Id);
            return ApiResponse<CuotaPolizaDto>.Ok(MapToDto(actualizada!), "Cuota actualizada correctamente");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var cuota = await _cuotaPolizaRepository.GetByIdAsync(id);
            if (cuota is null)
                return ApiResponse<bool>.Fail($"No existe una cuota con id {id}.", 404);

            _cuotaPolizaRepository.Delete(cuota);
            await _cuotaPolizaRepository.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Cuota eliminada correctamente");
        }

        private static CuotaPolizaDto MapToDto(CuotaPolizaEntity c) => new()
        {
            Id = c.Id,
            PolizaId = c.PolizaId,
            PolizaNroPoliza = c.Poliza?.NroPoliza ?? string.Empty,
            EstadoCuotaId = c.EstadoCuotaId,
            EstadoCuotaNombre = c.EstadoCuota?.Nombre ?? string.Empty,
            NroCuota = c.NroCuota,
            Monto = c.Monto,
            FechaVencimiento = c.FechaVencimiento,
            FechaPago = c.FechaPago
        };
    }
}