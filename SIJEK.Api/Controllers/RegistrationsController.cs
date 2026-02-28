using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/registrations")]
[Authorize(Roles = "Ajan Kredi")]
public class RegistrationsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public RegistrationsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpPost("draft")]
    public async Task<ActionResult<RegistrationDraftStatusDto>> SaveDraft(SaveRegistrationDraftDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdValue) || !int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var now = DateTime.UtcNow;

        await using var transaction = await _db.Database.BeginTransactionAsync();

        CreditRequest? credit = null;
        Client? client = null;

        if (!string.IsNullOrWhiteSpace(dto.ClientCode))
        {
            credit = await _db.CreditRequests
                .Include(c => c.Client)
                .Include(c => c.Garanties)
                .Include(c => c.Avaliseurs)
                .Include(c => c.ProofResidences)
                .Include(c => c.Evaluation)
                    .ThenInclude(e => e.InventoryItems)
                .Include(c => c.Evaluation)
                    .ThenInclude(e => e.SalesCycleEntries)
                .Where(c => c.Client.ClientCode == dto.ClientCode)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync();

            if (credit == null)
                return NotFound("KÃ²d kliyan an pa jwenn.");

            client = credit.Client;
        }

        if (client == null)
        {
            if (string.IsNullOrWhiteSpace(dto.Client.FullName))
                return BadRequest("Pou premye etap la, non kliyan an obligatwa.");

            if (dto.Client.BirthDate == null)
                return BadRequest("Pou premye etap la, dat nesans kliyan an obligatwa.");

            var clientCode = await ClientCodeGenerator.GenerateAsync(_db, dto.Client.FullName, dto.Client.BirthDate);
            client = new Client
            {
                FullName = dto.Client.FullName,
                ClientCode = clientCode,
                CreatedAt = now
            };
            ApplyClientUpdates(client, dto.Client);
            _db.Clients.Add(client);
            await _db.SaveChangesAsync();

            credit = new CreditRequest
            {
                ClientId = client.Id,
                Amount = dto.CreditRequest.Amount > 0 ? dto.CreditRequest.Amount : 0m,
                Status = dto.Finalize ? "An etid" : "Draft",
                CreatedBy = userId,
                CreatedAt = now
            };
            ApplyCreditUpdates(credit, dto.CreditRequest, dto.CurrentStep, dto.Finalize);
            credit.Evaluation = BuildOrUpdateEvaluation(null, dto.Evaluation);
            if (dto.Evaluation.InventoryItems.Any(i => !string.IsNullOrWhiteSpace(i.ProductName)))
            {
                credit.Evaluation.InventoryItems = dto.Evaluation.InventoryItems
                    .Where(i => !string.IsNullOrWhiteSpace(i.ProductName))
                    .Select(i => new InventoryItem
                    {
                        ProductName = i.ProductName,
                        SellPrice = i.SellPrice,
                        BuyPrice = i.BuyPrice,
                        Quantity = i.Quantity,
                        TotalSell = i.TotalSell,
                        TotalBuy = i.TotalBuy
                    })
                    .ToList();
            }
            if (dto.Evaluation.SalesCycleEntries.Any(s => s.Month > 0))
            {
                credit.Evaluation.SalesCycleEntries = dto.Evaluation.SalesCycleEntries
                    .Where(s => s.Month > 0)
                    .Select(s => new SalesCycleEntry
                    {
                        Month = s.Month,
                        Amount = s.Amount
                    })
                    .ToList();
            }
            _db.CreditRequests.Add(credit);
            await _db.SaveChangesAsync();
        }
        else
        {
            ApplyClientUpdates(client, dto.Client);
            ApplyCreditUpdates(credit!, dto.CreditRequest, dto.CurrentStep, dto.Finalize);
            credit!.CreatedAt = now;
            credit!.Evaluation = BuildOrUpdateEvaluation(credit.Evaluation, dto.Evaluation);
            await ReplaceCreditCollections(credit, dto.CreditRequest, dto.Evaluation);
            await _db.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        var registration = await BuildRegistrationDto(credit!.Id);
        if (registration == null)
            return StatusCode(500, "Pa kapab rekipere dosye draft la.");

        return Ok(new RegistrationDraftStatusDto
        {
            ClientCode = registration.Client.ClientCode,
            CreditRequestId = registration.CreditRequest.Id,
            Status = registration.CreditRequest.Status,
            CurrentStep = registration.CreditRequest.DecisionStatus,
            LastSavedAt = now,
            Registration = registration
        });
    }

    [HttpGet("draft/{clientCode}")]
    public async Task<ActionResult<RegistrationDraftStatusDto>> GetDraftByClientCode(string clientCode)
    {
        if (string.IsNullOrWhiteSpace(clientCode))
            return BadRequest("KÃ²d kliyan an obligatwa.");

        var credit = await _db.CreditRequests
            .Include(c => c.Client)
            .Where(c => c.Client.ClientCode == clientCode)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync();

        if (credit == null) return NotFound("KÃ²d kliyan an pa jwenn.");

        var registration = await BuildRegistrationDto(credit.Id);
        if (registration == null) return NotFound();

        return Ok(new RegistrationDraftStatusDto
        {
            ClientCode = registration.Client.ClientCode,
            CreditRequestId = registration.CreditRequest.Id,
            Status = registration.CreditRequest.Status,
            CurrentStep = registration.CreditRequest.DecisionStatus,
            LastSavedAt = credit.CreatedAt,
            Registration = registration
        });
    }

    [HttpGet("drafts")]
    public async Task<ActionResult<IEnumerable<RegistrationDraftListItemDto>>> ListDrafts([FromQuery] int limit = 20)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdValue) || !int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var max = Math.Clamp(limit, 1, 100);
        var items = await _db.CreditRequests
            .Include(c => c.Client)
            .Where(c => c.CreatedBy == userId && c.Status == "Draft")
            .OrderByDescending(c => c.CreatedAt)
            .Take(max)
            .Select(c => new RegistrationDraftListItemDto
            {
                ClientCode = c.Client.ClientCode,
                CreditRequestId = c.Id,
                ClientName = c.Client.FullName,
                CurrentStep = c.DecisionStatus,
                LastSavedAt = c.CreatedAt,
                Amount = c.Amount
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<RegistrationDto>> Create(CreateRegistrationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Client.FullName))
            return BadRequest("Non kliyan an obligatwa.");

        if (dto.Client.BirthDate == null)
            return BadRequest("Dat nesans kliyan an obligatwa pou jenere ID.");

        if (dto.CreditRequest.Amount <= 0)
            return BadRequest("Kantite prè a obligatwa.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdValue) || !int.TryParse(userIdValue, out var userId))
            return Unauthorized();
        var createdByFullName = await _db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync();

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var clientCode = await ClientCodeGenerator.GenerateAsync(_db, dto.Client.FullName, dto.Client.BirthDate);

        var client = new Client
        {
            FullName = dto.Client.FullName,
            ClientCode = clientCode,
            Phone = dto.Client.Phone,
            Address = dto.Client.Address,
            CinNif = dto.Client.CinNif,
            Sex = dto.Client.Sex,
            BirthDate = dto.Client.BirthDate,
            BirthPlace = dto.Client.BirthPlace,
            EducationLevel = dto.Client.EducationLevel,
            Nickname = dto.Client.Nickname,
            MaritalStatus = dto.Client.MaritalStatus,
            Profession = dto.Client.Profession,
            HomeOwnership = dto.Client.HomeOwnership,
            Section = dto.Client.Section,
            Locality = dto.Client.Locality,
            Zone = dto.Client.Zone,
            MotherName = dto.Client.MotherName,
            MotherAlive = dto.Client.MotherAlive,
            ChildrenCount = dto.Client.ChildrenCount,
            DependentsCount = dto.Client.DependentsCount,
            BusinessActivity = dto.Client.BusinessActivity,
            BusinessSector = dto.Client.BusinessSector,
            BusinessAddress = dto.Client.BusinessAddress,
            ReferenceName = dto.Client.ReferenceName,
            ReferenceAddress = dto.Client.ReferenceAddress,
            ReferencePhone = dto.Client.ReferencePhone,
            SpouseFullName = dto.Client.SpouseFullName,
            SpouseBirthDate = dto.Client.SpouseBirthDate,
            SpouseIdNumber = dto.Client.SpouseIdNumber,
            SpouseBirthPlace = dto.Client.SpouseBirthPlace,
            SpouseProfession = dto.Client.SpouseProfession,
            SpouseActivity = dto.Client.SpouseActivity,
            SpouseAddress = dto.Client.SpouseAddress,
            SpouseSex = dto.Client.SpouseSex,
            SpouseSince = dto.Client.SpouseSince,
            SpousePhone = dto.Client.SpousePhone,
            ProfilePhotoDataUrl = dto.Client.ProfilePhotoDataUrl,
            IdPhotoDataUrl = dto.Client.IdPhotoDataUrl,
            GpsLatitude = dto.Client.GpsLatitude,
            GpsLongitude = dto.Client.GpsLongitude,
            CreatedAt = DateTime.UtcNow
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var loanAmount = dto.CreditRequest.LoanAmount ?? dto.CreditRequest.Amount;

        var credit = new CreditRequest
        {
            ClientId = client.Id,
            Amount = dto.CreditRequest.Amount,
            ClientFileNumber = dto.CreditRequest.ClientFileNumber,
            LoanNumber = dto.CreditRequest.LoanNumber,
            PreviousLoanCount = dto.CreditRequest.PreviousLoanCount,
            InterestRate = dto.CreditRequest.InterestRate,
            InterestRateType = dto.CreditRequest.InterestRateType,
            IsGoodClient = dto.CreditRequest.IsGoodClient,
            LateCount = dto.CreditRequest.LateCount,
            LoanAmount = loanAmount,
            LoanStartDate = dto.CreditRequest.LoanStartDate,
            FirstPaymentDate = dto.CreditRequest.FirstPaymentDate,
            LoanEndDate = dto.CreditRequest.LoanEndDate,
            DurationMonths = dto.CreditRequest.DurationMonths,
            DurationFortnights = dto.CreditRequest.DurationFortnights,
            Purpose = dto.CreditRequest.Purpose,
            Status = string.IsNullOrWhiteSpace(dto.CreditRequest.Status) ? "An etid" : dto.CreditRequest.Status,
            RequestedAmount = dto.CreditRequest.RequestedAmount,
            RequestedMonths = dto.CreditRequest.RequestedMonths,
            RequestedFortnights = dto.CreditRequest.RequestedFortnights,
            RequestedInstallment = dto.CreditRequest.RequestedInstallment,
            DecisionStatus = dto.CreditRequest.DecisionStatus,
            RecommendedAmount = dto.CreditRequest.RecommendedAmount,
            RecommendedMonths = dto.CreditRequest.RecommendedMonths,
            RecommendedInstallment = dto.CreditRequest.RecommendedInstallment,
            DisbursementDate = dto.CreditRequest.DisbursementDate,
            PaymentSchedule = dto.CreditRequest.PaymentSchedule,
            DecisionNotes = dto.CreditRequest.DecisionNotes,
            ClientDeclarationAccepted = dto.CreditRequest.ClientDeclarationAccepted,
            ClientDeclarationDate = dto.CreditRequest.ClientDeclarationDate,
            DecisionLocation = dto.CreditRequest.DecisionLocation,
            DecisionSignatureName = dto.CreditRequest.DecisionSignatureName,
            DecisionSignatureDate = dto.CreditRequest.DecisionSignatureDate,
            ContractSigned = dto.CreditRequest.ContractSigned,
            ContractDate = dto.CreditRequest.ContractDate,
            ContractNotes = dto.CreditRequest.ContractNotes,
            CreatedBy = userId,
            EnteredByInitials = InitialsHelper.Build(createdByFullName),
            CreatedAt = DateTime.UtcNow,
            Garanties = dto.CreditRequest.Garanties.Select(g => new Garantie { Description = g.Description, EstimatedValue = g.EstimatedValue }).ToList(),
            Avaliseurs = dto.CreditRequest.Avaliseurs.Select(a => new Avaliseur { FullName = a.FullName, Phone = a.Phone }).ToList(),
            ProofResidences = dto.CreditRequest.ProofResidences.Select(p => new ProofResidence { DocumentPath = p.DocumentPath }).ToList()
        };

        credit.Evaluation = new CreditEvaluation
        {
            DailySales = dto.Evaluation.DailySales,
            WeeklySales = dto.Evaluation.WeeklySales,
            MonthlySales = dto.Evaluation.MonthlySales,
            TotalInventory = dto.Evaluation.TotalInventory,
            OtherIncome = dto.Evaluation.OtherIncome,
            CashOnHand = dto.Evaluation.CashOnHand,
            FamilyExpenses = dto.Evaluation.FamilyExpenses,
            AccountsReceivable = dto.Evaluation.AccountsReceivable,
            OtherDebts = dto.Evaluation.OtherDebts,
            MaxSales = dto.Evaluation.MaxSales,
            AvgSales = dto.Evaluation.AvgSales,
            MinSales = dto.Evaluation.MinSales,
            InventoryItems = dto.Evaluation.InventoryItems.Select(i => new InventoryItem
            {
                ProductName = i.ProductName,
                SellPrice = i.SellPrice,
                BuyPrice = i.BuyPrice,
                Quantity = i.Quantity,
                TotalSell = i.Quantity.HasValue && i.SellPrice.HasValue ? i.Quantity.Value * i.SellPrice.Value : i.TotalSell,
                TotalBuy = i.Quantity.HasValue && i.BuyPrice.HasValue ? i.Quantity.Value * i.BuyPrice.Value : i.TotalBuy
            }).ToList(),
            SalesCycleEntries = dto.Evaluation.SalesCycleEntries.Select(s => new SalesCycleEntry
            {
                Month = s.Month,
                Amount = s.Amount
            }).ToList()
        };

        _db.CreditRequests.Add(credit);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        var response = await BuildRegistrationDto(credit.Id);
        return CreatedAtAction(nameof(GetById), new { id = credit.Id }, response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RegistrationDto>> GetById(int id)
    {
        var result = await BuildRegistrationDto(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    private async Task<RegistrationDto?> BuildRegistrationDto(int creditId)
    {
        var credit = await _db.CreditRequests
            .Include(c => c.Client)
            .Include(c => c.Garanties)
            .Include(c => c.Avaliseurs)
            .Include(c => c.ProofResidences)
            .Include(c => c.Evaluation)
                .ThenInclude(e => e.InventoryItems)
            .Include(c => c.Evaluation)
                .ThenInclude(e => e.SalesCycleEntries)
            .FirstOrDefaultAsync(c => c.Id == creditId);

        if (credit == null) return null;

        var client = credit.Client;
        var evaluation = credit.Evaluation ?? new CreditEvaluation();

        return new RegistrationDto
        {
            Client = new ClientDto
            {
                Id = client.Id,
                FullName = client.FullName,
                ClientCode = client.ClientCode,
                Phone = client.Phone,
                Address = client.Address,
                CinNif = client.CinNif,
                Sex = client.Sex,
                BirthDate = client.BirthDate,
                BirthPlace = client.BirthPlace,
                EducationLevel = client.EducationLevel,
                Nickname = client.Nickname,
                MaritalStatus = client.MaritalStatus,
                Profession = client.Profession,
                HomeOwnership = client.HomeOwnership,
                Section = client.Section,
                Locality = client.Locality,
                Zone = client.Zone,
                MotherName = client.MotherName,
                MotherAlive = client.MotherAlive,
                ChildrenCount = client.ChildrenCount,
                DependentsCount = client.DependentsCount,
                BusinessActivity = client.BusinessActivity,
                BusinessSector = client.BusinessSector,
                BusinessAddress = client.BusinessAddress,
                ReferenceName = client.ReferenceName,
                ReferenceAddress = client.ReferenceAddress,
                ReferencePhone = client.ReferencePhone,
                SpouseFullName = client.SpouseFullName,
                SpouseBirthDate = client.SpouseBirthDate,
                SpouseIdNumber = client.SpouseIdNumber,
                SpouseBirthPlace = client.SpouseBirthPlace,
                SpouseProfession = client.SpouseProfession,
                SpouseActivity = client.SpouseActivity,
                SpouseAddress = client.SpouseAddress,
                SpouseSex = client.SpouseSex,
                SpouseSince = client.SpouseSince,
                SpousePhone = client.SpousePhone,
                ProfilePhotoDataUrl = client.ProfilePhotoDataUrl,
                IdPhotoDataUrl = client.IdPhotoDataUrl,
                GpsLatitude = client.GpsLatitude,
                GpsLongitude = client.GpsLongitude,
                CreatedAt = client.CreatedAt
            },
            CreditRequest = new CreditRequestDto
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
            },
            Evaluation = new CreditEvaluationDto
            {
                DailySales = evaluation.DailySales,
                WeeklySales = evaluation.WeeklySales,
                MonthlySales = evaluation.MonthlySales,
                TotalInventory = evaluation.TotalInventory,
                OtherIncome = evaluation.OtherIncome,
                CashOnHand = evaluation.CashOnHand,
                FamilyExpenses = evaluation.FamilyExpenses,
                AccountsReceivable = evaluation.AccountsReceivable,
                OtherDebts = evaluation.OtherDebts,
                MaxSales = evaluation.MaxSales,
                AvgSales = evaluation.AvgSales,
                MinSales = evaluation.MinSales,
                InventoryItems = evaluation.InventoryItems.Select(i => new InventoryItemDto
                {
                    ProductName = i.ProductName,
                    SellPrice = i.SellPrice,
                    BuyPrice = i.BuyPrice,
                    Quantity = i.Quantity,
                    TotalSell = i.TotalSell,
                    TotalBuy = i.TotalBuy
                }).ToList(),
                SalesCycleEntries = evaluation.SalesCycleEntries.Select(s => new SalesCycleEntryDto
                {
                    Month = s.Month,
                    Amount = s.Amount
                }).ToList()
            }
        };
    }

    private static void ApplyClientUpdates(Client client, CreateClientDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.FullName)) client.FullName = dto.FullName;
        client.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? client.Phone : dto.Phone;
        client.Address = string.IsNullOrWhiteSpace(dto.Address) ? client.Address : dto.Address;
        client.CinNif = string.IsNullOrWhiteSpace(dto.CinNif) ? client.CinNif : dto.CinNif;
        client.Sex = string.IsNullOrWhiteSpace(dto.Sex) ? client.Sex : dto.Sex;
        client.BirthDate = dto.BirthDate ?? client.BirthDate;
        client.BirthPlace = string.IsNullOrWhiteSpace(dto.BirthPlace) ? client.BirthPlace : dto.BirthPlace;
        client.EducationLevel = string.IsNullOrWhiteSpace(dto.EducationLevel) ? client.EducationLevel : dto.EducationLevel;
        client.Nickname = string.IsNullOrWhiteSpace(dto.Nickname) ? client.Nickname : dto.Nickname;
        client.MaritalStatus = string.IsNullOrWhiteSpace(dto.MaritalStatus) ? client.MaritalStatus : dto.MaritalStatus;
        client.Profession = string.IsNullOrWhiteSpace(dto.Profession) ? client.Profession : dto.Profession;
        client.HomeOwnership = string.IsNullOrWhiteSpace(dto.HomeOwnership) ? client.HomeOwnership : dto.HomeOwnership;
        client.Section = string.IsNullOrWhiteSpace(dto.Section) ? client.Section : dto.Section;
        client.Locality = string.IsNullOrWhiteSpace(dto.Locality) ? client.Locality : dto.Locality;
        client.Zone = string.IsNullOrWhiteSpace(dto.Zone) ? client.Zone : dto.Zone;
        client.MotherName = string.IsNullOrWhiteSpace(dto.MotherName) ? client.MotherName : dto.MotherName;
        client.MotherAlive = dto.MotherAlive ?? client.MotherAlive;
        client.ChildrenCount = dto.ChildrenCount ?? client.ChildrenCount;
        client.DependentsCount = dto.DependentsCount ?? client.DependentsCount;
        client.BusinessActivity = string.IsNullOrWhiteSpace(dto.BusinessActivity) ? client.BusinessActivity : dto.BusinessActivity;
        client.BusinessSector = string.IsNullOrWhiteSpace(dto.BusinessSector) ? client.BusinessSector : dto.BusinessSector;
        client.BusinessAddress = string.IsNullOrWhiteSpace(dto.BusinessAddress) ? client.BusinessAddress : dto.BusinessAddress;
        client.ReferenceName = string.IsNullOrWhiteSpace(dto.ReferenceName) ? client.ReferenceName : dto.ReferenceName;
        client.ReferenceAddress = string.IsNullOrWhiteSpace(dto.ReferenceAddress) ? client.ReferenceAddress : dto.ReferenceAddress;
        client.ReferencePhone = string.IsNullOrWhiteSpace(dto.ReferencePhone) ? client.ReferencePhone : dto.ReferencePhone;
        client.SpouseFullName = string.IsNullOrWhiteSpace(dto.SpouseFullName) ? client.SpouseFullName : dto.SpouseFullName;
        client.SpouseBirthDate = dto.SpouseBirthDate ?? client.SpouseBirthDate;
        client.SpouseIdNumber = string.IsNullOrWhiteSpace(dto.SpouseIdNumber) ? client.SpouseIdNumber : dto.SpouseIdNumber;
        client.SpouseBirthPlace = string.IsNullOrWhiteSpace(dto.SpouseBirthPlace) ? client.SpouseBirthPlace : dto.SpouseBirthPlace;
        client.SpouseProfession = string.IsNullOrWhiteSpace(dto.SpouseProfession) ? client.SpouseProfession : dto.SpouseProfession;
        client.SpouseActivity = string.IsNullOrWhiteSpace(dto.SpouseActivity) ? client.SpouseActivity : dto.SpouseActivity;
        client.SpouseAddress = string.IsNullOrWhiteSpace(dto.SpouseAddress) ? client.SpouseAddress : dto.SpouseAddress;
        client.SpouseSex = string.IsNullOrWhiteSpace(dto.SpouseSex) ? client.SpouseSex : dto.SpouseSex;
        client.SpouseSince = string.IsNullOrWhiteSpace(dto.SpouseSince) ? client.SpouseSince : dto.SpouseSince;
        client.SpousePhone = string.IsNullOrWhiteSpace(dto.SpousePhone) ? client.SpousePhone : dto.SpousePhone;
        client.ProfilePhotoDataUrl = string.IsNullOrWhiteSpace(dto.ProfilePhotoDataUrl) ? client.ProfilePhotoDataUrl : dto.ProfilePhotoDataUrl;
        client.IdPhotoDataUrl = string.IsNullOrWhiteSpace(dto.IdPhotoDataUrl) ? client.IdPhotoDataUrl : dto.IdPhotoDataUrl;
        client.GpsLatitude = dto.GpsLatitude ?? client.GpsLatitude;
        client.GpsLongitude = dto.GpsLongitude ?? client.GpsLongitude;
    }

    private static void ApplyCreditUpdates(CreditRequest credit, CreateCreditRequestDto dto, string? currentStep, bool finalize)
    {
        if (dto.Amount > 0) credit.Amount = dto.Amount;
        credit.ClientFileNumber = string.IsNullOrWhiteSpace(dto.ClientFileNumber) ? credit.ClientFileNumber : dto.ClientFileNumber;
        credit.LoanNumber = string.IsNullOrWhiteSpace(dto.LoanNumber) ? credit.LoanNumber : dto.LoanNumber;
        credit.PreviousLoanCount = dto.PreviousLoanCount ?? credit.PreviousLoanCount;
        credit.InterestRate = dto.InterestRate ?? credit.InterestRate;
        credit.InterestRateType = string.IsNullOrWhiteSpace(dto.InterestRateType) ? credit.InterestRateType : dto.InterestRateType;
        credit.IsGoodClient = dto.IsGoodClient ?? credit.IsGoodClient;
        credit.LateCount = dto.LateCount ?? credit.LateCount;
        credit.LoanAmount = dto.LoanAmount ?? credit.LoanAmount;
        credit.LoanStartDate = dto.LoanStartDate ?? credit.LoanStartDate;
        credit.FirstPaymentDate = dto.FirstPaymentDate ?? credit.FirstPaymentDate;
        credit.LoanEndDate = dto.LoanEndDate ?? credit.LoanEndDate;
        credit.DurationMonths = dto.DurationMonths ?? credit.DurationMonths;
        credit.DurationFortnights = dto.DurationFortnights ?? credit.DurationFortnights;
        credit.Purpose = string.IsNullOrWhiteSpace(dto.Purpose) ? credit.Purpose : dto.Purpose;
        credit.RequestedAmount = dto.RequestedAmount ?? credit.RequestedAmount;
        credit.RequestedMonths = dto.RequestedMonths ?? credit.RequestedMonths;
        credit.RequestedFortnights = dto.RequestedFortnights ?? credit.RequestedFortnights;
        credit.RequestedInstallment = dto.RequestedInstallment ?? credit.RequestedInstallment;
        credit.RecommendedAmount = dto.RecommendedAmount ?? credit.RecommendedAmount;
        credit.RecommendedMonths = dto.RecommendedMonths ?? credit.RecommendedMonths;
        credit.RecommendedInstallment = dto.RecommendedInstallment ?? credit.RecommendedInstallment;
        credit.DisbursementDate = dto.DisbursementDate ?? credit.DisbursementDate;
        credit.PaymentSchedule = string.IsNullOrWhiteSpace(dto.PaymentSchedule) ? credit.PaymentSchedule : dto.PaymentSchedule;
        credit.DecisionNotes = string.IsNullOrWhiteSpace(dto.DecisionNotes) ? credit.DecisionNotes : dto.DecisionNotes;
        credit.ClientDeclarationAccepted = dto.ClientDeclarationAccepted ?? credit.ClientDeclarationAccepted;
        credit.ClientDeclarationDate = dto.ClientDeclarationDate ?? credit.ClientDeclarationDate;
        credit.DecisionLocation = string.IsNullOrWhiteSpace(dto.DecisionLocation) ? credit.DecisionLocation : dto.DecisionLocation;
        credit.DecisionSignatureName = string.IsNullOrWhiteSpace(dto.DecisionSignatureName) ? credit.DecisionSignatureName : dto.DecisionSignatureName;
        credit.DecisionSignatureDate = dto.DecisionSignatureDate ?? credit.DecisionSignatureDate;
        credit.ContractSigned = dto.ContractSigned ?? credit.ContractSigned;
        credit.ContractDate = dto.ContractDate ?? credit.ContractDate;
        credit.ContractNotes = string.IsNullOrWhiteSpace(dto.ContractNotes) ? credit.ContractNotes : dto.ContractNotes;
        credit.DecisionStatus = string.IsNullOrWhiteSpace(currentStep) ? credit.DecisionStatus : currentStep;
        credit.Status = finalize ? "An etid" : "Draft";
    }

    private static CreditEvaluation BuildOrUpdateEvaluation(CreditEvaluation? existing, CreditEvaluationDto dto)
    {
        var evaluation = existing ?? new CreditEvaluation();
        evaluation.DailySales = dto.DailySales ?? evaluation.DailySales;
        evaluation.WeeklySales = dto.WeeklySales ?? evaluation.WeeklySales;
        evaluation.MonthlySales = dto.MonthlySales ?? evaluation.MonthlySales;
        evaluation.TotalInventory = dto.TotalInventory ?? evaluation.TotalInventory;
        evaluation.OtherIncome = dto.OtherIncome ?? evaluation.OtherIncome;
        evaluation.CashOnHand = dto.CashOnHand ?? evaluation.CashOnHand;
        evaluation.FamilyExpenses = dto.FamilyExpenses ?? evaluation.FamilyExpenses;
        evaluation.AccountsReceivable = dto.AccountsReceivable ?? evaluation.AccountsReceivable;
        evaluation.OtherDebts = dto.OtherDebts ?? evaluation.OtherDebts;
        evaluation.MaxSales = dto.MaxSales ?? evaluation.MaxSales;
        evaluation.AvgSales = dto.AvgSales ?? evaluation.AvgSales;
        evaluation.MinSales = dto.MinSales ?? evaluation.MinSales;
        return evaluation;
    }

    private async Task ReplaceCreditCollections(CreditRequest credit, CreateCreditRequestDto dto, CreditEvaluationDto evaluationDto)
    {
        if (dto.Garanties.Any(g => !string.IsNullOrWhiteSpace(g.Description)))
        {
            var existingGaranties = await _db.Garanties.Where(g => g.CreditRequestId == credit.Id).ToListAsync();
            _db.Garanties.RemoveRange(existingGaranties);
            credit.Garanties = dto.Garanties
                .Where(g => !string.IsNullOrWhiteSpace(g.Description))
                .Select(g => new Garantie { Description = g.Description, EstimatedValue = g.EstimatedValue, CreditRequestId = credit.Id })
                .ToList();
        }

        if (dto.Avaliseurs.Any(a => !string.IsNullOrWhiteSpace(a.FullName)))
        {
            var existingAvaliseurs = await _db.Avaliseurs.Where(a => a.CreditRequestId == credit.Id).ToListAsync();
            _db.Avaliseurs.RemoveRange(existingAvaliseurs);
            credit.Avaliseurs = dto.Avaliseurs
                .Where(a => !string.IsNullOrWhiteSpace(a.FullName))
                .Select(a => new Avaliseur { FullName = a.FullName, Phone = a.Phone, CreditRequestId = credit.Id })
                .ToList();
        }

        if (dto.ProofResidences.Any(p => !string.IsNullOrWhiteSpace(p.DocumentPath)))
        {
            var existingProofs = await _db.ProofResidences.Where(p => p.CreditRequestId == credit.Id).ToListAsync();
            _db.ProofResidences.RemoveRange(existingProofs);
            credit.ProofResidences = dto.ProofResidences
                .Where(p => !string.IsNullOrWhiteSpace(p.DocumentPath))
                .Select(p => new ProofResidence { DocumentPath = p.DocumentPath, CreditRequestId = credit.Id })
                .ToList();
        }

        if (evaluationDto.InventoryItems.Any(i => !string.IsNullOrWhiteSpace(i.ProductName)))
        {
            var existingInventory = await _db.InventoryItems.Where(i => i.CreditEvaluationId == credit.Evaluation!.Id).ToListAsync();
            _db.InventoryItems.RemoveRange(existingInventory);
            credit.Evaluation!.InventoryItems = evaluationDto.InventoryItems
                .Where(i => !string.IsNullOrWhiteSpace(i.ProductName))
                .Select(i => new InventoryItem
                {
                    CreditEvaluationId = credit.Evaluation.Id,
                    ProductName = i.ProductName,
                    SellPrice = i.SellPrice,
                    BuyPrice = i.BuyPrice,
                    Quantity = i.Quantity,
                    TotalSell = i.TotalSell,
                    TotalBuy = i.TotalBuy
                })
                .ToList();
        }

        if (evaluationDto.SalesCycleEntries.Any(s => s.Month > 0))
        {
            var existingSales = await _db.SalesCycleEntries.Where(s => s.CreditEvaluationId == credit.Evaluation!.Id).ToListAsync();
            _db.SalesCycleEntries.RemoveRange(existingSales);
            credit.Evaluation!.SalesCycleEntries = evaluationDto.SalesCycleEntries
                .Where(s => s.Month > 0)
                .Select(s => new SalesCycleEntry
                {
                    CreditEvaluationId = credit.Evaluation.Id,
                    Month = s.Month,
                    Amount = s.Amount
                })
                .ToList();
        }
    }
}
