using SIJEK.Api.Enums;

namespace SIJEK.Api.Entities;

/// <summary>
/// Reprezante yon peman ekstèn (Moncash, NatCash, Sogebank)
/// </summary>
public class ExternalPayment
{
    public int Id { get; set; }
    
    /// <summary>
    /// Referans inik pou peman ekstèn la
    /// </summary>
    public string Reference { get; set; } = default!;
    
    /// <summary>
    /// ID peman ki asosye a (si genyen)
    /// </summary>
    public int? PaymentId { get; set; }
    public Payment? Payment { get; set; }
    
    /// <summary>
    /// ID demand kredi ki asosye a peman an
    /// </summary>
    public int CreditRequestId { get; set; }
    
    /// <summary>
    /// Non kliyan ki fè peman an
    /// </summary>
    public string ClientName { get; set; } = default!;
    
    /// <summary>
    /// Kòd kliyan
    /// </summary>
    public string ClientCode { get; set; } = default!;
    
    /// <summary>
    /// Nimewo telefòn kliyan (pou Moncash/NatCash)
    /// </summary>
    public string? PhoneNumber { get; set; }
    
    /// <summary>
    /// Metòd peman itilize
    /// </summary>
    public PaymentMethod PaymentMethod { get; set; }
    
    /// <summary>
    /// Montan peman an
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Estati peman
    /// </summary>
    public PaymentStatus Status { get; set; } = PaymentStatus.PaFinPeye;
    
    /// <summary>
    /// Referans transaksyon ekstèn (soti Moncash/NatCash/Sogebank)
    /// </summary>
    public string? ExternalReference { get; set; }
    
    /// <summary>
    /// Kod rezilta soti nan pwovodè (sikse, echèk, elatriye)
    /// </summary>
    public string? ProviderCode { get; set; }
    
    /// <summary>
    /// Mesaj rezilta soti nan pwovodè a
    /// </summary>
    public string? ProviderMessage { get; set; }
    
    /// <summary>
    /// Dat peman te inisye
    /// </summary>
    public DateTime InitiatedAt { get; set; }
    
    /// <summary>
    /// Dat peman te finalizè
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// Dat dènye mizajou
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// Rezon echèk (si genyen)
    /// </summary>
    public string? FailureReason { get; set; }
    
    /// <summary>
    /// ID itilizatè ki inisye peman an (si fè pa yon ajan)
    /// </summary>
    public string? InitiatedByUserId { get; set; }
    
    /// <summary>
    /// IP Adrès kliyan
    /// </summary>
    public string? ClientIP { get; set; }
    
    /// <summary>
    /// Notasyon adisyonèl
    /// </summary>
    public string? Notes { get; set; }
}
