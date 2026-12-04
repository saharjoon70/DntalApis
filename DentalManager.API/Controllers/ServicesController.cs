using DentalManager.Application.DTOs.Services;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/services")]
[Authorize]
public class ServicesController : ControllerBase
{
    private readonly IServiceService _service;
    public ServicesController(IServiceService service) => _service = service;

    // ═══ List & Get ═══
    [HttpGet]
    public async Task<ActionResult<ServiceListResult>> GetList(
        [FromQuery] ServiceQueryDto query, CancellationToken ct)
        => Ok(await _service.GetListAsync(query, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);
        return dto == null ? NotFound() : Ok(dto);
    }

    // ═══ CRUD ═══
    [HttpPost]
    public async Task<ActionResult<ServiceDto>> Create(
        [FromBody] ServiceCreateDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ServiceDto>> Update(
        int id, [FromBody] ServiceUpdateDto dto, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    // ═══ Categories ═══
    [HttpGet("categories")]
    public async Task<ActionResult<List<ServiceCategoryDto>>> GetCategories(CancellationToken ct)
        => Ok(await _service.GetCategoriesAsync(ct));

    // ═══ قیمت‌ها ═══
    [HttpPut("{id:int}/prices")]
    public async Task<ActionResult<ServiceDto>> UpdatePrices(
        int id, [FromBody] ServicePriceUpdateDto dto, CancellationToken ct)
        => Ok(await _service.UpdatePricesAsync(id, dto, ct));

    [HttpPost("bulk-price")]
    public async Task<ActionResult<object>> BulkPriceUpdate(
        [FromBody] BulkPriceUpdateDto dto, CancellationToken ct)
    {
        var count = await _service.BulkPriceUpdateAsync(dto, ct);
        return Ok(new { updated = count });
    }
}