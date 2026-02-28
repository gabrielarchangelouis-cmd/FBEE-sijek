using SIJEK.Api.Enums;

public class Transaction
{
    public int Id { get; set; }
    
    /// <summary>
    /// Referans transaksyon inik
    /// </summary>
    public string Reference { get; set; } = default!;
    
    /// <summary>
    /// ID kont kote transaksyon fèt
    /// </summary>
    public int BankAccountId { get; set; }
    public BankAccount BankAccount { get; set; } = default!;
    
    /// <summary>
    /// Tip transaksyon (Depo, Retisman, Vireman, elatriye)
    /// </summary>
    public TransactionType TransactionType { get; set; }
    
    /// <summary>
    /// Estati transaksyon
    /// </summary>
    public TransactionStatus Status { get; set; } = TransactionStatus.Pandan;
    
    /// <summary>
    /// Montan transaksyon
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Montan before transaksyon
    /// </summary>
    public decimal BalanceBefore { get; set; }
    
    /// <summary>
    /// Montan after transaksyon
    /// </summary>
    public decimal BalanceAfter { get; set; }
    
    /// <summary>
    /// Deskripsyon transaksyon
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Kategori transaksyon
    /// </summary>
    public string? Category { get; set; }
    
    /// <summary>
    /// Kont korespondan ( pou vireman)
    /// </summary>
    public int? RelatedAccountId { get; set; }
    public BankAccount? RelatedAccount { get; set; }
    
    /// <summary>
    /// Non benefisye
    /// </summary>
    public string? BeneficiaryName { get; set; }
    
    /// <summary>
    /// Non mandan (pou vireman resi)
    /// </summary>
    public string? RemitterName { get; set; }
    
    /// <summary>
    /// Referans chèk
    /// </summary>
    public string? CheckReference { get; set; }
    
    /// <summary>
    /// Chanèl (ATM, Web, Branch, elatriye)
    /// </summary>
    public string? Channel { get; set; }
    
    /// <summary>
    /// Lye transaksyon an (ex: ID vireman)
    /// </summary>
    public int? TransferId { get; set; }
    public Transfer? Transfer { get; set; }
    
    /// <summary>
    /// ID itilizatè ki inisye transaksyon an
    /// </summary>
    public string? InitiatedByUserId { get; set; }
    public ApplicationUser? InitiatedByUser { get; set; }
    
    /// <summary>
    /// IP Adrès kliyan
    /// </summary>
    public string? ClientIP { get; set; }
    
    /// <summary>
    /// Dat transaksyon
    /// </summary>
    public DateTime TransactionDate { get; set; }
    
    /// <summary>
    /// Dat kreasyon
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Dat finalizasyon (lè fèli oswa fèmen)
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// Rezon r失败te
    /// </summary>
    public string? FailureReason { get; set; }
}
