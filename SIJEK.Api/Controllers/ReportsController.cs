using CsvHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIJEK.Api.DTOs;
using System.Globalization;
using System.IO;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin,Ajan Kredi,Sekrete Kredi,Direkte Kredi,Direkte Jeneral,Kontab,Rekouvreman")]
public class ReportsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ReportsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("swivi/aktif")]
    [Authorize(Policy = Permissions.SwiviAktif)]
    public async Task<IActionResult> SwiviAktif([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("Aktif");
        return Export(data, format, "swivi_aktif");
    }

    [HttpGet("swivi/an-reta")]
    [Authorize(Policy = Permissions.SwiviAnReta)]
    public async Task<IActionResult> SwiviAnReta([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("An reta");
        return Export(data, format, "swivi_an_reta");
    }

    [HttpGet("swivi/dekese")]
    [Authorize(Policy = Permissions.SwiviDekese)]
    public async Task<IActionResult> SwiviDekese([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("Dekese");
        return Export(data, format, "swivi_dekese");
    }

    [HttpGet("swivi/peye")]
    [Authorize(Policy = Permissions.SwiviPeye)]
    public async Task<IActionResult> SwiviPeye([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("Peye");
        return Export(data, format, "swivi_peye");
    }

    [HttpGet("swivi/apwouve")]
    [Authorize(Policy = Permissions.SwiviApwouve)]
    public async Task<IActionResult> SwiviApwouve([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("Apwouve");
        return Export(data, format, "swivi_apwouve");
    }

    [HttpGet("swivi/vizit")]
    [Authorize(Policy = Permissions.SwiviVizit)]
    public async Task<IActionResult> SwiviVizit([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("Vizit");
        return Export(data, format, "swivi_vizit");
    }

    [HttpGet("opef/rapo-kliyan-dekese")]
    [Authorize(Policy = Permissions.OpefRapokliyanDekese)]
    public async Task<IActionResult> OpefDekese([FromQuery] string? format)
    {
        var data = await CreditRequestStatusReport("Dekese");
        return Export(data, format, "opef_rapo_kliyan_dekese");
    }

    [HttpGet("opef/rezime")]
    [Authorize(Policy = Permissions.OpefRaporezimePeriyod)]
    public async Task<IActionResult> OpefRezime([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var range = DateRange(from, to);

        var totalDisbursed = await _db.Disbursements
            .Where(d => d.DisbursementDate >= range.from && d.DisbursementDate <= range.to)
            .SumAsync(d => (decimal?)d.Amount) ?? 0m;

        var totalPayments = await _db.Payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var summary = new[]
        {
            new
            {
                From = range.from,
                To = range.to,
                TotalDisbursed = totalDisbursed,
                TotalPayments = totalPayments,
                Net = totalDisbursed - totalPayments
            }
        };

        return Export(summary, format, "opef_rezime");
    }

    [HttpGet("opef/eta-rezilta")]
    [Authorize(Policy = Permissions.OpefEtaRezilta)]
    public async Task<IActionResult> OpefEtaRezilta([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var range = DateRange(from, to);

        var totalDisbursed = await _db.Disbursements
            .Where(d => d.DisbursementDate >= range.from && d.DisbursementDate <= range.to)
            .SumAsync(d => (decimal?)d.Amount) ?? 0m;

        var totalPayments = await _db.Payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var report = new[]
        {
            new
            {
                From = range.from,
                To = range.to,
                Income = totalPayments,
                Expenses = totalDisbursed,
                Result = totalPayments - totalDisbursed
            }
        };

        return Export(report, format, "opef_eta_rezilta");
    }

    [HttpGet("opef/bilan")]
    [Authorize(Policy = Permissions.OpefBilan)]
    public async Task<IActionResult> OpefBilan([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var range = DateRange(from, to);

        var totalDisbursed = await _db.Disbursements
            .Where(d => d.DisbursementDate >= range.from && d.DisbursementDate <= range.to)
            .SumAsync(d => (decimal?)d.Amount) ?? 0m;

        var totalPayments = await _db.Payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var report = new[]
        {
            new
            {
                From = range.from,
                To = range.to,
                Assets = totalDisbursed,
                Liabilities = totalPayments,
                Balance = totalDisbursed - totalPayments
            }
        };

        return Export(report, format, "opef_bilan");
    }

    [HttpGet("opef/pa-sosyal")]
    [Authorize(Policy = Permissions.OpefRapoPaSosyal)]
    public async Task<IActionResult> OpefPaSosyal([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var report = await BuildInvestorReportData(from, to);
        return Export(report.CapitalRows, format, "opef_rapo_pa_sosyal");
    }

    [HttpGet("opef/bnr")]
    [Authorize(Policy = Permissions.OpefBnr)]
    public async Task<IActionResult> OpefBnr([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var report = await BuildInvestorReportData(from, to);
        var rows = report.ProfitRows
            .Select(row => new InvestorBnrExportRow
            {
                FullName = row.FullName,
                InitialCapital = report.CapitalRows.FirstOrDefault(x => x.InvestorId == row.InvestorId)?.InitialCapital ?? 0m,
                TotalDeposits = report.CapitalRows.FirstOrDefault(x => x.InvestorId == row.InvestorId)?.TotalDeposits ?? 0m,
                TotalWithdrawals = report.CapitalRows.FirstOrDefault(x => x.InvestorId == row.InvestorId)?.TotalWithdrawals ?? 0m,
                NetProfit = row.ProfitShare,
                Reserve = 0m,
                FinalCapital = row.FinalCapital
            })
            .ToList();

        return Export(rows, format, "opef_bnr");
    }

    [HttpGet("opef/repatisyon-benefis")]
    [Authorize(Policy = Permissions.OpefRaporepartisyonBenefis)]
    public async Task<IActionResult> OpefRepatisyonBenefis([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var report = await BuildInvestorReportData(from, to);
        var rows = report.ProfitRows
            .Select((row, index) =>
            {
                var nameParts = (row.FullName ?? string.Empty)
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                return new InvestorBenefitSplitExportRow
                {
                    No = index + 1,
                    Code = row.Code?.ToLowerInvariant() ?? string.Empty,
                    FirstName = nameParts.Length > 0 ? nameParts[0] : row.FullName,
                    LastName = nameParts.Length > 1 ? string.Join(' ', nameParts.Skip(1)) : string.Empty,
                    InvestedCapital = row.InvestedCapital,
                    ProfitShare = row.ProfitShare,
                    Balance = row.ProfitShare - row.InvestedCapital
                };
            })
            .ToList();

        return Export(rows, format, "opef_repatisyon_benefis");
    }

    [HttpGet("pf/kalandriye")]
    [Authorize(Policy = Permissions.PfKrediKalandriye)]
    public async Task<IActionResult> PfKalandriye([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var range = DateRange(from, to);
        var items = await _db.Payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .Select(p => new { p.CreditRequestId, p.PaymentDate, p.Amount, p.Status })
            .ToListAsync();

        return Export(items, format, "pf_kalandriye");
    }

    [HttpGet("pf/kalandriye/fomil")]
    [Authorize(Policy = Permissions.PfKrediKalandriye)]
    public async Task<IActionResult> PfKalandriyeFomil([FromQuery] int creditRequestId, [FromQuery] string? format)
    {
        var credit = await _db.CreditRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == creditRequestId);

        if (credit == null)
            return NotFound(new { message = "Kredi a pa jwenn." });

        var rows = BuildPaymentFormulaRows(credit);
        return Export(rows, format, $"pf_kalandriye_fomil_{creditRequestId}");
    }

    [HttpGet("pf/similasyon-amortisman")]
    [Authorize(Policy = Permissions.PfKrediSimilasyonAmortisman)]
    public async Task<IActionResult> PfSimilasyon([FromQuery] int? creditRequestId, [FromQuery] string? format)
    {
        var query = _db.Payments.AsQueryable();
        if (creditRequestId.HasValue)
            query = query.Where(p => p.CreditRequestId == creditRequestId.Value);

        var items = await query
            .Select(p => new { p.CreditRequestId, p.PaymentDate, p.Amount })
            .ToListAsync();

        return Export(items, format, "pf_similasyon_amortisman");
    }

    [HttpGet("kourant/rekiperasyon")]
    [Authorize(Policy = Permissions.KourantRapoRekiperasyon)]
    public async Task<IActionResult> KourantRekiperasyon([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? format)
    {
        var range = DateRange(from, to);
        var items = await _db.Payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .Select(p => new { p.CreditRequestId, p.PaymentDate, p.Amount })
            .ToListAsync();

        return Export(items, format, "kourant_rekiperasyon");
    }

    [HttpGet("clients")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> ClientsReport([FromQuery] string? format)
    {
        var exportFormat = string.IsNullOrWhiteSpace(format) ? "xlsx" : format;
        var clients = await _db.Clients
            .Include(c => c.CreditRequests)
                .ThenInclude(cr => cr.Avaliseurs)
            .Include(c => c.CreditRequests)
                .ThenInclude(cr => cr.Payments)
            .ToListAsync();

        var items = BuildClientRepetwaRows(clients);

        if (string.Equals(exportFormat, "xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(exportFormat, "excel", StringComparison.OrdinalIgnoreCase))
        {
            var bytes = GenerateClientRepetwaExcel(items);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "clients_report.xlsx");
        }

        return Export(items, exportFormat, "clients_report");
    }

    [HttpGet("registrations/full")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> RegistrationsFullReport([FromQuery] string? format)
    {
        var credits = await _db.CreditRequests
            .Include(c => c.Client)
            .Include(c => c.Evaluation)
            .Include(c => c.Garanties)
            .Include(c => c.Avaliseurs)
            .Include(c => c.ProofResidences)
            .Include(c => c.CreatedByUser)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var rows = BuildRegistrationRows(credits);

        var exportFormat = string.IsNullOrWhiteSpace(format) ? "xlsx" : format;
        if (string.Equals(exportFormat, "xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(exportFormat, "excel", StringComparison.OrdinalIgnoreCase))
        {
            var bytes = GenerateClientCreditDetailedExcel(rows);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "rapo_anrejistreman_konple.xlsx");
        }
        if (string.Equals(exportFormat, "pdf", StringComparison.OrdinalIgnoreCase))
        {
            var bytes = GenerateRegistrationFormsPdf(rows);
            return File(bytes, "application/pdf", "rapo_anrejistreman_konple.pdf");
        }
        return Export(rows, exportFormat, "rapo_anrejistreman_konple");
    }

    [HttpGet("forms/avalize")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> AvalizeForm([FromQuery] int creditRequestId, [FromQuery] FormFieldOverrides? overrides)
    {
        if (creditRequestId <= 0) return BadRequest("creditRequestId pa valid.");
        var row = await GetRegistrationRowByCreditRequestId(creditRequestId);
        if (row == null) return NotFound("Dosye kredi a pa jwenn.");

        var bytes = GenerateAvalizeFormPdf(row, overrides);
        return File(bytes, "application/pdf", $"fom_avalize_{creditRequestId}.pdf");
    }

    [HttpGet("forms/dekesman")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> DekesmanForm([FromQuery] int creditRequestId, [FromQuery] FormFieldOverrides? overrides)
    {
        if (creditRequestId <= 0) return BadRequest("creditRequestId pa valid.");
        var row = await GetRegistrationRowByCreditRequestId(creditRequestId);
        if (row == null) return NotFound("Dosye kredi a pa jwenn.");

        var bytes = GenerateDekesmanFormPdf(row, overrides);
        return File(bytes, "application/pdf", $"fom_dekesman_{creditRequestId}.pdf");
    }

    [HttpGet("forms/garanti")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> GarantiForm([FromQuery] int creditRequestId, [FromQuery] FormFieldOverrides? overrides)
    {
        if (creditRequestId <= 0) return BadRequest("creditRequestId pa valid.");
        var row = await GetRegistrationRowByCreditRequestId(creditRequestId);
        if (row == null) return NotFound("Dosye kredi a pa jwenn.");

        var bytes = GenerateGarantiFormPdf(row, overrides);
        return File(bytes, "application/pdf", $"fom_garanti_{creditRequestId}.pdf");
    }

    [HttpGet("forms/otorizasyon")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> OtorizasyonForm([FromQuery] int creditRequestId, [FromQuery] FormFieldOverrides? overrides)
    {
        if (creditRequestId <= 0) return BadRequest("creditRequestId pa valid.");
        var row = await GetRegistrationRowByCreditRequestId(creditRequestId);
        if (row == null) return NotFound("Dosye kredi a pa jwenn.");

        var bytes = GenerateOtorizasyonFormPdf(row, overrides);
        return File(bytes, "application/pdf", $"fom_otorizasyon_{creditRequestId}.pdf");
    }

    [HttpGet("opef/workbook-konple")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> OpefWorkbookKonple([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var range = DateRange(from, to);

        List<ClientRepetwaExportRow> clientRows;
        List<RegistrationFullReportRow> creditRows;
        List<Payment> payments;
        List<Disbursement> disbursements;
        List<Investor> investors;

        try
        {
            var clients = await _db.Clients
                .Include(c => c.CreditRequests)
                    .ThenInclude(cr => cr.Avaliseurs)
                .Include(c => c.CreditRequests)
                    .ThenInclude(cr => cr.Payments)
                .ToListAsync();

            var credits = await _db.CreditRequests
                .Include(c => c.Client)
                .Include(c => c.Evaluation)
                .Include(c => c.Garanties)
                .Include(c => c.Avaliseurs)
                .Include(c => c.ProofResidences)
                .Include(c => c.CreatedByUser)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            clientRows = BuildClientRepetwaRows(clients);
            creditRows = BuildRegistrationRows(credits);
        }
        catch (SqlException)
        {
            var clientsBasic = await _db.Clients
                .Select(c => new { c.Id, c.FullName, c.Address, c.CreatedAt })
                .ToListAsync();
            var creditsBasic = await _db.CreditRequests
                .Select(c => new { c.Id, c.ClientId, c.Amount, c.Status, c.CreatedAt, c.Purpose })
                .ToListAsync();

            var clientMap = clientsBasic.ToDictionary(c => c.Id, c => c);
            clientRows = clientsBasic
                .OrderBy(c => c.FullName)
                .Select((c, i) =>
                {
                    var latestCredit = creditsBasic
                        .Where(cr => cr.ClientId == c.Id)
                        .OrderByDescending(cr => cr.CreatedAt)
                        .FirstOrDefault();
                    return new ClientRepetwaExportRow
                    {
                        No = i + 1,
                        SiyatiKliyan = c.FullName,
                        NonKliyan = c.FullName,
                        AdresKay = c.Address,
                        DosyeNo = $"CL-{c.Id:D4}",
                        MontanDenyePre = latestCredit?.Amount,
                        EstatiKliyanFBEE = latestCredit?.Status,
                        Aktif = string.Equals(latestCredit?.Status, "Peye", StringComparison.OrdinalIgnoreCase) ? "Fin peye" : "Pa fin peye"
                    };
                })
                .ToList();

            creditRows = creditsBasic
                .OrderByDescending(c => c.CreatedAt)
                .Select(c =>
                {
                    clientMap.TryGetValue(c.ClientId, out var client);
                    return new RegistrationFullReportRow
                    {
                        CreditRequestId = c.Id,
                        ClientCode = $"CL-{c.ClientId:D4}",
                        ClientName = client?.FullName,
                        Amount = c.Amount,
                        Purpose = c.Purpose,
                        Status = c.Status,
                        CreatedAt = c.CreatedAt
                    };
                })
                .ToList();
        }

        payments = await _db.Payments.ToListAsync();
        disbursements = await _db.Disbursements.ToListAsync();
        investors = await _db.Investors
            .Include(i => i.Movements)
            .OrderBy(i => i.Code)
            .ToListAsync();

        var workbookBytes = GenerateFullWorkbookFromTemplate(clientRows, creditRows, payments, disbursements, investors, range);

        return File(
            workbookBytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"fbee_workbook_konple_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx");
    }

    [HttpGet("registrations/agent-dashboard")]
    [Authorize(Policy = Permissions.OpefBazDone2)]
    public async Task<IActionResult> RegistrationsAgentDashboard([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var range = DateRange(from, to);

        var credits = await _db.CreditRequests
            .Include(c => c.Client)
            .Include(c => c.CreatedByUser)
            .Where(c => c.CreatedAt >= range.from && c.CreatedAt <= range.to)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var points = credits
            .GroupBy(c => new
            {
                Day = c.CreatedAt.Date,
                Agent = !string.IsNullOrWhiteSpace(c.EnteredByInitials)
                    ? c.EnteredByInitials!
                    : InitialsHelper.Build(c.CreatedByUser?.FullName) ?? "N/A"
            })
            .Select(g => new
            {
                Date = g.Key.Day.ToString("yyyy-MM-dd"),
                Agent = g.Key.Agent,
                Count = g.Count()
            })
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Agent)
            .ToList();

        var totalsByAgent = points
            .GroupBy(p => p.Agent)
            .Select(g => new
            {
                Agent = g.Key,
                Count = g.Sum(x => x.Count)
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        var latest = credits
            .OrderByDescending(c => c.CreatedAt)
            .Take(12)
            .Select(c => new
            {
                ClientCode = c.Client.ClientCode,
                ClientName = c.Client.FullName,
                LoanAmount = c.LoanAmount ?? c.Amount,
                CreatedAt = c.CreatedAt,
                Agent = !string.IsNullOrWhiteSpace(c.EnteredByInitials)
                    ? c.EnteredByInitials
                    : InitialsHelper.Build(c.CreatedByUser?.FullName)
            })
            .ToList();

        return Ok(new
        {
            From = range.from,
            To = range.to,
            TotalRegistrations = credits.Count,
            TotalsByAgent = totalsByAgent,
            Points = points,
            Latest = latest
        });
    }

    private static List<ClientRepetwaExportRow> BuildClientRepetwaRows(IReadOnlyList<Client> clients)
    {
        return clients
            .OrderBy(c => c.FullName)
            .Select((client, index) =>
            {
                var lastCredit = client.CreditRequests
                    .OrderByDescending(cr => cr.CreatedAt)
                    .FirstOrDefault();
                var firstCredit = client.CreditRequests
                    .OrderBy(cr => cr.CreatedAt)
                    .FirstOrDefault();
                var installment = lastCredit?.RequestedInstallment
                    ?? lastCredit?.RecommendedInstallment
                    ?? 0m;
                var lastPaymentDate = lastCredit?.Payments
                    .OrderByDescending(p => p.PaymentDate)
                    .Select(p => (DateTime?)p.PaymentDate)
                    .FirstOrDefault();
                var lateDays = 0;
                if (lastPaymentDate.HasValue && lastCredit?.FirstPaymentDate.HasValue == true)
                {
                    var diff = (lastPaymentDate.Value.Date - lastCredit.FirstPaymentDate.Value.Date).Days;
                    lateDays = diff > 0 ? diff : 0;
                }

                const decimal penaltyRate = 75m;
                return new ClientRepetwaExportRow
                {
                    No = index + 1,
                    SiyatiKliyan = client.FullName,
                    NonKliyan = client.FullName,
                    DatLiFet = client.BirthDate,
                    KoteLiFet = client.BirthPlace,
                    Seks = client.Sex,
                    DosyeNo = client.ClientCode,
                    JanDekesman = lastCredit?.PaymentSchedule,
                    ChekOuKont = null,
                    BankTransfe = null,
                    DirePremyePreMwa = firstCredit?.DurationMonths,
                    DatDekesmanPremyePre = firstCredit?.LoanStartDate,
                    AdresKay = client.Address,
                    AdresKomes = client.BusinessAddress,
                    EstatiPremyePre = firstCredit?.Status,
                    MontanDenyePre = lastCredit?.LoanAmount ?? lastCredit?.Amount,
                    DireDenyePreMwa = lastCredit?.DurationMonths,
                    NoPre = lastCredit?.LoanNumber,
                    VesmanChakMwa = installment,
                    DatDekesmanKob = lastCredit?.LoanStartDate,
                    KantiteJouDire = lastCredit?.DurationMonths.HasValue == true
                        ? lastCredit.DurationMonths.Value * 30
                        : null,
                    DatPeman = lastCredit?.FirstPaymentDate,
                    JouReta = lateDays,
                    PrevizyonPenalite = lateDays * penaltyRate,
                    PenaliteReyelPeye = 0m,
                    NonAvalize = lastCredit?.Avaliseurs.FirstOrDefault()?.FullName,
                    EstatiKliyanFBEE = lastCredit?.Status,
                    Aktif = string.Equals(lastCredit?.Status, "Peye", StringComparison.OrdinalIgnoreCase)
                        ? "Fin peye"
                        : "Pa fin peye"
                };
            })
            .ToList();
    }

    private static List<RegistrationFullReportRow> BuildRegistrationRows(IReadOnlyList<CreditRequest> credits)
    {
        return credits.Select(c =>
        {
            var avalize1 = c.Avaliseurs.ElementAtOrDefault(0);
            var avalize2 = c.Avaliseurs.ElementAtOrDefault(1);
            var garantiText = string.Join(" | ", c.Garanties.Select(g =>
                $"{g.Description} ({g.EstimatedValue?.ToString("0.##") ?? "N/A"})"));
            var proofText = string.Join(" | ", c.ProofResidences
                .Select(p => p.DocumentPath ?? string.Empty)
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            var eval = c.Evaluation;

            return new RegistrationFullReportRow
            {
                CreditRequestId = c.Id,
                ClientCode = c.Client.ClientCode,
                ClientName = c.Client.FullName,
                BirthDate = c.Client.BirthDate,
                BirthPlace = c.Client.BirthPlace,
                Address = c.Client.Address,
                BusinessAddress = c.Client.BusinessAddress,
                ClientFileNumber = c.ClientFileNumber,
                LoanNumber = c.LoanNumber,
                Amount = c.Amount,
                PreviousLoanCount = c.PreviousLoanCount,
                InterestRate = c.InterestRate,
                InterestRateType = c.InterestRateType,
                LoanStartDate = c.LoanStartDate,
                FirstPaymentDate = c.FirstPaymentDate,
                LoanEndDate = c.LoanEndDate,
                DurationMonths = c.DurationMonths,
                Purpose = c.Purpose,
                PaymentSchedule = c.PaymentSchedule,
                Status = c.Status,
                Garanties = garantiText,
                Avaliseur1Name = avalize1?.FullName,
                Avaliseur1Phone = avalize1?.Phone,
                Avaliseur2Name = avalize2?.FullName,
                Avaliseur2Phone = avalize2?.Phone,
                ProofResidences = proofText,
                DailySales = eval?.DailySales,
                WeeklySales = eval?.WeeklySales,
                MonthlySales = eval?.MonthlySales,
                TotalInventory = eval?.TotalInventory,
                OtherIncome = eval?.OtherIncome,
                CashOnHand = eval?.CashOnHand,
                FamilyExpenses = eval?.FamilyExpenses,
                AccountsReceivable = eval?.AccountsReceivable,
                OtherDebts = eval?.OtherDebts,
                DecisionLocation = c.DecisionLocation,
                DecisionSignatureName = c.DecisionSignatureName,
                DecisionSignatureDate = c.DecisionSignatureDate,
                ContractSigned = c.ContractSigned,
                ContractDate = c.ContractDate,
                ContractNotes = c.ContractNotes,
                ClientDeclarationAccepted = c.ClientDeclarationAccepted,
                ClientDeclarationDate = c.ClientDeclarationDate,
                CreatedAt = c.CreatedAt,
                AjanKiRanpliDosye = c.CreatedByUser?.FullName,
                AjanInisyalSaisie = !string.IsNullOrWhiteSpace(c.EnteredByInitials)
                    ? c.EnteredByInitials
                    : InitialsHelper.Build(c.CreatedByUser?.FullName)
            };
        }).ToList();
    }

    private async Task<List<object>> CreditRequestStatusReport(string status)
    {
        var items = await _db.CreditRequests
            .Include(c => c.Client)
            .Include(c => c.CreatedByUser)
            .Where(c => c.Status.ToLower() == status.ToLower())
            .Select(c => new
            {
                c.Id,
                c.ClientId,
                ClientName = c.Client.FullName,
                c.Amount,
                c.Status,
                c.CreatedAt,
                c.EnteredByInitials,
                AgentFullName = c.CreatedByUser.FullName
            })
            .ToListAsync();

        return items
            .Select(i => (object)new
            {
                i.Id,
                i.ClientId,
                i.ClientName,
                i.Amount,
                i.Status,
                i.CreatedAt,
                AjanInisyalSaisie = !string.IsNullOrWhiteSpace(i.EnteredByInitials)
                    ? i.EnteredByInitials
                    : InitialsHelper.Build(i.AgentFullName)
            })
            .ToList();
    }

    private static (DateTime from, DateTime to) DateRange(DateTime? from, DateTime? to)
    {
        var start = from ?? DateTime.UtcNow.Date.AddMonths(-1);
        var end = to ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);
        return (start, end);
    }

    private static IReadOnlyList<PaymentFormulaRow> BuildPaymentFormulaRows(CreditRequest credit)
    {
        var principalAmount = credit.RecommendedAmount
            ?? credit.RequestedAmount
            ?? credit.LoanAmount
            ?? credit.Amount;
        var rawInterestRate = credit.InterestRate ?? 0.038m;
        var interestRate = rawInterestRate > 1m ? rawInterestRate / 100m : rawInterestRate;
        var durationMonths = Math.Max(1, credit.DurationMonths ?? credit.RequestedMonths ?? credit.RecommendedMonths ?? 1);
        var dailyLateFee = 75m;
        var dossierFee = (principalAmount * 0.006m) * durationMonths;
        var commissionFee = (principalAmount * 0.006m) * durationMonths;
        var principalPortion = durationMonths > 0 ? principalAmount / durationMonths : principalAmount;
        var interestPortion = (principalAmount * interestRate) * 1m;
        var today = DateTime.UtcNow.Date;
        var dueDates = BuildExcelLikeScheduleDates(today);

        return dueDates
            .Select((dueDate, index) =>
            {
                var lateDays = (today - dueDate.Date).Days;
                var penaltyAmount = lateDays * dailyLateFee;
                var isFormulaDue = penaltyAmount >= 0;
                var amountToPay =
                    (principalPortion + interestPortion)
                    + (dossierFee / durationMonths)
                    + (commissionFee / durationMonths)
                    - (isFormulaDue ? 1m : 0m);

                return new PaymentFormulaRow
                {
                    Echeyans = index + 1,
                    Date = dueDate,
                    PorsyonPrensipal = principalPortion,
                    Entere = interestPortion,
                    JouReta = lateDays,
                    MontanPenalite = penaltyAmount,
                    KantiteKobKliyanApPeye = amountToPay,
                    EstatiPre = lateDays > 0 ? "An reta" : (isFormulaDue ? "Peye" : "Poko rive"),
                    AksyonRekouvreman = BuildRecoveryAction(lateDays)
                };
            })
            .ToList();
    }

    private static IReadOnlyList<DateTime> BuildExcelLikeScheduleDates(DateTime baseDate)
    {
        var increments = new[] { 31, 30, 31, 31, 31, 31, 31, 31, 31, 31, 31, 31 };
        var dates = new List<DateTime>(increments.Length);
        var current = baseDate.Date;

        foreach (var increment in increments)
        {
            current = current.AddDays(increment);
            dates.Add(current);
        }

        return dates;
    }

    private static string BuildRecoveryAction(int lateDays)
    {
        if (lateDays <= 0)
            return "Swivi nòmal avan echeyans";
        if (lateDays < 2)
            return "Kontak preventif ak kliyan";
        if (lateDays < 5)
            return "Premye rapèl kliyan";
        if (lateDays < 10)
            return "Dezyèm rapèl ak swivi telefòn";
        if (lateDays < 15)
            return "Twazyèm rapèl ak vizit";
        if (lateDays < 18)
            return "Katriyèm rapèl";
        if (lateDays < 25)
            return "Rapèl avalizè";
        if (lateDays < 30)
            return "Rapèl zanmitay";
        if (lateDays < 35)
            return "Swivi referan";
        if (lateDays < 45)
            return "Chanjman estati dosye";
        return "Prè an kontrarye / rekouvreman fòse";
    }

    private IActionResult Export<T>(IEnumerable<T> data, string? format, string fileName)
    {
        if (string.Equals(format, "xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(format, "excel", StringComparison.OrdinalIgnoreCase))
        {
            var excelBytes = GenerateExcel(data.ToList());
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{fileName}.xlsx");
        }

        if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
        {
            using var memory = new MemoryStream();
            using (var writer = new StreamWriter(memory, leaveOpen: true))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(data);
            }
            memory.Position = 0;
            return File(memory.ToArray(), "text/csv", $"{fileName}.csv");
        }

        if (string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase))
        {
            var list = data.ToList();
            var pdfBytes = GeneratePdf(list, fileName);
            return File(pdfBytes, "application/pdf", $"{fileName}.pdf");
        }

        return Ok(data);
    }

    private static byte[] GenerateExcel<T>(IReadOnlyList<T> data)
    {
        var properties = typeof(T).GetProperties();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.AddWorksheet("Rapò");

        for (var col = 0; col < properties.Length; col++)
        {
            worksheet.Cell(1, col + 1).Value = properties[col].Name;
            worksheet.Cell(1, col + 1).Style.Font.SetBold();
        }

        for (var row = 0; row < data.Count; row++)
        {
            var item = data[row];
            for (var col = 0; col < properties.Length; col++)
            {
                var value = properties[col].GetValue(item);
                worksheet.Cell(row + 2, col + 1).Value = value?.ToString() ?? string.Empty;
            }
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static byte[] GenerateClientRepetwaExcel(IReadOnlyList<ClientRepetwaExportRow> rows)
    {
        var templatePath = ResolveExcelTemplatePath();
        if (!string.IsNullOrWhiteSpace(templatePath))
        {
            return GenerateClientRepetwaExcelFromTemplate(rows, templatePath!);
        }

        using var workbook = new XLWorkbook();
        var ws = workbook.AddWorksheet("Repetwa 2.0");

        ws.Cell("W4").Value = "Penalite reta =";
        ws.Cell("X4").Value = 75;
        ws.Range("C5:F5").Merge();
        ws.Cell("C5").Value = "REPETWA KLIYAN YO";
        ws.Cell("C5").Style.Font.Bold = true;
        ws.Cell("C5").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var headers = new[]
        {
            "No","Siyati Kliyan","Non kliyan","Dat li fèt","Kote li fèt","Sèks","# Dosye-a",
            "Kijan dekesman-an fèt?","# Chèk la oubyen kont bankè-a","Non bank transfè-a fèt sou li-a",
            "Dire premye prè-a","Dat dekesman premye prè-a","Adrès kay kliyan-an","Adrès komès kliyan-an",
            "Estati premye Prè-a","Montan dènye prè-a","Dire dènye prè-a / mwa","No Prè-a",
            "Montan Vesman chak mwa yo","Dat dekesman kòb la","Kantite jou prè-a ap dire","Dat pèman",
            "Kantite jou reta","Previzyon frè penalite reta yo","Montan frè penalite reyèl ki peye",
            "Non avalizè Kliyan-an","Estati kliyan-an nan FBEE","Aktif"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(6, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Alignment.WrapText = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var line = 7 + r;
            ws.Cell(line, 1).Value = row.No;
            ws.Cell(line, 2).Value = row.SiyatiKliyan;
            ws.Cell(line, 3).Value = row.NonKliyan;
            ws.Cell(line, 4).Value = row.DatLiFet?.ToString("yyyy-MM-dd");
            ws.Cell(line, 5).Value = row.KoteLiFet;
            ws.Cell(line, 6).Value = row.Seks;
            ws.Cell(line, 7).Value = row.DosyeNo;
            ws.Cell(line, 8).Value = row.JanDekesman;
            ws.Cell(line, 9).Value = row.ChekOuKont;
            ws.Cell(line, 10).Value = row.BankTransfe;
            ws.Cell(line, 11).Value = row.DirePremyePreMwa;
            ws.Cell(line, 12).Value = row.DatDekesmanPremyePre?.ToString("yyyy-MM-dd");
            ws.Cell(line, 13).Value = row.AdresKay;
            ws.Cell(line, 14).Value = row.AdresKomes;
            ws.Cell(line, 15).Value = row.EstatiPremyePre;
            ws.Cell(line, 16).Value = row.MontanDenyePre;
            ws.Cell(line, 17).Value = row.DireDenyePreMwa;
            ws.Cell(line, 18).Value = row.NoPre;
            ws.Cell(line, 19).Value = row.VesmanChakMwa;
            ws.Cell(line, 20).Value = row.DatDekesmanKob?.ToString("yyyy-MM-dd");
            ws.Cell(line, 21).Value = row.KantiteJouDire;
            ws.Cell(line, 22).Value = row.DatPeman?.ToString("yyyy-MM-dd");
            ws.Cell(line, 23).Value = row.JouReta;
            ws.Cell(line, 24).Value = row.PrevizyonPenalite;
            ws.Cell(line, 25).Value = row.PenaliteReyelPeye;
            ws.Cell(line, 26).Value = row.NonAvalize;
            ws.Cell(line, 27).Value = row.EstatiKliyanFBEE;
            ws.Cell(line, 28).Value = row.Aktif;
        }

        var widths = new[] { 9d, 5.3d, 15d, 15.7d, 11.9d, 21d, 5.7d, 16d, 14d, 16d, 18.6d, 16d, 16d, 9.4d, 16d, 26.4d, 16d, 16d, 17.6d, 12.6d, 20.9d, 15d, 16d, 16d, 16d, 16d, 16d, 11d };
        for (var i = 0; i < widths.Length; i++)
        {
            ws.Column(i + 1).Width = widths[i];
        }

        ws.Range(7, 1, Math.Max(7, 6 + rows.Count), headers.Length).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(7, 1, Math.Max(7, 6 + rows.Count), headers.Length).Style.Border.InsideBorder = XLBorderStyleValues.Hair;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static byte[] GenerateClientCreditDetailedExcel(IReadOnlyList<RegistrationFullReportRow> rows)
    {
        var templatePath = ResolveExcelTemplatePath();
        if (!string.IsNullOrWhiteSpace(templatePath))
        {
            return GenerateClientCreditDetailedExcelFromTemplate(rows, templatePath!);
        }

        using var workbook = new XLWorkbook();
        var ws = workbook.AddWorksheet("Rapo KLIYAN dekese");

        ws.Range("B5:L5").Merge();
        ws.Cell("B5").Value = "RAPO KLIYAN DEKESE YO";
        ws.Cell("B5").Style.Font.Bold = true;
        ws.Cell("B5").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Range("B6:L6").Merge();
        ws.Cell("B6").Value = $"PERYOD: {DateTime.UtcNow.AddMonths(-11):MMMM yyyy} - {DateTime.UtcNow:MMMM yyyy}".ToUpperInvariant();
        ws.Cell("B6").Style.Font.Bold = true;
        ws.Cell("B6").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var headers = new[]
        {
            "No","Siyati Kliyan","Non kliyan","No Dosye-a","Dat dekesman-an","Montan ki Dekese a",
            "Dire prè-a/mwa","Kijan dekesman-an fèt?","# Chèk la oubyen kont bankè-a","Non bank transfè-a fèt sou li-a",
            "No Prè-a","Frè Dosye yo","Komisyon yo","Previzyon Enterè","Dat pèman","Kantite kob kliyan an peye chak mwa",
            "Total kob kliyan-an ap peye sou tout prè-a","Kantite mwa kliyan-an peye sou prè-a",
            "Total kob kliyan-an peye antou","Kantite mwa kliyan-an pa peye sou prè-a","Total kob kliyan-an pa peye sou prè-a",
            "Total frè Penalité reta ki peye","Enterè reyèl ki antre sou prè-a","Estati prè kliyan-an"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(7, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.WrapText = true;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }
        ws.Cell(7, 25).Value = "Ajan ki te ranpli dosye a";
        ws.Cell(7, 25).Style = ws.Cell(7, 24).Style;

        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var line = 8 + r;
            ws.Cell(line, 1).Value = r + 1;
            ws.Cell(line, 2).Value = row.ClientName;
            ws.Cell(line, 3).Value = row.ClientName;
            ws.Cell(line, 4).Value = row.ClientFileNumber ?? row.ClientCode;
            ws.Cell(line, 5).Value = row.LoanStartDate?.ToString("yyyy-MM-dd");
            ws.Cell(line, 6).Value = row.Amount;
            ws.Cell(line, 7).Value = row.DurationMonths;
            ws.Cell(line, 8).Value = row.PaymentSchedule;
            ws.Cell(line, 9).Value = "";
            ws.Cell(line, 10).Value = "";
            ws.Cell(line, 11).Value = row.LoanNumber;
            ws.Cell(line, 12).Value = "";
            ws.Cell(line, 13).Value = "";
            ws.Cell(line, 14).Value = row.InterestRate;
            ws.Cell(line, 15).Value = row.FirstPaymentDate?.ToString("yyyy-MM-dd");
            ws.Cell(line, 16).Value = "";
            ws.Cell(line, 17).Value = "";
            ws.Cell(line, 18).Value = "";
            ws.Cell(line, 19).Value = "";
            ws.Cell(line, 20).Value = "";
            ws.Cell(line, 21).Value = "";
            ws.Cell(line, 22).Value = "";
            ws.Cell(line, 23).Value = "";
            ws.Cell(line, 24).Value = row.Status;
            ws.Cell(line, 25).Value = row.AjanKiRanpliDosye ?? row.AjanInisyalSaisie;
        }

        ws.Columns(1, 25).AdjustToContents();
        ws.Range(8, 1, Math.Max(8, 7 + rows.Count), 25).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(8, 1, Math.Max(8, 7 + rows.Count), 25).Style.Border.InsideBorder = XLBorderStyleValues.Hair;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static string? ResolveExcelTemplatePath()
    {
        var candidates = new[]
        {
            @"E:\FBEE - Baz done yo 2.0 - Egzèsis 2025 -2026.xlsx",
            @"E:\FBEE project\FBEE - Baz done yo 2.0 - Egzèsis 2025 -2026.xlsx",
            Path.Combine(AppContext.BaseDirectory, "FBEE - Baz done yo 2.0-1 @@.xlsx"),
            Path.Combine(AppContext.BaseDirectory, "FBEE - Baz done yo 2.0 - Egzèsis 2025 -2026.xlsx"),
            Path.Combine(Directory.GetCurrentDirectory(), "FBEE - Baz done yo 2.0-1 @@.xlsx"),
            Path.Combine(Directory.GetCurrentDirectory(), "FBEE - Baz done yo 2.0 - Egzèsis 2025 -2026.xlsx"),
            @"D:\FBEE project\FBEE - Baz done yo 2.0-1 @@.xlsx"
        };

        return candidates.FirstOrDefault(System.IO.File.Exists);
    }

    private async Task<InvestorReportComputation> BuildInvestorReportData(DateTime? from, DateTime? to)
    {
        var range = DateRange(from, to);
        var investors = await _db.Investors
            .Include(i => i.Movements)
            .OrderBy(i => i.Code)
            .ToListAsync();

        var totalDisbursed = await _db.Disbursements
            .Where(d => d.DisbursementDate >= range.from && d.DisbursementDate <= range.to)
            .SumAsync(d => (decimal?)d.Amount) ?? 0m;

        var totalPaid = await _db.Payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var netResult = totalPaid - totalDisbursed;

        var investorRows = investors
            .Select(i =>
            {
                var totalDeposits = i.Movements
                    .Where(m => string.Equals(m.MovementType, "Apo", StringComparison.OrdinalIgnoreCase))
                    .Sum(m => m.Amount);
                var totalWithdrawals = i.Movements
                    .Where(m => string.Equals(m.MovementType, "Prelevman", StringComparison.OrdinalIgnoreCase))
                    .Sum(m => m.Amount);
                var investedCapital = Math.Max(0m, i.InitialCapital + totalDeposits - totalWithdrawals);
                var lastDepositDate = i.Movements
                    .Where(m => string.Equals(m.MovementType, "Apo", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.MovementDate)
                    .Select(m => (DateTime?)m.MovementDate)
                    .FirstOrDefault();
                var lastWithdrawalDate = i.Movements
                    .Where(m => string.Equals(m.MovementType, "Prelevman", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.MovementDate)
                    .Select(m => (DateTime?)m.MovementDate)
                    .FirstOrDefault();

                return new
                {
                    Investor = i,
                    TotalDeposits = totalDeposits,
                    TotalWithdrawals = totalWithdrawals,
                    InvestedCapital = investedCapital,
                    LastDepositDate = lastDepositDate,
                    LastWithdrawalDate = lastWithdrawalDate
                };
            })
            .ToList();

        var totalInvestedCapital = investorRows.Sum(x => x.InvestedCapital);

        var capitalRows = investorRows
            .Select(row => new InvestorCapitalDto
            {
                InvestorId = row.Investor.Id,
                Code = row.Investor.Code,
                FullName = row.Investor.FullName,
                InitialCapital = row.Investor.InitialCapital,
                InitialInvestmentDate = row.Investor.InitialInvestmentDate,
                TotalDeposits = row.TotalDeposits,
                TotalWithdrawals = row.TotalWithdrawals,
                TotalCapitalContribution = row.InvestedCapital,
                ShareCount = row.Investor.ShareCount,
                LastDepositDate = row.LastDepositDate,
                LastWithdrawalDate = row.LastWithdrawalDate,
                PercentageShare = totalInvestedCapital > 0m
                    ? decimal.Round((row.InvestedCapital / totalInvestedCapital) * 100m, 2)
                    : 0m
            })
            .ToList();

        var profitRows = investorRows
            .Select(row =>
            {
                var profitShare = totalInvestedCapital > 0m
                    ? decimal.Round(netResult * (row.InvestedCapital / totalInvestedCapital), 2)
                    : 0m;

                return new InvestorProfitDistributionDto
                {
                    InvestorId = row.Investor.Id,
                    Code = row.Investor.Code,
                    FullName = row.Investor.FullName,
                    InvestedCapital = row.InvestedCapital,
                    PercentageShare = totalInvestedCapital > 0m
                        ? decimal.Round((row.InvestedCapital / totalInvestedCapital) * 100m, 2)
                        : 0m,
                    NetProfit = netResult,
                    ProfitShare = profitShare,
                    FinalCapital = row.InvestedCapital + profitShare
                };
            })
            .ToList();

        return new InvestorReportComputation
        {
            Summary = new InvestorReportSummaryDto
            {
                From = range.from,
                To = range.to,
                TotalInitialCapital = investors.Sum(i => i.InitialCapital),
                TotalDeposits = capitalRows.Sum(i => i.TotalDeposits),
                TotalWithdrawals = capitalRows.Sum(i => i.TotalWithdrawals),
                TotalInvestedCapital = totalInvestedCapital,
                NetResult = netResult,
                InvestorCount = investors.Count
            },
            CapitalRows = capitalRows,
            ProfitRows = profitRows
        };
    }

    private static byte[] GenerateClientRepetwaExcelFromTemplate(IReadOnlyList<ClientRepetwaExportRow> rows, string templatePath)
    {
        using var workbook = new XLWorkbook(templatePath);
        var ws = workbook.Worksheets.FirstOrDefault(w => string.Equals(w.Name.Trim(), "Repetwa 2.0", StringComparison.OrdinalIgnoreCase))
                 ?? workbook.Worksheets.First();
        FillRepetwaTemplateSheet(ws, rows);
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static byte[] GenerateClientCreditDetailedExcelFromTemplate(IReadOnlyList<RegistrationFullReportRow> rows, string templatePath)
    {
        using var workbook = new XLWorkbook(templatePath);
        var ws = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Rapo KLIYAN dekese", StringComparison.OrdinalIgnoreCase))
                 ?? workbook.Worksheets.First();
        FillDekeseTemplateSheet(ws, rows, new Dictionary<int, decimal>(), new Dictionary<int, DateTime?>());
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
    private static byte[] GenerateFullWorkbookFromTemplate(
        IReadOnlyList<ClientRepetwaExportRow> clientRows,
        IReadOnlyList<RegistrationFullReportRow> creditRows,
        IReadOnlyList<Payment> payments,
        IReadOnlyList<Disbursement> disbursements,
        IReadOnlyList<Investor> investors,
        (DateTime from, DateTime to) range)
    {
        var templatePath = ResolveExcelTemplatePath();
        using var workbook = !string.IsNullOrWhiteSpace(templatePath)
            ? new XLWorkbook(templatePath!)
            : new XLWorkbook();
        var repetwaSheet = workbook.Worksheets.FirstOrDefault(w => string.Equals(w.Name.Trim(), "Repetwa 2.0", StringComparison.OrdinalIgnoreCase))
                          ?? workbook.AddWorksheet("Repetwa 2.0");
        FillRepetwaTemplateSheet(repetwaSheet, clientRows);
        var paymentsByCredit = payments
            .GroupBy(p => p.CreditRequestId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
        var latestPaymentByCredit = payments
            .GroupBy(p => p.CreditRequestId)
            .ToDictionary(g => g.Key, g => g.MaxBy(x => x.PaymentDate)?.PaymentDate);
        var dekeseSheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Rapo KLIYAN dekese", StringComparison.OrdinalIgnoreCase))
                         ?? workbook.AddWorksheet("Rapo KLIYAN dekese");
        FillDekeseTemplateSheet(dekeseSheet, creditRows, paymentsByCredit, latestPaymentByCredit);
        var disbursementsInRange = disbursements
            .Where(d => d.DisbursementDate >= range.from && d.DisbursementDate <= range.to)
            .ToList();
        var paymentsInRange = payments
            .Where(p => p.PaymentDate >= range.from && p.PaymentDate <= range.to)
            .ToList();
        var distinctClientCount = creditRows
            .Where(r => !string.IsNullOrWhiteSpace(r.ClientCode))
            .Select(r => r.ClientCode!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        var totalDisbursed = disbursementsInRange.Sum(x => x.Amount);
        var totalPaid = paymentsInRange.Sum(x => x.Amount);
        var totalPrincipal = creditRows.Sum(r => r.Amount);
        var totalRealInterest = Math.Max(0m, totalPaid - totalPrincipal);
        var netResult = totalPaid - totalDisbursed;
        var outstandingPrincipal = Math.Max(0m, totalPrincipal - payments.Sum(x => x.Amount));
        var totalAssets = totalPaid + outstandingPrincipal;
        var investorsBeforeResult = investors
            .Select(i =>
            {
                var apo = i.Movements
                    .Where(m => string.Equals(m.MovementType, "Apo", StringComparison.OrdinalIgnoreCase))
                    .Sum(m => m.Amount);
                var prelevman = i.Movements
                    .Where(m => string.Equals(m.MovementType, "Prelevman", StringComparison.OrdinalIgnoreCase))
                    .Sum(m => m.Amount);
                var invested = Math.Max(0m, i.InitialCapital + apo - prelevman);
                return new
                {
                    Investor = i,
                    Apo = apo,
                    Prelevman = prelevman,
                    Invested = invested
                };
            })
            .ToList();
        var totalInvested = investorsBeforeResult.Sum(x => x.Invested);
        var rezimeSheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Rapo rezime peryod la", StringComparison.OrdinalIgnoreCase));
        if (rezimeSheet != null)
        {
            TrySetCell(rezimeSheet, "C8", distinctClientCount);
            TrySetCell(rezimeSheet, "C9", totalDisbursed);
            TrySetCell(rezimeSheet, "C10", 0m);
            TrySetCell(rezimeSheet, "C11", totalRealInterest);
            TrySetCell(rezimeSheet, "C12", 0m);
            TrySetCell(rezimeSheet, "C13", 0m);
            TrySetCell(rezimeSheet, "C14", totalPaid);
        }
        var etaSheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Eta Rezilta yo", StringComparison.OrdinalIgnoreCase));
        if (etaSheet != null)
        {
            TrySetCell(etaSheet, "B8", totalDisbursed);
            TrySetCell(etaSheet, "B9", 0m);
            TrySetCell(etaSheet, "B10", totalRealInterest);
            TrySetCell(etaSheet, "B11", 0m);
            TrySetCell(etaSheet, "B12", 0m);
            TrySetCell(etaSheet, "B13", totalDisbursed + totalRealInterest);
            TrySetCell(etaSheet, "B34", netResult);
        }
        var bilanSheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Rapo Bilan - an", StringComparison.OrdinalIgnoreCase));
        if (bilanSheet != null)
        {
            TrySetCell(bilanSheet, "B11", totalPaid);
            TrySetCell(bilanSheet, "B12", outstandingPrincipal);
            TrySetCell(bilanSheet, "B13", 0m);
            TrySetCell(bilanSheet, "B14", 0m);
            TrySetCell(bilanSheet, "B16", totalAssets);
            TrySetCell(bilanSheet, "D16", totalAssets);
            TrySetCell(bilanSheet, "D14", totalAssets);
        }
        var repatisyonSheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Rapo Repatisyon benefis yo", StringComparison.OrdinalIgnoreCase));
        if (repatisyonSheet != null)
        {
            TrySetCell(repatisyonSheet, "E8", netResult);
            TrySetCell(repatisyonSheet, "G8", totalPrincipal);
        }
        var bnrSheet = workbook.Worksheets.FirstOrDefault(w => string.Equals(w.Name.Trim(), "BNR", StringComparison.OrdinalIgnoreCase));
        if (bnrSheet != null)
        {
            TrySetCell(bnrSheet, "E11", netResult);
            TrySetCell(bnrSheet, "G11", totalPrincipal + netResult);
        }

        var paSosyalSheet = workbook.Worksheets.FirstOrDefault(w => w.Name.Trim().StartsWith("Rapo pasosyal Envestis", StringComparison.OrdinalIgnoreCase));
        if (paSosyalSheet != null)
        {
            var lastDataRow = Math.Max(8, paSosyalSheet.LastRowUsed()?.RowNumber() ?? 8);
            paSosyalSheet.Range(8, 1, lastDataRow, 10).Clear(XLClearOptions.Contents);
            for (var i = 0; i < investorsBeforeResult.Count; i++)
            {
                var row = 8 + i;
                var investor = investorsBeforeResult[i];
                var lastApoDate = investor.Investor.Movements
                    .Where(m => string.Equals(m.MovementType, "Apo", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.MovementDate)
                    .Select(m => (DateTime?)m.MovementDate)
                    .FirstOrDefault();
                var lastPrelevmanDate = investor.Investor.Movements
                    .Where(m => string.Equals(m.MovementType, "Prelevman", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.MovementDate)
                    .Select(m => (DateTime?)m.MovementDate)
                    .FirstOrDefault();

                paSosyalSheet.Cell(row, 1).Value = investor.Investor.Code;
                paSosyalSheet.Cell(row, 2).Value = investor.Investor.FullName;
                paSosyalSheet.Cell(row, 3).Value = investor.Investor.InitialCapital;
                paSosyalSheet.Cell(row, 4).Value = investor.Investor.InitialInvestmentDate?.ToString("yyyy-MM-dd");
                paSosyalSheet.Cell(row, 5).Value = investor.Apo;
                paSosyalSheet.Cell(row, 6).Value = lastApoDate?.ToString("yyyy-MM-dd");
                paSosyalSheet.Cell(row, 7).Value = investor.Invested;
                paSosyalSheet.Cell(row, 8).Value = investor.Investor.ShareCount;
                paSosyalSheet.Cell(row, 9).Value = investor.Prelevman;
                paSosyalSheet.Cell(row, 10).Value = lastPrelevmanDate?.ToString("yyyy-MM-dd");
            }
        }

        if (bnrSheet != null)
        {
            var lastDataRow = Math.Max(11, bnrSheet.LastRowUsed()?.RowNumber() ?? 11);
            bnrSheet.Range(11, 1, lastDataRow, 7).Clear(XLClearOptions.Contents);
            for (var i = 0; i < investorsBeforeResult.Count; i++)
            {
                var row = 11 + i;
                var investor = investorsBeforeResult[i];
                var profitShare = totalInvested > 0m
                    ? decimal.Round(netResult * (investor.Invested / totalInvested), 2)
                    : 0m;
                var finalCapital = investor.Invested + profitShare;

                bnrSheet.Cell(row, 1).Value = investor.Investor.FullName;
                bnrSheet.Cell(row, 2).Value = investor.Investor.InitialCapital;
                bnrSheet.Cell(row, 3).Value = investor.Apo;
                bnrSheet.Cell(row, 4).Value = investor.Prelevman;
                bnrSheet.Cell(row, 5).Value = profitShare;
                bnrSheet.Cell(row, 6).Value = 0m;
                bnrSheet.Cell(row, 7).Value = finalCapital;
            }
        }

        if (repatisyonSheet != null)
        {
            var lastDataRow = Math.Max(10, repatisyonSheet.LastRowUsed()?.RowNumber() ?? 10);
            repatisyonSheet.Range(10, 1, lastDataRow, 7).Clear(XLClearOptions.Contents);
            for (var i = 0; i < investorsBeforeResult.Count; i++)
            {
                var row = 10 + i;
                var investor = investorsBeforeResult[i];
                var benefit = totalInvested > 0m
                    ? decimal.Round(netResult * (investor.Invested / totalInvested), 2)
                    : 0m;
                var bar = benefit - investor.Invested;
                var nameParts = investor.Investor.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var firstName = nameParts.Length > 0 ? nameParts[0] : investor.Investor.FullName;
                var lastName = nameParts.Length > 1 ? string.Join(' ', nameParts.Skip(1)) : "";

                repatisyonSheet.Cell(row, 1).Value = i + 1;
                repatisyonSheet.Cell(row, 2).Value = investor.Investor.Code.ToLowerInvariant();
                repatisyonSheet.Cell(row, 3).Value = firstName;
                repatisyonSheet.Cell(row, 4).Value = lastName;
                repatisyonSheet.Cell(row, 5).Value = investor.Invested;
                repatisyonSheet.Cell(row, 6).Value = benefit;
                repatisyonSheet.Cell(row, 7).Value = bar;
            }
        }
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
    private static void FillRepetwaTemplateSheet(IXLWorksheet ws, IReadOnlyList<ClientRepetwaExportRow> rows)
    {
        ws.Cell("A6").Value = "ID Kliyan (Auto)";
        ws.Cell("A6").Style = ws.Cell("B6").Style;
        var lastDataRow = Math.Max(7, ws.LastRowUsed()?.RowNumber() ?? 7);
        ws.Range(7, 1, lastDataRow, 31).Clear(XLClearOptions.Contents);
        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var line = 7 + r;
            ws.Cell(line, 1).Value = row.DosyeNo;
            ws.Cell(line, 2).Value = row.No;
            ws.Cell(line, 3).Value = row.SiyatiKliyan;
            ws.Cell(line, 4).Value = row.NonKliyan;
            ws.Cell(line, 5).Value = row.DatLiFet?.ToString("yyyy-MM-dd");
            ws.Cell(line, 6).Value = row.KoteLiFet;
            ws.Cell(line, 7).Value = row.Seks;
            ws.Cell(line, 8).Value = row.DosyeNo;
            ws.Cell(line, 9).Value = row.JanDekesman;
            ws.Cell(line, 10).Value = row.ChekOuKont;
            ws.Cell(line, 11).Value = row.BankTransfe;
            ws.Cell(line, 12).Value = row.BankTransfe;
            ws.Cell(line, 14).Value = row.DirePremyePreMwa;
            ws.Cell(line, 15).Value = row.DatDekesmanPremyePre?.ToString("yyyy-MM-dd");
            ws.Cell(line, 16).Value = row.AdresKay;
            ws.Cell(line, 17).Value = row.AdresKomes;
            ws.Cell(line, 18).Value = row.EstatiPremyePre;
            ws.Cell(line, 19).Value = row.MontanDenyePre;
            ws.Cell(line, 20).Value = row.DireDenyePreMwa;
            ws.Cell(line, 21).Value = row.NoPre;
            ws.Cell(line, 22).Value = row.VesmanChakMwa;
            ws.Cell(line, 23).Value = row.DatDekesmanKob?.ToString("yyyy-MM-dd");
            ws.Cell(line, 24).Value = row.KantiteJouDire;
            ws.Cell(line, 25).Value = row.DatPeman?.ToString("yyyy-MM-dd");
            ws.Cell(line, 26).Value = row.JouReta;
            ws.Cell(line, 27).Value = row.PrevizyonPenalite;
            ws.Cell(line, 28).Value = row.PenaliteReyelPeye;
            ws.Cell(line, 29).Value = row.NonAvalize;
            ws.Cell(line, 30).Value = row.EstatiKliyanFBEE;
            ws.Cell(line, 31).Value = row.Aktif;
        }
    }
    private static void FillDekeseTemplateSheet(
        IXLWorksheet ws,
        IReadOnlyList<RegistrationFullReportRow> rows,
        IReadOnlyDictionary<int, decimal> paymentsByCredit,
        IReadOnlyDictionary<int, DateTime?> latestPaymentByCredit)
    {
        var lastDataRow = Math.Max(8, ws.LastRowUsed()?.RowNumber() ?? 8);
        ws.Range(8, 1, lastDataRow, 26).Clear(XLClearOptions.Contents);
        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var line = 8 + r;
            var durationMonths = Math.Max(0, row.DurationMonths ?? 0);
            var installment = EstimateInstallment(row);
            var totalExpected = installment * durationMonths;
            var paid = paymentsByCredit.TryGetValue(row.CreditRequestId, out var paidAmount) ? paidAmount : 0m;
            var paidMonths = installment > 0m ? (int)Math.Min(durationMonths, Math.Floor(paid / installment)) : 0;
            var unpaidMonths = Math.Max(0, durationMonths - paidMonths);
            var unpaidAmount = Math.Max(0m, totalExpected - paid);
            var predictedInterest = Math.Max(0m, totalExpected - row.Amount);
            var realInterest = Math.Max(0m, paid - row.Amount);
            latestPaymentByCredit.TryGetValue(row.CreditRequestId, out var latestPaymentDate);
            ws.Cell(line, 1).Value = r + 1;
            ws.Cell(line, 2).Value = row.ClientName;
            ws.Cell(line, 3).Value = row.ClientName;
            ws.Cell(line, 4).Value = row.ClientFileNumber ?? row.ClientCode;
            ws.Cell(line, 5).Value = row.LoanStartDate?.ToString("yyyy-MM-dd");
            ws.Cell(line, 6).Value = row.Amount;
            ws.Cell(line, 7).Value = row.DurationMonths;
            ws.Cell(line, 8).Value = row.PaymentSchedule;
            ws.Cell(line, 9).Value = "";
            ws.Cell(line, 10).Value = "";
            ws.Cell(line, 11).Value = row.LoanNumber;
            ws.Cell(line, 12).Value = 0m;
            ws.Cell(line, 13).Value = 0m;
            ws.Cell(line, 14).Value = predictedInterest;
            ws.Cell(line, 15).Value = latestPaymentDate?.ToString("yyyy-MM-dd") ?? row.FirstPaymentDate?.ToString("yyyy-MM-dd");
            ws.Cell(line, 16).Value = installment;
            ws.Cell(line, 17).Value = totalExpected;
            ws.Cell(line, 18).Value = paidMonths;
            ws.Cell(line, 19).Value = paid;
            ws.Cell(line, 20).Value = unpaidMonths;
            ws.Cell(line, 21).Value = unpaidAmount;
            ws.Cell(line, 22).Value = 0m;
            ws.Cell(line, 23).Value = realInterest;
            ws.Cell(line, 24).Value = row.Status;
            ws.Cell(line, 25).Value = row.AjanKiRanpliDosye ?? row.AjanInisyalSaisie;
            ws.Cell(line, 26).Value = row.ClientCode;
        }
        ws.Cell("Y7").Value = "Estati pre kliyan-an";
        ws.Cell("Z7").Value = "Ajan ki te ranpli dosye a";
        ws.Cell("AA7").Value = "ID Kliyan (Auto)";
        ws.Cell("Z7").Style = ws.Cell("Y7").Style;
        ws.Cell("AA7").Style = ws.Cell("Y7").Style;
    }
    private static decimal EstimateInstallment(RegistrationFullReportRow row)
    {
        var durationMonths = Math.Max(0, row.DurationMonths ?? 0);
        if (durationMonths <= 0 || row.Amount <= 0m)
            return 0m;
        return decimal.Round(row.Amount / durationMonths, 2);
    }
    private static void TrySetCell(IXLWorksheet ws, string cellAddress, object value)
    {
        try
        {
            var cell = ws.Cell(cellAddress);
            switch (value)
            {
                case int v:
                    cell.Value = v;
                    break;
                case long v:
                    cell.Value = v;
                    break;
                case decimal v:
                    cell.Value = v;
                    break;
                case double v:
                    cell.Value = v;
                    break;
                case float v:
                    cell.Value = v;
                    break;
                case DateTime v:
                    cell.Value = v;
                    break;
                case bool v:
                    cell.Value = v;
                    break;
                default:
                    cell.Value = value?.ToString() ?? string.Empty;
                    break;
            }
        }
        catch
        {
            // Keep template intact if target cell address does not exist.
        }
    }
    private static byte[] GeneratePdf<T>(IReadOnlyList<T> data, string title)
    {
        var properties = typeof(T).GetProperties();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(20);
                page.Header().Text(title).SemiBold().FontSize(16);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (var _ in properties)
                            columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        foreach (var prop in properties)
                            header.Cell().Element(CellStyle).Text(prop.Name);
                    });

                    foreach (var row in data)
                    {
                        foreach (var prop in properties)
                        {
                            var value = prop.GetValue(row);
                            table.Cell().Element(CellStyle).Text(value?.ToString() ?? string.Empty);
                        }
                    }

                    static IContainer CellStyle(IContainer container)
                    {
                        return container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(4);
                    }
                });
            });
        });

        return document.GeneratePdf();
    }

    private async Task<RegistrationFullReportRow?> GetRegistrationRowByCreditRequestId(int creditRequestId)
    {
        var credit = await _db.CreditRequests
            .Include(c => c.Client)
            .Include(c => c.Evaluation)
            .Include(c => c.Garanties)
            .Include(c => c.Avaliseurs)
            .Include(c => c.ProofResidences)
            .Include(c => c.CreatedByUser)
            .FirstOrDefaultAsync(c => c.Id == creditRequestId);

        if (credit == null) return null;
        return BuildRegistrationRows(new List<CreditRequest> { credit }).FirstOrDefault();
    }

    private static byte[] GenerateAvalizeFormPdf(RegistrationFullReportRow row, FormFieldOverrides? overrides)
    {
        return GenerateSingleFormPdf(
            "FBEE - Fomile angajman avalize kredi gwoupe ak asosyasyon",
            row,
            new (string Label, string Value)[]
            {
                ("No dosye", SafeText(row.ClientFileNumber ?? row.ClientCode)),
                ("No pre", SafeText(row.LoanNumber)),
                ("Kliyan", SafeText(row.ClientName)),
                ("Avalize 1", SafeText(row.Avaliseur1Name)),
                ("Telefon avalize 1", SafeText(row.Avaliseur1Phone)),
                ("Avalize 2", SafeText(row.Avaliseur2Name)),
                ("Telefon avalize 2", SafeText(row.Avaliseur2Phone)),
                ("Montan pre", SafeMoney(row.Amount)),
                ("Dire pre", row.DurationMonths?.ToString() ?? "-"),
                ("Modalite peman", SafeText(row.PaymentSchedule)),
                ("Dat kontra", SafeDate(row.ContractDate)),
                ("Kote siyati", SafeText(row.DecisionLocation)),
                ("Non siyate", SafeText(row.DecisionSignatureName)),
                ("Dat siyati", SafeDate(row.DecisionSignatureDate))
            },
            "Nou menm avalize yo, nou rekonet nou pran angajman pou garanti peman pre sa a selon kondisyon FBEE.",
            overrides);
    }

    private static byte[] GenerateDekesmanFormPdf(RegistrationFullReportRow row, FormFieldOverrides? overrides)
    {
        return GenerateSingleFormPdf(
            "FBEE - Fomile Dekesman kredi gwoupe ak asosyativ la",
            row,
            new (string Label, string Value)[]
            {
                ("No dosye", SafeText(row.ClientFileNumber ?? row.ClientCode)),
                ("No pre", SafeText(row.LoanNumber)),
                ("Kliyan", SafeText(row.ClientName)),
                ("Montan apwouve", SafeMoney(row.Amount)),
                ("Dat dekesman", SafeDate(row.LoanStartDate)),
                ("Premye dat peman", SafeDate(row.FirstPaymentDate)),
                ("Dat fen pre", SafeDate(row.LoanEndDate)),
                ("Dire (mwa)", row.DurationMonths?.ToString() ?? "-"),
                ("Modalite peman", SafeText(row.PaymentSchedule)),
                ("Objektif pre", SafeText(row.Purpose)),
                ("Estati pre", SafeText(row.Status)),
                ("Ajan ki ranpli dosye", SafeText(row.AjanKiRanpliDosye ?? row.AjanInisyalSaisie)),
                ("Dat kreye dosye", SafeDate(row.CreatedAt))
            },
            "Fom sa a ateste dekesman pre a fet epi kliyan an resevwa montan an dapre kontra a.",
            overrides);
    }

    private static byte[] GenerateGarantiFormPdf(RegistrationFullReportRow row, FormFieldOverrides? overrides)
    {
        return GenerateSingleFormPdf(
            "FBEE - Fomile garanti kredi gwoupe ak asosyativ la",
            row,
            new (string Label, string Value)[]
            {
                ("No dosye", SafeText(row.ClientFileNumber ?? row.ClientCode)),
                ("No pre", SafeText(row.LoanNumber)),
                ("Kliyan", SafeText(row.ClientName)),
                ("Adres kliyan", SafeText(row.Address)),
                ("Adres komes", SafeText(row.BusinessAddress)),
                ("Deskripsyon garanti", SafeText(row.Garanties)),
                ("Montan pre", SafeMoney(row.Amount)),
                ("Dat kontra", SafeDate(row.ContractDate)),
                ("Deklarasyon kliyan", SafeBool(row.ClientDeclarationAccepted)),
                ("Kontra siyen", SafeBool(row.ContractSigned)),
                ("Not kontra", SafeText(row.ContractNotes)),
                ("Ajan ki ranpli dosye", SafeText(row.AjanKiRanpliDosye ?? row.AjanInisyalSaisie))
            },
            "Mwen deklare enfomasyon sou garanti yo korek epi mwen dakor garanti sa yo kapab itilize selon kondisyon legal yo.",
            overrides);
    }

    private static byte[] GenerateOtorizasyonFormPdf(RegistrationFullReportRow row, FormFieldOverrides? overrides)
    {
        return GenerateSingleFormPdf(
            "FBEE - Fomile Otorizasyon ekri oganizasyon ak legliz la",
            row,
            new (string Label, string Value)[]
            {
                ("No dosye", SafeText(row.ClientFileNumber ?? row.ClientCode)),
                ("Kliyan", SafeText(row.ClientName)),
                ("Dat li fet", SafeDate(row.BirthDate)),
                ("Kote li fet", SafeText(row.BirthPlace)),
                ("Adres kliyan", SafeText(row.Address)),
                ("Objektif pre", SafeText(row.Purpose)),
                ("Montan mande", SafeMoney(row.Amount)),
                ("Kote siyati", SafeText(row.DecisionLocation)),
                ("Non siyate", SafeText(row.DecisionSignatureName)),
                ("Dat siyati", SafeDate(row.DecisionSignatureDate)),
                ("Dat deklarasyon kliyan", SafeDate(row.ClientDeclarationDate)),
                ("Pr ev adrese", SafeText(row.ProofResidences))
            },
            "Dokiman sa a bay otorizasyon ekri pou FBEE verifye enfomasyon kliyan an avek oganizasyon/legliz konsene yo.",
            overrides);
    }

    private static byte[] GenerateSingleFormPdf(
        string title,
        RegistrationFullReportRow row,
        IReadOnlyList<(string Label, string Value)> items,
        string declaration,
        FormFieldOverrides? overrides)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(header =>
                {
                    header.Spacing(4);
                    header.Item().Text(title).SemiBold().FontSize(14);
                    header.Item().Text($"Kliyan: {SafeText(row.ClientName)} | Kod kliyan: {SafeText(row.ClientCode)} | No dosye kredi: {row.CreditRequestId}");
                    if (!string.IsNullOrWhiteSpace(overrides?.OrganizationName))
                        header.Item().Text($"Oganizasyon: {SafeText(overrides.OrganizationName)}");
                    if (!string.IsNullOrWhiteSpace(overrides?.ChurchName))
                        header.Item().Text($"Legliz: {SafeText(overrides.ChurchName)}");
                });

                page.Content().Column(col =>
                {
                    col.Spacing(8);
                    col.Item()
                        .Border(1)
                        .BorderColor(Colors.Grey.Lighten2)
                        .Padding(6)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });

                            foreach (var item in items)
                            {
                                table.Cell().Element(FormLabelCell).Text(item.Label);
                                table.Cell().Element(FormValueCell).Text(item.Value);
                            }
                        });

                    col.Item()
                        .Border(1)
                        .BorderColor(Colors.Grey.Lighten2)
                        .Padding(8)
                        .Text(string.IsNullOrWhiteSpace(overrides?.CustomDeclaration) ? declaration : SafeText(overrides.CustomDeclaration));

                    col.Item().PaddingTop(6).Text("Siyati yo").SemiBold().FontSize(10);
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Cell().Element(SignatureCell).Column(c =>
                        {
                            c.Item().Text($"Kliyan: {SafeText(row.ClientName)}");
                            c.Item().PaddingTop(20).Text("____________________________");
                            c.Item().Text($"Dat: {SafeDate(row.DecisionSignatureDate ?? row.ContractDate ?? row.CreatedAt)}");
                        });

                        table.Cell().Element(SignatureCell).Column(c =>
                        {
                            c.Item().Text($"Reprezantan: {SafeText(overrides?.RepresentativeName ?? row.DecisionSignatureName)}");
                            c.Item().PaddingTop(20).Text("____________________________");
                            c.Item().Text($"Tit: {SafeText(overrides?.RepresentativeTitle ?? "Responsab FBEE")}");
                        });
                    });

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Cell().Element(SignatureCell).Column(c =>
                        {
                            c.Item().Text($"Temwen 1: {SafeText(overrides?.WitnessOne)}");
                            c.Item().PaddingTop(18).Text("____________________________");
                        });

                        table.Cell().Element(SignatureCell).Column(c =>
                        {
                            c.Item().Text($"Temwen 2: {SafeText(overrides?.WitnessTwo)}");
                            c.Item().PaddingTop(18).Text("____________________________");
                        });
                    });
                });

                page.Footer().AlignRight().Text(t =>
                {
                    t.Span("Jenere: ");
                    t.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm"));
                });
            });
        });

        return document.GeneratePdf();
    }

    private static IContainer FormLabelCell(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten3)
            .PaddingVertical(3)
            .PaddingRight(6)
            .DefaultTextStyle(x => x.SemiBold());
    }

    private static IContainer FormValueCell(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten3)
            .PaddingVertical(3)
            .PaddingLeft(2);
    }

    private static IContainer SignatureCell(IContainer container)
    {
        return container
            .Border(1)
            .BorderColor(Colors.Grey.Lighten3)
            .Padding(8);
    }

    private static string SafeText(string? value) => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
    private static string SafeDate(DateTime? value) => value?.ToString("yyyy-MM-dd") ?? "-";
    private static string SafeMoney(decimal? value) => value.HasValue ? value.Value.ToString("0.##") : "-";
    private static string SafeBool(bool? value) => value.HasValue ? (value.Value ? "Wi" : "Non") : "-";

    public sealed class FormFieldOverrides
    {
        public string? OrganizationName { get; set; }
        public string? ChurchName { get; set; }
        public string? RepresentativeName { get; set; }
        public string? RepresentativeTitle { get; set; }
        public string? WitnessOne { get; set; }
        public string? WitnessTwo { get; set; }
        public string? CustomDeclaration { get; set; }
    }

    private sealed class InvestorReportComputation
    {
        public InvestorReportSummaryDto Summary { get; set; } = new();
        public List<InvestorCapitalDto> CapitalRows { get; set; } = new();
        public List<InvestorProfitDistributionDto> ProfitRows { get; set; } = new();
    }

    private sealed class InvestorBnrExportRow
    {
        public string FullName { get; set; } = string.Empty;
        public decimal InitialCapital { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public decimal NetProfit { get; set; }
        public decimal Reserve { get; set; }
        public decimal FinalCapital { get; set; }
    }

    private sealed class InvestorBenefitSplitExportRow
    {
        public int No { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public decimal InvestedCapital { get; set; }
        public decimal ProfitShare { get; set; }
        public decimal Balance { get; set; }
    }

    private static byte[] GenerateRegistrationFormsPdf(IReadOnlyList<RegistrationFullReportRow> rows)
    {
        static string Safe(string? value) => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
        static string DateText(DateTime? value) => value?.ToString("yyyy-MM-dd") ?? "-";
        static string MoneyText(decimal? value) => value.HasValue ? value.Value.ToString("0.##") : "-";
        static string BoolText(bool? value) => value.HasValue ? (value.Value ? "Wi" : "Non") : "-";

        var document = Document.Create(container =>
        {
            foreach (var row in rows)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(header =>
                    {
                        header.Spacing(4);
                        header.Item().Text("FBEE - Fom anrejistreman kredi ranpli").SemiBold().FontSize(14);
                        header.Item().Text($"Kliyan: {Safe(row.ClientName)} | Kod: {Safe(row.ClientCode)} | Dat: {DateText(row.CreatedAt)}");
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(6);

                        AddSection(col, "1. Enfomasyon Debaz Kliyan", new (string Label, string Value)[]
                        {
                            ("Siyati/Non kliyan", Safe(row.ClientName)),
                            ("Dat li fet", DateText(row.BirthDate)),
                            ("Kote li fet", Safe(row.BirthPlace)),
                            ("Adres kay kliyan an", Safe(row.Address)),
                            ("Adres komes kliyan an", Safe(row.BusinessAddress)),
                            ("Nimewo dosye", Safe(row.ClientFileNumber ?? row.ClientCode)),
                            ("Montan pre", MoneyText(row.Amount))
                        });

                        AddSection(col, "2. Kontinyite Fomil e Garanti Kredi A", new (string Label, string Value)[]
                        {
                            ("Nimewo pre", Safe(row.LoanNumber)),
                            ("Konbyen pre deja", row.PreviousLoanCount?.ToString() ?? "-"),
                            ("To entere (%)", row.InterestRate?.ToString("0.##") ?? "-"),
                            ("Tip to entere", Safe(row.InterestRateType)),
                            ("Dat dekesman", DateText(row.LoanStartDate)),
                            ("Premye dat peman", DateText(row.FirstPaymentDate)),
                            ("Dat fen pre", DateText(row.LoanEndDate)),
                            ("Dire (mwa)", row.DurationMonths?.ToString() ?? "-"),
                            ("Obje pre a", Safe(row.Purpose)),
                            ("Garanti", Safe(row.Garanties))
                        });

                        AddSection(col, "3. Fomil Angajman Avalize Kredi", new (string Label, string Value)[]
                        {
                            ("Avalize 1", Safe(row.Avaliseur1Name)),
                            ("Telefon avalize 1", Safe(row.Avaliseur1Phone)),
                            ("Avalize 2", Safe(row.Avaliseur2Name)),
                            ("Telefon avalize 2", Safe(row.Avaliseur2Phone))
                        });

                        AddSection(col, "4. Evalyasyon Kliyan", new (string Label, string Value)[]
                        {
                            ("Vant pa jou", MoneyText(row.DailySales)),
                            ("Vant pa semen", MoneyText(row.WeeklySales)),
                            ("Vant pa mwa", MoneyText(row.MonthlySales)),
                            ("Lot revni", MoneyText(row.OtherIncome)),
                            ("Depans fanmi", MoneyText(row.FamilyExpenses)),
                            ("Total stok", MoneyText(row.TotalInventory)),
                            ("Lajan cash", MoneyText(row.CashOnHand)),
                            ("Det kliyan dwe ou", MoneyText(row.AccountsReceivable)),
                            ("Lot det", MoneyText(row.OtherDebts))
                        });

                        AddSection(col, "5. Kontra Rekonesans Det", new (string Label, string Value)[]
                        {
                            ("Kote siyati", Safe(row.DecisionLocation)),
                            ("Non siyate", Safe(row.DecisionSignatureName)),
                            ("Dat siyati", DateText(row.DecisionSignatureDate)),
                            ("Dat kontra", DateText(row.ContractDate)),
                            ("Modalite peman", Safe(row.PaymentSchedule)),
                            ("Not kontra", Safe(row.ContractNotes)),
                            ("Deklarasyon kliyan", BoolText(row.ClientDeclarationAccepted)),
                            ("Kontra siyen", BoolText(row.ContractSigned)),
                            ("Pr ev adrese", Safe(row.ProofResidences)),
                            ("Ajan ki ranpli dosye a", Safe(row.AjanKiRanpliDosye ?? row.AjanInisyalSaisie))
                        });
                    });

                    page.Footer().AlignRight().Text(t =>
                    {
                        t.Span("Paj ");
                        t.CurrentPageNumber();
                    });
                });
            }
        });

        return document.GeneratePdf();

        static void AddSection(ColumnDescriptor col, string title, IReadOnlyList<(string Label, string Value)> items)
        {
            col.Item().PaddingTop(2).Text(title).SemiBold().FontSize(10);
            col.Item()
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(4)
                .Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(2);
                    });

                    foreach (var item in items)
                    {
                        table.Cell().Element(LabelCell).Text(item.Label);
                        table.Cell().Element(ValueCell).Text(item.Value);
                    }
                });
        }

        static IContainer LabelCell(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten3)
                .PaddingVertical(2)
                .PaddingRight(6)
                .DefaultTextStyle(x => x.SemiBold());
        }

        static IContainer ValueCell(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten3)
                .PaddingVertical(2)
                .PaddingLeft(2);
        }
    }

    private sealed class RegistrationFullReportRow
    {
        public int CreditRequestId { get; set; }
        public string? ClientCode { get; set; }
        public string? ClientName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? BirthPlace { get; set; }
        public string? Address { get; set; }
        public string? BusinessAddress { get; set; }
        public string? ClientFileNumber { get; set; }
        public string? LoanNumber { get; set; }
        public decimal Amount { get; set; }
        public int? PreviousLoanCount { get; set; }
        public decimal? InterestRate { get; set; }
        public string? InterestRateType { get; set; }
        public DateTime? LoanStartDate { get; set; }
        public DateTime? FirstPaymentDate { get; set; }
        public DateTime? LoanEndDate { get; set; }
        public int? DurationMonths { get; set; }
        public string? Purpose { get; set; }
        public string? PaymentSchedule { get; set; }
        public string? Status { get; set; }
        public string? Garanties { get; set; }
        public string? Avaliseur1Name { get; set; }
        public string? Avaliseur1Phone { get; set; }
        public string? Avaliseur2Name { get; set; }
        public string? Avaliseur2Phone { get; set; }
        public string? ProofResidences { get; set; }
        public decimal? DailySales { get; set; }
        public decimal? WeeklySales { get; set; }
        public decimal? MonthlySales { get; set; }
        public decimal? TotalInventory { get; set; }
        public decimal? OtherIncome { get; set; }
        public decimal? CashOnHand { get; set; }
        public decimal? FamilyExpenses { get; set; }
        public decimal? AccountsReceivable { get; set; }
        public decimal? OtherDebts { get; set; }
        public string? DecisionLocation { get; set; }
        public string? DecisionSignatureName { get; set; }
        public DateTime? DecisionSignatureDate { get; set; }
        public bool? ContractSigned { get; set; }
        public DateTime? ContractDate { get; set; }
        public string? ContractNotes { get; set; }
        public bool? ClientDeclarationAccepted { get; set; }
        public DateTime? ClientDeclarationDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? AjanKiRanpliDosye { get; set; }
        public string? AjanInisyalSaisie { get; set; }
    }

    private sealed class ClientRepetwaExportRow
    {
        public int No { get; set; }
        public string? SiyatiKliyan { get; set; }
        public string? NonKliyan { get; set; }
        public DateTime? DatLiFet { get; set; }
        public string? KoteLiFet { get; set; }
        public string? Seks { get; set; }
        public string? DosyeNo { get; set; }
        public string? JanDekesman { get; set; }
        public string? ChekOuKont { get; set; }
        public string? BankTransfe { get; set; }
        public int? DirePremyePreMwa { get; set; }
        public DateTime? DatDekesmanPremyePre { get; set; }
        public string? AdresKay { get; set; }
        public string? AdresKomes { get; set; }
        public string? EstatiPremyePre { get; set; }
        public decimal? MontanDenyePre { get; set; }
        public int? DireDenyePreMwa { get; set; }
        public string? NoPre { get; set; }
        public decimal? VesmanChakMwa { get; set; }
        public DateTime? DatDekesmanKob { get; set; }
        public int? KantiteJouDire { get; set; }
        public DateTime? DatPeman { get; set; }
        public int JouReta { get; set; }
        public decimal PrevizyonPenalite { get; set; }
        public decimal PenaliteReyelPeye { get; set; }
        public string? NonAvalize { get; set; }
        public string? EstatiKliyanFBEE { get; set; }
        public string? Aktif { get; set; }
    }

    private sealed class PaymentFormulaRow
    {
        public int Echeyans { get; set; }
        public DateTime Date { get; set; }
        public decimal PorsyonPrensipal { get; set; }
        public decimal Entere { get; set; }
        public int JouReta { get; set; }
        public decimal MontanPenalite { get; set; }
        public decimal KantiteKobKliyanApPeye { get; set; }
        public string EstatiPre { get; set; } = default!;
        public string AksyonRekouvreman { get; set; } = default!;
    }
}
