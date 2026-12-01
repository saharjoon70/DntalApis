namespace DentalManager.Application.DTOs.Patients;

public class CheckDuplicateRequestDto
{
    public string? Phone { get; set; }
    public string? NationalCode { get; set; }
}

public class CheckDuplicateResultDto
{
    public bool IsDuplicate { get; set; }
    public PatientDto? ExistingPatient { get; set; }
}