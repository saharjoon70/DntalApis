using DentalManager.Application.DTOs.Consent;

namespace DentalManager.Application.Interfaces;

public interface IConsentService
{
    Task<List<ConsentResponseDto>> GetByPatientAsync(long patientId, CancellationToken ct = default);
    Task<ConsentResponseDto> CreateAsync(long patientId, CreateConsentDto req, CancellationToken ct = default);
    Task<ConsentResponseDto?> AttachScanAsync(long patientId, long id, AttachConsentScanDto req, CancellationToken ct = default);
    Task<ConsentResponseDto?> MarkAsPhysicalAsync(long patientId, long id, CancellationToken ct = default);
    Task<bool> DeleteAsync(long patientId, long id, CancellationToken ct = default);
}