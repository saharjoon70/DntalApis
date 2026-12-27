using DentalManager.Application.DTOs.License;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/license")]
[Authorize]
public class LicenseController : ControllerBase
{
    private readonly ILicenseService _licenseService;

    public LicenseController(ILicenseService licenseService)
    {
        _licenseService = licenseService;
    }

    private int CurrentOfficeId =>
        int.TryParse(User.FindFirst("OfficeId")?.Value, out var id) ? id : 1;

    [HttpGet]
    public async Task<ActionResult<ClinicLicenseDto>> GetCurrent(CancellationToken ct)
    {
        var result = await _licenseService.GetCurrentAsync(CurrentOfficeId, ct);
        return Ok(result);
    }

    [HttpPost("verify")]
    public async Task<ActionResult<ClinicLicenseDto>> Verify(CancellationToken ct)
    {
        try
        {
            var result = await _licenseService.VerifyAsync(CurrentOfficeId, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("activate")]
    public async Task<ActionResult<ClinicLicenseDto>> Activate(
        [FromBody] ActivateLicenseRequestDto dto,
        CancellationToken ct)
    {
        try
        {
            var result = await _licenseService.ActivateAsync(CurrentOfficeId, dto, ct);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}