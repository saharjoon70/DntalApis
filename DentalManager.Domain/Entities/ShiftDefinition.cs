namespace DentalManager.Domain.Entities;

public class ShiftDefinition
{
    public int Id { get; set; }
    public string Key { get; set; } = null!;       // morning, noon, afternoon, night, full, off, custom_...
    public string Name { get; set; } = null!;      // صبح، ظهر، عصر، ...
    public string Icon { get; set; } = "🕐";
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public bool IsSystem { get; set; }
    public int SortOrder { get; set; }
}