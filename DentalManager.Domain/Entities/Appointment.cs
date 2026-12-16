

namespace DentalManager.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }

    public long PatientFolderId { get; set; }             // همان FK قبلی به PatientFolder
    public long DoctorId { get; set; }                    // FK به Doctor.Id
    public int? ServiceId { get; set; }                   // اختیاری: خدمت انتخاب‌شده

    public DateTime ScheduledAt { get; set; }
    public short Status { get; set; } = AppointmentStatus.Scheduled; // 0=Scheduled, 1=Completed, 2=Cancelled, 3=NoShow, 4=Moved
    public string? VisitType { get; set; }                // عنوان درمان / خدمت
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? TreatmentSessionId { get; set; }

    // ===== فیلدهای تکمیلی تقویم و مدیریت نوبت =====
    public string? Date { get; set; }                     // تاریخ شمسی yyyy-MM-dd
    public string? Time { get; set; }                     // ساعت HH:mm
    public int DurationMinutes { get; set; } = 30;
    public string? TreatmentPlanTitle { get; set; }
    public int? SessionNumber { get; set; }
    public int? TotalSessions { get; set; }
    public string? CancelReason { get; set; }
    public string? NoShowReason { get; set; }
    public string? CompletedNote { get; set; }
    public string? MovedFrom { get; set; }
    public string? MovedTo { get; set; }
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual PatientFolder PatientFolder { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual Service? Service { get; set; }
}