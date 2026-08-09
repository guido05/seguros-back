// Seguros/Controllers/Poliza_Controller/PolizasController.cs
using Application.Dtos.Generic;
using Application.Dtos.Poliza;
using Application.Services.Interfaces.IPoliza_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Poliza_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolizasController : ControllerBase
    {
        private readonly IPolizaService _polizaService;

        public PolizasController(IPolizaService polizaService)
        {
            _polizaService = polizaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _polizaService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _polizaService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePolizaDto dto)
        {
            var respuesta = await _polizaService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdatePolizaDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _polizaService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _polizaService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}