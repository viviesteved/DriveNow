using DriveNow.API.Data;
using DriveNow.API.Models;
using DriveNow.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ClienteService _clienteService;

        public ClientesController(AppDbContext context)
        {
            _context = context;
            _clienteService = new ClienteService();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetCliente()
        {
            var clientes = await Task.Run(() => _context.Clientes.ToList());
            return Ok(clientes);
        }

        [HttpPost]
        public IActionResult CreateCliente(Cliente cliente)
        {
            var erros = _clienteService.ValidarCliente(cliente);
            if (erros.Count > 0)
                return BadRequest(erros);
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            return CreatedAtAction(nameof(CreateCliente), new { id = cliente.Id }, cliente);
        }

        [HttpPut]
        public IActionResult EditCliente(Cliente cliente)
        {
            var erros = _clienteService.ValidarCliente(cliente);
            if (erros.Count > 0)
                return BadRequest(erros);

            var ClienteExistente = _context.Clientes.Find(cliente.Id);
            if (ClienteExistente == null)
                return NotFound();

            ClienteExistente.Nome = cliente.Nome;

            _context.Clientes.Update(ClienteExistente);
            _context.SaveChanges();

            return Ok(ClienteExistente);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCliente(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null)
                return NotFound();

            _context.Clientes.Remove(cliente);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpGet("{id}")]
        public IActionResult BuscarCliente(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }
    }
}