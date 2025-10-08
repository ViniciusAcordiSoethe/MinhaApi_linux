using Microsoft.AspNetCore.Mvc;
using MinhaAPI.Data;    
using MinhaAPI.Models;

namespace MinhaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BolosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BolosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Bolos.ToList());
        }

        [HttpPost]
        public IActionResult Create(Bolo bolo)
        {
            _context.Bolos.Add(bolo);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetAll), bolo);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Bolo bolo)
        {
            var existingBolo = _context.Bolos.Find(id);
            if (existingBolo == null)
            {
                return NotFound();
            }
            existingBolo.Nome = bolo.Nome;
            existingBolo.Sabor = bolo.Sabor;
            existingBolo.Preco = bolo.Preco;
            _context.SaveChanges();
            return Ok(new { Bolo = existingBolo, Mensagem = "Bolo atualizado com sucesso!" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var bolo = _context.Bolos.Find(id);
            if (bolo == null)
            {
                return NotFound();
            }
            _context.Bolos.Remove(bolo);
            _context.SaveChanges();
            return Ok(new { Mensagem = "Bolo deletado com sucesso!" });
        }
    }
}