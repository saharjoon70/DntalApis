using System.Security.Claims;
using DentalManager.Application.DTOs.Equipment;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/equipment")]
[Authorize]
public class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _service;

    public EquipmentController(IEquipmentService service)
    {
        _service = service;
    }

    [HttpGet("bundle")]
    public async Task<ActionResult<EquipmentBundleDto>> GetBundle(CancellationToken ct)
        => Ok(await _service.GetBundleAsync(ct));

    [HttpPost("items")]
    public async Task<ActionResult<ClinicEquipmentDto>> CreateEquipment([FromBody] ClinicEquipmentUpsertDto dto, CancellationToken ct)
    {
        try
        {
            return Ok(await _service.CreateEquipmentAsync(dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("items/{id:long}")]
    public async Task<ActionResult<ClinicEquipmentDto>> UpdateEquipment(long id, [FromBody] ClinicEquipmentUpsertDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateEquipmentAsync(id, dto, ct);
            return updated is null ? NotFound(new { message = "دستگاه یافت نشد." }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("items/{id:long}")]
    public async Task<IActionResult> DeleteEquipment(long id, CancellationToken ct)
    {
        var (ok, err) = await _service.DeleteEquipmentAsync(id, ct);
        return ok ? Ok(new { success = true }) : NotFound(new { message = err ?? "دستگاه یافت نشد." });
    }

    [HttpPost("movements")]
    public async Task<ActionResult<EquipmentMovementDto>> CreateMovement([FromBody] EquipmentMovementUpsertDto dto, CancellationToken ct)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _service.CreateMovementAsync(dto, userId, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("movements/{id:long}")]
    public async Task<ActionResult<EquipmentMovementDto>> UpdateMovement(long id, [FromBody] EquipmentMovementUpsertDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateMovementAsync(id, dto, ct);
            return updated is null ? NotFound(new { message = "رکورد یافت نشد." }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("movements/{id:long}/status")]
    public async Task<ActionResult<EquipmentMovementDto>> UpdateMovementStatus(long id, [FromBody] EquipmentMovementStatusDto dto, CancellationToken ct)
    {
        var updated = await _service.UpdateMovementStatusAsync(id, dto, ct);
        return updated is null ? NotFound(new { message = "رکورد یافت نشد." }) : Ok(updated);
    }

    [HttpDelete("movements/{id:long}")]
    public async Task<IActionResult> DeleteMovement(long id, CancellationToken ct)
    {
        var ok = await _service.DeleteMovementAsync(id, ct);
        return ok ? Ok(new { success = true }) : NotFound(new { message = "رکورد یافت نشد." });
    }
}
