using System.ComponentModel.DataAnnotations;

namespace DentalManager.Domain.Entities;

public class PatientRadiograph
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Type { get; set; } = "periapical"; // panoramic | periapical | cbct | bitewing

    [MaxLength(30)]
    public string Stage { get; set; } = "diagnostic"; // diagnostic | before | during | after

    [MaxLength(20)]
    public string? ToothNo { get; set; }

    [MaxLength(120)]
    public string Doctor { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Note { get; set; }

    [MaxLength(30)]
    public string DateLabel { get; set; } = string.Empty;

    [MaxLength(20)]
    public string TimeLabel { get; set; } = string.Empty;

    public long CreatedAt { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(1000)]
    public string? ExternalUrl { get; set; }

    public long? SizeBytes { get; set; }
    public long? OriginalSizeBytes { get; set; }

    // Navigation
    public virtual PatientFolder PatientFolder { get; set; } = null!;
}