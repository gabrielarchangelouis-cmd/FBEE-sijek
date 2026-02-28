using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/proof-residences")]
[Authorize]
public class ProofResidencesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ProofResidencesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProofResidenceDetailDto>>> GetAll()
    {
        var items = await _db.ProofResidences
            .Select(p => new ProofResidenceDetailDto
            {
                Id = p.Id,
                CreditRequestId = p.CreditRequestId,
                DocumentPath = p.DocumentPath
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProofResidenceDetailDto>> GetById(int id)
    {
        var p = await _db.ProofResidences.FindAsync(id);
        if (p == null) return NotFound();

        return Ok(new ProofResidenceDetailDto
        {
            Id = p.Id,
            CreditRequestId = p.CreditRequestId,
            DocumentPath = p.DocumentPath
        });
    }

    [HttpPost]
    public async Task<ActionResult<ProofResidenceDetailDto>> Create(CreateProofResidenceDetailDto dto)
    {
        var p = new ProofResidence
        {
            CreditRequestId = dto.CreditRequestId,
            DocumentPath = dto.DocumentPath
        };

        _db.ProofResidences.Add(p);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = p.Id }, new ProofResidenceDetailDto
        {
            Id = p.Id,
            CreditRequestId = p.CreditRequestId,
            DocumentPath = p.DocumentPath
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProofResidenceDetailDto dto)
    {
        var p = await _db.ProofResidences.FindAsync(id);
        if (p == null) return NotFound();

        p.DocumentPath = dto.DocumentPath;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.ProofResidences.FindAsync(id);
        if (p == null) return NotFound();

        _db.ProofResidences.Remove(p);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
