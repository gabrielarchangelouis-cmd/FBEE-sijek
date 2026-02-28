using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/registrations")]
[Authorize(Roles = "Admin,Sekrete Kredi")]
public class RegistrationFeedController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public RegistrationFeedController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("feed")]
    public async Task<IActionResult> Feed([FromQuery] DateTime? since, [FromQuery] int? limit)
    {
        var take = Math.Clamp(limit ?? 20, 1, 100);
        var sinceUtc = since?.ToUniversalTime();

        var query = _db.CreditRequests
            .AsNoTracking()
            .Include(c => c.Client)
            .Include(c => c.CreatedByUser)
            .AsQueryable();

        if (sinceUtc.HasValue)
        {
            query = query.Where(c => c.CreatedAt > sinceUtc.Value);
        }

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Take(take)
            .Select(c => new
            {
                c.Id,
                c.CreatedAt,
                ClientCode = c.Client.ClientCode,
                ClientName = c.Client.FullName,
                LoanAmount = c.LoanAmount ?? c.Amount,
                Agent = !string.IsNullOrWhiteSpace(c.EnteredByInitials)
                    ? c.EnteredByInitials
                    : InitialsHelper.Build(c.CreatedByUser != null ? c.CreatedByUser.FullName : null)
            })
            .ToListAsync();

        return Ok(new
        {
            ServerTimeUtc = DateTime.UtcNow,
            Count = items.Count,
            Items = items
        });
    }
}
