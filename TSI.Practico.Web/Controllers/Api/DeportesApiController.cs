using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Data;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class DeportesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DeportesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/DeportesApi
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Deporte>>> GetDeportes()
    {
        return await _context.Deportes.ToListAsync();
    }

    // GET: api/DeportesApi/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Deporte>> GetDeporte(int id)
    {
        var deporte = await _context.Deportes.FindAsync(id);
        if (deporte == null) return NotFound();
        return deporte;
    }

    // GET: api/DeportesApi/buscar?nombre=futbol
    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Deporte>>> BuscarDeporte(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
            return await _context.Deportes.ToListAsync();

        return await _context.Deportes
            .Where(d => d.Nombre.Contains(nombre))
            .ToListAsync();
    }

    // POST: api/DeportesApi
    [HttpPost]
    public async Task<ActionResult<Deporte>> PostDeporte(Deporte deporte)
    {
        _context.Deportes.Add(deporte);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDeporte), new { id = deporte.Id }, deporte);
    }

    // PUT: api/DeportesApi/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutDeporte(int id, Deporte deporte)
    {
        if (id != deporte.Id) return BadRequest();
        _context.Entry(deporte).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { if (!DeporteExists(id)) return NotFound(); else throw; }
        return NoContent();
    }

    // DELETE: api/DeportesApi/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDeporte(int id)
    {
        var deporte = await _context.Deportes.FindAsync(id);
        if (deporte == null) return NotFound();
        _context.Deportes.Remove(deporte);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool DeporteExists(int id) => _context.Deportes.Any(e => e.Id == id);
}