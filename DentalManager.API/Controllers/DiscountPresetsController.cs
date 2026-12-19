using DentalManager.Application.DTOs.Discounts;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.Api.Controllers;

[ApiController]
[Route("api/discounts")]
[Authorize]
public class DiscountPresetsController : ControllerBase
{
    private readonly IDiscountPresetService _service;

    public DiscountPresetsController(IDiscountPresetService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<DiscountPresetDto>>> GetList(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        var items = await _service.GetListAsync(includeInactive, ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<DiscountPresetDto>> Create(
        [FromBody] DiscountPresetCreateDto dto,
        CancellationToken ct)
    {
        try
        {
            var created = await _service.CreateAsync(dto, ct);
            return Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DiscountPresetDto>> Update(
        int id,
        [FromBody] DiscountPresetUpdateDto dto,
        CancellationToken ct)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "تخفیف مورد نظر یافت نشد." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "تخفیف مورد نظر یافت نشد." });
        }
    }
}