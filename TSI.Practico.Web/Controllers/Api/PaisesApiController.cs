using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Data;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaisesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaisesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PaisesApi
        // Retorna todos los países de la DB
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pais>>> GetPaises()
        {
            return await _context.Paises
                .Include(p => p.Confederacion)
                .ToListAsync();
        }
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Pais>>> BuscarPaises([FromQuery] string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) return await GetPaises();

            // Forzamos a minúsculas en ambos lados para asegurar el match
            return await _context.Paises
                .Include(p => p.Confederacion)
                .Where(p => p.Nombre.ToLower().Contains(nombre.ToLower()))
                .ToListAsync();
        }


        // GET: api/PaisesApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pais>> GetPais(int id)
        {
            // Cambiamos FindAsync por FirstOrDefault para poder usar Include
            var pais = await _context.Paises
                .Include(p => p.Confederacion)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pais == null) return NotFound();

            return pais;
        }
        // 3. POST: api/PaisesApi
        [HttpPost]
        public async Task<ActionResult<Pais>> PostPais(Pais pais)
        {
            pais.Id = 0;
            _context.Paises.Add(pais);
            await _context.SaveChangesAsync();

            // Aquí usamos GetPais (en singular) que es el método de arriba
            return CreatedAtAction(nameof(GetPais), new { id = pais.Id }, pais);
        }

        // PUT: api/PaisesApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPais(int id, Pais pais)
        {
            if (id != pais.Id)
            {
                return BadRequest(); // Error 400
            }

            _context.Entry(pais).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Paises.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent(); // Éxito 204
        }

        // DELETE: api/PaisesApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePais(int id)
        {
            var pais = await _context.Paises.FindAsync(id);
            if (pais == null)
            {
                return NotFound();
            }

            _context.Paises.Remove(pais);
            await _context.SaveChangesAsync();

            return NoContent(); // Éxito 204
        }
    }
}