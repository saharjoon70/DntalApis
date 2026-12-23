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
    public async Task<ActionResult<List<ClinicPaymentAccountDto>>> GetAccounts(CancellationToken ct)
        => Ok(await _service.GetAccountsAsync(ct));

    [HttpPost]
    public async Task<ActionResult<ClinicPaymentAccountDto>> CreateAccount(
        [FromBody] CreateClinicPaymentAccountDto dto,
        CancellationToken ct)
    {
        try
        {
            return Ok(await _service.CreateAccountAsync(dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{accountId:int}/default")]
    public async Task<IActionResult> SetDefaultAccount(int accountId, CancellationToken ct)
    {
        try
        {
            await _service.SetDefaultAccountAsync(accountId, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "حساب یا دستگاه پز یافت نشد." });
        }
    }

    [HttpDelete("{accountId:int}")]
    public async Task<IActionResult> DeleteAccount(int accountId, CancellationToken ct)
    {
        await _service.DeleteAccountAsync(accountId, ct);
        return NoContent();
    }
}