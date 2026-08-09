// Seguros/Controllers/Aseguradora_Controller/AseguradorasController.cs
using Application.Dtos.Aseguradora;
using Application.Dtos.Generic;
using Application.Services.Interfaces.IAseguradora_Service;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Aseguradora_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AseguradorasController : ControllerBase
    {
        private readonly IAseguradoraService _aseguradoraService;

        public AseguradorasController(IAseguradoraService aseguradoraService)
        {
            _aseguradoraService = aseguradoraService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _aseguradoraService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _aseguradoraService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAseguradoraDto dto)
        {
            var respuesta = await _aseguradoraService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateAseguradoraDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _aseguradoraService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _aseguradoraService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}