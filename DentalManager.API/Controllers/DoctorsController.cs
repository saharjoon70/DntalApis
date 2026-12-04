using DentalManager.Application.DTOs.Patients;
using DentalManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentalManager.API.Controllers;

[ApiController]
[Route("api/doctors")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _service;
    public DoctorsController(IDoctorService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<DoctorListItemDto>>> GetDoctors(CancellationToken ct)
        => Ok(await _service.GetActiveDoctorsAsync(ct));
}