namespace DentalManager.Application.DTOs.Services;

public class ServiceDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public bool NeedsSurface { get; set; }
    public bool NeedsMaterial { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";

    // قیمت‌ها به تفکیک گروه تعرفه
    public List<ServiceTariffDto> Tariffs { get; set; } = new();
}

public class ServiceTariffDto
{
    public int TariffGroupId { get; set; }
    public string TariffGroupName { get; set; } = "";
    public string TariffGroupCode { get; set; } = "";
    public decimal Price { get; set; }
}