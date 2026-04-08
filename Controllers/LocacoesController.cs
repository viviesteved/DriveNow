using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DriveNow.API.Data;
using DriveNow.API.Models;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Locacao>>> Get()
        {
            return await _context.Locacoes
                .Include(l => l.Cliente)
                .Include(l => l.Veiculo)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult> Post(Locacao locacao)
        {
            var veiculo = await _context.Veiculos.FindAsync(locacao.VeiculoId);

            if (veiculo == null)
                return BadRequest("Veículo não existe");

            var ocupado = await _context.Locacoes.AnyAsync(l =>
                l.VeiculoId == locacao.VeiculoId &&
                DateTime.Now >= l.DataRetirada &&
                DateTime.Now <= l.DataDevolucao);

            if (ocupado)
                return BadRequest("Veículo indisponível");

            var dias = (locacao.DataDevolucao - locacao.DataRetirada).Days;

            locacao.ValorTotal = dias * veiculo.ValorDiaria;

            _context.Locacoes.Add(locacao);
            await _context.SaveChangesAsync();

            return Ok(locacao);
        }
    }
}