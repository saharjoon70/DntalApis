namespace DentalManager.Domain.Entities;

public class Bank
{
    public short Id { get; set; }
    public string Name { get; set; } = "";        // ملی، ملت، سامان، ...
    public string Code { get; set; } = "";        // melli, mellat, saman -> /bank/{Code}.png
    public string Color { get; set; } = "#0ea5b7";
    public bool IsActive { get; set; } = true;
    public byte SortOrder { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}