using DentalManager.Application.DTOs.Radiograph;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

public class UploadRadiographForm
{
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = "periapical";
    public string Stage { get; set; } = "diagnostic";
    public string? ToothNo { get; set; }
    public string? Doctor { get; set; }
    public string? Note { get; set; }
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public string? ExternalUrl { get; set; }
    public long? OriginalSizeBytes { get; set; }
    public IFormFile? File { get; set; }
}

[ApiController]
[Route("api/patients/{patientId:long}/radiology")]
public class RadiologyController : ControllerBase
{
    private readonly IRadiologyService _radiologyService;

    public RadiologyController(IRadiologyService radiologyService)
    {
        _radiologyService = radiologyService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RadiographResponseDto>>> GetAll(long patientId, CancellationToken ct)
    {
        var items = await _radiologyService.GetByPatientAsync(patientId, ct);
        return Ok(items);
    }

    [HttpPost]
    [RequestSizeLimit(1_048_576)]
    public async Task<ActionResult<RadiographResponseDto>> Create(
        long patientId,
        [FromForm] UploadRadiographForm form,
        CancellationToken ct)
    {
        try
        {
            await using var fileStream = form.File?.OpenReadStream();

            var dto = new CreateRadiographDto
            {
                Title = form.Title,
                Type = form.Type,
                Stage = form.Stage,
                ToothNo = form.ToothNo,
                Doctor = form.Doctor,
                Note = form.Note,
                DateLabel = form.DateLabel,
                TimeLabel = form.TimeLabel,
                CreatedAt = form.CreatedAt,
                ExternalUrl = form.ExternalUrl,
                OriginalSizeBytes = form.OriginalSizeBytes,
                FileStream = fileStream,
                FileLength = form.File?.Length
            };

            var created = await _radiologyService.CreateAsync(patientId, dto, ct);
            return Ok(created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long patientId, long id, CancellationToken ct)
    {
        var deleted = await _radiologyService.DeleteAsync(patientId, id, ct);
        if (!deleted)
            return NotFound(new { message = "تصویر مورد نظر یافت نشد." });

        return NoContent();
    }
}