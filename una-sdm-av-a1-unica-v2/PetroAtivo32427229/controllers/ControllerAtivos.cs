using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetroAtivo32427229.Models;
using PetroAtivo32427229.Data;  


namespace PetroAtivo32427229.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AtivosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AtivosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ativos
        [HttpGet]
        public ActionResult<IEnumerable<Ativo>> GetAtivos()
        {
            return _context.Ativos.ToList();
        }

        // GET: api/ativos/{id}
        [HttpGet("{id}")]
        public ActionResult<Ativo> GetAtivo(int id)
        {
            var ativo = _context.Ativos.Find(id);
            if (ativo == null)
            {
                return NotFound();
            }
            return ativo;
        }

        // POST: api/ativos
        [HttpPost]
        public ActionResult<Ativo> PostAtivo(Ativo ativo)
        {
            _context.Ativos.Add(ativo);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetAtivo), new { id = ativo.Id }, ativo);
        }
    }
}
