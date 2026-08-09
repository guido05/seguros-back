using Application.Dtos.Estado_poliza;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IEstado_Poliza;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Estado_Poliza_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosPolizaController : ControllerBase
    {
        private readonly IEstadoPolizaService _estadoPolizaService;

        public EstadosPolizaController(IEstadoPolizaService estadoPolizaService)
        {
            _estadoPolizaService = estadoPolizaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _estadoPolizaService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _estadoPolizaService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEstadoPolizaDto dto)
        {
            var respuesta = await _estadoPolizaService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEstadoPolizaDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _estadoPolizaService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _estadoPolizaService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}