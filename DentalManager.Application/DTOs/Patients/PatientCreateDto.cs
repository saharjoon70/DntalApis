using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Patients;

public class PatientCreateDto
{
    [Required, MaxLength(100)] public string FirstName { get; set; } = null!;
    [Required, MaxLength(100)] public string LastName { get; set; } = null!;
    [Required, MaxLength(20)] public string Phone { get; set; } = null!;
    public string Gender { get; set; } = "male";

    [MaxLength(10)] public string? NationalCode { get; set; }
    public List<string> MedicalConditions { get; set; } = new();
    [MaxLength(2000)] public string? MedicalNote { get; set; }

    public bool HasInsurance { get; set; }
    [MaxLength(50)] // به جای InsuranceType
    public int? InsuranceContractId { get; set; }
    [MaxLength(50)] public string? InsuranceNumber { get; set; }
    public bool IsActiveInsurance { get; set; } = true;
    public DateOnly? InsuranceFromDate { get; set; }
    public DateOnly? InsuranceToDate { get; set; }
    public decimal? InsuranceCoverageLimit { get; set; }
    public decimal? InsuranceRemainingLimit { get; set; }
    public decimal? InsuranceFranchisePercent { get; set; }

    public DateTime? BirthDate { get; set; }
    [MaxLength(10)] public string? BloodType { get; set; }
    [MaxLength(200)] public string? Job { get; set; }
    [MaxLength(500)] public string? Address { get; set; }
    [MaxLength(50)] public string? ReferralSource { get; set; }
    [MaxLength(2000)] public string? Notes { get; set; }

    // ملاقات
    public long? AppointmentDoctorId { get; set; }
    public DateTime? AppointmentScheduledAt { get; set; }
    [MaxLength(50)] public string? AppointmentVisitType { get; set; }
    [MaxLength(1000)] public string? AppointmentNotes { get; set; }
}