namespace DentalManager.Domain.Entities;

public class TreatmentPlan
{
    public string Id { get; set; } = $"plan_{Guid.NewGuid():N}";
    public long PatientFolderId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string StartDate { get; set; } = "";
    public string? EndDate { get; set; }
    public string Status { get; set; } = "planned"; // planned | in-progress | completed | cancelled
    public string? ToothNosJson { get; set; }       // "[11,12,21]"
    public string? DoctorId { get; set; }
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public PatientFolder PatientFolder { get; set; } = null!;
    public ICollection<TreatmentSession> Sessions { get; set; } = new List<TreatmentSession>();
}

public class TreatmentSession
{
    public string Id { get; set; } = $"sess_{Guid.NewGuid():N}";
    public long PatientFolderId { get; set; }
    public string? PlanId { get; set; }
    public int SessionNumber { get; set; }
    public string Title { get; set; } = "";
    public string SessionDate { get; set; } = "";
    public string? SessionTime { get; set; }
    public string Status { get; set; } = "scheduled"; // scheduled | done | cancelled
    public string? DoctorId { get; set; }
    public string? AssistantId { get; set; }
    public string? Note { get; set; }
    public int? AppointmentId { get; set; }

    public string? DiscountType { get; set; }       // percent | amount
    public decimal? DiscountValue { get; set; }
    public string? DiscountReason { get; set; }

    public string? InsuranceType { get; set; }      // percent | amount | none
    public decimal? InsuranceValue { get; set; }
    public string? InsuranceName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public PatientFolder PatientFolder { get; set; } = null!;
    public TreatmentPlan? Plan { get; set; }
}

public class OdontogramRecord
{
    public string Id { get; set; } = $"rec_{Guid.NewGuid():N}";
    public long PatientFolderId { get; set; }
    public string Kind { get; set; } = "treatment"; // status | treatment | diagnosis
    public int ToothNo { get; set; }
    public string Date { get; set; } = "";
    public string? Note { get; set; }
    public string? Operator { get; set; }

    // Status fields
    public string? GroupId { get; set; }
    public string? ItemId { get; set; }
    public string? ValueJson { get; set; }

    // Treatment fields
    public string? TreatmentId { get; set; }
    public string? TreatmentLabel { get; set; }
    public string? Category { get; set; }
    public string? Surface { get; set; }
    public string? Material { get; set; }

    // Diagnosis fields
    public string? PlanLabel { get; set; }
    public string? ClinicalDx { get; set; }
    public string? DxValue { get; set; }

    // Common Treatment & Diagnosis fields
    public decimal Price { get; set; }
    public string? Status { get; set; }             // done | planned | cancelled
    public string? PlanId { get; set; }
    public string? PlanTitle { get; set; }
    public string? SessionId { get; set; }
    public string? SessionDate { get; set; }
    public string? SessionTime { get; set; }
    public string? DoctorId { get; set; }
    public string? AssistantId { get; set; }
    public string? Time { get; set; }

    public string? DiscountType { get; set; }
    public decimal? DiscountValue { get; set; }
    public string? DiscountReason { get; set; }
    public decimal? DiscountAmount { get; set; }

    public string? InsuranceType { get; set; }
    public decimal? InsuranceValue { get; set; }
    public string? InsuranceName { get; set; }
    public decimal? InsuranceAmount { get; set; }
    public decimal? PatientAmount { get; set; }

    public string? RadiographId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public PatientFolder PatientFolder { get; set; } = null!;
}