using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DailyFocus.API.Data;
using DailyFocus.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DailyFocus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetasController : ControllerBase
    {
        private readonly DailyFocusContext _context;

        public MetasController(DailyFocusContext context)
        {
            _context = context;
        }

        // GET: api/metas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Meta>>> GetMetas()
        {
            return await _context.Metas.ToListAsync();
        }

        // POST: api/metas
        [HttpPost]
        public async Task<ActionResult<Meta>> PostMeta(Meta meta)
        {
            _context.Metas.Add(meta);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMetas), new { id = meta.Id }, meta);
        }

        // PUT: api/metas/{id}/concluir
        [HttpPut("{id}/concluir")]
        public async Task<IActionResult> ConcluirMeta(int id)
        {
            var meta = await _context.Metas.FindAsync(id);
            if (meta == null) return NotFound();

            meta.Concluida = true;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/metas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMeta(int id)
        {
            var meta = await _context.Metas.FindAsync(id);
            if (meta == null) return NotFound();

            _context.Metas.Remove(meta);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
