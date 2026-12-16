namespace DentalManager.Application.DTOs.Appointments;

public class AppointmentDto
{
    public int Id { get; set; }
    public string? TreatmentSessionId { get; set; }
    public long PatientId { get; set; } // همان PatientFolderId
    public string PatientName { get; set; } = "";
    public string PatientPhone { get; set; } = "";

    public long DoctorId { get; set; }
    public string DoctorName { get; set; } = "";
    public string? DoctorSpecialty { get; set; }

    public int? ServiceId { get; set; }

    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public int DurationMinutes { get; set; }
    public DateTime ScheduledAt { get; set; }

    public string Status { get; set; } = "confirmed";
    public short StatusCode { get; set; }

    public string? TreatmentTitle { get; set; }
    public string? TreatmentPlanTitle { get; set; }
    public int? SessionNumber { get; set; }
    public int? TotalSessions { get; set; }

    public string? Note { get; set; }
    public string? CancelReason { get; set; }
    public string? NoShowReason { get; set; }
    public string? CompletedNote { get; set; }
    public string? MovedFrom { get; set; }
    public string? MovedTo { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class AppointmentCreateDto
{
    public long PatientId { get; set; } // PatientFolderId
    public long DoctorId { get; set; }
    public int? ServiceId { get; set; }

    public string Date { get; set; } = null!;
    public string Time { get; set; } = null!;
    public int DurationMinutes { get; set; } = 30;
    public DateTime? ScheduledAt { get; set; }

    public string? TreatmentTitle { get; set; }
    public string? TreatmentPlanTitle { get; set; }
    public int? SessionNumber { get; set; }
    public int? TotalSessions { get; set; }
    public string? Note { get; set; }
}

public class AppointmentUpdateDto
{
    public long? PatientId { get; set; }
    public long? DoctorId { get; set; }
    public int? ServiceId { get; set; }

    public string? Date { get; set; }
    public string? Time { get; set; }
    public int? DurationMinutes { get; set; }
    public DateTime? ScheduledAt { get; set; }

    public string? TreatmentTitle { get; set; }
    public string? TreatmentPlanTitle { get; set; }
    public int? SessionNumber { get; set; }
    public int? TotalSessions { get; set; }
    public string? Note { get; set; }
}

public class AppointmentStatusChangeDto
{
    public string Status { get; set; } = null!;
    public string? Reason { get; set; }
    public string? CompletedNote { get; set; }
    public string? NewDate { get; set; }
    public string? NewTime { get; set; }
    public string? MovedFromLabel { get; set; }
    public string? MovedToLabel { get; set; }
}

public class AppointmentQueryDto
{
    public string? MonthPrefix { get; set; }
    public string? Date { get; set; }
    public long? DoctorId { get; set; }
    public long? PatientId { get; set; }
    public string? Search { get; set; }
}