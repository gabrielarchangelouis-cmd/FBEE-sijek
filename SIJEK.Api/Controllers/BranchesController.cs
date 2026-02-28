using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIJEK.Api.DTOs;

[ApiController]
[Route("api/branches")]
[Authorize]
public class BranchesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public BranchesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BranchSummaryDto>>> GetAll()
    {
        var branches = await _db.Branches
            .Include(b => b.ParentBranch)
            .Select(b => new BranchSummaryDto
            {
                Id = b.Id,
                Code = b.Code,
                Name = b.Name,
                City = b.City,
                IsActive = b.IsActive,
                HasATM = b.HasATM
            })
            .ToListAsync();

        return Ok(branches);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BranchDto>> GetById(int id)
    {
        var b = await _db.Branches
            .Include(b => b.ParentBranch)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (b == null) return NotFound();

        return Ok(new BranchDto
        {
            Id = b.Id,
            Code = b.Code,
            Name = b.Name,
            Address = b.Address,
            City = b.City,
            Region = b.Region,
            Country = b.Country,
            Phone = b.Phone,
            Email = b.Email,
            SWIFTCode = b.SWIFTCode,
            ParentBranchId = b.ParentBranchId,
            ParentBranchName = b.ParentBranch?.Name,
            IsActive = b.IsActive,
            HasATM = b.HasATM,
            OpeningHours = b.OpeningHours,
            Latitude = b.Latitude,
            Longitude = b.Longitude,
            ManagerName = b.ManagerName,
            CreatedAt = b.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<BranchDto>> Create(CreateBranchDto dto)
    {
        // Check if code already exists
        var exists = await _db.Branches.AnyAsync(b => b.Code == dto.Code);
        if (exists)
            return BadRequest(new { message = "Kod branch sa deja egziste." });

        var branch = new Branch
        {
            Code = dto.Code,
            Name = dto.Name,
            Address = dto.Address,
            City = dto.City,
            Region = dto.Region,
            Country = dto.Country ?? "Ayiti",
            Phone = dto.Phone,
            Email = dto.Email,
            SWIFTCode = dto.SWIFTCode,
            ParentBranchId = dto.ParentBranchId,
            HasATM = dto.HasATM,
            OpeningHours = dto.OpeningHours,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            ManagerName = dto.ManagerName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Branches.Add(branch);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = branch.Id }, new BranchDto
        {
            Id = branch.Id,
            Code = branch.Code,
            Name = branch.Name,
            City = branch.City,
            Country = branch.Country,
            IsActive = branch.IsActive,
            HasATM = branch.HasATM,
            CreatedAt = branch.CreatedAt
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBranchDto dto)
    {
        var branch = await _db.Branches.FindAsync(id);
        if (branch == null) return NotFound();

        if (dto.Name != null)
            branch.Name = dto.Name;
        if (dto.Address != null)
            branch.Address = dto.Address;
        if (dto.City != null)
            branch.City = dto.City;
        if (dto.Region != null)
            branch.Region = dto.Region;
        if (dto.Country != null)
            branch.Country = dto.Country;
        if (dto.Phone != null)
            branch.Phone = dto.Phone;
        if (dto.Email != null)
            branch.Email = dto.Email;
        
        branch.IsActive = dto.IsActive;
        branch.HasATM = dto.HasATM;

        if (dto.OpeningHours != null)
            branch.OpeningHours = dto.OpeningHours;
        if (dto.ManagerName != null)
            branch.ManagerName = dto.ManagerName;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var branch = await _db.Branches.FindAsync(id);
        if (branch == null) return NotFound();

        // Check if branch has sub-branches
        var hasSubBranches = await _db.Branches.AnyAsync(b => b.ParentBranchId == id);
        if (hasSubBranches)
            return BadRequest(new { message = "Branch gen sub-branch. Pa ka efase." });

        // Check if branch has accounts
        var hasAccounts = await _db.BankAccounts.AnyAsync(a => a.BranchId == id);
        if (hasAccounts)
            return BadRequest(new { message = "Branch gen kont. Pa ka efase." });

        branch.IsActive = false;
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
