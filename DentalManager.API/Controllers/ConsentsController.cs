using System.Text.Json;
using DentalManager.Application.DTOs.Consent;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/patients/{patientId:long}/consents")]
public class ConsentsController : ControllerBase
{
    private readonly IConsentService _consentService;

    public ConsentsController(IConsentService consentService)
    {
        _consentService = consentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ConsentResponseDto>>> GetAll(long patientId, CancellationToken ct)
    {
        var items = await _consentService.GetByPatientAsync(patientId, ct);
        return Ok(items);
    }

    [HttpPost]
    [RequestSizeLimit(5_242_880)]
    public async Task<ActionResult<ConsentResponseDto>> Create(
        long patientId,
        [FromForm] CreateConsentForm form,
        CancellationToken ct)
    {
        try
        {
            List<string> keys;
            try
            {
                keys = JsonSerializer.Deserialize<List<string>>(form.TemplateKeysJson) ?? new List<string>();
            }
            catch
            {
                keys = new List<string>();
            }

            await using var sigStream = form.SignatureFile?.OpenReadStream();
            await using var scanStream = form.ScanFile?.OpenReadStream();

            var dto = new CreateConsentDto
            {
                DoctorId = form.DoctorId,
                Title = form.Title,
                TemplateKeys = keys,
                ToothNo = form.ToothNo,
                Doctor = form.Doctor,
                DateLabel = form.DateLabel,
                TimeLabel = form.TimeLabel,
                CreatedAt = form.CreatedAt,
                SignerRole = form.SignerRole,
                SignerName = form.SignerName,
                SignerNationalCode = form.SignerNationalCode,
                SignerRelation = form.SignerRelation,
                IsIlliterate = form.IsIlliterate,
                WitnessName = form.WitnessName,
                WitnessRelation = form.WitnessRelation,
                MedicalSnapshot = form.MedicalSnapshot,
                Method = form.Method,
                Text = form.Text,
                BinderNote = form.BinderNote,
                SignatureStream = sigStream,
                SignatureLength = form.SignatureFile?.Length,
                ScanStream = scanStream,
                ScanLength = form.ScanFile?.Length
            };

            var created = await _consentService.CreateAsync(patientId, dto, ct);
            return Ok(created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:long}/scan")]
    [RequestSizeLimit(3_145_728)]
    public async Task<ActionResult<ConsentResponseDto>> AttachScan(
        long patientId,
        long id,
        [FromForm] AttachConsentScanForm form,
        CancellationToken ct)
    {
        try
        {
            await using var stream = form.File.OpenReadStream();
            var updated = await _consentService.AttachScanAsync(patientId, id, new AttachConsentScanDto
            {
                FileStream = stream,
                FileLength = form.File.Length
            }, ct);

            if (updated == null)
                return NotFound(new { message = "رضایت‌نامه یافت نشد." });

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:long}/physical")]
    public async Task<ActionResult<ConsentResponseDto>> MarkAsPhysical(
        long patientId,
        long id,
        CancellationToken ct)
    {
        var updated = await _consentService.MarkAsPhysicalAsync(patientId, id, ct);
        if (updated == null)
            return NotFound(new { message = "رضایت‌نامه یافت نشد." });

        return Ok(updated);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long patientId, long id, CancellationToken ct)
    {
        try
        {
            var deleted = await _consentService.DeleteAsync(patientId, id, ct);
            if (!deleted)
                return NotFound(new { message = "رضایت‌نامه یافت نشد." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }


public class CreateConsentForm
{
    public long? DoctorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TemplateKeysJson { get; set; } = "[]";
    public string? ToothNo { get; set; }
    public string? Doctor { get; set; }
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public string SignerRole { get; set; } = "patient";
    public string SignerName { get; set; } = string.Empty;
    public string? SignerNationalCode { get; set; }
    public string? SignerRelation { get; set; }
    public bool IsIlliterate { get; set; }
    public string? WitnessName { get; set; }
    public string? WitnessRelation { get; set; }
    public string? MedicalSnapshot { get; set; }
    public string Method { get; set; } = "print";
    public string Text { get; set; } = string.Empty;
    public string? BinderNote { get; set; }

    public IFormFile? SignatureFile { get; set; }
    public IFormFile? ScanFile { get; set; }
}

public class AttachConsentScanForm
{
    public IFormFile File { get; set; } = null!;
}

}