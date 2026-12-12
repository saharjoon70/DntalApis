using DentalManager.Application.DTOs.Odontogram;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/patients/{patientId:long}/odontogram")]
[Authorize]
public class OdontogramController : ControllerBase
{
    private readonly IOdontogramService _service;
    public OdontogramController(IOdontogramService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PatientChartBundleDto>> GetBundle(long patientId, CancellationToken ct)
        => Ok(await _service.GetPatientBundleAsync(patientId, ct));

    [HttpPost("plans")]
    public async Task<ActionResult<TreatmentPlanDto>> UpsertPlan(long patientId, [FromBody] TreatmentPlanDto dto, CancellationToken ct)
        => Ok(await _service.UpsertPlanAsync(patientId, dto, ct));

    [HttpDelete("plans/{planId}")]
    public async Task<IActionResult> DeletePlan(long patientId, string planId, CancellationToken ct)
    {
        await _service.DeletePlanAsync(planId, ct);
        return NoContent();
    }

    [HttpPost("sessions")]
    public async Task<ActionResult<TreatmentSessionDto>> UpsertSession(long patientId, [FromBody] TreatmentSessionDto dto, CancellationToken ct)
        => Ok(await _service.UpsertSessionAsync(patientId, dto, ct));

    [HttpDelete("sessions/{sessionId}")]
    public async Task<IActionResult> DeleteSession(long patientId, string sessionId, CancellationToken ct)
    {
        await _service.DeleteSessionAsync(sessionId, ct);
        return NoContent();
    }

    [HttpPost("records")]
    public async Task<ActionResult<OdontogramRecordDto>> UpsertRecord(long patientId, [FromBody] OdontogramRecordDto dto, CancellationToken ct)
        => Ok(await _service.UpsertRecordAsync(patientId, dto, ct));

    [HttpDelete("records/{recordId}")]
    public async Task<IActionResult> DeleteRecord(long patientId, string recordId, CancellationToken ct)
    {
        await _service.DeleteRecordAsync(recordId, ct);
        return NoContent();
    }
}