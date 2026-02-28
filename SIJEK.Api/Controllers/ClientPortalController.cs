using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/client-portal")]
[Authorize(Roles = "Kliyan,Admin,Ajan Kredi,Sekrete Kredi,Direkte Kredi,Direkte Jeneral,Kontab,Rekouvreman")]
public class ClientPortalController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ClientPortalController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ClientDashboardSummaryDto>> GetSummary(
        [FromQuery] string clientCode,
        [FromQuery] decimal? penaltyPerLateDay)
    {
        var isKliyan = User.IsInRole("Kliyan");
        string? effectiveClientCode = string.IsNullOrWhiteSpace(clientCode) ? null : clientCode.Trim();

        if (isKliyan)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var linkedCode = await _db.Users
                .Where(u => u.Id == userId)
                .Select(u => u.ClientCode)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(linkedCode))
                return BadRequest("Kont kliyan sa a pa mare ak clientCode.");

            effectiveClientCode = linkedCode.Trim();
        }

        if (string.IsNullOrWhiteSpace(effectiveClientCode))
            return BadRequest("clientCode obligatwa.");

        var normalizedCode = effectiveClientCode;
        var latePenalty = penaltyPerLateDay ?? 75m;

        var credit = await _db.CreditRequests
            .Include(c => c.Client)
            .Where(c => c.Client.ClientCode == normalizedCode)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync();

        if (credit == null)
            return NotFound("Pa gen kredi jwenn pou clientCode sa a.");

        var payments = await _db.Payments
            .Where(p => p.CreditRequestId == credit.Id)
            .ToListAsync();
        var lastPayment = payments
            .OrderByDescending(p => p.PaymentDate)
            .ThenByDescending(p => p.Id)
            .FirstOrDefault();

        var principal = credit.LoanAmount ?? credit.Amount;
        var totalPaid = payments.Sum(p => p.Amount);
        var outstanding = Math.Max(0m, principal - totalPaid);

        var installment = credit.RequestedInstallment
            ?? credit.RecommendedInstallment
            ?? (credit.DurationMonths.HasValue && credit.DurationMonths > 0
                ? Math.Round(principal / credit.DurationMonths.Value, 2)
                : principal);

        var today = DateTime.UtcNow.Date;
        var paidToday = payments
            .Where(p => p.PaymentDate.Date == today)
            .Sum(p => p.Amount);

        var nextDueDate = ComputeNextDueDate(credit.FirstPaymentDate, credit.LoanEndDate, today);
        var daysToNextDue = nextDueDate.HasValue ? (nextDueDate.Value.Date - today).Days : 0;
        var lateDays = nextDueDate.HasValue && daysToNextDue < 0 ? Math.Abs(daysToNextDue) : 0;
        var penaltyAmount = lateDays > 0 ? Math.Round(lateDays * latePenalty, 2) : 0m;
        var amountToPayToday = outstanding <= 0m
            ? 0m
            : Math.Round(Math.Min(outstanding, installment + penaltyAmount), 2);

        return Ok(new ClientDashboardSummaryDto
        {
            ClientCode = credit.Client.ClientCode,
            ClientName = credit.Client.FullName,
            ClientPhone = credit.Client.Phone,
            CreditRequestId = credit.Id,
            LoanNumber = credit.LoanNumber,
            PrincipalAmount = principal,
            InstallmentAmount = installment,
            TotalPaid = totalPaid,
            OutstandingBalance = outstanding,
            NextDueDate = nextDueDate,
            DaysToNextDue = daysToNextDue,
            LateDays = lateDays,
            PenaltyAmount = penaltyAmount,
            AmountToPayToday = amountToPayToday,
            PaidToday = paidToday,
            PenaltyPerLateDay = latePenalty,
            PaymentCount = payments.Count,
            LastPaymentId = lastPayment?.Id,
            LastPaymentDate = lastPayment?.PaymentDate,
            LastPaymentAmount = lastPayment?.Amount,
            ReminderMessage = BuildReminderMessage(daysToNextDue, lateDays, nextDueDate)
        });
    }

    private static DateTime? ComputeNextDueDate(DateTime? firstPaymentDate, DateTime? loanEndDate, DateTime today)
    {
        if (!firstPaymentDate.HasValue)
            return null;

        var next = firstPaymentDate.Value.Date;
        while (next < today)
        {
            next = next.AddMonths(1);
        }

        if (loanEndDate.HasValue && next > loanEndDate.Value.Date)
            return null;

        return next;
    }

    private static string BuildReminderMessage(int daysToNextDue, int lateDays, DateTime? nextDueDate)
    {
        if (!nextDueDate.HasValue)
            return "Pa gen dat peman pwochen ki disponib.";

        if (lateDays > 0)
            return $"Ou an reta depi {lateDays} jou. Tanpri regle peman ou vit.";

        if (daysToNextDue == 0)
            return "Jodi a se dat peman kredi a.";

        if (daysToNextDue > 0 && daysToNextDue <= 3)
            return $"Rapel: ou gen {daysToNextDue} jou anvan dat peman an.";

        return $"Pwochen dat peman ou se {nextDueDate:yyyy-MM-dd}.";
    }
}
