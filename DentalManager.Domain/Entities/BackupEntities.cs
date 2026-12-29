using System.ComponentModel.DataAnnotations;

namespace DentalManager.Domain.Entities;

public class BackupRecord
{
    public long Id { get; set; }

    [MaxLength(200)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Type { get; set; } = "manual"; // manual | auto

    [MaxLength(50)]
    public string DateTimeLabel { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public bool IncludesMedia { get; set; } = true;

    [MaxLength(500)]
    public string StoragePath { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Status { get; set; } = "success"; // success | failed

    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BackupSetting
{
    public int Id { get; set; } = 1;
    public bool Enabled { get; set; }

    [MaxLength(20)]
    public string Frequency { get; set; } = "daily"; // daily | weekly | monthly

    [MaxLength(10)]
    public string Time { get; set; } = "23:00";

    public int DayOfWeek { get; set; } // 0=شنبه ... 6=جمعه
    public int DayOfMonth { get; set; } = 1;
    public int MaxBackups { get; set; } = 10;
    public bool IncludeMedia { get; set; } = true;

    public DateTime? LastAutoRunAtUtc { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}