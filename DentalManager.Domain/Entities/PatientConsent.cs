using System.ComponentModel.DataAnnotations;

namespace DentalManager.Domain.Entities;

public class PatientConsent
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public long? DoctorId { get; set; }

    [MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string TemplateKeysJson { get; set; } = "[]";

    [MaxLength(50)]
    public string? ToothNo { get; set; }

    [MaxLength(150)]
    public string DoctorName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string DateLabel { get; set; } = string.Empty;

    [MaxLength(20)]
    public string TimeLabel { get; set; } = string.Empty;

    public long CreatedAt { get; set; }

    [MaxLength(30)]
    public string SignerRole { get; set; } = "patient"; // patient | guardian | parents

    [MaxLength(150)]
    public string SignerName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? SignerNationalCode { get; set; }

    [MaxLength(80)]
    public string? SignerRelation { get; set; }

    public bool IsIlliterate { get; set; }

    [MaxLength(150)]
    public string? WitnessName { get; set; }

    [MaxLength(80)]
    public string? WitnessRelation { get; set; }

    [MaxLength(1000)]
    public string? MedicalSnapshot { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "pending"; // pending | signed_digital | signed_scan | physical_only

    [MaxLength(20)]
    public string Method { get; set; } = "print"; // print | digital | physical

    public string Text { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? SignatureUrl { get; set; }

    [MaxLength(500)]
    public string? ScanUrl { get; set; }

    [MaxLength(300)]
    public string? BinderNote { get; set; }

    public virtual PatientFolder PatientFolder { get; set; } = null!;
    public virtual Doctor? Doctor { get; set; }
}