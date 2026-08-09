using Application.Dtos.Generic;
using Application.Dtos.Tipo_poliza;
using Application.Services.Interfaces.ITipo_Poliza_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Tipo_Poliza_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposPolizaController : ControllerBase
    {
        private readonly ITipoPolizaService _tipoPolizaService;

        public TiposPolizaController(ITipoPolizaService tipoPolizaService)
        {
            _tipoPolizaService = tipoPolizaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _tipoPolizaService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _tipoPolizaService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTipoPolizaDto dto)
        {
            var respuesta = await _tipoPolizaService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTipoPolizaDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _tipoPolizaService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _tipoPolizaService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}