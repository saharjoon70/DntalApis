using DentalManager.Application.DTOs.Backup;

namespace DentalManager.Application.Interfaces;

public interface IBackupService
{
    Task<List<BackupFileDto>> GetAllAsync(CancellationToken ct = default);
    Task<BackupFileDto> CreateAsync(CreateBackupRequestDto req, CancellationToken ct = default);
    Task<BackupDownloadResultDto?> DownloadAsync(long id, CancellationToken ct = default);
    Task<bool> DeleteAsync(long id, CancellationToken ct = default);

    Task<BackupSettingsDto> GetSettingsAsync(CancellationToken ct = default);
    Task<BackupSettingsDto> SaveSettingsAsync(BackupSettingsDto dto, CancellationToken ct = default);

    Task RestoreByIdAsync(long id, CancellationToken ct = default);
    Task RestoreFromFileAsync(RestoreFromFileDto req, CancellationToken ct = default);
}