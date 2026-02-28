using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/permissions")]
[Authorize(Roles = "Admin")]
public class PermissionsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public PermissionsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PermissionDto>>> GetAll()
    {
        var items = await _db.Permissions
            .Select(p => new PermissionDto { Id = p.Id, Name = p.Name, Description = p.Description })
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<PermissionDto>> Create(CreatePermissionDto dto)
    {
        var permission = new Permission { Name = dto.Name, Description = dto.Description };
        _db.Permissions.Add(permission);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new PermissionDto { Id = permission.Id, Name = permission.Name, Description = permission.Description });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreatePermissionDto dto)
    {
        var permission = await _db.Permissions.FindAsync(id);
        if (permission == null) return NotFound();

        permission.Name = dto.Name;
        permission.Description = dto.Description;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var permission = await _db.Permissions.FindAsync(id);
        if (permission == null) return NotFound();

        _db.Permissions.Remove(permission);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
