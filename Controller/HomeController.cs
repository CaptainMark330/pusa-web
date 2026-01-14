using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PusaWeb.Data;
using PusaWeb.Models;

namespace PusaWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PusaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PusaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pusa>>> GetAll()
        {
            return await _context.MgaPusa.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pusa>> Get(int id)
        {
            var pusa = await _context.MgaPusa.FindAsync(id);
            if (pusa == null) return NotFound();
            return pusa;
        }

        [HttpPost]
        public async Task<ActionResult<Pusa>> Create(Pusa pusa)
        {
            _context.MgaPusa.Add(pusa);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = pusa.CatId }, pusa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Pusa pusa)
        {
            if (id != pusa.CatId) return BadRequest();

            _context.Entry(pusa).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pusa = await _context.MgaPusa.FindAsync(id);
            if (pusa == null) return NotFound();

            _context.MgaPusa.Remove(pusa);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
