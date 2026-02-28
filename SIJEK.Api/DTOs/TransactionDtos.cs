using SIJEK.Api.Enums;

namespace SIJEK.Api.DTOs;

public class TransactionDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = default!;
    public int BankAccountId { get; set; }
    public string? AccountNumber { get; set; }
    public TransactionType TransactionType { get; set; }
    public TransactionStatus Status { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int? RelatedAccountId { get; set; }
    public string? RelatedAccountNumber { get; set; }
    public string? BeneficiaryName { get; set; }
    public string? RemitterName { get; set; }
    public string? Channel { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
}

public class CreateTransactionDto
{
    public int BankAccountId { get; set; }
    public TransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int? RelatedAccountId { get; set; }
    public string? BeneficiaryName { get; set; }
    public string? RemitterName { get; set; }
    public string? Channel { get; set; }
}

public class DepositDto
{
    public int BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? Channel { get; set; }
}

public class WithdrawalDto
{
    public int BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? Channel { get; set; }
}

public class TransactionSummaryDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = default!;
    public string TransactionTypeName { get; set; } = default!;
    public string StatusName { get; set; } = default!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Description { get; set; }
}
