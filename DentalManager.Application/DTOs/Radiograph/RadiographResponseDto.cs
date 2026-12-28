namespace DentalManager.Application.DTOs.Radiograph;

public class RadiographResponseDto
{
    public string Id { get; set; } = string.Empty;
    public long PatientId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Stage { get; set; } = string.Empty;
    public string? ToothNo { get; set; }
    public string Doctor { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public string? ImageUrl { get; set; }
    public string? ExternalUrl { get; set; }
    public long? SizeBytes { get; set; }
    public long? OriginalSizeBytes { get; set; }
}

public class CreateRadiographDto
{
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = "periapical";
    public string Stage { get; set; } = "diagnostic";
    public string? ToothNo { get; set; }
    public string? Doctor { get; set; }
    public string? Note { get; set; }
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public string? ExternalUrl { get; set; }
    public long? OriginalSizeBytes { get; set; }

    public Stream? FileStream { get; set; }
    public long? FileLength { get; set; }
}