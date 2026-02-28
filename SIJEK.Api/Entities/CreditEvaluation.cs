// Entities/CreditEvaluation.cs
public class CreditEvaluation
{
    public int Id { get; set; }
    public int CreditRequestId { get; set; }
    public CreditRequest CreditRequest { get; set; } = default!;

    public decimal? DailySales { get; set; }
    public decimal? WeeklySales { get; set; }
    public decimal? MonthlySales { get; set; }
    public decimal? TotalInventory { get; set; }
    public decimal? OtherIncome { get; set; }
    public decimal? CashOnHand { get; set; }
    public decimal? FamilyExpenses { get; set; }
    public decimal? AccountsReceivable { get; set; }
    public decimal? OtherDebts { get; set; }
    public decimal? MaxSales { get; set; }
    public decimal? AvgSales { get; set; }
    public decimal? MinSales { get; set; }

    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    public ICollection<SalesCycleEntry> SalesCycleEntries { get; set; } = new List<SalesCycleEntry>();
}
