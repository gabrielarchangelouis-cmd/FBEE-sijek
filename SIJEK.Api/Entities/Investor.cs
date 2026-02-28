public class Investor
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public decimal InitialCapital { get; set; }
    public DateTime? InitialInvestmentDate { get; set; }
    public int ShareCount { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InvestorMovement> Movements { get; set; } = new List<InvestorMovement>();
}

