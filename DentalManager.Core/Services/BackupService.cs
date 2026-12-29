using System.Globalization;
using System.IO.Compression;
using DentalManager.Application.DTOs.Backup;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DentalManager.Core.Services;

public class BackupService : IBackupService
{
    private readonly DentalContext _db;
    private readonly string _backupsFolder;
    private readonly string _uploadsFolder;
    private readonly string _storageHint;

    public BackupService(DentalContext db, IConfiguration configuration)
    {
        _db = db;

        var configuredPath = configuration["BackupSettings:StoragePath"];
        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            _backupsFolder = Path.GetFullPath(configuredPath.Trim());
            _storageHint = _backupsFolder;
        }
        else
        {
            _backupsFolder = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "Backups");
            _storageHint = "App_Data/Backups";
        }

        _uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
    }

    public async Task<List<BackupFileDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _db.BackupRecords
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

        return items.Select(MapToDto).ToList();
    }

    public async Task<BackupFileDto> CreateAsync(CreateBackupRequestDto req, CancellationToken ct = default)
    {
        var settings = await GetOrCreateSettingsEntityAsync(ct);
        Directory.CreateDirectory(_backupsFolder);

        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var ext = settings.IncludeMedia ? "zip" : "bak";
        var fileName = $"backup_{stamp}.{ext}";
        var finalPath = Path.Combine(_backupsFolder, fileName);
        var tempBakPath = Path.Combine(_backupsFolder, $"temp_{stamp}.bak");
        var dateLabel = string.IsNullOrWhiteSpace(req.DateTimeLabel)
            ? FormatNowJalali()
            : req.DateTimeLabel.Trim();

        try
        {
            var targetBak = settings.IncludeMedia ? tempBakPath : finalPath;
            await ExecuteSqlBackupAsync(targetBak, ct);

            if (settings.IncludeMedia)
            {
                await CreateZipPackageAsync(finalPath, targetBak, ct);
                if (File.Exists(tempBakPath))
                    File.Delete(tempBakPath);
            }

            var sizeBytes = new FileInfo(finalPath).Length;

            var record = new BackupRecord
            {
                FileName = fileName,
                Type = req.Type == "auto" ? "auto" : "manual",
                DateTimeLabel = dateLabel,
                SizeBytes = sizeBytes,
                IncludesMedia = settings.IncludeMedia,
                StoragePath = _backupsFolder,
                Status = "success",
                CreatedAt = DateTime.UtcNow
            };

            _db.BackupRecords.Add(record);
            await _db.SaveChangesAsync(ct);

            await TrimOldBackupsAsync(settings.MaxBackups, ct);

            return MapToDto(record);
        }
        catch (Exception ex)
        {
            if (File.Exists(tempBakPath)) File.Delete(tempBakPath);
            if (File.Exists(finalPath)) File.Delete(finalPath);

            var failed = new BackupRecord
            {
                FileName = fileName,
                Type = req.Type == "auto" ? "auto" : "manual",
                DateTimeLabel = dateLabel,
                SizeBytes = 0,
                IncludesMedia = settings.IncludeMedia,
                StoragePath = _backupsFolder,
                Status = "failed",
                ErrorMessage = ex.Message.Length > 950 ? ex.Message[..950] : ex.Message,
                CreatedAt = DateTime.UtcNow
            };

            _db.BackupRecords.Add(failed);
            await _db.SaveChangesAsync(ct);

            throw new InvalidOperationException("خطا در تهیه نسخه پشتیبان: " + ex.Message, ex);
        }
    }

    public async Task<BackupDownloadResultDto?> DownloadAsync(long id, CancellationToken ct = default)
    {
        var record = await _db.BackupRecords.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (record == null || record.Status != "success")
            return null;

        var fullPath = Path.Combine(record.StoragePath, record.FileName);
        if (!File.Exists(fullPath))
            return null;

        var contentType = record.FileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
            ? "application/zip"
            : "application/octet-stream";

        return new BackupDownloadResultDto
        {
            Stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read),
            FileName = record.FileName,
            ContentType = contentType
        };
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
    {
        var record = await _db.BackupRecords.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (record == null) return false;

        var fullPath = Path.Combine(record.StoragePath, record.FileName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        _db.BackupRecords.Remove(record);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<BackupSettingsDto> GetSettingsAsync(CancellationToken ct = default)
    {
        var s = await GetOrCreateSettingsEntityAsync(ct);
        return MapSettingsToDto(s);
    }

    public async Task<BackupSettingsDto> SaveSettingsAsync(BackupSettingsDto dto, CancellationToken ct = default)
    {
        var s = await GetOrCreateSettingsEntityAsync(ct);

        s.Enabled = dto.Enabled;
        s.Frequency = dto.Frequency is "daily" or "weekly" or "monthly" ? dto.Frequency : "daily";
        s.Time = string.IsNullOrWhiteSpace(dto.Time) ? "23:00" : dto.Time.Trim();
        s.DayOfWeek = Math.Clamp(dto.DayOfWeek, 0, 6);
        s.DayOfMonth = Math.Clamp(dto.DayOfMonth, 1, 30);
        s.MaxBackups = Math.Clamp(dto.MaxBackups, 1, 100);
        s.IncludeMedia = dto.IncludeMedia;
        s.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return MapSettingsToDto(s);
    }

    public async Task RestoreByIdAsync(long id, CancellationToken ct = default)
    {
        var record = await _db.BackupRecords.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException("نسخه پشتیبان یافت نشد.");

        var fullPath = Path.Combine(record.StoragePath, record.FileName);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("فایل پشتیبان روی سرور یافت نشد.");

        await RestorePackageFromDiskAsync(fullPath, ct);
    }

    public async Task RestoreFromFileAsync(RestoreFromFileDto req, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(req.FileName).ToLowerInvariant();
        if (ext != ".zip" && ext != ".bak")
            throw new ArgumentException("فقط فایل‌های .zip و .bak مجاز هستند.");

        Directory.CreateDirectory(_backupsFolder);
        var tempUploadPath = Path.Combine(_backupsFolder, $"restore_upload_{Guid.NewGuid():N}{ext}");

        try
        {
            await using (var fs = new FileStream(tempUploadPath, FileMode.Create))
            {
                await req.FileStream.CopyToAsync(fs, ct);
            }

            await RestorePackageFromDiskAsync(tempUploadPath, ct);
        }
        finally
        {
            if (File.Exists(tempUploadPath))
                File.Delete(tempUploadPath);
        }
    }

    private async Task RestorePackageFromDiskAsync(string packagePath, CancellationToken ct)
    {
        var ext = Path.GetExtension(packagePath).ToLowerInvariant();
        string bakPath = packagePath;
        string? extractedBakPath = null;

        try
        {
            if (ext == ".zip")
            {
                using var zip = ZipFile.OpenRead(packagePath);
                var bakEntry = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
                    ?? throw new ArgumentException("فایل بکاپ دیتابیس (.bak) داخل فایل ZIP یافت نشد.");

                extractedBakPath = Path.Combine(_backupsFolder, $"restore_{Guid.NewGuid():N}.bak");
                bakEntry.ExtractToFile(extractedBakPath, overwrite: true);
                bakPath = extractedBakPath;

                foreach (var entry in zip.Entries.Where(e =>
                             e.FullName.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase) &&
                             !string.IsNullOrEmpty(e.Name)))
                {
                    var rel = entry.FullName["uploads/".Length..].Replace('/', Path.DirectorySeparatorChar);
                    var targetPath = Path.Combine(_uploadsFolder, rel);
                    Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
                    entry.ExtractToFile(targetPath, overwrite: true);
                }
            }

            await ExecuteSqlRestoreAsync(bakPath, ct);
        }
        finally
        {
            if (extractedBakPath != null && File.Exists(extractedBakPath))
                File.Delete(extractedBakPath);
        }
    }

    private async Task ExecuteSqlBackupAsync(string bakFilePath, CancellationToken ct)
    {
        var connStr = _db.Database.GetConnectionString()
            ?? throw new InvalidOperationException("رشته اتصال دیتابیس یافت نشد.");

        var csb = new SqlConnectionStringBuilder(connStr);
        var dbName = csb.InitialCatalog;
        if (string.IsNullOrWhiteSpace(dbName))
            throw new InvalidOperationException("نام دیتابیس در Connection String مشخص نیست.");

        var safePath = bakFilePath.Replace("'", "''");
        var sql = $"BACKUP DATABASE [{dbName}] TO DISK = N'{safePath}' WITH INIT, STATS = 10";

        await using var conn = new SqlConnection(connStr);
        await conn.OpenAsync(ct);
        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 300 };
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task ExecuteSqlRestoreAsync(string bakFilePath, CancellationToken ct)
    {
        var connStr = _db.Database.GetConnectionString()
            ?? throw new InvalidOperationException("رشته اتصال دیتابیس یافت نشد.");

        var csb = new SqlConnectionStringBuilder(connStr);
        var dbName = csb.InitialCatalog;
        csb.InitialCatalog = "master";

        var safePath = bakFilePath.Replace("'", "''");
        var sql = $@"
ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [{dbName}] FROM DISK = N'{safePath}' WITH REPLACE;
ALTER DATABASE [{dbName}] SET MULTI_USER;";

        await using var conn = new SqlConnection(csb.ConnectionString);
        await conn.OpenAsync(ct);
        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 300 };
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task CreateZipPackageAsync(string zipPath, string bakFilePath, CancellationToken ct)
    {
        await Task.Run(() =>
        {
            using var fs = new FileStream(zipPath, FileMode.Create);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Create);

            zip.CreateEntryFromFile(bakFilePath, "database.bak", CompressionLevel.Optimal);

            if (Directory.Exists(_uploadsFolder))
            {
                foreach (var file in Directory.GetFiles(_uploadsFolder, "*", SearchOption.AllDirectories))
                {
                    var rel = Path.GetRelativePath(_uploadsFolder, file).Replace('\\', '/');
                    zip.CreateEntryFromFile(file, $"uploads/{rel}", CompressionLevel.Optimal);
                }
            }
        }, ct);
    }

    private async Task<BackupSetting> GetOrCreateSettingsEntityAsync(CancellationToken ct)
    {
        var s = await _db.BackupSettings.FirstOrDefaultAsync(x => x.Id == 1, ct);
        if (s != null) return s;

        s = new BackupSetting { Id = 1 };
        _db.BackupSettings.Add(s);
        await _db.SaveChangesAsync(ct);
        return s;
    }

    private async Task TrimOldBackupsAsync(int maxBackups, CancellationToken ct)
    {
        if (maxBackups <= 0) return;

        var extras = await _db.BackupRecords
            .OrderByDescending(x => x.CreatedAt)
            .Skip(maxBackups)
            .ToListAsync(ct);

        if (extras.Count == 0) return;

        foreach (var item in extras)
        {
            var fullPath = Path.Combine(item.StoragePath, item.FileName);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        _db.BackupRecords.RemoveRange(extras);
        await _db.SaveChangesAsync(ct);
    }

    private BackupFileDto MapToDto(BackupRecord x) => new()
    {
        Id = x.Id.ToString(),
        FileName = x.FileName,
        Type = x.Type,
        DateTime = x.DateTimeLabel,
        SizeBytes = x.SizeBytes,
        Size = FormatSize(x.SizeBytes),
        IncludesMedia = x.IncludesMedia,
        Status = x.Status,
        ErrorMessage = x.ErrorMessage
    };

    private BackupSettingsDto MapSettingsToDto(BackupSetting s) => new()
    {
        Enabled = s.Enabled,
        Frequency = s.Frequency,
        Time = s.Time,
        DayOfWeek = s.DayOfWeek,
        DayOfMonth = s.DayOfMonth,
        MaxBackups = s.MaxBackups,
        IncludeMedia = s.IncludeMedia,
        StorageHint = _storageHint
    };

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }

    private static string FormatNowJalali()
    {
        var now = DateTime.Now;
        var pc = new PersianCalendar();
        return $"{pc.GetYear(now):0000}/{pc.GetMonth(now):00}/{pc.GetDayOfMonth(now):00} - {now:HH:mm}";
    }
}