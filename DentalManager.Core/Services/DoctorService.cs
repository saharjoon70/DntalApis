using DentalManager.Application.DTOs.Patients;
using DentalManager.Application.Interfaces;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class DoctorService : IDoctorService
{
    private readonly DentalContext _ctx;
    public DoctorService(DentalContext ctx) => _ctx = ctx;

    public async Task<List<DoctorListItemDto>> GetActiveDoctorsAsync(CancellationToken ct = default)
    {
        return await _ctx.Doctors
            .Include(d => d.User)
            .Where(d => d.User != null && d.User.IsActive == true)
            .OrderBy(d => d.User!.LastName)
            .ThenBy(d => d.User!.FirstName)
            .Select(d => new DoctorListItemDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = (d.User!.FirstName + " " + d.User!.LastName).Trim(),
                Specialty = d.Specialty,
                MedicalCode = d.MedicalCode
            })
            .ToListAsync(ct);
    }
}