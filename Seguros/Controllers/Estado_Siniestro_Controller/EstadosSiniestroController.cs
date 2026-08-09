using Application.Dtos.Estado_siniestro;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IEstado_Siniestro_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Estado_Siniestro_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosSiniestroController : ControllerBase
    {
        private readonly IEstadoSiniestroService _estadoSiniestroService;

        public EstadosSiniestroController(IEstadoSiniestroService estadoSiniestroService)
        {
            _estadoSiniestroService = estadoSiniestroService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _estadoSiniestroService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _estadoSiniestroService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEstadoSiniestroDto dto)
        {
            var respuesta = await _estadoSiniestroService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEstadoSiniestroDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _estadoSiniestroService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _estadoSiniestroService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}