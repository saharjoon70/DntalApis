using DentalManager.Application.DTOs.Settings;

namespace DentalManager.Application.Interfaces;

public interface IClinicSettingsService
{
    Task<ClinicDto> GetCurrentClinicAsync(int? officeId = null, CancellationToken ct = default);
    Task<ClinicDto> UpdateClinicAsync(int clinicId, UpdateClinicDto dto, CancellationToken ct = default);
    Task<string> UpdateCurrencyAsync(int clinicId, string currency, CancellationToken ct = default);
    Task<string> UploadLogoAsync(int clinicId, Stream fileStream, string fileName, string contentType, long fileSize, CancellationToken ct = default);
    Task DeleteLogoAsync(int clinicId, CancellationToken ct = default);
    Task<string> UploadSignatureAsync(
     int clinicId,
     Stream fileStream,
     string fileName,
     string contentType,
     long fileSize,
     CancellationToken ct = default);

    Task DeleteSignatureAsync(int clinicId, CancellationToken ct = default);

    Task<string> UploadStampAsync(
        int clinicId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken ct = default);

    Task DeleteStampAsync(int clinicId, CancellationToken ct = default);



}