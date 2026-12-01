using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Services;

public class ServiceCreateDto
{
    [Required, MaxLength(100)] public string Code { get; set; } = null!;
    [Required, MaxLength(200)] public string Name { get; set; } = null!;
    [MaxLength(1000)] public string? Description { get; set; }
    [MaxLength(50)] public string? Icon { get; set; }
    public bool NeedsSurface { get; set; }
    public bool NeedsMaterial { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    [Required] public int CategoryId { get; set; }

    // قیمت‌ها (اختیاری — می‌توان بعداً اضافه کرد)
    public List<ServiceTariffCreateDto> Tariffs { get; set; } = new();
}

public class ServiceTariffCreateDto
{
    public int TariffGroupId { get; set; }
    public decimal Price { get; set; }
}