// Seguros/Controllers/Vehiculo_Controller/VehiculosController.cs
using Application.Dtos.Generic;
using Application.Dtos.Vehiculo;
using Application.Services.Interfaces.IVehiculo_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Vehiculo_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculosController : ControllerBase
    {
        private readonly IVehiculoService _vehiculoService;

        public VehiculosController(IVehiculoService vehiculoService)
        {
            _vehiculoService = vehiculoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _vehiculoService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _vehiculoService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(VehiculoCreateDto dto)
        {
            var respuesta = await _vehiculoService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, VehiculoUpdateDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _vehiculoService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _vehiculoService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}