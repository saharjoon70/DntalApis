using System.Security.Claims;
using DentalManager.Application.DTOs.Payments;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class CashierController : ControllerBase
{
    private readonly IPaymentService _service;
    private readonly ISmsService _smsService;

    public CashierController(IPaymentService service, ISmsService smsService)
    {
        _service = service;
        _smsService = smsService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<CashierSummaryDto>> GetSummary(CancellationToken ct)
        => Ok(await _service.GetCashierSummaryAsync(ct));

    [HttpGet("methods")]
    public async Task<ActionResult<List<PaymentMethodDto>>> GetMethods([FromQuery] bool includeInactive = false, CancellationToken ct = default)
        => Ok(await _service.GetPaymentMethodsAsync(includeInactive, ct));

    [HttpGet("transactions")]
    public async Task<ActionResult<CashierTransactionsResultDto>> GetTransactions(
        [FromQuery] CashierTransactionQueryDto query,
        CancellationToken ct)
        => Ok(await _service.GetTransactionsAsync(query, ct));

    [HttpGet("debtors")]
    public async Task<ActionResult<CashierDebtorsResultDto>> GetDebtors(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _service.GetDebtorsAsync(search, page, pageSize, ct));

    [HttpGet("cheques")]
    public async Task<ActionResult<CashierChequesResultDto>> GetCheques(
        [FromQuery] string? search,
        [FromQuery] ChequeStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _service.GetAllChequesAsync(search, status, page, pageSize, ct));

    [HttpGet("installments")]
    public async Task<ActionResult<CashierInstallmentsResultDto>> GetInstallments(
        [FromQuery] string? search,
        [FromQuery] InstallmentStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _service.GetAllInstallmentsAsync(search, status, page, pageSize, ct));

    [HttpGet("notifications")]
    public async Task<ActionResult<List<AppNotificationDto>>> GetNotifications(CancellationToken ct)
    {
        var roles = string.Join(",", User.FindAll(ClaimTypes.Role)
            .Concat(User.FindAll("role"))
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.OrdinalIgnoreCase));
        return Ok(await _service.GetFinancialNotificationsAsync(roles, ct));
    }

    [HttpPost("notify-sms")]
    public async Task<ActionResult<SmsNotifyResponseDto>> SendSmsPlaceholder(
        [FromBody] SmsNotifyRequestDto dto,
        CancellationToken ct)
    {
        var phone = dto.Phone?.Trim() ?? "";
        var text = dto.Message?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(text))
            return BadRequest(new { message = "متن پیامک نمی‌تواند خالی باشد." });

        // TODO: پس از اتصال پنل پیامک واقعی (کاوه‌نگار / ملی‌پیامک / ...) داخل SmsService.cs، پیامک واقعی ارسال می‌شود.
        await _smsService.SendAsync(string.IsNullOrWhiteSpace(phone) ? "pending-recipient" : phone, text, ct);

        return Ok(new SmsNotifyResponseDto
        {
            Success = true,
            GatewayConnected = false,
            Channel = "sms",
            Status = "queued_mock",
            Message = "درخواست پیامک ثبت شد (درگاه پیامک هنوز متصل نشده و پس از اتصال فعال می‌شود)."
        });
    }
}
