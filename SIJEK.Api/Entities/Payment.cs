// Entities/Payment.cs
using SIJEK.Api.Enums;

public class Payment
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public CreditRequest CreditRequest { get; set; } = default!;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Estati peman: Aktif, FinPeye, PaFinPeye, AnReta, Radye
    /// </summary>
    public PaymentStatus Status { get; set; } = PaymentStatus.PaFinPeye;
}
