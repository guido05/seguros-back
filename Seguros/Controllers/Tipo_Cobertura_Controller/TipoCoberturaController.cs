using Application.Dtos.Generic;
using Application.Dtos.Tipo_cobertura;
using Application.Services.Interfaces.ITipo_Cobertura_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Tipo_Cobertura_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposCoberturaController : ControllerBase
    {
        private readonly ITipoCoberturaService _tipoCoberturaService;

        public TiposCoberturaController(ITipoCoberturaService tipoCoberturaService)
        {
            _tipoCoberturaService = tipoCoberturaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _tipoCoberturaService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _tipoCoberturaService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTipoCoberturaDto dto)
        {
            var respuesta = await _tipoCoberturaService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTipoCoberturaDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _tipoCoberturaService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _tipoCoberturaService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}