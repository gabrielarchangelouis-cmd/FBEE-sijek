// Entities/Disbursement.cs
public class Disbursement
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public CreditRequest CreditRequest { get; set; } = default!;
    public DateTime DisbursementDate { get; set; }
    public decimal Amount { get; set; }
}
