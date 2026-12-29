namespace DentalManager.Domain.Entities;

public class PatientFolder
{
    // شناسه
    public long Id { get; set; }                              // ⭐ long (auto-increment)
    public string FileNo { get; set; } = null!;               // ⭐ عدد به صورت string، مثل "1001"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    // اطلاعات ضروری
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public bool Gender { get; set; }

    // اطلاعات تکمیلی مهم
    public string? NationalCode { get; set; }
    public string? MedicalConditionsJson { get; set; }
    public string? MedicalNote { get; set; }

    // بیمه
    public bool HasInsurance { get; set; }
    public int? InsuranceContractId { get; set; }
    public string? InsuranceNumber { get; set; }
    public bool IsActiveInsurance { get; set; }
    public DateOnly? InsuranceFromDate { get; set; }
    public DateOnly? InsuranceToDate { get; set; }
    public decimal? InsuranceCoverageLimit { get; set; }
    public decimal? InsuranceRemainingLimit { get; set; }
    public decimal? InsuranceFranchisePercent { get; set; }
    public DateTime? LastInsuranceInquiryAt { get; set; }

    // سایر
    public DateTime? BirthDate { get; set; }
    public string? BloodType { get; set; }
    public string? Job { get; set; }
    public string? Address { get; set; }
    public string? ReferralSource { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public virtual InsuranceContract? InsuranceContract { get; set; }   // ⭐
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<PatientRadiograph> Radiographs { get; set; } = new List<PatientRadiograph>();
    public virtual ICollection<PatientConsent> Consents { get; set; } = new List<PatientConsent>();

}