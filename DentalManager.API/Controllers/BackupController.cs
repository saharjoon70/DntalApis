
using DentalManager.API.Services;
using DentalManager.Application.DTOs.Backup;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/backups")]
public class BackupController : ControllerBase
{
    private readonly IBackupService _backupService;
    private readonly BackupScheduleSignal _scheduleSignal;

    public BackupController(IBackupService backupService, BackupScheduleSignal scheduleSignal)
    {
        _backupService = backupService;
        _scheduleSignal = scheduleSignal;
    }

    [HttpGet]
    public async Task<ActionResult<List<BackupFileDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _backupService.GetAllAsync(ct));
    }

    [HttpPost]
    public async Task<ActionResult<BackupFileDto>> Create(
        [FromBody] CreateBackupRequestDto req,
        CancellationToken ct)
    {
        try
        {
            return Ok(await _backupService.CreateAsync(req, ct));
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id:long}/download")]
    public async Task<IActionResult> Download(long id, CancellationToken ct)
    {
        var result = await _backupService.DownloadAsync(id, ct);
        if (result == null)
            return NotFound(new { message = "فایل پشتیبان یافت نشد." });

        return File(result.Stream, result.ContentType, result.FileName);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var deleted = await _backupService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = "نسخه پشتیبان یافت نشد." });

        return NoContent();
    }

    [HttpGet("settings")]
    public async Task<ActionResult<BackupSettingsDto>> GetSettings(CancellationToken ct)
    {
        return Ok(await _backupService.GetSettingsAsync(ct));
    }

    [HttpPut("settings")]
    public async Task<ActionResult<BackupSettingsDto>> SaveSettings(
        [FromBody] BackupSettingsDto dto,
        CancellationToken ct)
    {
        var saved = await _backupService.SaveSettingsAsync(dto, ct);
        _scheduleSignal.NotifySettingsChanged();
        return Ok(saved);
    }

    [HttpPost("{id:long}/restore")]
    public async Task<IActionResult> RestoreById(long id, CancellationToken ct)
    {
        try
        {
            await _backupService.RestoreByIdAsync(id, ct);
            return Ok(new { message = "بازیابی کامل با موفقیت انجام شد." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    public class RestoreUploadForm
    {
        public IFormFile File { get; set; } = null!;
    }
    [HttpPost("restore-upload")]
    [RequestSizeLimit(524_288_000)] // 500 MB
    public async Task<IActionResult> RestoreUpload(
        [FromForm] RestoreUploadForm form,
        CancellationToken ct)
    {
        try
        {
            await using var stream = form.File.OpenReadStream();
            await _backupService.RestoreFromFileAsync(new RestoreFromFileDto
            {
                FileStream = stream,
                FileName = form.File.FileName
            }, ct);

            return Ok(new { message = "بازیابی کامل از فایل آپلودشده انجام شد." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}