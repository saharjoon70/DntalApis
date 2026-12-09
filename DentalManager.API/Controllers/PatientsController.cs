using DentalManager.Application.DTOs.Patients;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _service;
    public PatientsController(IPatientService service) => _service = service;

    [HttpGet("sidebar")]
    public async Task<ActionResult<PatientSidebarResultDto>> GetSidebar(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 40,
        CancellationToken ct = default)
        => Ok(await _service.GetSidebarAsync(search, page, pageSize, ct));

    [HttpGet]
    public async Task<ActionResult<PatientListResult>> GetList([FromQuery] PatientQueryDto query, CancellationToken ct)
        => Ok(await _service.GetListAsync(query, ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PatientDto>> GetById(long id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Create([FromBody] PatientCreateDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<PatientDto>> Update(long id, [FromBody] PatientUpdateDto dto, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("quick-search")]
    public async Task<ActionResult<List<PatientQuickSearchDto>>> QuickSearch(
        [FromQuery] string? q, CancellationToken ct)
        => Ok(await _service.QuickSearchAsync(q, ct));

    [HttpPatch("{id:long}/toggle-active")]
    public async Task<ActionResult<PatientDto>> ToggleActive(long id, CancellationToken ct)
        => Ok(await _service.ToggleActiveAsync(id, ct));

    [HttpPost("check-duplicate")]
    public async Task<ActionResult<CheckDuplicateResultDto>> CheckDuplicate(
        [FromBody] CheckDuplicateRequestDto dto, CancellationToken ct)
        => Ok(await _service.CheckDuplicateAsync(dto, ct));
}