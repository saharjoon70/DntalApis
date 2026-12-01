namespace DentalManager.Application.DTOs.Patients;

public class PatientDto
{
    public long Id { get; set; }                             // ⭐ long
    public string FileNo { get; set; } = null!;
    public string FullName { get; set; } = "";

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Gender { get; set; } = "male";

    public string? NationalCode { get; set; }
    public List<string> MedicalConditions { get; set; } = new();
    public string? MedicalNote { get; set; }

    public bool HasInsurance { get; set; }
    public int? InsuranceContractId { get; set; }
    public string? InsuranceContractName { get; set; }      // ⭐ نام بیمه (برای نمایش)
    public string? InsuranceContractCode { get; set; }      // ⭐ کد بیمه
    public decimal? InsuranceContractCoveragePercent { get; set; }   // ⭐
    public decimal? InsuranceContractFranchisePercent { get; set; }  // ⭐
    public string? InsuranceNumber { get; set; }
    public bool IsActiveInsurance { get; set; }
    public DateOnly? InsuranceFromDate { get; set; }
    public DateOnly? InsuranceToDate { get; set; }
    public decimal? InsuranceCoverageLimit { get; set; }
    public decimal? InsuranceRemainingLimit { get; set; }
    public decimal? InsuranceFranchisePercent { get; set; }

    public DateTime? BirthDate { get; set; }
    public int? Age { get; set; }
    public string? BloodType { get; set; }
    public string? Job { get; set; }
    public string? Address { get; set; }
    public string? ReferralSource { get; set; }
    public string? Notes { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public AppointmentSummaryDto? LastAppointment { get; set; }
}

public class AppointmentSummaryDto
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public short Status { get; set; }                        // ⭐ short
    public string? VisitType { get; set; }
    public string DoctorName { get; set; } = "";
}