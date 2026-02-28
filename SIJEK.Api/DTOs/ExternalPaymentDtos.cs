using SIJEK.Api.Enums;

namespace SIJEK.Api.DTOs;

/// <summary>
/// DTO pou Kreye yon nouvo peman ekstèn
/// </summary>
public class CreateExternalPaymentDto
{
    /// <summary>
    /// ID demand kredi ki peman an pou
    /// </summary>
    public int CreditRequestId { get; set; }
    
    /// <summary>
    /// Metòd peman itilize
    /// </summary>
    public PaymentMethod PaymentMethod { get; set; }
    
    /// <summary>
    /// Montan peman an
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Nimewo telefòn kliyan (pou Moncash/NatCash)
    /// </summary>
    public string? PhoneNumber { get; set; }
    
    /// <summary>
    /// Non kliyan
    /// </summary>
    public string? ClientName { get; set; }
    
    /// <summary>
    /// Kòd kliyan
    /// </summary>
    public string? ClientCode { get; set; }
}

/// <summary>
/// DTO pou reponn yon peman ekstèn
/// </summary>
public class ExternalPaymentDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = default!;
    public int? PaymentId { get; set; }
    public int CreditRequestId { get; set; }
    public string ClientName { get; set; } = default!;
    public string ClientCode { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string PaymentMethodName { get; set; } = default!;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public string StatusName { get; set; } = default!;
    public string? ExternalReference { get; set; }
    public string? ProviderCode { get; set; }
    public string? ProviderMessage { get; set; }
    public DateTime InitiatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? FailureReason { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// DTO pou Webhook callback soti Moncash/NatCash
/// </summary>
public class ExternalPaymentWebhookDto
{
    /// <summary>
    /// Referans transaksyon soti nan pwovodè
    /// </summary>
    public string external_reference { get; set; } = default!;
    
    /// <summary>
    /// Kod rezilta (000 = sikse)
    /// </summary>
    public string code { get; set; } = default!;
    
    /// <summary>
    /// Mesaj rezilta
    /// </summary>
    public string message { get; set; } = default!;
    
    /// <summary>
    /// Montan transaksyon
    /// </summary>
    public decimal amount { get; set; }
    
    /// <summary>
    /// Nimewo telefòn itilize
    /// </summary>
    public string? phone { get; set; }
    
    /// <summary>
    /// Dat transaksyon
    /// </summary>
    public DateTime? transaction_date { get; set; }
}

/// <summary>
/// DTO pou reponsen kreye peman Moncash/NatCash
/// </summary>
public class InitiateMobileMoneyResponseDto
{
    /// <summary>
    /// Referans peman an nan sistèm nou an
    /// </summary>
    public string payment_reference { get; set; } = default!;
    
    /// <summary>
    /// Referans transaksyon ekstèn
    /// </summary>
    public string? external_reference { get; set; }
    
    /// <summary>
    /// URL pou itilizatè a fè peman
    /// </summary>
    public string? payment_url { get; set; }
    
    /// <summary>
    /// Kòd rezilta
    /// </summary>
    public string code { get; set; } = default!;
    
    /// <summary>
    /// Mesaj rezilta
    /// </summary>
    public string message { get; set; } = default!;
}

/// <summary>
/// DTO pou kreye vireman Sogebank
/// </summary>
public class CreateSogebankTransferDto
{
    /// <summary>
    /// ID demand kredi ki peman an pou
    /// </summary>
    public int CreditRequestId { get; set; }
    
    /// <summary>
    /// Montan peman an
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Non titilè kont Sogebank
    /// </summary>
    public string AccountHolderName { get; set; } = default!;
    
    /// <summary>
    /// Nimewo kont Sogebank
    /// </summary>
    public string AccountNumber { get; set; } = default!;
    
    /// <summary>
    /// Referans vireman (opsyonel)
    /// </summary>
    public string? TransferReference { get; set; }
}

/// <summary>
/// DTO pou lis peman ekstèn
/// </summary>
public class ExternalPaymentSummaryDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = default!;
    public string ClientName { get; set; } = default!;
    public string ClientCode { get; set; } = default!;
    public string PaymentMethodName { get; set; } = default!;
    public decimal Amount { get; set; }
    public string StatusName { get; set; } = default!;
    public DateTime InitiatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
