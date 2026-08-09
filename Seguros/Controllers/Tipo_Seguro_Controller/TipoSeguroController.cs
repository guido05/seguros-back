using Application.Dtos.Generic;
using Application.Dtos.Tipo_seguro;
using Application.Services.Interfaces.ITipo_Seguro_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Tipo_Seguro_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposSeguroController : ControllerBase
    {
        private readonly ITipoSeguroService _tipoSeguroService;

        public TiposSeguroController(ITipoSeguroService tipoSeguroService)
        {
            _tipoSeguroService = tipoSeguroService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _tipoSeguroService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _tipoSeguroService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTipoSeguroDto dto)
        {
            var respuesta = await _tipoSeguroService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTipoSeguroDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _tipoSeguroService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _tipoSeguroService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}