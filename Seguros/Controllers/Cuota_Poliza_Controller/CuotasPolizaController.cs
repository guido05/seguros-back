using Application.Dtos.Cuota_poliza;
using Application.Dtos.Generic;
using Application.Services.Interfaces.ICuota_Poliza_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Cuota_Poliza_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuotasPolizaController : ControllerBase
    {
        private readonly ICuotaPolizaService _cuotaPolizaService;

        public CuotasPolizaController(ICuotaPolizaService cuotaPolizaService)
        {
            _cuotaPolizaService = cuotaPolizaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _cuotaPolizaService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _cuotaPolizaService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCuotaPolizaDto dto)
        {
            var respuesta = await _cuotaPolizaService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCuotaPolizaDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _cuotaPolizaService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _cuotaPolizaService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}