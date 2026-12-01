namespace DentalManager.Application.DTOs.Services;

public class ServiceListResult
{
    public List<ServiceDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize == 0 ? 1 : (int)Math.Ceiling((double)Total / PageSize);

    // KPI
    public int TotalServices { get; set; }
    public int ActiveServices { get; set; }
    public int TotalCategories { get; set; }
}