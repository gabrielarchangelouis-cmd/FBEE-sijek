using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/avaliseurs")]
[Authorize]
public class AvaliseursController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AvaliseursController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AvaliseurDetailDto>>> GetAll()
    {
        var items = await _db.Avaliseurs
            .Select(a => new AvaliseurDetailDto
            {
                Id = a.Id,
                CreditRequestId = a.CreditRequestId,
                FullName = a.FullName,
                Phone = a.Phone
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AvaliseurDetailDto>> GetById(int id)
    {
        var a = await _db.Avaliseurs.FindAsync(id);
        if (a == null) return NotFound();

        return Ok(new AvaliseurDetailDto
        {
            Id = a.Id,
            CreditRequestId = a.CreditRequestId,
            FullName = a.FullName,
            Phone = a.Phone
        });
    }

    [HttpPost]
    public async Task<ActionResult<AvaliseurDetailDto>> Create(CreateAvaliseurDto dto)
    {
        var a = new Avaliseur
        {
            CreditRequestId = dto.CreditRequestId,
            FullName = dto.FullName,
            Phone = dto.Phone
        };

        _db.Avaliseurs.Add(a);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = a.Id }, new AvaliseurDetailDto
        {
            Id = a.Id,
            CreditRequestId = a.CreditRequestId,
            FullName = a.FullName,
            Phone = a.Phone
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateAvaliseurDto dto)
    {
        var a = await _db.Avaliseurs.FindAsync(id);
        if (a == null) return NotFound();

        a.FullName = dto.FullName;
        a.Phone = dto.Phone;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Avaliseurs.FindAsync(id);
        if (a == null) return NotFound();

        _db.Avaliseurs.Remove(a);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
