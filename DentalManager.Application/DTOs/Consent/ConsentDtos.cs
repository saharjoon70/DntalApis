namespace DentalManager.Application.DTOs.Consent;

public class ConsentResponseDto
{
    public string Id { get; set; } = string.Empty;
    public long PatientId { get; set; }
    public long? DoctorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<string> TemplateKeys { get; set; } = new();
    public string? ToothNo { get; set; }
    public string Doctor { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public string SignerRole { get; set; } = "patient";
    public string SignerName { get; set; } = string.Empty;
    public string? SignerNationalCode { get; set; }
    public string? SignerRelation { get; set; }
    public bool IsIlliterate { get; set; }
    public string? WitnessName { get; set; }
    public string? WitnessRelation { get; set; }
    public string? MedicalSnapshot { get; set; }
    public string Status { get; set; } = "pending";
    public string Method { get; set; } = "print";
    public string Text { get; set; } = string.Empty;
    public string? SignatureDataUrl { get; set; }
    public string? ScanDataUrl { get; set; }
    public string? BinderNote { get; set; }
}

public class CreateConsentDto
{
    public long? DoctorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<string> TemplateKeys { get; set; } = new();
    public string? ToothNo { get; set; }
    public string? Doctor { get; set; }
    public string DateLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
    public string SignerRole { get; set; } = "patient";
    public string SignerName { get; set; } = string.Empty;
    public string? SignerNationalCode { get; set; }
    public string? SignerRelation { get; set; }
    public bool IsIlliterate { get; set; }
    public string? WitnessName { get; set; }
    public string? WitnessRelation { get; set; }
    public string? MedicalSnapshot { get; set; }
    public string Status { get; set; } = "pending";
    public string Method { get; set; } = "print";
    public string Text { get; set; } = string.Empty;
    public string? BinderNote { get; set; }

    public Stream? SignatureStream { get; set; }
    public long? SignatureLength { get; set; }

    public Stream? ScanStream { get; set; }
    public long? ScanLength { get; set; }
}

public class AttachConsentScanDto
{
    public Stream FileStream { get; set; } = null!;
    public long FileLength { get; set; }
}