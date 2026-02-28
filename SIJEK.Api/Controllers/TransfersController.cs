using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIJEK.Api.DTOs;
using SIJEK.Api.Enums;

[ApiController]
[Route("api/transfers")]
[Authorize]
public class TransfersController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TransfersController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransferSummaryDto>>> GetAll(
        [FromQuery] int? fromAccountId = null,
        [FromQuery] int? toAccountId = null,
        [FromQuery] TransferType? type = null,
        [FromQuery] TransferStatus? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var query = _db.Transfers
            .Include(t => t.FromAccount)
            .Include(t => t.ToAccount)
            .Include(t => t.Branch)
            .AsQueryable();

        if (fromAccountId.HasValue)
            query = query.Where(t => t.FromAccountId == fromAccountId.Value);
        if (toAccountId.HasValue)
            query = query.Where(t => t.ToAccountId == toAccountId.Value);
        if (type.HasValue)
            query = query.Where(t => t.TransferType == type.Value);
        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);
        if (fromDate.HasValue)
            query = query.Where(t => t.TransferDate >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(t => t.TransferDate <= toDate.Value);

        var transfers = await query
            .OrderByDescending(t => t.TransferDate)
            .Select(t => new TransferSummaryDto
            {
                Id = t.Id,
                Reference = t.Reference,
                TransferTypeName = t.TransferType.ToString(),
                StatusName = t.Status.ToString(),
                FromAccountNumber = t.FromAccount.AccountNumber,
                ToAccountNumber = t.ToAccount.AccountNumber,
                Amount = t.Amount,
                Fee = t.Fee,
                TransferDate = t.TransferDate
            })
            .ToListAsync();

        return Ok(transfers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransferDto>> GetById(int id)
    {
        var t = await _db.Transfers
            .Include(t => t.FromAccount)
            .Include(t => t.ToAccount)
            .Include(t => t.Branch)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (t == null) return NotFound();

        return Ok(new TransferDto
        {
            Id = t.Id,
            Reference = t.Reference,
            TransferType = t.TransferType,
            Status = t.Status,
            FromAccountId = t.FromAccountId,
            FromAccountNumber = t.FromAccount.AccountNumber,
            FromHolderName = t.FromAccount.HolderName,
            ToAccountId = t.ToAccountId,
            ToAccountNumber = t.ToAccount.AccountNumber,
            ToHolderName = t.ToAccount.HolderName,
            Amount = t.Amount,
            Fee = t.Fee,
            TotalAmount = t.TotalAmount,
            FromIBAN = t.FromIBAN,
            ToIBAN = t.ToIBAN,
            BeneficiaryName = t.BeneficiaryName,
            RemitterName = t.RemitterName,
            BeneficiaryBank = t.BeneficiaryBank,
            BeneficiaryBankSWIFT = t.BeneficiaryBankSWIFT,
            Reason = t.Reason,
            TransferDate = t.TransferDate,
            ExpectedDeliveryDate = t.ExpectedDeliveryDate,
            CompletedAt = t.CompletedAt,
            InitiatedByUserId = t.InitiatedByUserId,
            BranchId = t.BranchId,
            BranchName = t.Branch?.Name,
            CreatedAt = t.CreatedAt,
            FailureReason = t.FailureReason,
            ReturnReason = t.ReturnReason
        });
    }

    [HttpPost]
    public async Task<ActionResult<TransferDto>> Create(CreateTransferDto dto)
    {
        var fromAccount = await _db.BankAccounts.FindAsync(dto.FromAccountId);
        var toAccount = await _db.BankAccounts.FindAsync(dto.ToAccountId);

        if (fromAccount == null || toAccount == null)
            return NotFound();

        if (fromAccount.Status != AccountStatus.Aktif || toAccount.Status != AccountStatus.Aktif)
            return BadRequest(new { message = "Yon oswa plizyè kont pa aktif." });

        // Calculate fee based on transfer type
        var fee = CalculateFee(dto.TransferType, dto.Amount);
        var totalAmount = dto.Amount + fee;

        if (fromAccount.AvailableBalance < totalAmount)
            return BadRequest(new { message = "Balan pa sufizan." });

        // Deduct from source account
        var fromBalanceBefore = fromAccount.Balance;
        fromAccount.Balance -= totalAmount;
        fromAccount.AvailableBalance -= totalAmount;
        fromAccount.LastActivityDate = DateTime.UtcNow;

        // Add to destination account
        var toBalanceBefore = toAccount.Balance;
        toAccount.Balance += dto.Amount;
        toAccount.AvailableBalance += dto.Amount;
        toAccount.LastActivityDate = DateTime.UtcNow;

        var transfer = new Transfer
        {
            Reference = GenerateTransferReference(),
            TransferType = dto.TransferType,
            Status = TransferStatus.Fekonfime,
            FromAccountId = dto.FromAccountId,
            ToAccountId = dto.ToAccountId,
            Amount = dto.Amount,
            Fee = fee,
            TotalAmount = totalAmount,
            FromIBAN = fromAccount.IBAN,
            ToIBAN = toAccount.IBAN,
            BeneficiaryName = dto.BeneficiaryName,
            RemitterName = fromAccount.HolderName,
            BeneficiaryBank = dto.BeneficiaryBank,
            BeneficiaryBankSWIFT = dto.BeneficiaryBankSWIFT,
            Reason = dto.Reason,
            BranchId = dto.BranchId,
            TransferDate = DateTime.UtcNow,
            ExpectedDeliveryDate = DateTime.UtcNow.AddDays(GetDeliveryDays(dto.TransferType)),
            CompletedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        // Create transactions for both accounts
        var fromTransaction = new Transaction
        {
            Reference = GenerateReference(),
            BankAccountId = dto.FromAccountId,
            TransactionType = TransactionType.ViremanBay,
            Status = TransactionStatus.Fekonfime,
            Amount = totalAmount,
            BalanceBefore = fromBalanceBefore,
            BalanceAfter = fromAccount.Balance,
            Description = $"Vireman bay {toAccount.HolderName}",
            RelatedAccountId = dto.ToAccountId,
            BeneficiaryName = dto.BeneficiaryName,
            Channel = "API",
            TransferId = transfer.Id,
            TransactionDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow
        };

        var toTransaction = new Transaction
        {
            Reference = GenerateReference(),
            BankAccountId = dto.ToAccountId,
            TransactionType = TransactionType.ViremanResi,
            Status = TransactionStatus.Fekonfime,
            Amount = dto.Amount,
            BalanceBefore = toBalanceBefore,
            BalanceAfter = toAccount.Balance,
            Description = $"Vireman resi de {fromAccount.HolderName}",
            RelatedAccountId = dto.FromAccountId,
            RemitterName = fromAccount.HolderName,
            Channel = "API",
            TransferId = transfer.Id,
            TransactionDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow
        };

        _db.Transfers.Add(transfer);
        _db.Transactions.Add(fromTransaction);
        _db.Transactions.Add(toTransaction);
        await _db.SaveChangesAsync();

        return Ok(new TransferDto
        {
            Id = transfer.Id,
            Reference = transfer.Reference,
            TransferType = transfer.TransferType,
            Status = transfer.Status,
            FromAccountId = transfer.FromAccountId,
            FromAccountNumber = fromAccount.AccountNumber,
            ToAccountId = transfer.ToAccountId,
            ToAccountNumber = toAccount.AccountNumber,
            Amount = transfer.Amount,
            Fee = transfer.Fee,
            TotalAmount = transfer.TotalAmount,
            BeneficiaryName = transfer.BeneficiaryName,
            RemitterName = transfer.RemitterName,
            TransferDate = transfer.TransferDate,
            CompletedAt = transfer.CompletedAt,
            CreatedAt = transfer.CreatedAt
        });
    }

    [HttpPost("internal")]
    public async Task<ActionResult<TransferDto>> InternalTransfer(TransferInternalDto dto)
    {
        var createDto = new CreateTransferDto
        {
            TransferType = TransferType.AntKont,
            FromAccountId = dto.FromAccountId,
            ToAccountId = dto.ToAccountId,
            Amount = dto.Amount,
            BeneficiaryName = "", // Will be filled from account
            Reason = dto.Reason
        };

        return await Create(createDto);
    }

    private decimal CalculateFee(TransferType type, decimal amount)
    {
        return type switch
        {
            TransferType.Domestik => amount * 0.01m, // 1%
            TransferType.Entènasyonal => amount * 0.025m, // 2.5%
            TransferType.AntBranch => 0, // Free
            TransferType.AntKont => 0, // Free
            _ => 0
        };
    }

    private int GetDeliveryDays(TransferType type)
    {
        return type switch
        {
            TransferType.Domestik => 1,
            TransferType.Entènasyonal => 3,
            TransferType.AntBranch => 0,
            TransferType.AntKont => 0,
            _ => 1
        };
    }

    private string GenerateTransferReference()
    {
        return $"TRF{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }

    private string GenerateReference()
    {
        return $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }
}
