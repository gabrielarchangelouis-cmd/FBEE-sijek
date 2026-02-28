// Entities/InventoryItem.cs
public class InventoryItem
{
    public int Id { get; set; }
    public int CreditEvaluationId { get; set; }
    public CreditEvaluation CreditEvaluation { get; set; } = default!;

    public string ProductName { get; set; } = default!;
    public decimal? SellPrice { get; set; }
    public decimal? BuyPrice { get; set; }
    public int? Quantity { get; set; }
    public decimal? TotalSell { get; set; }
    public decimal? TotalBuy { get; set; }
}
