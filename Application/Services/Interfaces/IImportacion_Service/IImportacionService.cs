using Application.Dtos.Generic;
using Application.Dtos.Importacion;

namespace Application.Services.Interfaces.IImportacion_Service
{
    public interface IImportacionService
    {
        Task<ApiResponse<ImportacionResultadoDto>> ImportarMarcasYModelosAsync();
    }
}