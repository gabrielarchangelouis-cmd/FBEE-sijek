using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIJEK.Api.DTOs;
using SIJEK.Api.Enums;

[ApiController]
[Route("api/cards")]
[Authorize]
public class CardsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CardsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BankCardDto>>> GetAll([FromQuery] int? accountId = null)
    {
        var query = _db.BankCards
            .Include(c => c.BankAccount)
            .AsQueryable();

        if (accountId.HasValue)
            query = query.Where(c => c.BankAccountId == accountId.Value);

        var cards = await query
            .Select(c => new BankCardDto
            {
                Id = c.Id,
                CardNumber = c.CardNumber,
                MaskedCardNumber = c.MaskedCardNumber,
                CardType = c.CardType,
                Status = c.Status,
                HolderName = c.HolderName,
                ExpiryMonth = c.ExpiryMonth,
                ExpiryYear = c.ExpiryYear,
                BankAccountId = c.BankAccountId,
                AccountNumber = c.BankAccount.AccountNumber,
                SpendingLimit = c.SpendingLimit,
                WithdrawalLimit = c.WithdrawalLimit,
                DailyLimit = c.DailyLimit,
                ATMEnabled = c.ATMEnabled,
                POSEnabled = c.POSEnabled,
                OnlineEnabled = c.OnlineEnabled,
                InternationalEnabled = c.InternationalEnabled,
                ActivatedAt = c.ActivatedAt,
                CreatedAt = c.CreatedAt,
                BlockedAt = c.BlockedAt,
                BlockReason = c.BlockReason
            })
            .ToListAsync();

        return Ok(cards);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BankCardDto>> GetById(int id)
    {
        var c = await _db.BankCards
            .Include(c => c.BankAccount)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (c == null) return NotFound();

        return Ok(new BankCardDto
        {
            Id = c.Id,
            CardNumber = c.CardNumber,
            MaskedCardNumber = c.MaskedCardNumber,
            CardType = c.CardType,
            Status = c.Status,
            HolderName = c.HolderName,
            ExpiryMonth = c.ExpiryMonth,
            ExpiryYear = c.ExpiryYear,
            BankAccountId = c.BankAccountId,
            AccountNumber = c.BankAccount.AccountNumber,
            SpendingLimit = c.SpendingLimit,
            WithdrawalLimit = c.WithdrawalLimit,
            DailyLimit = c.DailyLimit,
            ATMEnabled = c.ATMEnabled,
            POSEnabled = c.POSEnabled,
            OnlineEnabled = c.OnlineEnabled,
            InternationalEnabled = c.InternationalEnabled,
            ActivatedAt = c.ActivatedAt,
            CreatedAt = c.CreatedAt,
            BlockedAt = c.BlockedAt,
            BlockReason = c.BlockReason
        });
    }

    [HttpPost]
    public async Task<ActionResult<BankCardDto>> Create(CreateBankCardDto dto)
    {
        var account = await _db.BankAccounts.FindAsync(dto.BankAccountId);
        if (account == null) return NotFound();

        var maskedNumber = MaskCardNumber(dto.CardNumber);

        var card = new BankCard
        {
            CardNumber = dto.CardNumber,
            MaskedCardNumber = maskedNumber,
            CardType = dto.CardType,
            Status = CardStatus.PouAktive,
            HolderName = dto.HolderName,
            ExpiryMonth = dto.ExpiryMonth,
            ExpiryYear = dto.ExpiryYear,
            CVV = dto.CVV,
            BankAccountId = dto.BankAccountId,
            SpendingLimit = dto.SpendingLimit,
            WithdrawalLimit = dto.WithdrawalLimit,
            DailyLimit = dto.DailyLimit,
            ATMEnabled = dto.ATMEnabled,
            POSEnabled = dto.POSEnabled,
            OnlineEnabled = dto.OnlineEnabled,
            InternationalEnabled = dto.InternationalEnabled,
            EncryptedPIN = dto.EncryptedPIN,
            CreatedAt = DateTime.UtcNow
        };

        _db.BankCards.Add(card);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = card.Id }, new BankCardDto
        {
            Id = card.Id,
            MaskedCardNumber = card.MaskedCardNumber,
            CardType = card.CardType,
            Status = card.Status,
            HolderName = card.HolderName,
            ExpiryMonth = card.ExpiryMonth,
            ExpiryYear = card.ExpiryYear,
            BankAccountId = card.BankAccountId,
            SpendingLimit = card.SpendingLimit,
            WithdrawalLimit = card.WithdrawalLimit,
            DailyLimit = card.DailyLimit,
            ATMEnabled = card.ATMEnabled,
            POSEnabled = card.POSEnabled,
            OnlineEnabled = card.OnlineEnabled,
            InternationalEnabled = card.InternationalEnabled,
            CreatedAt = card.CreatedAt
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBankCardDto dto)
    {
        var card = await _db.BankCards.FindAsync(id);
        if (card == null) return NotFound();

        if (dto.Status != default)
            card.Status = dto.Status;
        if (dto.SpendingLimit != null)
            card.SpendingLimit = dto.SpendingLimit;
        if (dto.WithdrawalLimit != null)
            card.WithdrawalLimit = dto.WithdrawalLimit;
        if (dto.DailyLimit != null)
            card.DailyLimit = dto.DailyLimit;
        
        card.ATMEnabled = dto.ATMEnabled;
        card.POSEnabled = dto.POSEnabled;
        card.OnlineEnabled = dto.OnlineEnabled;
        card.InternationalEnabled = dto.InternationalEnabled;

        if (dto.BlockReason != null)
            card.BlockReason = dto.BlockReason;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var card = await _db.BankCards.FindAsync(id);
        if (card == null) return NotFound();

        card.Status = CardStatus.Aktif;
        card.ActivatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/block")]
    public async Task<IActionResult> Block(int id, BlockBankCardDto dto)
    {
        var card = await _db.BankCards.FindAsync(id);
        if (card == null) return NotFound();

        card.Status = CardStatus.Bloke;
        card.BlockedAt = DateTime.UtcNow;
        card.BlockReason = dto.BlockReason;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/unblock")]
    public async Task<IActionResult> Unblock(int id)
    {
        var card = await _db.BankCards.FindAsync(id);
        if (card == null) return NotFound();

        card.Status = CardStatus.Aktif;
        card.BlockReason = null;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var card = await _db.BankCards.FindAsync(id);
        if (card == null) return NotFound();

        if (card.Status == CardStatus.Aktif)
            return BadRequest(new { message = "Pa ka efase kat aktif." });

        _db.BankCards.Remove(card);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private string MaskCardNumber(string cardNumber)
    {
        if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
            return "****";
        
        // Show only last 4 digits
        return $"****-****-****-{cardNumber[^4..]}";
    }
}
