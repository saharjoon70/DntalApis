using System.ComponentModel.DataAnnotations;

namespace DentalManager.Domain.Entities;

public class Doctor
{
    public long Id { get; set; }
    public string UserId { get; set; } = null!;
    public string? MedicalCode { get; set; }
    public string? Specialty { get; set; }

    public byte[]? SignatureImage { get; set; }
    [MaxLength(50)]
    public string? SignatureContentType { get; set; }

    public byte[]? StampImage { get; set; }
    [MaxLength(50)]
    public string? StampContentType { get; set; }

    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<ServiceDoctor> ServiceDoctors { get; set; } = new List<ServiceDoctor>();
}