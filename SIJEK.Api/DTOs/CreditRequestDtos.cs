public class CreditRequestDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string? ClientCode { get; set; }
    public string? ClientName { get; set; }
    public string? ClientPhone { get; set; }
    public decimal Amount { get; set; }
    public string? ClientFileNumber { get; set; }
    public string? LoanNumber { get; set; }
    public int? PreviousLoanCount { get; set; }
    public decimal? InterestRate { get; set; }
    public string? InterestRateType { get; set; }
    public bool? IsGoodClient { get; set; }
    public int? LateCount { get; set; }
    public decimal? LoanAmount { get; set; }
    public DateTime? LoanStartDate { get; set; }
    public DateTime? FirstPaymentDate { get; set; }
    public DateTime? LoanEndDate { get; set; }
    public int? DurationMonths { get; set; }
    public int? DurationFortnights { get; set; }
    public string? Purpose { get; set; }
    public string Status { get; set; } = default!;
    public decimal? RequestedAmount { get; set; }
    public int? RequestedMonths { get; set; }
    public int? RequestedFortnights { get; set; }
    public decimal? RequestedInstallment { get; set; }
    public string? DecisionStatus { get; set; }
    public decimal? RecommendedAmount { get; set; }
    public int? RecommendedMonths { get; set; }
    public decimal? RecommendedInstallment { get; set; }
    public DateTime? DisbursementDate { get; set; }
    public string? PaymentSchedule { get; set; }
    public string? DecisionNotes { get; set; }
    public bool? ClientDeclarationAccepted { get; set; }
    public DateTime? ClientDeclarationDate { get; set; }
    public string? DecisionLocation { get; set; }
    public string? DecisionSignatureName { get; set; }
    public DateTime? DecisionSignatureDate { get; set; }
    public bool? ContractSigned { get; set; }
    public DateTime? ContractDate { get; set; }
    public string? ContractNotes { get; set; }
    public int CreatedBy { get; set; }
    public string? EnteredByInitials { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<GarantieDto> Garanties { get; set; } = new();
    public List<AvaliseurDto> Avaliseurs { get; set; } = new();
    public List<ProofResidenceDto> ProofResidences { get; set; } = new();
}

public class UpdateCreditRequestDto
{
    public decimal Amount { get; set; }
    public string? ClientFileNumber { get; set; }
    public string? LoanNumber { get; set; }
    public int? PreviousLoanCount { get; set; }
    public decimal? InterestRate { get; set; }
    public string? InterestRateType { get; set; }
    public bool? IsGoodClient { get; set; }
    public int? LateCount { get; set; }
    public decimal? LoanAmount { get; set; }
    public DateTime? LoanStartDate { get; set; }
    public DateTime? FirstPaymentDate { get; set; }
    public DateTime? LoanEndDate { get; set; }
    public int? DurationMonths { get; set; }
    public int? DurationFortnights { get; set; }
    public string? Purpose { get; set; }
    public string Status { get; set; } = "An etid";
    public decimal? RequestedAmount { get; set; }
    public int? RequestedMonths { get; set; }
    public int? RequestedFortnights { get; set; }
    public decimal? RequestedInstallment { get; set; }
    public string? DecisionStatus { get; set; }
    public decimal? RecommendedAmount { get; set; }
    public int? RecommendedMonths { get; set; }
    public decimal? RecommendedInstallment { get; set; }
    public DateTime? DisbursementDate { get; set; }
    public string? PaymentSchedule { get; set; }
    public string? DecisionNotes { get; set; }
    public bool? ClientDeclarationAccepted { get; set; }
    public DateTime? ClientDeclarationDate { get; set; }
    public string? DecisionLocation { get; set; }
    public string? DecisionSignatureName { get; set; }
    public DateTime? DecisionSignatureDate { get; set; }
    public bool? ContractSigned { get; set; }
    public DateTime? ContractDate { get; set; }
    public string? ContractNotes { get; set; }
    public List<GarantieDto> Garanties { get; set; } = new();
    public List<AvaliseurDto> Avaliseurs { get; set; } = new();
    public List<ProofResidenceDto> ProofResidences { get; set; } = new();
}
