using SIJEK.Api.Enums;

public class Transfer
{
    public int Id { get; set; }
    
    /// <summary>
    /// Referans vireman inik
    /// </summary>
    public string Reference { get; set; } = default!;
    
    /// <summary>
    /// Tip vireman (Domestik, Entènasyonal, elatriye)
    /// </summary>
    public TransferType TransferType { get; set; }
    
    /// <summary>
    /// Estati vireman
    /// </summary>
    public TransferStatus Status { get; set; } = TransferStatus.Pandan;
    
    /// <summary>
    /// ID kont voyeur
    /// </summary>
    public int FromAccountId { get; set; }
    public BankAccount FromAccount { get; set; } = default!;
    
    /// <summary>
    /// ID kont reseptè
    /// </summary>
    public int ToAccountId { get; set; }
    public BankAccount ToAccount { get; set; } = default!;
    
    /// <summary>
    /// Montan voye
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Frè vireman
    /// </summary>
    public decimal Fee { get; set; }
    
    /// <summary>
    /// Montan total (Amount + Fee)
    /// </summary>
    public decimal TotalAmount { get; set; }
    
    /// <summary>
    /// Rasyon kont voyeur (IBAN)
    /// </summary>
    public string? FromIBAN { get; set; }
    
    /// <summary>
    /// Rasyon kont reseptè (IBAN)
    /// </summary>
    public string? ToIBAN { get; set; }
    
    /// <summary>
    /// Non benefisye
    /// </summary>
    public string BeneficiaryName { get; set; } = default!;
    
    /// <summary>
    /// Non mandan
    /// </summary>
    public string RemitterName { get; set; } = default!;
    
    /// <summary>
    /// Bank benefisye (pou vireman entènasyonal)
    /// </summary>
    public string? BeneficiaryBank { get; set; }
    
    /// <summary>
    /// SWIFT bank benefisye
    /// </summary>
    public string? BeneficiaryBankSWIFT { get; set; }
    
    /// <summary>
    /// Adrès benefisye
    /// </summary>
    public string? BeneficiaryAddress { get; set; }
    
    /// <summary>
    /// Rezònman vireman
    /// </summary>
    public string? Reason { get; set; }
    
    /// <summary>
    /// Referans chèk
    /// </summary>
    public string? CheckReference { get; set; }
    
    /// <summary>
    /// Referans transaksyon ekstèn
    /// </summary>
    public string? ExternalReference { get; set; }
    
    /// <summary>
    /// Dat vireman
    /// </summary>
    public DateTime TransferDate { get; set; }
    
    /// <summary>
    /// Dat pwomèd Delivery
    /// </summary>
    public DateTime? ExpectedDeliveryDate { get; set; }
    
    /// <summary>
    /// Dat finalizasyon
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// ID itilizatè ki inisye vireman
    /// </summary>
    public string? InitiatedByUserId { get; set; }
    public ApplicationUser? InitiatedByUser { get; set; }
    
    /// <summary>
    /// ID branch kote vireman fèt
    /// </summary>
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }
    
    /// <summary>
    /// IP Adrès kliyan
    /// </summary>
    public string? ClientIP { get; set; }
    
    /// <summary>
    /// Rezon r失败te
    /// </summary>
    public string? FailureReason { get; set; }
    
    /// <summary>
    /// Rezon retounen
    /// </summary>
    public string? ReturnReason { get; set; }
    
    /// <summary>
    /// Dat kreasyon
    /// </summary>
    public DateTime CreatedAt { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
