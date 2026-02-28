public class ClientDashboardSummaryDto
{
    public string ClientCode { get; set; } = default!;
    public string ClientName { get; set; } = default!;
    public string? ClientPhone { get; set; }
    public int CreditRequestId { get; set; }
    public string? LoanNumber { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InstallmentAmount { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal OutstandingBalance { get; set; }
    public DateTime? NextDueDate { get; set; }
    public int DaysToNextDue { get; set; }
    public int LateDays { get; set; }
    public decimal PenaltyAmount { get; set; }
    public decimal AmountToPayToday { get; set; }
    public decimal PaidToday { get; set; }
    public decimal PenaltyPerLateDay { get; set; }
    public int PaymentCount { get; set; }
    public int? LastPaymentId { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    public decimal? LastPaymentAmount { get; set; }
    public string ReminderMessage { get; set; } = default!;
}
