namespace DentalManager.Application.DTOs.Discounts;

public class DiscountPresetDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Type { get; set; } = "percent"; // percent | amount
    public decimal Value { get; set; }
    public string Color { get; set; } = "#0ea5b7";
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

public class DiscountPresetCreateDto
{
    public string Title { get; set; } = "";
    public string Type { get; set; } = "percent";
    public decimal Value { get; set; }
    public string? Color { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; } = 0;
}

public class DiscountPresetUpdateDto
{
    public string? Title { get; set; }
    public string? Type { get; set; }
    public decimal? Value { get; set; }
    public string? Color { get; set; }
    public bool? IsActive { get; set; }
    public int? SortOrder { get; set; }
}