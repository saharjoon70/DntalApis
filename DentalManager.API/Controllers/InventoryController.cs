using System.Security.Claims;
using DentalManager.Application.DTOs.Inventory;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    [HttpGet("bundle")]
    public async Task<ActionResult<InventoryBundleDto>> GetBundle(CancellationToken ct)
        => Ok(await _service.GetBundleAsync(ct));

    // ═══════════ Items ═══════════

    [HttpPost("items")]
    public async Task<ActionResult<InventoryItemDto>> CreateItem([FromBody] InventoryItemUpsertDto dto, CancellationToken ct)
    {
        try
        {
            return Ok(await _service.CreateItemAsync(dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("items/{id:long}")]
    public async Task<ActionResult<InventoryItemDto>> UpdateItem(long id, [FromBody] InventoryItemUpsertDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateItemAsync(id, dto, ct);
            return updated is null ? NotFound(new { message = "کالا یافت نشد." }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("items/{id:long}")]
    public async Task<IActionResult> DeleteItem(long id, CancellationToken ct)
    {
        var (ok, err) = await _service.DeleteItemAsync(id, ct);
        return ok ? Ok(new { success = true }) : NotFound(new { message = err ?? "کالا یافت نشد." });
    }

    // ═══════════ Suppliers ═══════════

    [HttpPost("suppliers")]
    public async Task<ActionResult<InventorySupplierDto>> CreateSupplier([FromBody] InventorySupplierUpsertDto dto, CancellationToken ct)
    {
        try
        {
            return Ok(await _service.CreateSupplierAsync(dto, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("suppliers/{id:long}")]
    public async Task<ActionResult<InventorySupplierDto>> UpdateSupplier(long id, [FromBody] InventorySupplierUpsertDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateSupplierAsync(id, dto, ct);
            return updated is null ? NotFound(new { message = "تأمین‌کننده یافت نشد." }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("suppliers/{id:long}")]
    public async Task<IActionResult> DeleteSupplier(long id, CancellationToken ct)
    {
        var (ok, err) = await _service.DeleteSupplierAsync(id, ct);
        return ok ? Ok(new { success = true }) : NotFound(new { message = err ?? "تأمین‌کننده یافت نشد." });
    }

    [HttpGet("suppliers/{id:long}/history")]
    public async Task<ActionResult<List<InventoryEntryDto>>> GetSupplierHistory(long id, CancellationToken ct)
        => Ok(await _service.GetSupplierHistoryAsync(id, ct));

    // ═══════════ Entries / Exits / Stocktaking ═══════════

    [HttpPost("entries")]
    public async Task<ActionResult<InventoryEntryDto>> CreateEntry([FromBody] InventoryEntryCreateDto dto, CancellationToken ct)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name;
            return Ok(await _service.CreateEntryAsync(dto, userId, userName, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("exits")]
    public async Task<ActionResult<InventoryExitDto>> CreateExit([FromBody] InventoryExitCreateDto dto, CancellationToken ct)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name;
            return Ok(await _service.CreateExitAsync(dto, userId, userName, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("stocktakings")]
    public async Task<ActionResult<InventoryStocktakingDto>> CreateStocktaking([FromBody] InventoryStocktakingCreateDto dto, CancellationToken ct)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _service.CreateStocktakingAsync(dto, userId, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("stocktakings/{id:long}")]
    public async Task<ActionResult<InventoryStocktakingDto>> GetStocktaking(long id, CancellationToken ct)
    {
        var res = await _service.GetStocktakingByIdAsync(id, ct);
        return res is null ? NotFound(new { message = "گزارش انبارگردانی یافت نشد." }) : Ok(res);
    }

    // ═══════════ Reports ═══════════

    [HttpGet("reports/{type}")]
    public async Task<ActionResult<InventoryReportDto>> GetReport(string type, CancellationToken ct)
        => Ok(await _service.GetReportAsync(type, ct));
}
