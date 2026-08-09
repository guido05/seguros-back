using Application.Services.Interfaces.IImportacion_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Importacion_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportacionController : ControllerBase
    {
        private readonly IImportacionService _importacionService;

        public ImportacionController(IImportacionService importacionService)
        {
            _importacionService = importacionService;
        }

        [HttpPost("marcas-modelos")]
        public async Task<IActionResult> ImportarMarcasYModelos()
        {
            var respuesta = await _importacionService.ImportarMarcasYModelosAsync();
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}