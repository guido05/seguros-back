using Application.Dtos.Generic;
using Application.Dtos.Siniestro;
using Application.Services.Interfaces.ISiniestro_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Siniestro_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class SiniestrosController : ControllerBase
    {
        private readonly ISiniestroService _siniestroService;

        public SiniestrosController(ISiniestroService siniestroService)
        {
            _siniestroService = siniestroService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _siniestroService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _siniestroService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSiniestroDto dto)
        {
            var respuesta = await _siniestroService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateSiniestroDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _siniestroService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _siniestroService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}