using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VeiculosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Post(Veiculo veiculo)
        {
            _context.Veiculos.Add(veiculo);
            _context.SaveChanges();

            return Ok(veiculo);
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Veiculos.ToList());
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, Veiculo veiculo)
        {
            if (id != veiculo.Id)
                return BadRequest();

            var existente = await _context.Veiculos.FindAsync(id);

            if (existente == null)
                return NotFound();

            var placaExiste = await _context.Veiculos
                .AnyAsync(v => v.Placa == veiculo.Placa && v.Id != id);

            if (placaExiste)
                return BadRequest("Já existe outro veículo com essa placa.");

            existente.Modelo = veiculo.Modelo;
            existente.Placa = veiculo.Placa;
            existente.ValorDiaria = veiculo.ValorDiaria;
            existente.AgenciaId = veiculo.AgenciaId;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}