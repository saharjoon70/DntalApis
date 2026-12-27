using System.ComponentModel.DataAnnotations;

namespace DentalManager.Domain.Entities;

public enum ClinicType : byte
{
    PrivateOffice = 1, // مطب خصوصی
    Clinic = 2,        // کلینیک / درمانگاه
    Polyclinic = 3     // پلی‌کلینیک / مرکز تخصصی
}

public class Clinic
{
    public int Id { get; set; }
    public ClinicType Type { get; set; } = ClinicType.PrivateOffice;
    public string Name { get; set; } = "";
    public string TechnicalManagerName { get; set; } = "";
    public string MedicalSystemCode { get; set; } = "";
    public string? EstablishmentLicenseNo { get; set; }
    public string? NationalEconomicCode { get; set; }

    public string Phone { get; set; } = "";
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }

    public string? Province { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string Address { get; set; } = "";
    public string? WorkingHours { get; set; }

    public string Currency { get; set; } = "IRT"; // IRT (تومان) یا IRR (ریال)

    public byte[]? LogoData { get; set; }
    public string? LogoContentType { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[]? SignatureImage { get; set; }
    [MaxLength(50)]
    public string? SignatureContentType { get; set; }

    public byte[]? StampImage { get; set; }
    [MaxLength(50)]
    public string? StampContentType { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ClinicSubscription? Subscription { get; set; }
}