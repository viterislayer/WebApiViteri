using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TuProyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Mantenimientocontroller : ControllerBase
    {
        private readonly AppDbContext _context;

        public Mantenimientocontroller(AppDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MantenimientoAvion>>> GetMantenimiento()
        {
            return await _context.Mantenimientos.ToListAsync();
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<MantenimientoAvion>> PostMantenimiento(MantenimientoAvion mantenimiento)
        {
            _context.Mantenimientos.Add(mantenimiento);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMantenimiento), new { id = mantenimiento.id_mantenimiento }, mantenimiento);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMantenimiento(int id, MantenimientoAvion mantenimiento)
        {
            if (id != mantenimiento.id_mantenimiento) return BadRequest();

            _context.Entry(mantenimiento).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMantenimiento(int id)
        {
            var mantenimiento = await _context.Mantenimientos.FindAsync(id);
            if (mantenimiento == null) return NotFound();

            _context.Mantenimientos.Remove(mantenimiento);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}