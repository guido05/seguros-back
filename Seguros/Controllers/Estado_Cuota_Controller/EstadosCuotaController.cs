using Application.Dtos.Estado_cuota;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IEstado_Cuota;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Estado_Cuota_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosCuotaController : ControllerBase
    {
        private readonly IEstadoCuotaService _estadoCuotaService;

        public EstadosCuotaController(IEstadoCuotaService estadoCuotaService)
        {
            _estadoCuotaService = estadoCuotaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _estadoCuotaService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _estadoCuotaService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEstadoCuotaDto dto)
        {
            var respuesta = await _estadoCuotaService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEstadoCuotaDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _estadoCuotaService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _estadoCuotaService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}