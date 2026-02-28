using SIJEK.Api.Enums;

public class BankAccount
{
    public int Id { get; set; }
    
    /// <summary>
    /// Nimewo kont bankè
    /// </summary>
    public string AccountNumber { get; set; } = default!;
    
    /// <summary>
    /// Tip kont (Epay, Chèk, Depo, elatriye)
    /// </summary>
    public AccountType AccountType { get; set; }
    
    /// <summary>
    /// Estati kont (Aktif, Fèmen, Bloke, elatriye)
    /// </summary>
    public AccountStatus Status { get; set; } = AccountStatus.Aktif;
    
    /// <summary>
    /// Non titulè kont
    /// </summary>
    public string HolderName { get; set; } = default!;
    
    /// <summary>
    /// ID kliyan ki posede kont la
    /// </summary>
    public int? ClientId { get; set; }
    public Client? Client { get; set; }
    
    /// <summary>
    /// ID itilizatè ki posede kont la
    /// </summary>
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    
    /// <summary>
    /// Balan kont aktyèl
    /// </summary>
    public decimal Balance { get; set; }
    
    /// <summary>
    /// Balan disponib
    /// </summary>
    public decimal AvailableBalance { get; set; }
    
    /// <summary>
    /// Balan resève (pou chèk)
    /// </summary>
    public decimal ReservedBalance { get; set; }
    
    /// <summary>
    /// Limite chèk
    /// </summary>
    public decimal? OverdraftLimit { get; set; }
    
    /// <summary>
    /// ID branch kote kont la ye
    /// </summary>
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }
    
    /// <summary>
    /// Dat kreasyon kont
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Dat dènye aktivite
    /// </summary>
    public DateTime? LastActivityDate { get; set; }
    
    /// <summary>
    /// Dat fèmtur kont
    /// </summary>
    public DateTime? ClosedAt { get; set; }
    
    /// <summary>
    /// Rasyon kont (IBAN fòma lokal)
    /// </summary>
    public string? IBAN { get; set; }
    
    /// <summary>
    /// Kod SWIFT/BIC
    /// </summary>
    public string? SWIFTBIC { get; set; }
    
    /// <summary>
    /// Not
    /// </summary>
    public string? Notes { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<BankCard> Cards { get; set; } = new List<BankCard>();
}
