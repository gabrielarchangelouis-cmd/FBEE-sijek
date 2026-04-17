using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using SIJEK.Api.DTOs;
using SIJEK.Api.Entities;
using SIJEK.Api.Enums;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMobileMoneyService _mobileMoneyService;
    private readonly IWebhookSignatureVerifier _webhookSignatureVerifier;

    public PaymentsController(
        ApplicationDbContext db,
        IMobileMoneyService mobileMoneyService,
        IWebhookSignatureVerifier webhookSignatureVerifier)
    {
        _db = db;
        _mobileMoneyService = mobileMoneyService;
        _webhookSignatureVerifier = webhookSignatureVerifier;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAll(
        [FromQuery] int? creditRequestId = null,
        [FromQuery] string? clientCode = null)
    {
        var query = _db.Payments
            .AsNoTracking()
            .AsQueryable();

        if (creditRequestId.HasValue)
            query = query.Where(p => p.CreditRequestId == creditRequestId.Value);

        if (!string.IsNullOrWhiteSpace(clientCode))
        {
            var normalizedClientCode = clientCode.Trim();
            query = query.Where(p => p.CreditRequest.Client.ClientCode == normalizedClientCode);
        }

        var items = await BuildPaymentDtoQuery(query)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentDto>> GetById(int id)
    {
        var p = await BuildPaymentDtoQuery(_db.Payments.AsNoTracking().Where(x => x.Id == id))
            .FirstOrDefaultAsync();
        if (p == null) return NotFound();

        return Ok(p);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create(CreatePaymentDto dto)
    {
        var p = new Payment
        {
            CreditRequestId = dto.CreditRequestId,
            PaymentDate = dto.PaymentDate,
            Amount = dto.Amount,
            Status = dto.Status ?? PaymentStatus.PaFinPeye
        };

        _db.Payments.Add(p);
        await _db.SaveChangesAsync();

        var created = await BuildPaymentDtoQuery(_db.Payments.AsNoTracking().Where(x => x.Id == p.Id))
            .FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = p.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePaymentDto dto)
    {
        var p = await _db.Payments.FindAsync(id);
        if (p == null) return NotFound();

        p.PaymentDate = dto.PaymentDate;
        p.Amount = dto.Amount;
        p.Status = dto.Status;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Payments.FindAsync(id);
        if (p == null) return NotFound();

        _db.Payments.Remove(p);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("external")]
    public async Task<ActionResult<ExternalPaymentDto>> CreateExternalPayment(CreateExternalPaymentDto dto)
    {
        var creditRequest = await _db.CreditRequests.FindAsync(dto.CreditRequestId);
        if (creditRequest == null)
            return NotFound(new { message = "Demand kredi a pa egziste." });

        var externalPayment = new ExternalPayment
        {
            Reference = GeneratePaymentReference(),
            CreditRequestId = dto.CreditRequestId,
            ClientName = dto.ClientName ?? "Unknown",
            ClientCode = dto.ClientCode ?? "",
            PhoneNumber = dto.PhoneNumber,
            PaymentMethod = dto.PaymentMethod,
            Amount = dto.Amount,
            Status = PaymentStatus.PaFinPeye,
            InitiatedAt = DateTime.UtcNow,
            ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        _db.ExternalPayments.Add(externalPayment);
        await _db.SaveChangesAsync();

        return Ok(MapToExternalPaymentDto(externalPayment));
    }

    [HttpPost("moncash")]
    public async Task<ActionResult<InitiateMobileMoneyResponseDto>> InitiateMoncashPayment(CreateExternalPaymentDto dto)
    {
        return await InitiateMobileMoneyPayment(dto, PaymentMethod.Moncash);
    }

    [HttpPost("natcash")]
    public async Task<ActionResult<InitiateMobileMoneyResponseDto>> InitiateNatCashPayment(CreateExternalPaymentDto dto)
    {
        return await InitiateMobileMoneyPayment(dto, PaymentMethod.NatCash);
    }

    [HttpPost("webhook/{provider}")]
    [AllowAnonymous]
    public async Task<ActionResult> HandleWebhook(string provider, [FromBody] ExternalPaymentWebhookDto webhookDto)
    {
        var rawBody = await ReadRawBodyAsync();
        if (!_webhookSignatureVerifier.Verify(provider, rawBody, Request.Headers, out var signatureError))
        {
            return Unauthorized(new { message = signatureError ?? "Webhook signature pa valid." });
        }

        var payment = await _db.ExternalPayments
            .FirstOrDefaultAsync(p =>
                p.Reference == webhookDto.external_reference ||
                p.ExternalReference == webhookDto.external_reference);

        if (payment == null)
            return NotFound(new { message = "Peman pa jwenn." });

        payment.ExternalReference = webhookDto.external_reference;
        payment.ProviderCode = webhookDto.code;
        payment.ProviderMessage = webhookDto.message;
        payment.UpdatedAt = DateTime.UtcNow;

        if (webhookDto.code == "000" || webhookDto.code == "200")
        {
            payment.Status = PaymentStatus.FinPeye;
            payment.CompletedAt = DateTime.UtcNow;

            var internalPayment = new Payment
            {
                CreditRequestId = payment.CreditRequestId,
                PaymentDate = DateTime.UtcNow,
                Amount = webhookDto.amount,
                Status = PaymentStatus.FinPeye
            };
            _db.Payments.Add(internalPayment);
            payment.PaymentId = internalPayment.Id;
        }
        else
        {
            payment.Status = PaymentStatus.Radye;
            payment.FailureReason = webhookDto.message;
        }

        await _db.SaveChangesAsync();
        return Ok(new { code = "000", message = "Webhook resevwa." });
    }

    private async Task<string> ReadRawBodyAsync()
    {
        if (Request.Body.CanSeek)
        {
            Request.Body.Position = 0;
        }

        using var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var rawBody = await reader.ReadToEndAsync();

        if (Request.Body.CanSeek)
        {
            Request.Body.Position = 0;
        }

        return rawBody;
    }

    [HttpGet("external/{reference}")]
    public async Task<ActionResult<ExternalPaymentDto>> GetExternalPaymentStatus(string reference)
    {
        var payment = await _db.ExternalPayments
            .FirstOrDefaultAsync(p => p.Reference == reference);

        if (payment == null)
            return NotFound(new { message = "Peman pa jwenn." });

        return Ok(MapToExternalPaymentDto(payment));
    }

    [HttpGet("external")]
    public async Task<ActionResult<IEnumerable<ExternalPaymentSummaryDto>>> GetAllExternalPayments(
        [FromQuery] PaymentMethod? method = null,
        [FromQuery] PaymentStatus? status = null,
        [FromQuery] int? creditRequestId = null)
    {
        var query = _db.ExternalPayments.AsQueryable();

        if (method.HasValue)
            query = query.Where(p => p.PaymentMethod == method.Value);
        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);
        if (creditRequestId.HasValue)
            query = query.Where(p => p.CreditRequestId == creditRequestId.Value);

        var items = await query
            .OrderByDescending(p => p.InitiatedAt)
            .Select(p => new ExternalPaymentSummaryDto
            {
                Id = p.Id,
                Reference = p.Reference,
                ClientName = p.ClientName,
                ClientCode = p.ClientCode,
                PaymentMethodName = p.PaymentMethod.ToString(),
                Amount = p.Amount,
                StatusName = p.Status.ToString(),
                InitiatedAt = p.InitiatedAt,
                CompletedAt = p.CompletedAt
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost("sogebank")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ExternalPaymentDto>> CreateSogebankTransfer(CreateSogebankTransferDto dto)
    {
        var creditRequest = await _db.CreditRequests.FindAsync(dto.CreditRequestId);
        if (creditRequest == null)
            return NotFound(new { message = "Demand kredi a pa egziste." });

        var externalPayment = new ExternalPayment
        {
            Reference = GeneratePaymentReference(),
            CreditRequestId = dto.CreditRequestId,
            ClientName = dto.AccountHolderName,
            ClientCode = dto.AccountNumber,
            PaymentMethod = PaymentMethod.Sogebank,
            Amount = dto.Amount,
            Status = PaymentStatus.PaFinPeye,
            ExternalReference = dto.TransferReference,
            InitiatedAt = DateTime.UtcNow,
            ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
            Notes = $"Vireman Sogebank: Titile {dto.AccountHolderName}, Kont {dto.AccountNumber}"
        };

        _db.ExternalPayments.Add(externalPayment);
        await _db.SaveChangesAsync();

        return Ok(MapToExternalPaymentDto(externalPayment));
    }

    [HttpPost("external/{reference}/confirm")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ExternalPaymentDto>> ConfirmSogebankPayment(string reference)
    {
        var payment = await _db.ExternalPayments
            .FirstOrDefaultAsync(p => p.Reference == reference);

        if (payment == null)
            return NotFound(new { message = "Peman pa jwenn." });

        if (payment.PaymentMethod != PaymentMethod.Sogebank)
            return BadRequest(new { message = "Se pa yon peman Sogebank." });

        if (payment.Status == PaymentStatus.FinPeye)
            return BadRequest(new { message = "Peman deja konfime." });

        payment.Status = PaymentStatus.FinPeye;
        payment.CompletedAt = DateTime.UtcNow;

        var internalPayment = new Payment
        {
            CreditRequestId = payment.CreditRequestId,
            PaymentDate = DateTime.UtcNow,
            Amount = payment.Amount,
            Status = PaymentStatus.FinPeye
        };
        _db.Payments.Add(internalPayment);
        payment.PaymentId = internalPayment.Id;

        await _db.SaveChangesAsync();

        return Ok(MapToExternalPaymentDto(payment));
    }

    private async Task<ActionResult<InitiateMobileMoneyResponseDto>> InitiateMobileMoneyPayment(
        CreateExternalPaymentDto dto,
        PaymentMethod expectedMethod)
    {
        if (dto.PaymentMethod != expectedMethod)
            return BadRequest(new { message = $"Metod peman dwe {expectedMethod}." });

        if (dto.Amount <= 0)
            return BadRequest(new { message = "Montan peman an dwe plis pase zewo." });

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            return BadRequest(new { message = $"Nimewo telefon obligatwa pou {expectedMethod}." });

        var creditRequest = await _db.CreditRequests.FindAsync(dto.CreditRequestId);
        if (creditRequest == null)
            return NotFound(new { message = "Demand kredi a pa egziste." });

        var externalPayment = new ExternalPayment
        {
            Reference = GeneratePaymentReference(),
            CreditRequestId = dto.CreditRequestId,
            ClientName = dto.ClientName ?? "Unknown",
            ClientCode = dto.ClientCode ?? "",
            PhoneNumber = dto.PhoneNumber,
            PaymentMethod = expectedMethod,
            Amount = dto.Amount,
            Status = PaymentStatus.PaFinPeye,
            InitiatedAt = DateTime.UtcNow,
            ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        _db.ExternalPayments.Add(externalPayment);

        var providerResult = await _mobileMoneyService.InitiateAsync(expectedMethod, dto, externalPayment.Reference);

        externalPayment.ExternalReference = providerResult.ExternalReference;
        externalPayment.ProviderCode = providerResult.Code;
        externalPayment.ProviderMessage = providerResult.Message;
        externalPayment.UpdatedAt = DateTime.UtcNow;

        if (!providerResult.IsSuccess)
        {
            externalPayment.Status = PaymentStatus.Radye;
            externalPayment.FailureReason = providerResult.Message;
        }

        await _db.SaveChangesAsync();

        var response = new InitiateMobileMoneyResponseDto
        {
            payment_reference = externalPayment.Reference,
            external_reference = externalPayment.ExternalReference,
            payment_url = providerResult.PaymentUrl,
            code = providerResult.Code,
            message = providerResult.Message
        };

        if (!providerResult.IsSuccess)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }

    private string GeneratePaymentReference()
    {
        return $"PAY{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }

    private ExternalPaymentDto MapToExternalPaymentDto(ExternalPayment p)
    {
        return new ExternalPaymentDto
        {
            Id = p.Id,
            Reference = p.Reference,
            PaymentId = p.PaymentId,
            CreditRequestId = p.CreditRequestId,
            ClientName = p.ClientName,
            ClientCode = p.ClientCode,
            PhoneNumber = p.PhoneNumber,
            PaymentMethod = p.PaymentMethod,
            PaymentMethodName = p.PaymentMethod.ToString(),
            Amount = p.Amount,
            Status = p.Status,
            StatusName = p.Status.ToString(),
            ExternalReference = p.ExternalReference,
            ProviderCode = p.ProviderCode,
            ProviderMessage = p.ProviderMessage,
            InitiatedAt = p.InitiatedAt,
            CompletedAt = p.CompletedAt,
            UpdatedAt = p.UpdatedAt,
            FailureReason = p.FailureReason,
            Notes = p.Notes
        };
    }

    private IQueryable<PaymentDto> BuildPaymentDtoQuery(IQueryable<Payment> query)
    {
        return query.Select(p => new PaymentDto
        {
            Id = p.Id,
            CreditRequestId = p.CreditRequestId,
            ClientCode = p.CreditRequest.Client.ClientCode,
            ClientName = p.CreditRequest.Client.FullName,
            ClientFileNumber = p.CreditRequest.ClientFileNumber,
            LoanNumber = p.CreditRequest.LoanNumber,
            DurationMonths = p.CreditRequest.DurationMonths,
            DisbursementDate = p.CreditRequest.DisbursementDate ?? p.CreditRequest.LoanStartDate,
            ScheduledDueDate = p.CreditRequest.FirstPaymentDate,
            PaymentDate = p.PaymentDate,
            Amount = p.Amount,
            Status = p.Status,
            PaymentMethod = _db.ExternalPayments
                .Where(ep => ep.PaymentId == p.Id)
                .Select(ep => (PaymentMethod?)ep.PaymentMethod)
                .FirstOrDefault(),
            PaymentMethodName = _db.ExternalPayments
                .Where(ep => ep.PaymentId == p.Id)
                .Select(ep => ep.PaymentMethod.ToString())
                .FirstOrDefault(),
            ExternalPaymentReference = _db.ExternalPayments
                .Where(ep => ep.PaymentId == p.Id)
                .Select(ep => ep.ExternalReference ?? ep.Reference)
                .FirstOrDefault(),
            Notes = _db.ExternalPayments
                .Where(ep => ep.PaymentId == p.Id)
                .Select(ep => ep.Notes)
                .FirstOrDefault()
        });
    }
}
