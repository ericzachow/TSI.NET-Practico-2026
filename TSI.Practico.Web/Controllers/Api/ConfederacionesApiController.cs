using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Data;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class ConfederacionesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ConfederacionesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/ConfederacionesApi
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Confederacion>>> GetConfederaciones()
    {
        return await _context.Confederaciones.ToListAsync();
    }

    // GET: api/ConfederacionesApi/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Confederacion>> GetConfederacion(int id)
    {
        var confederacion = await _context.Confederaciones.FindAsync(id);
        if (confederacion == null) return NotFound();
        return confederacion;
    }

    // GET: api/ConfederacionesApi/buscar?nombre=conmebol
    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Confederacion>>> BuscarConfederacion(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
            return await _context.Confederaciones.ToListAsync();

        return await _context.Confederaciones
            .Where(c => c.Nombre.Contains(nombre))
            .ToListAsync();
    }

    // POST: api/ConfederacionesApi
    [HttpPost]
    public async Task<ActionResult<Confederacion>> PostConfederacion(Confederacion confederacion)
    {
        _context.Confederaciones.Add(confederacion);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetConfederacion), new { id = confederacion.Id }, confederacion);
    }

    // PUT: api/ConfederacionesApi/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutConfederacion(int id, Confederacion confederacion)
    {
        if (id != confederacion.Id) return BadRequest();
        _context.Entry(confederacion).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { if (!ConfederacionExists(id)) return NotFound(); else throw; }
        return NoContent();
    }

    // DELETE: api/ConfederacionesApi/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteConfederacion(int id)
    {
        var confederacion = await _context.Confederaciones.FindAsync(id);
        if (confederacion == null) return NotFound();
        _context.Confederaciones.Remove(confederacion);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool ConfederacionExists(int id) => _context.Confederaciones.Any(e => e.Id == id);
}
