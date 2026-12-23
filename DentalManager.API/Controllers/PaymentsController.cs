using DentalManager.Application.DTOs.Payments;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/patients/{patientId:long}/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service) => _service = service;

    [HttpGet("bundle")]
    public async Task<ActionResult<PatientPaymentBundleDto>> GetBundle(long patientId, CancellationToken ct)
        => Ok(await _service.GetPatientBundleAsync(patientId, ct));

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> CreatePayment(long patientId, [FromBody] CreatePaymentDto dto, CancellationToken ct)
    {
        try
        {
            return Ok(await _service.CreatePaymentAsync(patientId, dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{paymentId:long}")]
    public async Task<IActionResult> DeletePayment(long paymentId, CancellationToken ct)
    {
        await _service.DeletePaymentAsync(paymentId, ct);
        return NoContent();
    }

    [HttpPost("cheques")]
    public async Task<ActionResult<ChequeDto>> CreateCheque(long patientId, [FromBody] CreateChequeDto dto, CancellationToken ct)
    {
        try
        {
            return Ok(await _service.CreateChequeAsync(patientId, dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("cheques/{chequeId:long}/status")]
    public async Task<ActionResult<ChequeDto>> UpdateChequeStatus(long chequeId, [FromBody] UpdateChequeStatusDto dto, CancellationToken ct)
        => Ok(await _service.UpdateChequeStatusAsync(chequeId, dto.Status, ct));

    [HttpPatch("installments/{installmentId:long}/status")]
    public async Task<ActionResult<InstallmentDto>> UpdateInstallmentStatus(long installmentId, [FromBody] UpdateInstallmentStatusDto dto, CancellationToken ct)
        => Ok(await _service.UpdateInstallmentStatusAsync(installmentId, dto.Status, ct));
}