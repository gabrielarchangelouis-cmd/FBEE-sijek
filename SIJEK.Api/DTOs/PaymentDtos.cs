using SIJEK.Api.Enums;

namespace SIJEK.Api.DTOs;

public class PaymentDto
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public string? ClientCode { get; set; }
    public string? ClientName { get; set; }
    public string? ClientFileNumber { get; set; }
    public string? LoanNumber { get; set; }
    public int? DurationMonths { get; set; }
    public DateTime? DisbursementDate { get; set; }
    public DateTime? ScheduledDueDate { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    
    /// <summary>
    /// Metòd peman itilize (nvo)
    /// </summary>
    public PaymentMethod? PaymentMethod { get; set; }
    
    /// <summary>
    /// Non metòd peman
    /// </summary>
    public string? PaymentMethodName { get; set; }
    
    /// <summary>
    /// Referans peman ekstèn (si genyen)
    /// </summary>
    public string? ExternalPaymentReference { get; set; }
    
    /// <summary>
    /// Notasyon adisyonèl
    /// </summary>
    public string? Notes { get; set; }
}

public class CreatePaymentDto
{
    public int CreditRequestId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus? Status { get; set; }
    
    /// <summary>
    /// Metòd peman itilize
    /// </summary>
    public PaymentMethod? PaymentMethod { get; set; }
    
    /// <summary>
    /// Referans peman ekstèn
    /// </summary>
    public string? ExternalPaymentReference { get; set; }
    
    /// <summary>
    /// Notasyon adisyonèl
    /// </summary>
    public string? Notes { get; set; }
}

public class UpdatePaymentDto
{
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    
    /// <summary>
    /// Metòd peman
    /// </summary>
    public PaymentMethod? PaymentMethod { get; set; }
    
    /// <summary>
    /// Notasyon adisyonèl
    /// </summary>
    public string? Notes { get; set; }
}
