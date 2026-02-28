// Entities/SalesCycleEntry.cs
public class SalesCycleEntry
{
    public int Id { get; set; }
    public int CreditEvaluationId { get; set; }
    public CreditEvaluation CreditEvaluation { get; set; } = default!;

    public int Month { get; set; }
    public decimal? Amount { get; set; }
}
