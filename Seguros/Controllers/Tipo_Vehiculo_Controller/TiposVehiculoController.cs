using Application.Dtos.Generic;
using Application.Dtos.Tipo_vehiculo;
using Application.Services.Interfaces.ITipo_Vehiculo_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Tipo_Vehiculo_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposVehiculoController : ControllerBase
    {
        private readonly ITipoVehiculoService _tipoVehiculoService;

        public TiposVehiculoController(ITipoVehiculoService tipoVehiculoService)
        {
            _tipoVehiculoService = tipoVehiculoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _tipoVehiculoService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _tipoVehiculoService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTipoVehiculoDto dto)
        {
            var respuesta = await _tipoVehiculoService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTipoVehiculoDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _tipoVehiculoService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _tipoVehiculoService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}