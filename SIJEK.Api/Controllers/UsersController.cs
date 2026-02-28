using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _config;
    private readonly ApplicationDbContext _db;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        IConfiguration config,
        ApplicationDbContext db)
    {
        _userManager = userManager;
        _config = config;
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var users = _userManager.Users.ToList();
        var result = new List<UserDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                ClientCode = user.ClientCode,
                IsActive = user.IsActive,
                Roles = roles.ToList()
            });
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            ClientCode = user.ClientCode,
            IsActive = user.IsActive,
            Roles = roles.ToList()
        });
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserDto dto)
    {
        var result = await CreateUserInternal(dto);
        if (!result.Created || result.User == null)
            return BadRequest(result.Error ?? "Kreyasyon pwofil la echwe.");

        return CreatedAtAction(nameof(GetById), new { id = result.User.Id }, result.User);
    }

    [HttpPost("bulk")]
    public async Task<ActionResult<CreateUsersBulkResultDto>> CreateBulk(CreateUsersBulkDto dto)
    {
        if (dto.Users == null || dto.Users.Count == 0)
            return BadRequest("Pa gen pwofil pou kreye.");

        var response = new CreateUsersBulkResultDto
        {
            Total = dto.Users.Count
        };

        foreach (var userDto in dto.Users)
        {
            var result = await CreateUserInternal(userDto);
            response.Items.Add(new BulkUserResultItemDto
            {
                Email = userDto.Email ?? string.Empty,
                Created = result.Created,
                Error = result.Error
            });

            if (result.Created) response.CreatedCount++;
            else response.FailedCount++;
        }

        return Ok(response);
    }

    [HttpGet("client-candidates")]
    public async Task<ActionResult<IEnumerable<ClientAccountCandidateDto>>> GetClientCandidates(
        [FromQuery] bool withoutAccountOnly = true)
    {
        var clientsWithLoan = await _db.CreditRequests
            .Where(cr => !string.IsNullOrWhiteSpace(cr.Client.ClientCode))
            .Where(cr =>
                cr.DisbursementDate.HasValue ||
                cr.Disbursements.Any() ||
                cr.Status == "Apwouve" ||
                cr.Status == "Dekese" ||
                cr.Status == "Aktif" ||
                cr.Status == "An reta")
            .Select(cr => new
            {
                cr.ClientId,
                cr.Client.FullName,
                cr.Client.ClientCode
            })
            .Distinct()
            .ToListAsync();

        var clientCodes = clientsWithLoan
            .Select(c => c.ClientCode)
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct()
            .ToList();

        var usedCodes = await _userManager.Users
            .Where(u => u.ClientCode != null && clientCodes.Contains(u.ClientCode))
            .Select(u => u.ClientCode!)
            .Distinct()
            .ToListAsync();

        var codeSet = usedCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var result = clientsWithLoan
            .Select(c => new ClientAccountCandidateDto
            {
                ClientId = c.ClientId,
                FullName = c.FullName,
                ClientCode = c.ClientCode,
                HasLoan = true,
                HasAccount = codeSet.Contains(c.ClientCode)
            })
            .OrderBy(c => c.FullName)
            .ToList();

        if (withoutAccountOnly)
            result = result.Where(x => !x.HasAccount).ToList();

        return Ok(result);
    }

    [HttpPost("client-accounts")]
    public async Task<ActionResult<CreateClientAccountsResultDto>> CreateClientAccounts(CreateClientAccountsDto dto)
    {
        if (dto.ClientCodes == null || dto.ClientCodes.Count == 0)
            return BadRequest("Pa gen client code pou trete.");

        var role = string.IsNullOrWhiteSpace(dto.Role) ? "Kliyan" : dto.Role.Trim();
        var emailDomain = (dto.EmailDomain ?? "client.sijek.local").Trim().TrimStart('@').ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(emailDomain))
            emailDomain = "client.sijek.local";
        var response = new CreateClientAccountsResultDto
        {
            Total = dto.ClientCodes.Count
        };

        foreach (var rawCode in dto.ClientCodes)
        {
            var clientCode = (rawCode ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(clientCode))
            {
                response.FailedCount++;
                response.Items.Add(new BulkUserResultItemDto
                {
                    Email = string.Empty,
                    Created = false,
                    Error = "Client code vid."
                });
                continue;
            }

            var client = await _db.Clients.FirstOrDefaultAsync(c => c.ClientCode == clientCode);
            if (client == null)
            {
                response.FailedCount++;
                response.Items.Add(new BulkUserResultItemDto
                {
                    Email = $"{clientCode.ToLowerInvariant()}@{emailDomain}",
                    Created = false,
                    Error = "Kliyan an pa egziste."
                });
                continue;
            }

            var hasLoan = await _db.CreditRequests.AnyAsync(cr =>
                cr.ClientId == client.Id &&
                (cr.DisbursementDate.HasValue ||
                 cr.Disbursements.Any() ||
                 cr.Status == "Apwouve" ||
                 cr.Status == "Dekese" ||
                 cr.Status == "Aktif" ||
                 cr.Status == "An reta"));

            if (!hasLoan)
            {
                response.SkippedCount++;
                response.Items.Add(new BulkUserResultItemDto
                {
                    Email = $"{clientCode.ToLowerInvariant()}@{emailDomain}",
                    Created = false,
                    Error = "Kliyan sa a poko jwenn pre."
                });
                continue;
            }

            var alreadyHasAccount = await _userManager.Users.AnyAsync(u => u.ClientCode == clientCode);
            if (alreadyHasAccount)
            {
                response.SkippedCount++;
                response.Items.Add(new BulkUserResultItemDto
                {
                    Email = $"{clientCode.ToLowerInvariant()}@{emailDomain}",
                    Created = false,
                    Error = "Kont kliyan sa a deja egziste."
                });
                continue;
            }

            var emailSafeCode = clientCode.ToLowerInvariant().Replace(" ", "").Replace("/", "-");
            var dtoUser = new CreateUserDto
            {
                FullName = client.FullName,
                Email = $"{emailSafeCode}@{emailDomain}",
                ClientCode = clientCode,
                Password = dto.Password,
                Roles = new List<string> { role }
            };

            var result = await CreateUserInternal(dtoUser);
            response.Items.Add(new BulkUserResultItemDto
            {
                Email = dtoUser.Email,
                Created = result.Created,
                Error = result.Error
            });

            if (result.Created) response.CreatedCount++;
            else response.FailedCount++;
        }

        return Ok(response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        user.FullName = dto.FullName;
        user.ClientCode = dto.ClientCode;
        user.IsActive = dto.IsActive;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return NoContent();
    }

    [HttpPut("{id:int}/roles")]
    public async Task<IActionResult> SetRoles(int id, SetUserRolesDto dto)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        var remove = currentRoles.Except(dto.Roles).ToList();
        var add = dto.Roles.Except(currentRoles).ToList();

        if (remove.Any()) await _userManager.RemoveFromRolesAsync(user, remove);
        if (add.Any()) await _userManager.AddToRolesAsync(user, add);

        return NoContent();
    }

    private async Task<(bool Created, UserDto? User, string? Error)> CreateUserInternal(CreateUserDto dto)
    {
        var email = (dto.Email ?? string.Empty).Trim();
        var fullName = (dto.FullName ?? string.Empty).Trim();
        var roles = dto.Roles?.Where(r => !string.IsNullOrWhiteSpace(r)).Select(r => r.Trim()).Distinct().ToList()
            ?? new List<string>();

        if (string.IsNullOrWhiteSpace(fullName))
            return (false, null, "Non itilizate a obligatwa.");
        if (string.IsNullOrWhiteSpace(email))
            return (false, null, "Imel itilizate a obligatwa.");
        if (!roles.Any())
            return (false, null, "Fok omwen 1 wol disponib.");

        var exists = await _userManager.FindByEmailAsync(email);
        if (exists != null)
            return (false, null, "Imel sa a deja itilize.");

        var defaultPassword = _config["DefaultUserPassword"];
        var passwordToUse = string.IsNullOrWhiteSpace(dto.Password) ? defaultPassword : dto.Password;
        if (string.IsNullOrWhiteSpace(passwordToUse))
            return (false, null, "Modpas pa defo pa defini.");

        var user = new ApplicationUser
        {
            FullName = fullName,
            Email = email,
            UserName = email,
            ClientCode = string.IsNullOrWhiteSpace(dto.ClientCode) ? null : dto.ClientCode.Trim(),
            IsActive = true,
            EmailConfirmed = true,
            MustChangePassword = true
        };

        var createResult = await _userManager.CreateAsync(user, passwordToUse);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(" | ", createResult.Errors.Select(e => e.Description));
            return (false, null, errors);
        }

        var roleResult = await _userManager.AddToRolesAsync(user, roles);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            var roleErrors = string.Join(" | ", roleResult.Errors.Select(e => e.Description));
            return (false, null, roleErrors);
        }

        var assignedRoles = await _userManager.GetRolesAsync(user);
        return (true, new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            ClientCode = user.ClientCode,
            IsActive = user.IsActive,
            Roles = assignedRoles.ToList()
        }, null);
    }
}
