namespace DentalManager.Domain.Entities;

public class DiscountPreset
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DiscountValueType Type { get; set; } = DiscountValueType.Percent; // byte: 1=Percent, 2=Amount
    public decimal Value { get; set; }
    public string Color { get; set; } = "#0ea5b7";
    public bool IsActive { get; set; } = true;
    public byte SortOrder { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}