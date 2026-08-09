using Application.Dtos.Generic;
using Application.Dtos.Tipo_siniestro;
using Application.Services.Interfaces.ITipo_Siniestro_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Tipo_Siniestro_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposSiniestroController : ControllerBase
    {
        private readonly ITipoSiniestroService _tipoSiniestroService;

        public TiposSiniestroController(ITipoSiniestroService tipoSiniestroService)
        {
            _tipoSiniestroService = tipoSiniestroService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _tipoSiniestroService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _tipoSiniestroService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTipoSiniestroDto dto)
        {
            var respuesta = await _tipoSiniestroService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTipoSiniestroDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _tipoSiniestroService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _tipoSiniestroService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}