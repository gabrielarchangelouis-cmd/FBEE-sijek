using SIJEK.Api.Enums;

public class BankCard
{
    public int Id { get; set; }
    
    /// <summary>
    /// Nimewo kat (chanje pou sekirite)
    /// </summary>
    public string CardNumber { get; set; } = default!;
    
    /// <summary>
    /// Kataksekib (masked)
    /// </summary>
    public string MaskedCardNumber { get; set; } = default!;
    
    /// <summary>
    /// Tip kat (ATM, Debit, Kre)
    /// </summary>
    public CardType CardType { get; set; }
    
    /// <summary>
    /// Estati kat
    /// </summary>
    public CardStatus Status { get; set; } = CardStatus.PouAktive;
    
    /// <summary>
    /// Non sou kat
    /// </summary>
    public string HolderName { get; set; } = default!;
    
    /// <summary>
    /// Mwa ekspirasyon (MM)
    /// </summary>
    public int ExpiryMonth { get; set; }
    
    /// <summary>
    /// Ane ekspirasyon (YYYY)
    /// </summary>
    public int ExpiryYear { get; set; }
    
    /// <summary>
    /// Kod CVV
    /// </summary>
    public string CVV { get; set; } = default!;
    
    /// <summary>
    /// ID kont ki asosye ak kat la
    /// </summary>
    public int BankAccountId { get; set; }
    public BankAccount BankAccount { get; set; } = default!;
    
    /// <summary>
    /// Limite depans
    /// </summary>
    public decimal? SpendingLimit { get; set; }
    
    /// <summary>
    /// Limite withdraw
    /// </summary>
    public decimal? WithdrawalLimit { get; set; }
    
    /// <summary>
    /// Limite transaksyon Jou
    /// </summary>
    public decimal? DailyLimit { get; set; }
    
    /// <summary>
    /// PIN (ankode)
    /// </summary>
    public string? EncryptedPIN { get; set; }
    
    /// <summary>
    /// Chèche si ATM itilizab
    /// </summary>
    public bool ATMEnabled { get; set; } = true;
    
    /// <summary>
    /// Chèche si POS itilizab
    /// </summary>
    public bool POSEnabled { get; set; } = true;
    
    /// <summary>
    /// Chèche si Online itilizab
    /// </summary>
    public bool OnlineEnabled { get; set; } = true;
    
    /// <summary>
    /// Chèche si Entènasyonal itilizab
    /// </summary>
    public bool InternationalEnabled { get; set; } = false;
    
    /// <summary>
    /// Dat aktivasyon
    /// </summary>
    public DateTime? ActivatedAt { get; set; }
    
    /// <summary>
    /// Dat kreasyon
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Dat demaraj
    /// </summary>
    public DateTime? BlockedAt { get; set; }
    
    /// <summary>
    /// Rezon bloke
    /// </summary>
    public string? BlockReason { get; set; }
    
    /// <summary>
    /// Rezon r失败te
    /// </summary>
    public string? FailureReason { get; set; }
}
