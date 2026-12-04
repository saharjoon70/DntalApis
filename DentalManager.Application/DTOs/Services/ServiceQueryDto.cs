namespace DentalManager.Application.DTOs.Services;

public class ServiceQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public long? DoctorId { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}