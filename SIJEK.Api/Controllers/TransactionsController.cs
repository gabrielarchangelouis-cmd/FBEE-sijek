using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIJEK.Api.DTOs;
using SIJEK.Api.Enums;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TransactionsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionSummaryDto>>> GetAll(
        [FromQuery] int? accountId = null,
        [FromQuery] TransactionType? type = null,
        [FromQuery] TransactionStatus? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var query = _db.Transactions
            .Include(t => t.BankAccount)
            .AsQueryable();

        if (accountId.HasValue)
            query = query.Where(t => t.BankAccountId == accountId.Value);
        if (type.HasValue)
            query = query.Where(t => t.TransactionType == type.Value);
        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);
        if (fromDate.HasValue)
            query = query.Where(t => t.TransactionDate >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(t => t.TransactionDate <= toDate.Value);

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
            .Select(t => new TransactionSummaryDto
            {
                Id = t.Id,
                Reference = t.Reference,
                TransactionTypeName = t.TransactionType.ToString(),
                StatusName = t.Status.ToString(),
                Amount = t.Amount,
                TransactionDate = t.TransactionDate,
                Description = t.Description
            })
            .ToListAsync();

        return Ok(transactions);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransactionDto>> GetById(int id)
    {
        var t = await _db.Transactions
            .Include(t => t.BankAccount)
            .Include(t => t.RelatedAccount)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (t == null) return NotFound();

        return Ok(new TransactionDto
        {
            Id = t.Id,
            Reference = t.Reference,
            BankAccountId = t.BankAccountId,
            AccountNumber = t.BankAccount?.AccountNumber,
            TransactionType = t.TransactionType,
            Status = t.Status,
            Amount = t.Amount,
            BalanceBefore = t.BalanceBefore,
            BalanceAfter = t.BalanceAfter,
            Description = t.Description,
            Category = t.Category,
            RelatedAccountId = t.RelatedAccountId,
            RelatedAccountNumber = t.RelatedAccount?.AccountNumber,
            BeneficiaryName = t.BeneficiaryName,
            RemitterName = t.RemitterName,
            Channel = t.Channel,
            TransactionDate = t.TransactionDate,
            CreatedAt = t.CreatedAt,
            CompletedAt = t.CompletedAt,
            FailureReason = t.FailureReason
        });
    }

    [HttpGet("by-account/{accountId:int}")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetByAccount(int accountId)
    {
        var transactions = await _db.Transactions
            .Include(t => t.BankAccount)
            .Include(t => t.RelatedAccount)
            .Where(t => t.BankAccountId == accountId)
            .OrderByDescending(t => t.TransactionDate)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                Reference = t.Reference,
                BankAccountId = t.BankAccountId,
                AccountNumber = t.BankAccount != null ? t.BankAccount.AccountNumber : null,
                TransactionType = t.TransactionType,
                Status = t.Status,
                Amount = t.Amount,
                BalanceBefore = t.BalanceBefore,
                BalanceAfter = t.BalanceAfter,
                Description = t.Description,
                RelatedAccountNumber = t.RelatedAccount != null ? t.RelatedAccount.AccountNumber : null,
                BeneficiaryName = t.BeneficiaryName,
                RemitterName = t.RemitterName,
                TransactionDate = t.TransactionDate,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return Ok(transactions);
    }

    [HttpPost("deposit")]
    public async Task<ActionResult<TransactionDto>> Deposit(DepositDto dto)
    {
        var account = await _db.BankAccounts.FindAsync(dto.BankAccountId);
        if (account == null) return NotFound();
        if (account.Status != AccountStatus.Aktif)
            return BadRequest(new { message = "Kont la pa aktif." });

        var balanceBefore = account.Balance;
        account.Balance += dto.Amount;
        account.AvailableBalance += dto.Amount;
        account.LastActivityDate = DateTime.UtcNow;

        var transaction = new Transaction
        {
            Reference = GenerateReference(),
            BankAccountId = dto.BankAccountId,
            TransactionType = TransactionType.Depo,
            Status = TransactionStatus.Fekonfime,
            Amount = dto.Amount,
            BalanceBefore = balanceBefore,
            BalanceAfter = account.Balance,
            Description = dto.Description ?? "Depo",
            Channel = dto.Channel ?? "Branch",
            TransactionDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return Ok(new TransactionDto
        {
            Id = transaction.Id,
            Reference = transaction.Reference,
            BankAccountId = transaction.BankAccountId,
            TransactionType = transaction.TransactionType,
            Status = transaction.Status,
            Amount = transaction.Amount,
            BalanceBefore = transaction.BalanceBefore,
            BalanceAfter = transaction.BalanceAfter,
            Description = transaction.Description,
            TransactionDate = transaction.TransactionDate,
            CreatedAt = transaction.CreatedAt,
            CompletedAt = transaction.CompletedAt
        });
    }

    [HttpPost("withdrawal")]
    public async Task<ActionResult<TransactionDto>> Withdrawal(WithdrawalDto dto)
    {
        var account = await _db.BankAccounts.FindAsync(dto.BankAccountId);
        if (account == null) return NotFound();
        if (account.Status != AccountStatus.Aktif)
            return BadRequest(new { message = "Kont la pa aktif." });

        var availableBalance = account.AvailableBalance - (account.OverdraftLimit ?? 0);
        if (dto.Amount > availableBalance)
            return BadRequest(new { message = "Balan pa sufizan." });

        var balanceBefore = account.Balance;
        account.Balance -= dto.Amount;
        account.AvailableBalance -= dto.Amount;
        account.LastActivityDate = DateTime.UtcNow;

        var transaction = new Transaction
        {
            Reference = GenerateReference(),
            BankAccountId = dto.BankAccountId,
            TransactionType = TransactionType.Retisman,
            Status = TransactionStatus.Fekonfime,
            Amount = dto.Amount,
            BalanceBefore = balanceBefore,
            BalanceAfter = account.Balance,
            Description = dto.Description ?? "Retisman",
            Channel = dto.Channel ?? "Branch",
            TransactionDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return Ok(new TransactionDto
        {
            Id = transaction.Id,
            Reference = transaction.Reference,
            BankAccountId = transaction.BankAccountId,
            TransactionType = transaction.TransactionType,
            Status = transaction.Status,
            Amount = transaction.Amount,
            BalanceBefore = transaction.BalanceBefore,
            BalanceAfter = transaction.BalanceAfter,
            Description = transaction.Description,
            TransactionDate = transaction.TransactionDate,
            CreatedAt = transaction.CreatedAt,
            CompletedAt = transaction.CompletedAt
        });
    }

    private string GenerateReference()
    {
        return $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }
}
