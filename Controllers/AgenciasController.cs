using DriveNow.API.Data;
using DriveNow.API.Models;
using DriveNow.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgenciaController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ViaCepService _viacepService;

        public AgenciaController(AppDbContext context, ViaCepService viacepService)
        {
            _context = context;
            _viacepService = viacepService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agencia>>> GetAgencias()
        {
            var agencia = await _context.Agencias.ToListAsync();
            return agencia;
        }

        [HttpPost]
        public async Task<IActionResult> PostAgencia(Agencia agencia)
        {
            var endereco = await _viacepService.BuscarEnderecoAsync(agencia.Cep);

            if (endereco != null)
            {
                agencia.Logradouro = endereco.logradouro;
                agencia.Bairro = endereco.bairro;
                agencia.Localidade = endereco.localidade;
                agencia.Uf = endereco.uf;
            }

            _context.Agencias.Add(agencia);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAgencias), new { id = agencia.Id }, agencia);

        }

        [HttpPut]
        public IActionResult EditAgencia(Agencia agencia)
        {

            var agenciaExistente = _context.Agencias.Find(agencia.Id);
            if (agenciaExistente == null)
                return NotFound();

            agenciaExistente.NomeFantasia = agencia.NomeFantasia;

            if (agenciaExistente == null)
            {
                return BadRequest("CEP inválido ou não encontrado.");
            }
            else
            {

                agencia.Logradouro = agenciaExistente.Logradouro;
                agencia.Bairro = agenciaExistente.Bairro;
                agencia.Localidade = agenciaExistente.Localidade;
                agencia.Uf = agenciaExistente.Uf;

            }

            _context.Agencias.Update(agenciaExistente);
            _context.SaveChanges();

            return Ok(agenciaExistente);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteConsultorio(int id)
        {
            var agencia = _context.Agencias.Find(id);
            if (agencia == null)
                return NotFound();

            _context.Agencias.Remove(agencia);
            _context.SaveChanges();

            return NoContent();
        }

    }

}