using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/disbursements")]
[Authorize]
public class DisbursementsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public DisbursementsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DisbursementDto>>> GetAll()
    {
        var items = await _db.Disbursements
            .Select(d => new DisbursementDto
            {
                Id = d.Id,
                CreditRequestId = d.CreditRequestId,
                DisbursementDate = d.DisbursementDate,
                Amount = d.Amount
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DisbursementDto>> GetById(int id)
    {
        var d = await _db.Disbursements.FindAsync(id);
        if (d == null) return NotFound();

        return Ok(new DisbursementDto
        {
            Id = d.Id,
            CreditRequestId = d.CreditRequestId,
            DisbursementDate = d.DisbursementDate,
            Amount = d.Amount
        });
    }

    [HttpPost]
    public async Task<ActionResult<DisbursementDto>> Create(CreateDisbursementDto dto)
    {
        var d = new Disbursement
        {
            CreditRequestId = dto.CreditRequestId,
            DisbursementDate = dto.DisbursementDate,
            Amount = dto.Amount
        };

        _db.Disbursements.Add(d);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = d.Id }, new DisbursementDto
        {
            Id = d.Id,
            CreditRequestId = d.CreditRequestId,
            DisbursementDate = d.DisbursementDate,
            Amount = d.Amount
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDisbursementDto dto)
    {
        var d = await _db.Disbursements.FindAsync(id);
        if (d == null) return NotFound();

        d.DisbursementDate = dto.DisbursementDate;
        d.Amount = dto.Amount;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var d = await _db.Disbursements.FindAsync(id);
        if (d == null) return NotFound();

        _db.Disbursements.Remove(d);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
