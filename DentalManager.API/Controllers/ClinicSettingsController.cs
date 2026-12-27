using System.Security.Claims;
using DentalManager.Application.DTOs.Settings;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/settings/clinic")]
[Authorize]
public class ClinicSettingsController : ControllerBase
{
    private readonly IClinicSettingsService _service;

    public ClinicSettingsController(IClinicSettingsService service)
    {
        _service = service;
    }

    private int? GetCurrentOfficeId()
    {
        var claim = User.FindFirstValue("officeId");
        return int.TryParse(claim, out var id) ? id : null;
    }

    [HttpGet]
    public async Task<ActionResult<ClinicDto>> GetCurrent(CancellationToken ct)
    {
        var officeId = GetCurrentOfficeId();
        return Ok(await _service.GetCurrentClinicAsync(officeId, ct));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClinicDto>> Update(int id, [FromBody] UpdateClinicDto dto, CancellationToken ct)
    {
        var officeId = GetCurrentOfficeId();
        if (officeId.HasValue && officeId.Value != id)
            return Forbid();

        try
        {
            return Ok(await _service.UpdateClinicAsync(id, dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}/currency")]
    public async Task<ActionResult<object>> UpdateCurrency(int id, [FromBody] UpdateClinicCurrencyDto dto, CancellationToken ct)
    {
        var officeId = GetCurrentOfficeId();
        if (officeId.HasValue && officeId.Value != id)
            return Forbid();

        try
        {
            var saved = await _service.UpdateCurrencyAsync(id, dto.Currency, ct);
            return Ok(new { currency = saved });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/logo")]
    [RequestSizeLimit(512 * 1024)]
    public async Task<ActionResult<object>> UploadLogo(int id, IFormFile file, CancellationToken ct)
    {
        var officeId = GetCurrentOfficeId();
        if (officeId.HasValue && officeId.Value != id)
            return Forbid();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایلی ارسال نشده است." });

        try
        {
            await using var stream = file.OpenReadStream();
            var url = await _service.UploadLogoAsync(id, stream, file.FileName, file.ContentType, file.Length, ct);
            return Ok(new { logoUrl = url });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}/logo")]
    public async Task<IActionResult> DeleteLogo(int id, CancellationToken ct)
    {
        var officeId = GetCurrentOfficeId();
        if (officeId.HasValue && officeId.Value != id)
            return Forbid();

        try
        {
            await _service.DeleteLogoAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/signature")]
    public async Task<ActionResult<object>> UploadSignature(int id, IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایل تصویری انتخاب نشده است." });

        try
        {
            await using var stream = file.OpenReadStream();
            var url = await _service.UploadSignatureAsync(
                id, stream, file.FileName, file.ContentType, file.Length, ct);
            return Ok(new { signatureUrl = url });
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}/signature")]
    public async Task<IActionResult> DeleteSignature(int id, CancellationToken ct)
    {
        await _service.DeleteSignatureAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/stamp")]
    public async Task<ActionResult<object>> UploadStamp(int id, IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایل تصویری انتخاب نشده است." });

        try
        {
            await using var stream = file.OpenReadStream();
            var url = await _service.UploadStampAsync(
                id, stream, file.FileName, file.ContentType, file.Length, ct);
            return Ok(new { stampUrl = url });
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}/stamp")]
    public async Task<IActionResult> DeleteStamp(int id, CancellationToken ct)
    {
        await _service.DeleteStampAsync(id, ct);
        return NoContent();
    }

}