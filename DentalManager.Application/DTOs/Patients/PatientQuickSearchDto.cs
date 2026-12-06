namespace DentalManager.Application.DTOs.Patients;

public class PatientQuickSearchDto
{
    public long Id { get; set; }
    public string? FileNo { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? NationalCode { get; set; }
}