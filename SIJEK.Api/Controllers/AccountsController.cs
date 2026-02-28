using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIJEK.Api.DTOs;
using SIJEK.Api.Enums;

[ApiController]
[Route("api/accounts")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AccountsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BankAccountSummaryDto>>> GetAll()
    {
        var accounts = await _db.BankAccounts
            .Include(a => a.Branch)
            .Select(a => new BankAccountSummaryDto
            {
                Id = a.Id,
                AccountNumber = a.AccountNumber,
                AccountTypeName = a.AccountType.ToString(),
                StatusName = a.Status.ToString(),
                HolderName = a.HolderName,
                Balance = a.Balance,
                AvailableBalance = a.AvailableBalance
            })
            .ToListAsync();
        return Ok(accounts);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BankAccountDto>> GetById(int id)
    {
        var a = await _db.BankAccounts
            .Include(a => a.Branch)
            .FirstOrDefaultAsync(a => a.Id == id);
        
        if (a == null) return NotFound();

        return Ok(new BankAccountDto
        {
            Id = a.Id,
            AccountNumber = a.AccountNumber,
            AccountType = a.AccountType,
            Status = a.Status,
            HolderName = a.HolderName,
            ClientId = a.ClientId,
            UserId = a.UserId,
            Balance = a.Balance,
            AvailableBalance = a.AvailableBalance,
            ReservedBalance = a.ReservedBalance,
            OverdraftLimit = a.OverdraftLimit,
            BranchId = a.BranchId,
            BranchName = a.Branch?.Name,
            CreatedAt = a.CreatedAt,
            LastActivityDate = a.LastActivityDate,
            IBAN = a.IBAN,
            SWIFTBIC = a.SWIFTBIC
        });
    }

    [HttpGet("by-client/{clientId:int}")]
    public async Task<ActionResult<IEnumerable<BankAccountDto>>> GetByClient(int clientId)
    {
        var accounts = await _db.BankAccounts
            .Include(a => a.Branch)
            .Where(a => a.ClientId == clientId)
            .Select(a => new BankAccountDto
            {
                Id = a.Id,
                AccountNumber = a.AccountNumber,
                AccountType = a.AccountType,
                Status = a.Status,
                HolderName = a.HolderName,
                Balance = a.Balance,
                AvailableBalance = a.AvailableBalance,
                BranchName = a.Branch != null ? a.Branch.Name : null,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();
        return Ok(accounts);
    }

    [HttpPost]
    public async Task<ActionResult<BankAccountDto>> Create(CreateBankAccountDto dto)
    {
        var account = new BankAccount
        {
            AccountNumber = dto.AccountNumber,
            AccountType = dto.AccountType,
            Status = AccountStatus.Aktif,
            HolderName = dto.HolderName,
            ClientId = dto.ClientId,
            UserId = dto.UserId,
            Balance = dto.InitialBalance ?? 0,
            AvailableBalance = dto.InitialBalance ?? 0,
            OverdraftLimit = dto.OverdraftLimit,
            BranchId = dto.BranchId,
            IBAN = dto.IBAN,
            SWIFTBIC = dto.SWIFTBIC,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _db.BankAccounts.Add(account);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = account.Id }, new BankAccountDto
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            AccountType = account.AccountType,
            Status = account.Status,
            HolderName = account.HolderName,
            Balance = account.Balance,
            AvailableBalance = account.AvailableBalance,
            CreatedAt = account.CreatedAt
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBankAccountDto dto)
    {
        var account = await _db.BankAccounts.FindAsync(id);
        if (account == null) return NotFound();

        if (dto.Status != default)
            account.Status = dto.Status;
        if (dto.HolderName != null)
            account.HolderName = dto.HolderName;
        if (dto.OverdraftLimit != null)
            account.OverdraftLimit = dto.OverdraftLimit;
        if (dto.BranchId != null)
            account.BranchId = dto.BranchId;
        if (dto.Notes != null)
            account.Notes = dto.Notes;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var account = await _db.BankAccounts.FindAsync(id);
        if (account == null) return NotFound();

        // Only allow deletion if balance is 0 and no active cards
        if (account.Balance != 0)
            return BadRequest(new { message = "Kont gen lajan. Pa ka efase." });

        var hasActiveCards = await _db.BankCards.AnyAsync(c => c.BankAccountId == id && c.Status == CardStatus.Aktif);
        if (hasActiveCards)
            return BadRequest(new { message = "Kont gen kat aktif. Pa ka efase." });

        account.Status = AccountStatus.Fèmen;
        account.ClosedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(int id)
    {
        var account = await _db.BankAccounts.FindAsync(id);
        if (account == null) return NotFound();

        account.Status = AccountStatus.Fèmen;
        account.ClosedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/block")]
    public async Task<IActionResult> Block(int id)
    {
        var account = await _db.BankAccounts.FindAsync(id);
        if (account == null) return NotFound();

        account.Status = AccountStatus.Bloke;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/unblock")]
    public async Task<IActionResult> Unblock(int id)
    {
        var account = await _db.BankAccounts.FindAsync(id);
        if (account == null) return NotFound();

        account.Status = AccountStatus.Aktif;
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
