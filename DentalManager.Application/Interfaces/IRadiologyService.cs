using DentalManager.Application.DTOs.Radiograph;

namespace DentalManager.Application.Interfaces;

public interface IRadiologyService
{
    Task<List<RadiographResponseDto>> GetByPatientAsync(long patientId, CancellationToken ct = default);
    Task<RadiographResponseDto> CreateAsync(long patientId, CreateRadiographDto req, CancellationToken ct = default);
    Task<bool> DeleteAsync(long patientId, long id, CancellationToken ct = default);
}