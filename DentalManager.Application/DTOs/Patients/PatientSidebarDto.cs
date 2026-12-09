namespace DentalManager.Application.DTOs.Patients;

public class PatientSidebarItemDto
{
    public long Id { get; set; }
    public string FileNo { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Gender { get; set; } = "female"; // "male" | "female"
    public int? Age { get; set; }
    public bool HasInsurance { get; set; }
    public int Visits { get; set; }
}

public class PatientSidebarResultDto
{
    public List<PatientSidebarItemDto> Items { get; set; } = new();
    public int Total { get; set; }
    public bool HasMore { get; set; }
}