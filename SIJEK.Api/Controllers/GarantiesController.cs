using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/garanties")]
[Authorize]
public class GarantiesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public GarantiesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GarantieDetailDto>>> GetAll()
    {
        var items = await _db.Garanties
            .Select(g => new GarantieDetailDto
            {
                Id = g.Id,
                CreditRequestId = g.CreditRequestId,
                Description = g.Description,
                EstimatedValue = g.EstimatedValue
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GarantieDetailDto>> GetById(int id)
    {
        var g = await _db.Garanties.FindAsync(id);
        if (g == null) return NotFound();

        return Ok(new GarantieDetailDto
        {
            Id = g.Id,
            CreditRequestId = g.CreditRequestId,
            Description = g.Description,
            EstimatedValue = g.EstimatedValue
        });
    }

    [HttpPost]
    public async Task<ActionResult<GarantieDetailDto>> Create(CreateGarantieDto dto)
    {
        var g = new Garantie
        {
            CreditRequestId = dto.CreditRequestId,
            Description = dto.Description,
            EstimatedValue = dto.EstimatedValue
        };

        _db.Garanties.Add(g);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = g.Id }, new GarantieDetailDto
        {
            Id = g.Id,
            CreditRequestId = g.CreditRequestId,
            Description = g.Description,
            EstimatedValue = g.EstimatedValue
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateGarantieDto dto)
    {
        var g = await _db.Garanties.FindAsync(id);
        if (g == null) return NotFound();

        g.Description = dto.Description;
        g.EstimatedValue = dto.EstimatedValue;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var g = await _db.Garanties.FindAsync(id);
        if (g == null) return NotFound();

        _db.Garanties.Remove(g);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
