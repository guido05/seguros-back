using Application.Dtos.Cliente;
using Application.Dtos.Generic;
using Application.Services.Interfaces.ICliente_Interface;
using Microsoft.AspNetCore.Mvc;

namespace Seguros.Controllers.Cliente_Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // GET: api/clientes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var respuesta = await _clienteService.GetAllAsync();
            return StatusCode(respuesta.Code, respuesta);
        }

        // GET: api/clientes/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var respuesta = await _clienteService.GetByIdAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateClienteDto dto)
        {
            var respuesta = await _clienteService.CreateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateClienteDto dto)
        {
            if (id != dto.Id)
                return StatusCode(400, ApiResponse<object>.Fail("El id de la ruta no coincide con el id del cuerpo."));

            var respuesta = await _clienteService.UpdateAsync(dto);
            return StatusCode(respuesta.Code, respuesta);
        }

        // DELETE: api/clientes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var respuesta = await _clienteService.DeleteAsync(id);
            return StatusCode(respuesta.Code, respuesta);
        }
    }
}