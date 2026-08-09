using Application.Dtos.Cuota_poliza;
using Application.Services.Interfaces.Generic;

namespace Application.Services.Interfaces.ICuota_Poliza_Service
{
    public interface ICuotaPolizaService : IGenericService<CuotaPolizaDto, CreateCuotaPolizaDto, UpdateCuotaPolizaDto>
    {
    }
}