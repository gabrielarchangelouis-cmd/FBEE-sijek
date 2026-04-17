using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/credit-requests")]
[Authorize(Roles = "Admin,Ajan Kredi,Sekrete Kredi,Direkte Kredi,Direkte Jeneral,Kontab,Rekouvreman")]
public class CreditRequestsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CreditRequestsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CreditRequestDto>>> GetAll()
    {
        var items = await _db.CreditRequests
            .Include(c => c.Client)
            .Include(c => c.Garanties)
            .Include(c => c.Avaliseurs)
            .Include(c => c.ProofResidences)
            .ToListAsync();

        var result = items.Select(c => new CreditRequestDto
        {
            Id = c.Id,
            ClientId = c.ClientId,
            ClientCode = c.Client.ClientCode,
            ClientName = c.Client.FullName,
            ClientPhone = c.Client.Phone,
            Amount = c.Amount,
            ClientFileNumber = c.ClientFileNumber,
            LoanNumber = c.LoanNumber,
            PreviousLoanCount = c.PreviousLoanCount,
            InterestRate = c.InterestRate,
            InterestRateType = c.InterestRateType,
            IsGoodClient = c.IsGoodClient,
            LateCount = c.LateCount,
            LoanAmount = c.LoanAmount,
            LoanStartDate = c.LoanStartDate,
            FirstPaymentDate = c.FirstPaymentDate,
            LoanEndDate = c.LoanEndDate,
            DurationMonths = c.DurationMonths,
            DurationFortnights = c.DurationFortnights,
            Purpose = c.Purpose,
            Status = c.Status,
            RequestedAmount = c.RequestedAmount,
            RequestedMonths = c.RequestedMonths,
            RequestedFortnights = c.RequestedFortnights,
            RequestedInstallment = c.RequestedInstallment,
            DecisionStatus = c.DecisionStatus,
            RecommendedAmount = c.RecommendedAmount,
            RecommendedMonths = c.RecommendedMonths,
            RecommendedInstallment = c.RecommendedInstallment,
            DisbursementDate = c.DisbursementDate,
            PaymentSchedule = c.PaymentSchedule,
            DecisionNotes = c.DecisionNotes,
            ClientDeclarationAccepted = c.ClientDeclarationAccepted,
            ClientDeclarationDate = c.ClientDeclarationDate,
            DecisionLocation = c.DecisionLocation,
            DecisionSignatureName = c.DecisionSignatureName,
            DecisionSignatureDate = c.DecisionSignatureDate,
            ContractSigned = c.ContractSigned,
            ContractDate = c.ContractDate,
            ContractNotes = c.ContractNotes,
            CreatedBy = c.CreatedBy,
            EnteredByInitials = c.EnteredByInitials,
            CreatedAt = c.CreatedAt,
            Garanties = c.Garanties.Select(g => new GarantieDto { Description = g.Description, EstimatedValue = g.EstimatedValue }).ToList(),
            Avaliseurs = c.Avaliseurs.Select(a => new AvaliseurDto { FullName = a.FullName, Phone = a.Phone }).ToList(),
            ProofResidences = c.ProofResidences.Select(p => new ProofResidenceDto { DocumentPath = p.DocumentPath }).ToList()
        });

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CreditRequestDto>> GetById(int id)
    {
        var c = await _db.CreditRequests
            .Include(x => x.Client)
            .Include(x => x.Garanties)
            .Include(x => x.Avaliseurs)
            .Include(x => x.ProofResidences)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (c == null) return NotFound();

        return Ok(new CreditRequestDto
        {
            Id = c.Id,
            ClientId = c.ClientId,
            ClientCode = c.Client.ClientCode,
            ClientName = c.Client.FullName,
            ClientPhone = c.Client.Phone,
            Amount = c.Amount,
            ClientFileNumber = c.ClientFileNumber,
            LoanNumber = c.LoanNumber,
            PreviousLoanCount = c.PreviousLoanCount,
            InterestRate = c.InterestRate,
            InterestRateType = c.InterestRateType,
            IsGoodClient = c.IsGoodClient,
            LateCount = c.LateCount,
            LoanAmount = c.LoanAmount,
            LoanStartDate = c.LoanStartDate,
            FirstPaymentDate = c.FirstPaymentDate,
            LoanEndDate = c.LoanEndDate,
            DurationMonths = c.DurationMonths,
            DurationFortnights = c.DurationFortnights,
            Purpose = c.Purpose,
            Status = c.Status,
            RequestedAmount = c.RequestedAmount,
            RequestedMonths = c.RequestedMonths,
            RequestedFortnights = c.RequestedFortnights,
            RequestedInstallment = c.RequestedInstallment,
            DecisionStatus = c.DecisionStatus,
            RecommendedAmount = c.RecommendedAmount,
            RecommendedMonths = c.RecommendedMonths,
            RecommendedInstallment = c.RecommendedInstallment,
            DisbursementDate = c.DisbursementDate,
            PaymentSchedule = c.PaymentSchedule,
            DecisionNotes = c.DecisionNotes,
            ClientDeclarationAccepted = c.ClientDeclarationAccepted,
            ClientDeclarationDate = c.ClientDeclarationDate,
            DecisionLocation = c.DecisionLocation,
            DecisionSignatureName = c.DecisionSignatureName,
            DecisionSignatureDate = c.DecisionSignatureDate,
            ContractSigned = c.ContractSigned,
            ContractDate = c.ContractDate,
            ContractNotes = c.ContractNotes,
            CreatedBy = c.CreatedBy,
            EnteredByInitials = c.EnteredByInitials,
            CreatedAt = c.CreatedAt,
            Garanties = c.Garanties.Select(g => new GarantieDto { Description = g.Description, EstimatedValue = g.EstimatedValue }).ToList(),
            Avaliseurs = c.Avaliseurs.Select(a => new AvaliseurDto { FullName = a.FullName, Phone = a.Phone }).ToList(),
            ProofResidences = c.ProofResidences.Select(p => new ProofResidenceDto { DocumentPath = p.DocumentPath }).ToList()
        });
    }

    [HttpPost]
    [Authorize(Policy = Permissions.DekreEvaluation)]
    public async Task<ActionResult<CreditRequestDto>> Create(CreateCreditRequestDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdValue) || !int.TryParse(userIdValue, out var userId))
            return Unauthorized();
        var createdByFullName = await _db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync();

        var credit = new CreditRequest
        {
            ClientId = dto.ClientId,
            Amount = dto.Amount,
            ClientFileNumber = dto.ClientFileNumber,
            LoanNumber = dto.LoanNumber,
            PreviousLoanCount = dto.PreviousLoanCount,
            InterestRate = dto.InterestRate,
            InterestRateType = dto.InterestRateType,
            IsGoodClient = dto.IsGoodClient,
            LateCount = dto.LateCount,
            LoanAmount = dto.LoanAmount,
            LoanStartDate = dto.LoanStartDate,
            FirstPaymentDate = dto.FirstPaymentDate,
            LoanEndDate = dto.LoanEndDate,
            DurationMonths = dto.DurationMonths,
            DurationFortnights = dto.DurationFortnights,
            Purpose = dto.Purpose,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "An etid" : dto.Status,
            RequestedAmount = dto.RequestedAmount,
            RequestedMonths = dto.RequestedMonths,
            RequestedFortnights = dto.RequestedFortnights,
            RequestedInstallment = dto.RequestedInstallment,
            DecisionStatus = dto.DecisionStatus,
            RecommendedAmount = dto.RecommendedAmount,
            RecommendedMonths = dto.RecommendedMonths,
            RecommendedInstallment = dto.RecommendedInstallment,
            DisbursementDate = dto.DisbursementDate,
            PaymentSchedule = dto.PaymentSchedule,
            DecisionNotes = dto.DecisionNotes,
            ClientDeclarationAccepted = dto.ClientDeclarationAccepted,
            ClientDeclarationDate = dto.ClientDeclarationDate,
            DecisionLocation = dto.DecisionLocation,
            DecisionSignatureName = dto.DecisionSignatureName,
            DecisionSignatureDate = dto.DecisionSignatureDate,
            ContractSigned = dto.ContractSigned,
            ContractDate = dto.ContractDate,
            ContractNotes = dto.ContractNotes,
            CreatedBy = userId,
            EnteredByInitials = InitialsHelper.Build(createdByFullName),
            CreatedAt = DateTime.UtcNow,
            Garanties = dto.Garanties.Select(g => new Garantie { Description = g.Description, EstimatedValue = g.EstimatedValue }).ToList(),
            Avaliseurs = dto.Avaliseurs.Select(a => new Avaliseur { FullName = a.FullName, Phone = a.Phone }).ToList(),
            ProofResidences = dto.ProofResidences.Select(p => new ProofResidence { DocumentPath = p.DocumentPath }).ToList()
        };

        _db.CreditRequests.Add(credit);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = credit.Id }, new CreditRequestDto
        {
            Id = credit.Id,
            ClientId = credit.ClientId,
            Amount = credit.Amount,
            ClientFileNumber = credit.ClientFileNumber,
            LoanNumber = credit.LoanNumber,
            PreviousLoanCount = credit.PreviousLoanCount,
            InterestRate = credit.InterestRate,
            InterestRateType = credit.InterestRateType,
            IsGoodClient = credit.IsGoodClient,
            LateCount = credit.LateCount,
            LoanAmount = credit.LoanAmount,
            LoanStartDate = credit.LoanStartDate,
            FirstPaymentDate = credit.FirstPaymentDate,
            LoanEndDate = credit.LoanEndDate,
            DurationMonths = credit.DurationMonths,
            DurationFortnights = credit.DurationFortnights,
            Purpose = credit.Purpose,
            Status = credit.Status,
            RequestedAmount = credit.RequestedAmount,
            RequestedMonths = credit.RequestedMonths,
            RequestedFortnights = credit.RequestedFortnights,
            RequestedInstallment = credit.RequestedInstallment,
            DecisionStatus = credit.DecisionStatus,
            RecommendedAmount = credit.RecommendedAmount,
            RecommendedMonths = credit.RecommendedMonths,
            RecommendedInstallment = credit.RecommendedInstallment,
            DisbursementDate = credit.DisbursementDate,
            PaymentSchedule = credit.PaymentSchedule,
            DecisionNotes = credit.DecisionNotes,
            ClientDeclarationAccepted = credit.ClientDeclarationAccepted,
            ClientDeclarationDate = credit.ClientDeclarationDate,
            DecisionLocation = credit.DecisionLocation,
            DecisionSignatureName = credit.DecisionSignatureName,
            DecisionSignatureDate = credit.DecisionSignatureDate,
            ContractSigned = credit.ContractSigned,
            ContractDate = credit.ContractDate,
            ContractNotes = credit.ContractNotes,
            CreatedBy = credit.CreatedBy,
            EnteredByInitials = credit.EnteredByInitials,
            CreatedAt = credit.CreatedAt,
            Garanties = credit.Garanties.Select(g => new GarantieDto { Description = g.Description, EstimatedValue = g.EstimatedValue }).ToList(),
            Avaliseurs = credit.Avaliseurs.Select(a => new AvaliseurDto { FullName = a.FullName, Phone = a.Phone }).ToList(),
            ProofResidences = credit.ProofResidences.Select(p => new ProofResidenceDto { DocumentPath = p.DocumentPath }).ToList()
        });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permissions.DekreEvaluation)]
    public async Task<IActionResult> Update(int id, UpdateCreditRequestDto dto)
    {
        var credit = await _db.CreditRequests
            .Include(x => x.Garanties)
            .Include(x => x.Avaliseurs)
            .Include(x => x.ProofResidences)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (credit == null) return NotFound();

        credit.Amount = dto.Amount;
        credit.ClientFileNumber = dto.ClientFileNumber;
        credit.LoanNumber = dto.LoanNumber;
        credit.PreviousLoanCount = dto.PreviousLoanCount;
        credit.InterestRate = dto.InterestRate;
        credit.InterestRateType = dto.InterestRateType;
        credit.IsGoodClient = dto.IsGoodClient;
        credit.LateCount = dto.LateCount;
        credit.LoanAmount = dto.LoanAmount;
        credit.LoanStartDate = dto.LoanStartDate;
        credit.FirstPaymentDate = dto.FirstPaymentDate;
        credit.LoanEndDate = dto.LoanEndDate;
        credit.DurationMonths = dto.DurationMonths;
        credit.DurationFortnights = dto.DurationFortnights;
        credit.Purpose = dto.Purpose;
        credit.Status = dto.Status;
        credit.RequestedAmount = dto.RequestedAmount;
        credit.RequestedMonths = dto.RequestedMonths;
        credit.RequestedFortnights = dto.RequestedFortnights;
        credit.RequestedInstallment = dto.RequestedInstallment;
        credit.DecisionStatus = dto.DecisionStatus;
        credit.RecommendedAmount = dto.RecommendedAmount;
        credit.RecommendedMonths = dto.RecommendedMonths;
        credit.RecommendedInstallment = dto.RecommendedInstallment;
        credit.DisbursementDate = dto.DisbursementDate;
        credit.PaymentSchedule = dto.PaymentSchedule;
        credit.DecisionNotes = dto.DecisionNotes;
        credit.ClientDeclarationAccepted = dto.ClientDeclarationAccepted;
        credit.ClientDeclarationDate = dto.ClientDeclarationDate;
        credit.DecisionLocation = dto.DecisionLocation;
        credit.DecisionSignatureName = dto.DecisionSignatureName;
        credit.DecisionSignatureDate = dto.DecisionSignatureDate;
        credit.ContractSigned = dto.ContractSigned;
        credit.ContractDate = dto.ContractDate;
        credit.ContractNotes = dto.ContractNotes;

        _db.Garanties.RemoveRange(credit.Garanties);
        _db.Avaliseurs.RemoveRange(credit.Avaliseurs);
        _db.ProofResidences.RemoveRange(credit.ProofResidences);

        credit.Garanties = dto.Garanties.Select(g => new Garantie { Description = g.Description, EstimatedValue = g.EstimatedValue }).ToList();
        credit.Avaliseurs = dto.Avaliseurs.Select(a => new Avaliseur { FullName = a.FullName, Phone = a.Phone }).ToList();
        credit.ProofResidences = dto.ProofResidences.Select(p => new ProofResidence { DocumentPath = p.DocumentPath }).ToList();

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permissions.DekreEvaluation)]
    public async Task<IActionResult> Delete(int id)
    {
        var credit = await _db.CreditRequests.FindAsync(id);
        if (credit == null) return NotFound();

        _db.CreditRequests.Remove(credit);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
