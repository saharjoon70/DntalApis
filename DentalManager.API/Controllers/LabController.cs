using System.Security.Claims;
using DentalManager.Application.DTOs.Lab;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/lab")]
[Authorize]
public class LabController : ControllerBase
{
    private readonly ILabService _service;

    public LabController(ILabService service)
    {
        _service = service;
    }

    // ═══════════ Laboratories ═══════════

    [HttpGet("laboratories")]
    public async Task<ActionResult<List<LaboratoryDto>>> GetLaboratories(
        [FromQuery] bool includeInactive = true,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
        => Ok(await _service.GetLaboratoriesAsync(includeInactive, search, ct));

    [HttpPost("laboratories")]
    public async Task<ActionResult<LaboratoryDto>> CreateLaboratory(
        [FromBody] LaboratoryUpsertDto dto,
        CancellationToken ct)
    {
        try
        {
            var created = await _service.CreateLaboratoryAsync(dto, ct);
            return Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("laboratories/{id:long}")]
    public async Task<ActionResult<LaboratoryDto>> UpdateLaboratory(
        long id,
        [FromBody] LaboratoryUpsertDto dto,
        CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateLaboratoryAsync(id, dto, ct);
            return updated is null ? NotFound(new { message = "لابراتوار یافت نشد." }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("laboratories/{id:long}")]
    public async Task<IActionResult> DeleteLaboratory(long id, CancellationToken ct)
    {
        var (ok, err) = await _service.DeleteLaboratoryAsync(id, ct);
        if (!ok) return BadRequest(new { message = err ?? "حذف لابراتوار ناموفق بود." });
        return Ok(new { success = true });
    }

    // ═══════════ Orders ═══════════

    [HttpGet("orders")]
    public async Task<ActionResult<LabOrderListResultDto>> GetOrders(
        [FromQuery] LabOrderQueryDto query,
        CancellationToken ct)
        => Ok(await _service.GetOrdersAsync(query, ct));

    [HttpGet("orders/{id:long}")]
    public async Task<ActionResult<LabOrderDto>> GetOrder(long id, CancellationToken ct)
    {
        var order = await _service.GetOrderByIdAsync(id, ct);
        return order is null ? NotFound(new { message = "سفارش لابراتوار یافت نشد." }) : Ok(order);
    }

    [HttpGet("patients/{patientId:long}/orders")]
    public async Task<ActionResult<List<LabPatientPreviousOrderDto>>> GetPatientPreviousOrders(
        long patientId,
        CancellationToken ct)
        => Ok(await _service.GetPatientPreviousOrdersAsync(patientId, ct));

    [HttpPost("orders")]
    public async Task<ActionResult<LabOrderDto>> CreateOrder(
        [FromBody] LabOrderUpsertDto dto,
        CancellationToken ct)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var created = await _service.CreateOrderAsync(dto, userId, ct);
            return Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("orders/{id:long}")]
    public async Task<ActionResult<LabOrderDto>> UpdateOrder(
        long id,
        [FromBody] LabOrderUpsertDto dto,
        CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateOrderAsync(id, dto, ct);
            return updated is null ? NotFound(new { message = "سفارش لابراتوار یافت نشد." }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("orders/{id:long}/status")]
    public async Task<ActionResult<LabOrderDto>> UpdateStatus(
        long id,
        [FromBody] LabOrderStatusUpdateDto dto,
        CancellationToken ct)
    {
        var updated = await _service.UpdateOrderStatusAsync(id, dto, ct);
        return updated is null ? NotFound(new { message = "سفارش لابراتوار یافت نشد." }) : Ok(updated);
    }

    [HttpDelete("orders/{id:long}")]
    public async Task<IActionResult> DeleteOrder(long id, CancellationToken ct)
    {
        var ok = await _service.DeleteOrderAsync(id, ct);
        return ok ? Ok(new { success = true }) : NotFound(new { message = "سفارش لابراتوار یافت نشد." });
    }
}
