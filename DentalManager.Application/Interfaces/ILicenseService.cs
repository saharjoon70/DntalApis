using DentalManager.Application.DTOs.License;

namespace DentalManager.Application.Interfaces;

public interface ILicenseService
{
    Task<ClinicLicenseDto> GetCurrentAsync(int officeId, CancellationToken ct = default);
    Task<ClinicLicenseDto> VerifyAsync(int officeId, CancellationToken ct = default);
    Task<ClinicLicenseDto> ActivateAsync(int officeId, ActivateLicenseRequestDto dto, CancellationToken ct = default);
}