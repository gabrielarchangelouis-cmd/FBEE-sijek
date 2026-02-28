using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/roles")]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ApplicationDbContext _db;

    public RolesController(RoleManager<ApplicationRole> roleManager, ApplicationDbContext db)
    {
        _roleManager = roleManager;
        _db = db;
    }

    [HttpGet]
    public ActionResult<IEnumerable<RoleDto>> GetAll()
    {
        var roles = _roleManager.Roles
            .Select(r => new RoleDto { Id = r.Id, Name = r.Name!, Description = r.Description })
            .ToList();
        return Ok(roles);
    }

    [HttpPost]
    public async Task<ActionResult<RoleDto>> Create(CreateRoleDto dto)
    {
        var role = new ApplicationRole { Name = dto.Name, Description = dto.Description };
        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return CreatedAtAction(nameof(GetAll), new RoleDto { Id = role.Id, Name = role.Name!, Description = role.Description });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateRoleDto dto)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null) return NotFound();

        role.Name = dto.Name;
        role.Description = dto.Description;
        var result = await _roleManager.UpdateAsync(role);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null) return NotFound();

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return NoContent();
    }

    [HttpPut("{id:int}/permissions")]
    public async Task<IActionResult> SetPermissions(int id, SetRolePermissionsDto dto)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null) return NotFound();

        var permissions = _db.Permissions.Where(p => dto.Permissions.Contains(p.Name)).ToList();
        var existing = _db.RolePermissions.Where(rp => rp.RoleId == role.Id).ToList();

        _db.RolePermissions.RemoveRange(existing);
        foreach (var permission in permissions)
        {
            _db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
