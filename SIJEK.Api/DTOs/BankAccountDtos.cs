using SIJEK.Api.Enums;

namespace SIJEK.Api.DTOs;

public class BankAccountDto
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = default!;
    public AccountType AccountType { get; set; }
    public AccountStatus Status { get; set; }
    public string HolderName { get; set; } = default!;
    public int? ClientId { get; set; }
    public string? UserId { get; set; }
    public decimal Balance { get; set; }
    public decimal AvailableBalance { get; set; }
    public decimal ReservedBalance { get; set; }
    public decimal? OverdraftLimit { get; set; }
    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastActivityDate { get; set; }
    public string? IBAN { get; set; }
    public string? SWIFTBIC { get; set; }
}

public class CreateBankAccountDto
{
    public string AccountNumber { get; set; } = default!;
    public AccountType AccountType { get; set; }
    public string HolderName { get; set; } = default!;
    public int? ClientId { get; set; }
    public string? UserId { get; set; }
    public decimal? InitialBalance { get; set; }
    public decimal? OverdraftLimit { get; set; }
    public int? BranchId { get; set; }
    public string? IBAN { get; set; }
    public string? SWIFTBIC { get; set; }
    public string? Notes { get; set; }
}

public class UpdateBankAccountDto
{
    public AccountStatus Status { get; set; }
    public string? HolderName { get; set; }
    public decimal? OverdraftLimit { get; set; }
    public int? BranchId { get; set; }
    public string? Notes { get; set; }
}

public class BankAccountSummaryDto
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = default!;
    public string AccountTypeName { get; set; } = default!;
    public string StatusName { get; set; } = default!;
    public string HolderName { get; set; } = default!;
    public decimal Balance { get; set; }
    public decimal AvailableBalance { get; set; }
}
