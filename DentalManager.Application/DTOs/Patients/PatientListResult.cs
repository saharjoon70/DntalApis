namespace DentalManager.Application.DTOs.Patients;

public class PatientListResult
{
    public List<PatientDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize == 0 ? 1 : (int)Math.Ceiling((double)Total / PageSize);

    public int TotalPatients { get; set; }
    public int TodayCount { get; set; }
    public int WithInsuranceCount { get; set; }
}