using System.Security.Claims;
using DentalManager.Application.DTOs.PatientNotes;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.Api.Controllers;

[ApiController]
[Route("api/patients/{patientId:long}/notes")]
[Authorize]
public class PatientNotesController : ControllerBase
{
    private readonly IPatientNoteService _service;

    public PatientNotesController(IPatientNoteService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<PatientNoteDto>>> GetList(long patientId, CancellationToken ct)
    {
        var items = await _service.GetByPatientAsync(patientId, ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<PatientNoteDto>> Create(
        long patientId,
        [FromBody] PatientNoteCreateDto dto,
        CancellationToken ct)
    {
        try
        {
            var currentUserName =
                User.FindFirst("fullName")?.Value
                ?? User.FindFirst(ClaimTypes.Name)?.Value
                ?? User.Identity?.Name;

            var created = await _service.CreateAsync(patientId, dto, currentUserName, ct);
            return Ok(created);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "پرونده بیمار یافت نشد." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{noteId:int}")]
    public async Task<ActionResult<PatientNoteDto>> Update(
        long patientId,
        int noteId,
        [FromBody] PatientNoteUpdateDto dto,
        CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateAsync(patientId, noteId, dto, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "یادداشت یافت نشد." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{noteId:int}/priority")]
    public async Task<ActionResult<PatientNoteDto>> ChangePriority(
        long patientId,
        int noteId,
        [FromBody] PatientNotePriorityDto dto,
        CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateAsync(
                patientId,
                noteId,
                new PatientNoteUpdateDto { Priority = dto.Priority },
                ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "یادداشت یافت نشد." });
        }
    }

    [HttpDelete("{noteId:int}")]
    public async Task<IActionResult> Delete(long patientId, int noteId, CancellationToken ct)
    {
        try
        {
            await _service.DeleteAsync(patientId, noteId, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "یادداشت یافت نشد." });
        }
    }
}