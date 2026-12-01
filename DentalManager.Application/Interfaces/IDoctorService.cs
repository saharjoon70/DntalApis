using DentalManager.Application.DTOs.Doctors;

namespace DentalManager.Application.Interfaces;

public interface IDoctorService
{
    Task<List<DoctorListItemDto>> GetActiveDoctorsAsync(CancellationToken ct = default);
}