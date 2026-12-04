using DentalManager.Application.DTOs.Insurance;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/insurance")]
[Authorize]
public class InsuranceController : ControllerBase
{
    private readonly IInsuranceService _service;
    public InsuranceController(IInsuranceService service) => _service = service;

    // ═══ Contracts ═══
    [HttpGet]
    public async Task<ActionResult<List<InsuranceContractDto>>> GetAll(
        [FromQuery] bool includeInactive = false, CancellationToken ct = default)
        => Ok(await _service.GetAllAsync(includeInactive, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InsuranceContractDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<InsuranceContractDto>> Create(
        [FromBody] InsuranceContractCreateDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<InsuranceContractDto>> Update(
        int id, [FromBody] InsuranceContractUpdateDto dto, CancellationToken ct)
        => Ok(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    // ═══ Coverages ═══
    [HttpGet("{id:int}/coverages")]
    public async Task<ActionResult<List<InsuranceCoverageDto>>> GetCoverages(
        int id, CancellationToken ct)
        => Ok(await _service.GetCoveragesAsync(id, ct));

    [HttpPost("{id:int}/coverages/{serviceId:int}")]
    public async Task<IActionResult> SetCoverage(
        int id, int serviceId, [FromQuery] bool isCovered, CancellationToken ct)
    {
        await _service.SetCoverageAsync(id, serviceId, isCovered, ct);
        return Ok();
    }

    [HttpPost("{id:int}/coverages/bulk")]
    public async Task<IActionResult> SetCoverageBulk(
        int id, [FromBody] BulkCoverageDto dto, CancellationToken ct)
    {
        await _service.SetCoverageBulkAsync(id, dto.ServiceIds, dto.IsCovered, ct);
        return Ok();
    }

    // ═══ محاسبه قیمت ═══
    [HttpPost("calculate-price")]
    public async Task<ActionResult<InsurancePriceCalculationDto>> CalculatePrice(
        [FromBody] CalculatePriceRequestDto dto, CancellationToken ct)
        => Ok(await _service.CalculatePriceAsync(
            dto.ServiceId, dto.TariffGroupId, dto.InsuranceContractId, ct));
}

// ═══ DTOهای ورودی این کنترلر ═══
public class BulkCoverageDto
{
    public List<int> ServiceIds { get; set; } = new();
    public bool IsCovered { get; set; }
}

public class CalculatePriceRequestDto
{
    public int ServiceId { get; set; }
    public int TariffGroupId { get; set; }
    public int? InsuranceContractId { get; set; }
}