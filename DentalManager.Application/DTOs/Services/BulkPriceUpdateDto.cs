namespace DentalManager.Application.DTOs.Services;

public class BulkPriceUpdateDto
{
    public List<int> ServiceIds { get; set; } = new();
    public string Type { get; set; } = "fixed";           // "fixed" | "percent"
    public string Direction { get; set; } = "increase";   // "increase" | "decrease"
    public decimal Value { get; set; }
    public int? TargetTariffGroupId { get; set; }         // null = همه‌ی گروه‌ها
}