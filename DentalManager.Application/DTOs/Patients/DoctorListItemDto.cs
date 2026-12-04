namespace DentalManager.Application.DTOs.Patients;

public class DoctorListItemDto
{
    public long Id { get; set; }                    // Doctor.Id
    public string UserId { get; set; } = null!;
    public string FullName { get; set; } = "";
    public string? Specialty { get; set; }
    public string? MedicalCode { get; set; }
}