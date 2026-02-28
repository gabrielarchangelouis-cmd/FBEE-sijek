// Entities/Garantie.cs
public class Garantie
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public CreditRequest CreditRequest { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal? EstimatedValue { get; set; }
}
