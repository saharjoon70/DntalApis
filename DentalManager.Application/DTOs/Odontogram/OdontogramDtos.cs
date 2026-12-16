using System.Text.Json;

namespace DentalManager.Application.DTOs.Odontogram;

public class PatientChartBundleDto
{
    public List<TreatmentPlanDto> Plans { get; set; } = new();
    public List<TreatmentSessionDto> Sessions { get; set; } = new();
    public List<OdontogramRecordDto> Records { get; set; } = new();
}

public class TreatmentPlanDto
{
    public string Id { get; set; } = "";
    public string PatientId { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string StartDate { get; set; } = "";
    public string? EndDate { get; set; }
    public string Status { get; set; } = "planned";
    public List<int> ToothNos { get; set; } = new();
    public string? DoctorId { get; set; }
    public string? Color { get; set; }
    public long CreatedAt { get; set; }
    public long UpdatedAt { get; set; }
}

public class TreatmentSessionDto
{
    public string Id { get; set; } = "";
    public int? AppointmentId { get; set; }
    public string PatientId { get; set; } = "";
    public string? PlanId { get; set; }
    public int SessionNumber { get; set; }
    public string Title { get; set; } = "";
    public string SessionDate { get; set; } = "";
    public string? SessionTime { get; set; }
    public string Status { get; set; } = "scheduled";
    public string? DoctorId { get; set; }
    public string? AssistantId { get; set; }
    public string? Note { get; set; }
    public string? DiscountType { get; set; }
    public decimal? DiscountValue { get; set; }
    public string? DiscountReason { get; set; }
    public string? InsuranceType { get; set; }
    public decimal? InsuranceValue { get; set; }
    public string? InsuranceName { get; set; }
    public long CreatedAt { get; set; }
    public long UpdatedAt { get; set; }
}

public class OdontogramRecordDto
{
    public string Id { get; set; } = "";
    public string Kind { get; set; } = "treatment";
    public string PatientId { get; set; } = "";
    public int ToothNo { get; set; }
    public string Date { get; set; } = "";
    public string Note { get; set; } = "";
    public string? Operator { get; set; }
    public long CreatedAt { get; set; }

    // Status
    public string? GroupId { get; set; }
    public string? ItemId { get; set; }
    public JsonElement? Value { get; set; }

    // Treatment
    public string? TreatmentId { get; set; }
    public string? TreatmentLabel { get; set; }
    public string? Category { get; set; }
    public string? Surface { get; set; }
    public string? Material { get; set; }

    // Diagnosis
    public string? PlanLabel { get; set; }
    public string? ClinicalDx { get; set; }
    public string? DxValue { get; set; }

    // Common
    public decimal Price { get; set; }
    public string? Status { get; set; }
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
}