public class InvestorMovement
{
    public int Id { get; set; }
    public int InvestorId { get; set; }
    public Investor Investor { get; set; } = default!;
    public string MovementType { get; set; } = default!; // Apo | Prelevman
    public decimal Amount { get; set; }
    public DateTime MovementDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

