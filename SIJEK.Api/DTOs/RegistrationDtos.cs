public class CreateRegistrationDto
{
    public CreateClientDto Client { get; set; } = new();
    public CreateCreditRequestDto CreditRequest { get; set; } = new();
    public CreditEvaluationDto Evaluation { get; set; } = new();
}

public class SaveRegistrationDraftDto
{
    public string? ClientCode { get; set; }
    public string? CurrentStep { get; set; }
    public bool Finalize { get; set; }
    public CreateClientDto Client { get; set; } = new();
    public CreateCreditRequestDto CreditRequest { get; set; } = new();
    public CreditEvaluationDto Evaluation { get; set; } = new();
}

public class RegistrationDraftStatusDto
{
    public string ClientCode { get; set; } = default!;
    public int CreditRequestId { get; set; }
    public string Status { get; set; } = default!;
    public string? CurrentStep { get; set; }
    public DateTime LastSavedAt { get; set; }
    public RegistrationDto Registration { get; set; } = new();
}

public class RegistrationDraftListItemDto
{
    public string ClientCode { get; set; } = default!;
    public int CreditRequestId { get; set; }
    public string ClientName { get; set; } = default!;
    public string? CurrentStep { get; set; }
    public DateTime LastSavedAt { get; set; }
    public decimal Amount { get; set; }
}

public class RegistrationDto
{
    public ClientDto Client { get; set; } = new();
    public CreditRequestDto CreditRequest { get; set; } = new();
    public CreditEvaluationDto Evaluation { get; set; } = new();
}

public class CreditEvaluationDto
{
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
    public List<InventoryItemDto> InventoryItems { get; set; } = new();
    public List<SalesCycleEntryDto> SalesCycleEntries { get; set; } = new();
}

public class InventoryItemDto
{
    public string ProductName { get; set; } = default!;
    public decimal? SellPrice { get; set; }
    public decimal? BuyPrice { get; set; }
    public int? Quantity { get; set; }
    public decimal? TotalSell { get; set; }
    public decimal? TotalBuy { get; set; }
}

public class SalesCycleEntryDto
{
    public int Month { get; set; }
    public decimal? Amount { get; set; }
}
