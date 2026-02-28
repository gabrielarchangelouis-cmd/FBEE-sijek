using SIJEK.Api.Enums;

namespace SIJEK.Api.DTOs;

public class TransferDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = default!;
    public TransferType TransferType { get; set; }
    public TransferStatus Status { get; set; }
    public int FromAccountId { get; set; }
    public string? FromAccountNumber { get; set; }
    public string? FromHolderName { get; set; }
    public int ToAccountId { get; set; }
    public string? ToAccountNumber { get; set; }
    public string? ToHolderName { get; set; }
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public decimal TotalAmount { get; set; }
    public string? FromIBAN { get; set; }
    public string? ToIBAN { get; set; }
    public string BeneficiaryName { get; set; } = default!;
    public string RemitterName { get; set; } = default!;
    public string? BeneficiaryBank { get; set; }
    public string? BeneficiaryBankSWIFT { get; set; }
    public string? Reason { get; set; }
    public DateTime TransferDate { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? InitiatedByUserId { get; set; }
    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? FailureReason { get; set; }
    public string? ReturnReason { get; set; }
}

public class CreateTransferDto
{
    public TransferType TransferType { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string BeneficiaryName { get; set; } = default!;
    public string? BeneficiaryBank { get; set; }
    public string? BeneficiaryBankSWIFT { get; set; }
    public string? BeneficiaryAddress { get; set; }
    public string? Reason { get; set; }
    public int? BranchId { get; set; }
}

public class TransferInternalDto
{
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
}

public class TransferSummaryDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = default!;
    public string TransferTypeName { get; set; } = default!;
    public string StatusName { get; set; } = default!;
    public string FromAccountNumber { get; set; } = default!;
    public string ToAccountNumber { get; set; } = default!;
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public DateTime TransferDate { get; set; }
}
