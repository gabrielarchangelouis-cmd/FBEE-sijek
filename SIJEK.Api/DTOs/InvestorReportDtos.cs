namespace SIJEK.Api.DTOs;

/// <summary>
/// DTO for investor capital contribution report (Rapò Pasosyal Envestisè)
/// </summary>
public class InvestorCapitalDto
{
    public int InvestorId { get; set; }
    public string Code { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public decimal InitialCapital { get; set; }
    public DateTime? InitialInvestmentDate { get; set; }
    public decimal TotalDeposits { get; set; }      // Total depo (Apo)
    public decimal TotalWithdrawals { get; set; }   // Total retrait (Prelevman)
    public decimal TotalCapitalContribution { get; set; }  // InitialCapital + Deposits - Withdrawals
    public int ShareCount { get; set; }
    public DateTime? LastDepositDate { get; set; }
    public DateTime? LastWithdrawalDate { get; set; }
    public decimal PercentageShare { get; set; }    // Percentage of total investor capital
}

/// <summary>
/// DTO for profit distribution report (Rapò Repatisyon Benefis)
/// </summary>
public class InvestorProfitDistributionDto
{
    public int InvestorId { get; set; }
    public string Code { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public decimal InvestedCapital { get; set; }   // Total capital invested
    public decimal PercentageShare { get; set; }   // Percentage of total
    public decimal NetProfit { get; set; }         // Net result to distribute
    public decimal ProfitShare { get; set; }       // Investor's share of profit
    public decimal FinalCapital { get; set; }      // InvestedCapital + ProfitShare
}

/// <summary>
/// Summary DTO for both reports
/// </summary>
public class InvestorReportSummaryDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TotalInitialCapital { get; set; }
    public decimal TotalDeposits { get; set; }
    public decimal TotalWithdrawals { get; set; }
    public decimal TotalInvestedCapital { get; set; }
    public decimal NetResult { get; set; }
    public int InvestorCount { get; set; }
}
