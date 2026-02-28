public class DisbursementDto
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public DateTime DisbursementDate { get; set; }
    public decimal Amount { get; set; }
}

public class CreateDisbursementDto
{
    public int CreditRequestId { get; set; }
    public DateTime DisbursementDate { get; set; }
    public decimal Amount { get; set; }
}

public class UpdateDisbursementDto
{
    public DateTime DisbursementDate { get; set; }
    public decimal Amount { get; set; }
}
