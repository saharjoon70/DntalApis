using DentalManager.Application.DTOs.Shifts;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/shifts")]
[Authorize]
public class ShiftsController : ControllerBase
{
    private readonly IShiftService _service;
    public ShiftsController(IShiftService service) => _service = service;

    [HttpGet("board")]
    public async Task<ActionResult<ShiftBoardDto>> GetBoard(CancellationToken ct)
        => Ok(await _service.GetBoardAsync(ct));

    [HttpPut("board")]
    [Authorize(Roles = "Admin,SuperAdmin,Secretary")]
    public async Task<IActionResult> SaveBoard([FromBody] SaveShiftsRequestDto dto, CancellationToken ct)
    {
        await _service.SaveBoardAsync(dto, ct);
        return Ok(new { message = "شیفت‌ها با موفقیت ذخیره شد" });
    }

    [HttpPut("definitions")]
    [Authorize(Roles = "Admin,SuperAdmin,Secretary")]
    public async Task<IActionResult> SaveDefinitions([FromBody] List<ShiftDefinitionDto> dto, CancellationToken ct)
    {
        await _service.SaveDefinitionsAsync(dto, ct);
        return Ok(new { message = "تنظیمات ساعت شیفت‌ها ذخیره شد" });
    }

    [HttpGet("doctors")]
    public async Task<ActionResult<List<DoctorDayShiftDto>>> GetDoctorShifts(
        [FromQuery] long? doctorId, CancellationToken ct)
        => Ok(await _service.GetDoctorShiftsAsync(doctorId, ct));
}