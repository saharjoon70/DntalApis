namespace DentalManager.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }

    
    public long PatientFolderId { get; set; }             // ⭐ long
    public long DoctorId { get; set; }                    // long (Doctor.Id)

    public DateTime ScheduledAt { get; set; }
    public short Status { get; set; } = 0;                 // ⭐ short: 0=Scheduled, 1=Completed, 2=Cancelled, 3=NoShow
    public string? VisitType { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual PatientFolder PatientFolder { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
}