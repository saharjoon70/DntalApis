using DentalManager.Application.DTOs.Payments;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/payment-accounts")]
[Authorize]
public class PaymentAccountsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentAccountsController(IPaymentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<ClinicPaymentAccountDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAccountsAsync(ct));

    [HttpPost]
    public async Task<ActionResult<ClinicPaymentAccountDto>> Create([FromBody] CreateClinicPaymentAccountDto dto, CancellationToken ct)
        => Ok(await _service.CreateAccountAsync(dto, ct));

    [HttpPatch("{accountId:long}/default")]
    public async Task<IActionResult> SetDefault(long accountId, CancellationToken ct)
    {
        await _service.SetDefaultAccountAsync(accountId, ct);
        return NoContent();
    }

    [HttpDelete("{accountId:long}")]
    public async Task<IActionResult> Delete(long accountId, CancellationToken ct)
    {
        await _service.DeleteAccountAsync(accountId, ct);
        return NoContent();
    }
}