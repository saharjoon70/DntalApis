using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Services;

public class ServiceUpdateDto
{
    [MaxLength(200)] public string? Name { get; set; }
    [MaxLength(1000)] public string? Description { get; set; }
    [MaxLength(50)] public string? Icon { get; set; }
    public bool? NeedsSurface { get; set; }
    public bool? NeedsMaterial { get; set; }
    public bool? IsActive { get; set; }
    public int? SortOrder { get; set; }
    public int? CategoryId { get; set; }

    // به‌روزرسانی پزشکان انجام‌دهنده و قیمت‌هایشان
    public List<DoctorServiceItemDto>? Doctors { get; set; }
}