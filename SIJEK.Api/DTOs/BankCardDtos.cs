using SIJEK.Api.Enums;

namespace SIJEK.Api.DTOs;

public class BankCardDto
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = default!;
    public string MaskedCardNumber { get; set; } = default!;
    public CardType CardType { get; set; }
    public CardStatus Status { get; set; }
    public string HolderName { get; set; } = default!;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public int BankAccountId { get; set; }
    public string? AccountNumber { get; set; }
    public decimal? SpendingLimit { get; set; }
    public decimal? WithdrawalLimit { get; set; }
    public decimal? DailyLimit { get; set; }
    public bool ATMEnabled { get; set; }
    public bool POSEnabled { get; set; }
    public bool OnlineEnabled { get; set; }
    public bool InternationalEnabled { get; set; }
    public DateTime? ActivatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? BlockedAt { get; set; }
    public string? BlockReason { get; set; }
}

public class CreateBankCardDto
{
    public string CardNumber { get; set; } = default!;
    public string HolderName { get; set; } = default!;
    public CardType CardType { get; set; }
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public string CVV { get; set; } = default!;
    public int BankAccountId { get; set; }
    public decimal? SpendingLimit { get; set; }
    public decimal? WithdrawalLimit { get; set; }
    public decimal? DailyLimit { get; set; }
    public bool ATMEnabled { get; set; } = true;
    public bool POSEnabled { get; set; } = true;
    public bool OnlineEnabled { get; set; } = true;
    public bool InternationalEnabled { get; set; } = false;
    public string? EncryptedPIN { get; set; }
}

public class UpdateBankCardDto
{
    public CardStatus Status { get; set; }
    public decimal? SpendingLimit { get; set; }
    public decimal? WithdrawalLimit { get; set; }
    public decimal? DailyLimit { get; set; }
    public bool ATMEnabled { get; set; }
    public bool POSEnabled { get; set; }
    public bool OnlineEnabled { get; set; }
    public bool InternationalEnabled { get; set; }
    public string? BlockReason { get; set; }
}

public class BlockBankCardDto
{
    public string BlockReason { get; set; } = default!;
}
