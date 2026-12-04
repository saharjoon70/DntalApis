using DentalManager.Application.DTOs.Patients;

namespace DentalManager.Application.Interfaces;

public interface IDoctorService
{
    Task<List<DoctorListItemDto>> GetActiveDoctorsAsync(CancellationToken ct = default);
}